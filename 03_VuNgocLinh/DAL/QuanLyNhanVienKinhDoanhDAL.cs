using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyNhanVienKinhDoanh (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: NHANVIEN, TAIKHOAN, VAITRO, KHACHHANG, COHOI, LEAD, DONHANG, CHITIEU_KINHDOANH, NHATKY.
    ///
    /// Nhân viên kinh doanh = nhân viên có tài khoản vai trò NVKD.
    /// Tiến độ chỉ tiêu tính giống trang Tổng quan (QuanLyKinhDoanhTongQuanDAL): tổng DONHANG.TONGTIEN
    /// (không tính đơn HUY) do nhân viên lập, NGAYDATHANG nằm trong kỳ chỉ tiêu.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch.
    /// </summary>
    public static class QuanLyNhanVienKinhDoanhDAL
    {
        private const string NhanVienKhongHopLe =
            "Nhân viên không hợp lệ: phải đang làm việc và có tài khoản vai trò Nhân viên kinh doanh.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Mỗi nhân viên kinh doanh một dòng: hồ sơ, khối lượng phụ trách và chỉ tiêu của kỳ chứa hôm nay (nếu có).</summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT nv.MANV, nv.MANVNOIBO, nv.HOTEN, nv.EMAILCONGVIEC, nv.SDT, nv.NGAYVAOLAM, nv.CHUCVU, nv.PHONGBAN, " +
                "       nv.TRANGTHAILAMVIEC, " +
                "       (SELECT COUNT(*) FROM KHACHHANG kh WHERE kh.MANV = nv.MANV AND kh.TRANGTHAI = 'HOAT_DONG') AS SO_KH, " +
                "       (SELECT COUNT(*) FROM COHOI c WHERE c.MANV_PHUTRACH = nv.MANV AND c.TRANGTHAI = 'DANG_MO') AS SO_CH_MO, " +
                "       (SELECT ISNULL(SUM(c.GIATRIDUKIEN), 0) FROM COHOI c " +
                "         WHERE c.MANV_PHUTRACH = nv.MANV AND c.TRANGTHAI = 'DANG_MO') AS GIATRI_CH_MO, " +
                "       (SELECT COUNT(*) FROM LEAD l WHERE l.MANV = nv.MANV " +
                "         AND l.TRANGTHAI NOT IN ('DA_CHUYEN_DOI', 'KHONG_PHU_HOP')) AS SO_LEAD, " +
                "       ct.MACHITIEU, ct.TUNGAY, ct.DENNGAY, ct.CHITIEUDOANHTHU AS CHI_TIEU, x.THUC_HIEN " +
                "FROM NHANVIEN nv " +
                "OUTER APPLY (SELECT TOP (1) c.MACHITIEU, c.TUNGAY, c.DENNGAY, c.CHITIEUDOANHTHU " +
                "             FROM CHITIEU_KINHDOANH c " +
                "             WHERE c.MANV = nv.MANV AND CAST(SYSDATETIME() AS DATE) BETWEEN c.TUNGAY AND c.DENNGAY " +
                "             ORDER BY c.TUNGAY DESC) ct " +
                "OUTER APPLY (SELECT ISNULL(SUM(dh.TONGTIEN), 0) AS THUC_HIEN FROM DONHANG dh " +
                "             WHERE ct.MACHITIEU IS NOT NULL AND dh.MANV = nv.MANV AND dh.TRANGTHAI <> 'HUY' " +
                "               AND dh.NGAYDATHANG >= ct.TUNGAY AND dh.NGAYDATHANG <= ct.DENNGAY) x " +
                "WHERE EXISTS (SELECT 1 FROM TAIKHOAN tk JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "              WHERE tk.MANV = nv.MANV AND vt.KYHIEUVAITRO IN ('NVKD', 'NHAN_VIEN_KINH_DOANH')) " +
                "ORDER BY nv.HOTEN");
        }

        /// <summary>Toàn bộ chỉ tiêu đã giao cho một nhân viên (kỳ mới nhất trước), kèm doanh số thực hiện của từng kỳ.</summary>
        public static DataTable LayChiTieu(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT ct.MACHITIEU, ct.MANV, ct.TUNGAY, ct.DENNGAY, ct.CHITIEUDOANHTHU AS CHI_TIEU, ct.GHICHU, " +
                "       tl.HOTEN AS NGUOI_THIETLAP, x.THUC_HIEN, " +
                "       CASE WHEN ct.TUNGAY > CAST(SYSDATETIME() AS DATE) THEN 1 ELSE 0 END AS CHUA_BAT_DAU, " +
                "       CASE WHEN CAST(SYSDATETIME() AS DATE) BETWEEN ct.TUNGAY AND ct.DENNGAY THEN 1 ELSE 0 END AS DANG_CHAY " +
                "FROM CHITIEU_KINHDOANH ct " +
                "JOIN NHANVIEN tl ON tl.MANV = ct.MANV_THIETLAP " +
                "CROSS APPLY (SELECT ISNULL(SUM(dh.TONGTIEN), 0) AS THUC_HIEN FROM DONHANG dh " +
                "             WHERE dh.MANV = ct.MANV AND dh.TRANGTHAI <> 'HUY' " +
                "               AND dh.NGAYDATHANG >= ct.TUNGAY AND dh.NGAYDATHANG <= ct.DENNGAY) x " +
                "WHERE ct.MANV = @nv " +
                "ORDER BY ct.TUNGAY DESC",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Khách hàng đang hoạt động kèm nhân viên đang phụ trách (để chọn phân công).</summary>
        public static DataTable LayKhachHangDeChon()
        {
            return DataProvider.ExecuteQuery(
                "SELECT kh.MAKH, kh.MAKHNOIBO, kh.TENDONVI, kh.TINHTHANH, kh.MANV, nv.HOTEN AS TEN_NV, " +
                "       (SELECT COUNT(*) FROM COHOI c WHERE c.MAKH = kh.MAKH AND c.TRANGTHAI = 'DANG_MO') AS SO_CH_MO " +
                "FROM KHACHHANG kh " +
                "JOIN NHANVIEN nv ON nv.MANV = kh.MANV " +
                "WHERE kh.TRANGTHAI = 'HOAT_DONG' " +
                "ORDER BY kh.TENDONVI");
        }

        /// <summary>Cơ hội đang mở kèm khách hàng và nhân viên đang phụ trách (để chọn phân công).</summary>
        public static DataTable LayCoHoiDeChon()
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MACH, c.TENCOHOI, kh.TENDONVI, c.GIATRIDUKIEN, c.GIAIDOAN, c.MANV_PHUTRACH AS MANV, nv.HOTEN AS TEN_NV " +
                "FROM COHOI c " +
                "JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "JOIN NHANVIEN nv ON nv.MANV = c.MANV_PHUTRACH " +
                "WHERE c.TRANGTHAI = 'DANG_MO' " +
                "ORDER BY kh.TENDONVI, c.TENCOHOI");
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
        //  PHÂN CÔNG
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Chuyển khách hàng cho nhân viên maNV. kemCoHoi = true thì các cơ hội ĐANG MỞ của khách hàng đó
        /// cũng chuyển theo. Khách đã thuộc maNV thì bỏ qua.
        /// </summary>
        public static KetQuaPhanCong PhanCongKhachHang(int maNV, IList<int> dsMaKH, bool kemCoHoi, int? nguoiThucHien)
        {
            KetQuaPhanCong kq = new KetQuaPhanCong();
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenNv = LayTenNhanVienNhan(conn, tran, maNV);

                foreach (int maKH in dsMaKH)
                {
                    string tenKh;
                    int manvCu;
                    using (SqlCommand cmd = new SqlCommand("SELECT TENDONVI, MANV FROM KHACHHANG WHERE MAKH = @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maKH);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) continue;          // khách hàng đã bị xóa: bỏ qua
                            tenKh = rd.GetString(0);
                            manvCu = rd.GetInt32(1);
                        }
                    }

                    if (manvCu != maNV)
                    {
                        using (SqlCommand cmd = new SqlCommand("UPDATE KHACHHANG SET MANV = @nv WHERE MAKH = @id", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@nv", maNV);
                            cmd.Parameters.AddWithValue("@id", maKH);
                            cmd.ExecuteNonQuery();
                        }
                        kq.SoKhachHang++;
                        GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "KHACHHANG", maKH,
                            "MANV=" + manvCu, "MANV=" + maNV,
                            "Phân công khách hàng " + tenKh + " cho " + tenNv);
                    }

                    if (kemCoHoi)
                    {
                        int soCh;
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE COHOI SET MANV_PHUTRACH = @nv " +
                            "WHERE MAKH = @id AND TRANGTHAI = 'DANG_MO' AND MANV_PHUTRACH <> @nv", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@nv", maNV);
                            cmd.Parameters.AddWithValue("@id", maKH);
                            soCh = cmd.ExecuteNonQuery();
                        }
                        if (soCh > 0)
                        {
                            kq.SoCoHoi += soCh;
                            GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "KHACHHANG", maKH, null, null,
                                "Chuyển " + soCh + " cơ hội đang mở của khách hàng " + tenKh + " cho " + tenNv);
                        }
                    }
                }
            });
            return kq;
        }

        /// <summary>Chuyển các cơ hội ĐANG MỞ cho nhân viên maNV; cơ hội đã đóng hoặc đã thuộc maNV thì bỏ qua.</summary>
        public static KetQuaPhanCong PhanCongCoHoi(int maNV, IList<int> dsMaCH, int? nguoiThucHien)
        {
            KetQuaPhanCong kq = new KetQuaPhanCong();
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenNv = LayTenNhanVienNhan(conn, tran, maNV);

                foreach (int maCH in dsMaCH)
                {
                    string tenCh, trangThai;
                    int manvCu;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TENCOHOI, TRANGTHAI, MANV_PHUTRACH FROM COHOI WHERE MACH = @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maCH);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) continue;
                            tenCh = rd.GetString(0);
                            trangThai = rd.GetString(1);
                            manvCu = rd.GetInt32(2);
                        }
                    }

                    if (trangThai != "DANG_MO" || manvCu == maNV) continue;

                    using (SqlCommand cmd = new SqlCommand("UPDATE COHOI SET MANV_PHUTRACH = @nv WHERE MACH = @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@nv", maNV);
                        cmd.Parameters.AddWithValue("@id", maCH);
                        cmd.ExecuteNonQuery();
                    }
                    kq.SoCoHoi++;
                    GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "COHOI", maCH,
                        "MANV_PHUTRACH=" + manvCu, "MANV_PHUTRACH=" + maNV,
                        "Phân công cơ hội " + tenCh + " cho " + tenNv);
                }
            });
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  CHỈ TIÊU
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Giao mới (MaChiTieu = 0) hoặc sửa chỉ tiêu. Ném InvalidOperationException nếu kỳ bị chồng lên kỳ khác
        /// của cùng nhân viên. maNvThietLap là MANV của quản lý đang giao chỉ tiêu.
        /// </summary>
        public static int LuuChiTieu(ChiTieuInput ct, int maNvThietLap, int? nguoiThucHien)
        {
            int ma = ct.MaChiTieu;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenNv = LayTenNhanVienNhan(conn, tran, ct.MaNV);

                int trung;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM CHITIEU_KINHDOANH " +
                    "WHERE MANV = @nv AND MACHITIEU <> @id AND TUNGAY <= @den AND DENNGAY >= @tu", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@nv", ct.MaNV);
                    cmd.Parameters.AddWithValue("@id", ct.MaChiTieu);
                    cmd.Parameters.Add("@tu", SqlDbType.Date).Value = ct.TuNgay.Date;
                    cmd.Parameters.Add("@den", SqlDbType.Date).Value = ct.DenNgay.Date;
                    trung = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (trung > 0)
                    throw new InvalidOperationException("Kỳ chỉ tiêu bị trùng hoặc chồng lên một kỳ đã giao cho nhân viên này.");

                if (ct.MaChiTieu == 0)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO CHITIEU_KINHDOANH (MANV, MANV_THIETLAP, TUNGAY, DENNGAY, CHITIEUDOANHTHU, GHICHU) " +
                        "OUTPUT inserted.MACHITIEU " +
                        "VALUES (@nv, @tl, @tu, @den, @tien, @gc)", conn, tran))
                    {
                        GanThamSoChiTieu(cmd, ct, maNvThietLap);
                        ma = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE CHITIEU_KINHDOANH SET MANV_THIETLAP = @tl, TUNGAY = @tu, DENNGAY = @den, " +
                        "CHITIEUDOANHTHU = @tien, GHICHU = @gc " +
                        "WHERE MACHITIEU = @id AND MANV = @nv", conn, tran))
                    {
                        GanThamSoChiTieu(cmd, ct, maNvThietLap);
                        cmd.Parameters.AddWithValue("@id", ct.MaChiTieu);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Không tìm thấy chỉ tiêu. Hãy làm mới danh sách.");
                    }
                }

                GhiNhatKy(conn, tran, nguoiThucHien, ct.MaChiTieu == 0 ? "THEM" : "SUA", "CHITIEU_KINHDOANH", ma, null,
                    "CHITIEU=" + ct.ChiTieuDoanhThu.ToString("0") + ";TU=" + ct.TuNgay.ToString("yyyy-MM-dd") + ";DEN=" + ct.DenNgay.ToString("yyyy-MM-dd"),
                    (ct.MaChiTieu == 0 ? "Giao" : "Sửa") + " chỉ tiêu doanh thu cho " + tenNv);
            });
            return ma;
        }

        /// <summary>Chỉ xóa được chỉ tiêu của kỳ CHƯA bắt đầu; kỳ đang chạy hoặc đã qua phải giữ lại để đối chiếu kết quả.</summary>
        public static void XoaChiTieu(int maChiTieu, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                int maNv;
                bool chuaBatDau;
                decimal chiTieu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MANV, CHITIEUDOANHTHU, CASE WHEN TUNGAY > CAST(SYSDATETIME() AS DATE) THEN 1 ELSE 0 END " +
                    "FROM CHITIEU_KINHDOANH WHERE MACHITIEU = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maChiTieu);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                            throw new InvalidOperationException("Không tìm thấy chỉ tiêu. Hãy làm mới danh sách.");
                        maNv = rd.GetInt32(0);
                        chiTieu = rd.GetDecimal(1);
                        chuaBatDau = rd.GetInt32(2) == 1;
                    }
                }

                if (!chuaBatDau)
                    throw new InvalidOperationException("Kỳ chỉ tiêu đã bắt đầu nên không thể xóa. Hãy sửa lại số tiền nếu cần.");

                using (SqlCommand cmd = new SqlCommand("DELETE FROM CHITIEU_KINHDOANH WHERE MACHITIEU = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maChiTieu);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "CHITIEU_KINHDOANH", maChiTieu,
                    "CHITIEU=" + chiTieu.ToString("0"), null,
                    "Xóa chỉ tiêu chưa bắt đầu của nhân viên #" + maNv);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════

        /// <summary>Họ tên nhân viên nếu hợp lệ để nhận phân công / chỉ tiêu; ngược lại ném InvalidOperationException.</summary>
        private static string LayTenNhanVienNhan(SqlConnection conn, SqlTransaction tran, int maNV)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT nv.HOTEN FROM NHANVIEN nv " +
                "WHERE nv.MANV = @nv AND nv.TRANGTHAILAMVIEC = 'DANG_LAM' " +
                "  AND EXISTS (SELECT 1 FROM TAIKHOAN tk JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "              WHERE tk.MANV = nv.MANV AND vt.KYHIEUVAITRO IN ('NVKD', 'NHAN_VIEN_KINH_DOANH'))", conn, tran))
            {
                cmd.Parameters.AddWithValue("@nv", maNV);
                object o = cmd.ExecuteScalar();
                if (o == null) throw new InvalidOperationException(NhanVienKhongHopLe);
                return Convert.ToString(o);
            }
        }

        private static void GanThamSoChiTieu(SqlCommand cmd, ChiTieuInput ct, int maNvThietLap)
        {
            cmd.Parameters.AddWithValue("@nv", ct.MaNV);
            cmd.Parameters.AddWithValue("@tl", maNvThietLap);
            cmd.Parameters.Add("@tu", SqlDbType.Date).Value = ct.TuNgay.Date;
            cmd.Parameters.Add("@den", SqlDbType.Date).Value = ct.DenNgay.Date;
            SqlParameter tien = cmd.Parameters.Add("@tien", SqlDbType.Decimal);
            tien.Precision = 18;
            tien.Scale = 2;
            tien.Value = ct.ChiTieuDoanhThu;
            cmd.Parameters.AddWithValue("@gc", string.IsNullOrWhiteSpace(ct.GhiChu) ? (object)DBNull.Value : ct.GhiChu.Trim());
        }

        private static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien, string hanhDong,
                                      string doiTuong, long maDich, string cu, string moi, string ghiChu)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, MABANGHITACDONG, DULIEUCU, DULIEUMOI, GHICHU) " +
                "VALUES (@tk, @hd, @dt, @dich, @cu, @moi, @gc)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tk", nguoiThucHien.HasValue ? (object)nguoiThucHien.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@hd", hanhDong);
                cmd.Parameters.AddWithValue("@dt", doiTuong);
                cmd.Parameters.AddWithValue("@dich", maDich);
                cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cu) ? (object)DBNull.Value : cu);
                cmd.Parameters.AddWithValue("@moi", string.IsNullOrEmpty(moi) ? (object)DBNull.Value : moi);
                cmd.Parameters.AddWithValue("@gc", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
