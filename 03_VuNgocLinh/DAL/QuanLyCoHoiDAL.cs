using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyCoHoi (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: COHOI, COHOI_SANPHAM, SANPHAM, KHACHHANG, NHANVIEN, TAIKHOAN, VAITRO, BAOGIA, HOATDONG, DONHANG, NHATKY.
    ///
    /// Trạng thái cơ hội: DANG_MO | THANH_CONG | THAT_BAI | DA_DONG.
    ///   - Chỉ sửa được cơ hội ĐANG MỞ; cơ hội đã đóng phải mở lại trước.
    ///   - THAT_BAI bắt buộc có lý do (ràng buộc CK_COHOI_THATBAI).
    ///   - Chỉ xóa được cơ hội chưa có báo giá và chưa có hoạt động / lịch hẹn; còn lại thì đóng.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch.
    /// </summary>
    public static class QuanLyCoHoiDAL
    {
        private const string KhongTimThay = "Không tìm thấy cơ hội (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Toàn bộ cơ hội (đang mở trước, hạn chốt gần nhất trước), kèm số báo giá, số hoạt động và sản phẩm quan tâm.</summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MACH, c.MAKH, kh.TENDONVI, c.MANV_PHUTRACH AS MANV, nv.HOTEN AS TEN_NV, " +
                "       c.MANV_TAO, nt.HOTEN AS TEN_NV_TAO, c.TENCOHOI, c.NHUCAU, c.GIATRIDUKIEN, c.NGAYDUKIENCHOT, " +
                "       c.GIAIDOAN, c.TYLETHANHCONG, c.NGUONCOHOI, c.TRANGTHAI, c.LYDOTHATBAI, c.GHICHU, c.NGAYTAO, " +
                "       (SELECT COUNT(*) FROM BAOGIA b WHERE b.MACH = c.MACH) AS SO_BAOGIA, " +
                "       (SELECT COUNT(*) FROM HOATDONG h WHERE h.MACH = c.MACH) AS SO_HOATDONG, " +
                "       STUFF((SELECT N', ' + sp.TENSP FROM COHOI_SANPHAM cs " +
                "              JOIN SANPHAM sp ON sp.MASP = cs.MASP WHERE cs.MACH = c.MACH ORDER BY sp.TENSP " +
                "              FOR XML PATH(N''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'') AS SAN_PHAM " +
                "FROM COHOI c " +
                "JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "JOIN NHANVIEN nv ON nv.MANV = c.MANV_PHUTRACH " +
                "JOIN NHANVIEN nt ON nt.MANV = c.MANV_TAO " +
                "ORDER BY CASE c.TRANGTHAI WHEN 'DANG_MO' THEN 0 ELSE 1 END, " +
                "         CASE WHEN c.NGAYDUKIENCHOT IS NULL THEN 1 ELSE 0 END, c.NGAYDUKIENCHOT, c.NGAYTAO DESC");
        }

        /// <summary>Khách hàng đang hoạt động (để chọn khi tạo cơ hội).</summary>
        public static DataTable LayKhachHang()
        {
            return DataProvider.ExecuteQuery(
                "SELECT MAKH, MAKHNOIBO, TENDONVI FROM KHACHHANG WHERE TRANGTHAI = 'HOAT_DONG' ORDER BY TENDONVI");
        }

        /// <summary>
        /// Sản phẩm đang bán, cộng thêm các sản phẩm đã gắn với cơ hội maCH (kể cả đã ngừng bán)
        /// để khi sửa không làm mất lựa chọn cũ. maCH = 0: chỉ lấy sản phẩm đang bán.
        /// </summary>
        public static DataTable LaySanPham(int maCH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT sp.MASP, sp.MASPNOIBO, sp.TENSP FROM SANPHAM sp " +
                "WHERE sp.TRANGTHAI = 'DANG_BAN' " +
                "   OR sp.MASP IN (SELECT MASP FROM COHOI_SANPHAM WHERE MACH = @ch) " +
                "ORDER BY sp.TENSP",
                new SqlParameter("@ch", maCH));
        }

        /// <summary>MASP đã gắn với cơ hội.</summary>
        public static DataTable LaySanPhamDaChon(int maCH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT MASP FROM COHOI_SANPHAM WHERE MACH = @ch",
                new SqlParameter("@ch", maCH));
        }

        /// <summary>MATK theo tên đăng nhập; null nếu không có (dùng để ghi nhật ký).</summary>
        public static int? LayMaTaiKhoan(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return null;
            object v = DataProvider.ExecuteScalar(
                "SELECT MATK FROM TAIKHOAN WHERE TENDANGNHAP = @u",
                new SqlParameter("@u", tenDangNhap));
            return v == null ? (int?)null : Convert.ToInt32(v);
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Tạo cơ hội (trạng thái ĐANG MỞ) kèm sản phẩm quan tâm; trả về MACH mới.</summary>
        public static int ThemCoHoi(CoHoiInput ch, int maNvTao, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenKh = LayTenKhachHang(conn, tran, ch.MaKH);
                string tenNv = LayTenNhanVienPhuTrach(conn, tran, ch.MaNVPhuTrach);

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO COHOI (MAKH, MANV_PHUTRACH, MANV_TAO, TENCOHOI, NHUCAU, GIATRIDUKIEN, NGAYDUKIENCHOT, " +
                    "                   GIAIDOAN, TYLETHANHCONG, NGUONCOHOI, GHICHU) " +
                    "OUTPUT inserted.MACH " +
                    "VALUES (@kh, @pt, @tao, @ten, @nc, @gt, @ngay, @gd, @tl, @nguon, @gc)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@kh", ch.MaKH);
                    cmd.Parameters.AddWithValue("@pt", ch.MaNVPhuTrach);
                    cmd.Parameters.AddWithValue("@tao", maNvTao);
                    GanThamSoChung(cmd, ch);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                GhiSanPham(conn, tran, maMoi, ch.DanhSachMaSP);

                GhiNhatKy(conn, tran, nguoiThucHien, "THEM", maMoi, null,
                    "TENCOHOI=" + ch.TenCoHoi + ";GIATRI=" + ch.GiaTriDuKien.ToString("0"),
                    "Tạo cơ hội " + ch.TenCoHoi + " cho khách hàng " + tenKh + ", giao " + tenNv);
            });
            return maMoi;
        }

        /// <summary>Sửa cơ hội đang mở và thay toàn bộ danh sách sản phẩm quan tâm. Không đổi khách hàng / người phụ trách.</summary>
        public static void SuaCoHoi(CoHoiInput ch, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string trangThai, giaiDoanCu;
                decimal giaTriCu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TRANGTHAI, ISNULL(GIAIDOAN, N''), GIATRIDUKIEN FROM COHOI WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", ch.MaCH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        trangThai = rd.GetString(0);
                        giaiDoanCu = rd.GetString(1);
                        giaTriCu = rd.GetDecimal(2);
                    }
                }
                if (trangThai != "DANG_MO")
                    throw new InvalidOperationException("Cơ hội đã đóng nên không sửa được. Hãy mở lại cơ hội trước.");

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE COHOI SET TENCOHOI = @ten, NHUCAU = @nc, GIATRIDUKIEN = @gt, NGAYDUKIENCHOT = @ngay, " +
                    "GIAIDOAN = @gd, TYLETHANHCONG = @tl, NGUONCOHOI = @nguon, GHICHU = @gc " +
                    "WHERE MACH = @id", conn, tran))
                {
                    GanThamSoChung(cmd, ch);
                    cmd.Parameters.AddWithValue("@id", ch.MaCH);
                    cmd.ExecuteNonQuery();
                }

                GhiSanPham(conn, tran, ch.MaCH, ch.DanhSachMaSP);

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", ch.MaCH,
                    "GIAIDOAN=" + giaiDoanCu + ";GIATRI=" + giaTriCu.ToString("0"),
                    "GIAIDOAN=" + (ch.GiaiDoan ?? string.Empty).Trim() + ";GIATRI=" + ch.GiaTriDuKien.ToString("0"),
                    "Cập nhật cơ hội " + ch.TenCoHoi);
            });
        }

        /// <summary>
        /// Đóng cơ hội đang mở với kết quả THANH_CONG | THAT_BAI | DA_DONG.
        /// THAT_BAI: lyDo bắt buộc, lưu vào LYDOTHATBAI. Các kết quả khác: lyDo (nếu có) nối vào GHICHU.
        /// </summary>
        public static void DongCoHoi(int maCH, string trangThaiMoi, string lyDo, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ten, trangThai;
                using (SqlCommand cmd = new SqlCommand("SELECT TENCOHOI, TRANGTHAI FROM COHOI WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        ten = rd.GetString(0);
                        trangThai = rd.GetString(1);
                    }
                }
                if (trangThai != "DANG_MO")
                    throw new InvalidOperationException("Cơ hội này đã được đóng trước đó. Hãy làm mới danh sách.");

                bool thatBai = trangThaiMoi == "THAT_BAI";
                using (SqlCommand cmd = new SqlCommand(
                    thatBai
                        ? "UPDATE COHOI SET TRANGTHAI = @t, LYDOTHATBAI = @ly WHERE MACH = @id"
                        : "UPDATE COHOI SET TRANGTHAI = @t, " +
                          "GHICHU = CASE WHEN @ly IS NULL THEN GHICHU " +
                          "              ELSE LEFT(ISNULL(GHICHU + N' | ', N'') + @ly, 500) END " +
                          "WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@t", trangThaiMoi);
                    cmd.Parameters.AddWithValue("@ly", string.IsNullOrWhiteSpace(lyDo) ? (object)DBNull.Value : lyDo.Trim());
                    cmd.Parameters.AddWithValue("@id", maCH);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", maCH,
                    "TRANGTHAI=DANG_MO", "TRANGTHAI=" + trangThaiMoi,
                    "Đóng cơ hội " + ten + (string.IsNullOrWhiteSpace(lyDo) ? string.Empty : ": " + lyDo.Trim()));
            });
        }

        /// <summary>Mở lại cơ hội đã đóng (xóa lý do thất bại). Không mở lại được nếu đã phát sinh đơn hàng từ cơ hội này.</summary>
        public static void MoLaiCoHoi(int maCH, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ten, trangThai;
                using (SqlCommand cmd = new SqlCommand("SELECT TENCOHOI, TRANGTHAI FROM COHOI WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        ten = rd.GetString(0);
                        trangThai = rd.GetString(1);
                    }
                }
                if (trangThai == "DANG_MO")
                    throw new InvalidOperationException("Cơ hội này đang mở sẵn. Hãy làm mới danh sách.");

                int soDon;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM DONHANG dh JOIN BAOGIA b ON b.MABG = dh.MABG WHERE b.MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    soDon = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (soDon > 0)
                    throw new InvalidOperationException("Cơ hội đã phát sinh " + soDon + " đơn hàng nên không thể mở lại.");

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE COHOI SET TRANGTHAI = 'DANG_MO', LYDOTHATBAI = NULL WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", maCH,
                    "TRANGTHAI=" + trangThai, "TRANGTHAI=DANG_MO", "Mở lại cơ hội " + ten);
            });
        }

        /// <summary>Xóa hẳn cơ hội (kèm liên kết sản phẩm). Chỉ khi chưa có báo giá và chưa có hoạt động / lịch hẹn nào gắn với nó.</summary>
        public static void XoaCoHoi(int maCH, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ten;
                using (SqlCommand cmd = new SqlCommand("SELECT TENCOHOI FROM COHOI WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    object o = cmd.ExecuteScalar();
                    if (o == null) throw new InvalidOperationException(KhongTimThay);
                    ten = Convert.ToString(o);
                }

                int soBaoGia, soHoatDong;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT (SELECT COUNT(*) FROM BAOGIA WHERE MACH = @id), (SELECT COUNT(*) FROM HOATDONG WHERE MACH = @id)",
                    conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        rd.Read();
                        soBaoGia = rd.GetInt32(0);
                        soHoatDong = rd.GetInt32(1);
                    }
                }
                if (soBaoGia > 0 || soHoatDong > 0)
                {
                    throw new InvalidOperationException(
                        "Cơ hội đã có " + soBaoGia + " báo giá và " + soHoatDong +
                        " hoạt động / lịch hẹn nên không xóa được. Hãy đóng cơ hội thay vì xóa.");
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM COHOI_SANPHAM WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    cmd.ExecuteNonQuery();
                }
                using (SqlCommand cmd = new SqlCommand("DELETE FROM COHOI WHERE MACH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maCH);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "XOA", maCH, "TENCOHOI=" + ten, null, "Xóa cơ hội " + ten);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private static string LayTenKhachHang(SqlConnection conn, SqlTransaction tran, int maKH)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TENDONVI FROM KHACHHANG WHERE MAKH = @k AND TRANGTHAI = 'HOAT_DONG'", conn, tran))
            {
                cmd.Parameters.AddWithValue("@k", maKH);
                object o = cmd.ExecuteScalar();
                if (o == null)
                    throw new InvalidOperationException("Khách hàng không tồn tại hoặc đã ngừng giao dịch.");
                return Convert.ToString(o);
            }
        }

        /// <summary>Người phụ trách phải đang làm việc và có tài khoản vai trò NVKD hoặc QLKD.</summary>
        private static string LayTenNhanVienPhuTrach(SqlConnection conn, SqlTransaction tran, int maNV)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT nv.HOTEN FROM NHANVIEN nv " +
                "WHERE nv.MANV = @nv AND nv.TRANGTHAILAMVIEC = 'DANG_LAM' " +
                "  AND EXISTS (SELECT 1 FROM TAIKHOAN tk JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "              WHERE tk.MANV = nv.MANV AND vt.KYHIEUVAITRO IN ('NVKD', 'QLKD', 'NHAN_VIEN_KINH_DOANH', 'QUAN_LY_KINH_DOANH'))", conn, tran))
            {
                cmd.Parameters.AddWithValue("@nv", maNV);
                object o = cmd.ExecuteScalar();
                if (o == null)
                    throw new InvalidOperationException("Nhân viên phụ trách không hợp lệ: phải đang làm việc và là nhân viên / quản lý kinh doanh.");
                return Convert.ToString(o);
            }
        }

        /// <summary>Thay toàn bộ liên kết sản phẩm quan tâm của cơ hội bằng danh sách mới (bỏ trùng).</summary>
        private static void GhiSanPham(SqlConnection conn, SqlTransaction tran, int maCH, IList<int> dsMaSP)
        {
            using (SqlCommand cmd = new SqlCommand("DELETE FROM COHOI_SANPHAM WHERE MACH = @ch", conn, tran))
            {
                cmd.Parameters.AddWithValue("@ch", maCH);
                cmd.ExecuteNonQuery();
            }

            if (dsMaSP == null) return;
            HashSet<int> daThem = new HashSet<int>();
            foreach (int sp in dsMaSP)
            {
                if (!daThem.Add(sp)) continue;
                using (SqlCommand cmd = new SqlCommand("INSERT INTO COHOI_SANPHAM (MACH, MASP) VALUES (@ch, @sp)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ch", maCH);
                    cmd.Parameters.AddWithValue("@sp", sp);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void GanThamSoChung(SqlCommand cmd, CoHoiInput ch)
        {
            cmd.Parameters.AddWithValue("@ten", ch.TenCoHoi);
            cmd.Parameters.AddWithValue("@nc", Gt(ch.NhuCau));

            SqlParameter gt = cmd.Parameters.Add("@gt", SqlDbType.Decimal);
            gt.Precision = 18;
            gt.Scale = 2;
            gt.Value = ch.GiaTriDuKien;

            SqlParameter ngay = cmd.Parameters.Add("@ngay", SqlDbType.Date);
            ngay.Value = ch.NgayDuKienChot.HasValue ? (object)ch.NgayDuKienChot.Value.Date : DBNull.Value;

            cmd.Parameters.AddWithValue("@gd", Gt(ch.GiaiDoan));

            SqlParameter tl = cmd.Parameters.Add("@tl", SqlDbType.Decimal);
            tl.Precision = 5;
            tl.Scale = 2;
            tl.Value = ch.TyLeThanhCong;

            cmd.Parameters.AddWithValue("@nguon", Gt(ch.NguonCoHoi));
            cmd.Parameters.AddWithValue("@gc", Gt(ch.GhiChu));
        }

        /// <summary>Chuỗi rỗng / khoảng trắng → NULL của CSDL.</summary>
        private static object Gt(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
        }

        private static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien, string hanhDong,
                                      long maDich, string cu, string moi, string ghiChu)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, MABANGHITACDONG, DULIEUCU, DULIEUMOI, GHICHU) " +
                "VALUES (@tk, @hd, 'COHOI', @dich, @cu, @moi, @gc)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tk", nguoiThucHien.HasValue ? (object)nguoiThucHien.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@hd", hanhDong);
                cmd.Parameters.AddWithValue("@dich", maDich);
                cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cu) ? (object)DBNull.Value : cu);
                cmd.Parameters.AddWithValue("@moi", string.IsNullOrEmpty(moi) ? (object)DBNull.Value : moi);
                cmd.Parameters.AddWithValue("@gc", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
