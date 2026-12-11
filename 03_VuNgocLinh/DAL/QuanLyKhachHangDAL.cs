using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyKhachHang (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: KHACHHANG, NGUOILIENHE, NHANVIEN, TAIKHOAN, VAITRO, COHOI, HOPDONG, NHATKY và view VW_CONGNO_KHACHHANG.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class QuanLyKhachHangDAL
    {
        private const string KhongTimThay = "Không tìm thấy khách hàng (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Danh sách khách hàng; maNVPhamVi != null thì chỉ lấy khách do nhân viên đó phụ trách.</summary>
        public static DataTable LayDanhSach(int? maNVPhamVi)
        {
            return DataProvider.ExecuteQuery(
                "SELECT kh.MAKH, kh.MAKHNOIBO, kh.TENDONVI, kh.LOAIDONVI, kh.CAPHOC, kh.MASOTHUE, kh.DIACHI, kh.TINHTHANH, " +
                "       kh.SDT, kh.EMAIL, kh.NGUONKHACHHANG, kh.TRANGTHAI, kh.NGAYTAO, kh.MANV, nv.HOTEN AS TEN_NV, " +
                "       (SELECT COUNT(*) FROM COHOI c WHERE c.MAKH = kh.MAKH AND c.TRANGTHAI = 'DANG_MO') AS SO_COHOI_MO, " +
                "       ISNULL(cn.TONG_CON_PHAI_THU, 0) AS CONG_NO " +
                "FROM KHACHHANG kh " +
                "JOIN NHANVIEN nv ON nv.MANV = kh.MANV " +
                "LEFT JOIN VW_CONGNO_KHACHHANG cn ON cn.MAKH = kh.MAKH " +
                "WHERE (@nv IS NULL OR kh.MANV = @nv) " +
                "ORDER BY kh.TENDONVI",
                ThamSoInt("@nv", maNVPhamVi));
        }

        public static DataTable LayNguoiLienHe(int maKH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT MANGUOILIENHE, MAKH, HOTEN, CHUCVU, SDT, EMAIL, LALIENHECHINH, GHICHU " +
                "FROM NGUOILIENHE WHERE MAKH = @id " +
                "ORDER BY LALIENHECHINH DESC, HOTEN",
                new SqlParameter("@id", maKH));
        }

        /// <summary>Nhân viên có thể phụ trách khách hàng: đang làm việc, có tài khoản hoạt động vai trò NVKD hoặc QLKD.</summary>
        public static DataTable LayNhanVienPhuTrach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT nv.MANV, nv.MANVNOIBO, nv.HOTEN " +
                "FROM NHANVIEN nv " +
                "WHERE nv.TRANGTHAILAMVIEC = 'DANG_LAM' " +
                "  AND EXISTS (SELECT 1 FROM TAIKHOAN tk " +
                "              JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "              WHERE tk.MANV = nv.MANV AND tk.TRANGTHAI = 'HOAT_DONG' " +
                "                AND vt.KYHIEUVAITRO IN ('NVKD', 'QLKD', 'NHAN_VIEN_KINH_DOANH', 'QUAN_LY_KINH_DOANH')) " +
                "ORDER BY nv.HOTEN");
        }

        /// <summary>Khách hàng có do nhân viên maNV phụ trách không (kiểm tra quyền của nhân viên kinh doanh).</summary>
        public static bool ThuocNhanVien(int maKH, int maNV)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT 1 FROM KHACHHANG WHERE MAKH = @k AND MANV = @nv",
                new SqlParameter("@k", maKH),
                new SqlParameter("@nv", maNV));
            return v != null;
        }

        /// <summary>Số hợp đồng đã ký nhưng chưa kết thúc (DA_KY, DANG_THUC_HIEN).</summary>
        public static int DemHopDongChuaKetThuc(int maKH)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM HOPDONG WHERE MAKH = @k AND TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN')",
                new SqlParameter("@k", maKH));
            return Convert.ToInt32(v);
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
        //  GHI KHÁCH HÀNG
        // ════════════════════════════════════════════════════════════

        /// <summary>Thêm khách hàng (kèm người liên hệ chính nếu có); trả về MAKH mới. Ném SqlException nếu trùng MST / mã nội bộ.</summary>
        public static int ThemKhachHang(KhachHangInput kh, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO KHACHHANG (MANV, MAKHNOIBO, TENDONVI, LOAIDONVI, CAPHOC, MASOTHUE, DIACHI, TINHTHANH, SDT, EMAIL, NGUONKHACHHANG) " +
                    "OUTPUT inserted.MAKH " +
                    "VALUES (@nv, @ma, @ten, @loai, @cap, @mst, @dc, @tinh, @sdt, @em, @nguon)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@nv", kh.MaNV);
                    cmd.Parameters.AddWithValue("@ma", Gt(kh.MaKHNoiBo));
                    cmd.Parameters.AddWithValue("@ten", kh.TenDonVi);
                    cmd.Parameters.AddWithValue("@loai", kh.LoaiDonVi);
                    cmd.Parameters.AddWithValue("@cap", Gt(kh.CapHoc));
                    cmd.Parameters.AddWithValue("@mst", Gt(kh.MaSoThue));
                    cmd.Parameters.AddWithValue("@dc", Gt(kh.DiaChi));
                    cmd.Parameters.AddWithValue("@tinh", Gt(kh.TinhThanh));
                    cmd.Parameters.AddWithValue("@sdt", Gt(kh.Sdt));
                    cmd.Parameters.AddWithValue("@em", Gt(kh.Email));
                    cmd.Parameters.AddWithValue("@nguon", Gt(kh.NguonKhachHang));
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Không nhập mã nội bộ: tự sinh KH00001, KH00002... (bỏ qua nếu mã đó đã bị dùng)
                if (string.IsNullOrWhiteSpace(kh.MaKHNoiBo))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE KHACHHANG SET MAKHNOIBO = 'KH' + RIGHT('00000' + CAST(MAKH AS VARCHAR(10)), 5) " +
                        "WHERE MAKH = @id AND NOT EXISTS (SELECT 1 FROM KHACHHANG " +
                        "    WHERE MAKHNOIBO = 'KH' + RIGHT('00000' + CAST(@id AS VARCHAR(10)), 5))", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maMoi);
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!string.IsNullOrWhiteSpace(kh.LienHeHoTen))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO NGUOILIENHE (MAKH, HOTEN, CHUCVU, SDT, EMAIL, LALIENHECHINH) " +
                        "VALUES (@k, @ht, @cv, @sdt, @em, 1)", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@k", maMoi);
                        cmd.Parameters.AddWithValue("@ht", kh.LienHeHoTen);
                        cmd.Parameters.AddWithValue("@cv", Gt(kh.LienHeChucVu));
                        cmd.Parameters.AddWithValue("@sdt", Gt(kh.LienHeSdt));
                        cmd.Parameters.AddWithValue("@em", Gt(kh.LienHeEmail));
                        cmd.ExecuteNonQuery();
                    }
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "KHACHHANG", maMoi, null,
                    "TENDONVI=" + kh.TenDonVi, "Thêm khách hàng " + kh.TenDonVi);
            });
            return maMoi;
        }

        /// <summary>Sửa thông tin khách hàng (không đổi nhân viên phụ trách: dùng mục Phân công khách hàng).</summary>
        public static void SuaKhachHang(KhachHangInput kh, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenCu;
                using (SqlCommand cmd = new SqlCommand("SELECT TENDONVI FROM KHACHHANG WHERE MAKH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", kh.MaKH);
                    object o = cmd.ExecuteScalar();
                    if (o == null) throw new InvalidOperationException(KhongTimThay);
                    tenCu = Convert.ToString(o);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE KHACHHANG SET MAKHNOIBO = @ma, TENDONVI = @ten, LOAIDONVI = @loai, CAPHOC = @cap, " +
                    "MASOTHUE = @mst, DIACHI = @dc, TINHTHANH = @tinh, SDT = @sdt, EMAIL = @em, NGUONKHACHHANG = @nguon " +
                    "WHERE MAKH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ma", Gt(kh.MaKHNoiBo));
                    cmd.Parameters.AddWithValue("@ten", kh.TenDonVi);
                    cmd.Parameters.AddWithValue("@loai", kh.LoaiDonVi);
                    cmd.Parameters.AddWithValue("@cap", Gt(kh.CapHoc));
                    cmd.Parameters.AddWithValue("@mst", Gt(kh.MaSoThue));
                    cmd.Parameters.AddWithValue("@dc", Gt(kh.DiaChi));
                    cmd.Parameters.AddWithValue("@tinh", Gt(kh.TinhThanh));
                    cmd.Parameters.AddWithValue("@sdt", Gt(kh.Sdt));
                    cmd.Parameters.AddWithValue("@em", Gt(kh.Email));
                    cmd.Parameters.AddWithValue("@nguon", Gt(kh.NguonKhachHang));
                    cmd.Parameters.AddWithValue("@id", kh.MaKH);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "KHACHHANG", kh.MaKH,
                    "TENDONVI=" + tenCu, "TENDONVI=" + kh.TenDonVi,
                    "Cập nhật thông tin khách hàng " + kh.TenDonVi);
            });
        }

        /// <summary>Số bản ghi còn ràng buộc với khách hàng (cơ hội, hợp đồng, tài khoản đăng nhập): có thì không được xóa.</summary>
        public static DataRow DemRangBuocXoa(int maKH)
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT (SELECT COUNT(*) FROM COHOI WHERE MAKH = @k) AS SO_COHOI, " +
                "       (SELECT COUNT(*) FROM HOPDONG WHERE MAKH = @k) AS SO_HOPDONG, " +
                "       (SELECT COUNT(*) FROM TAIKHOAN WHERE MAKH = @k) AS SO_TAIKHOAN",
                new SqlParameter("@k", maKH));
            return dt.Rows[0];
        }

        /// <summary>
        /// Xóa khách hàng chưa phát sinh giao dịch: xóa luôn người liên hệ và lịch hẹn của riêng khách hàng này;
        /// lịch sử làm việc còn gắn với lead cũ được giữ lại (chỉ bỏ liên kết khách hàng); lead đã chuyển đổi
        /// quay về TIEM_NANG. Gọi sau khi đã kiểm tra DemRangBuocXoa.
        /// </summary>
        public static void XoaKhachHang(int maKH, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ten;
                using (SqlCommand cmd = new SqlCommand("SELECT TENDONVI FROM KHACHHANG WHERE MAKH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maKH);
                    object o = cmd.ExecuteScalar();
                    if (o == null) throw new InvalidOperationException(KhongTimThay);
                    ten = Convert.ToString(o);
                }

                ChayTheoKhachHang(conn, tran, "DELETE FROM HOATDONG WHERE MAKH = @k AND MALEAD IS NULL AND MACH IS NULL", maKH);
                ChayTheoKhachHang(conn, tran, "UPDATE HOATDONG SET MAKH = NULL WHERE MAKH = @k AND MALEAD IS NOT NULL AND MACH IS NULL", maKH);
                ChayTheoKhachHang(conn, tran,
                    "UPDATE LEAD SET TRANGTHAI = 'TIEM_NANG' WHERE TRANGTHAI = 'DA_CHUYEN_DOI' " +
                    "AND MALEAD = (SELECT MALEAD FROM KHACHHANG WHERE MAKH = @k)", maKH);
                ChayTheoKhachHang(conn, tran, "DELETE FROM NGUOILIENHE WHERE MAKH = @k", maKH);
                ChayTheoKhachHang(conn, tran, "DELETE FROM KHACHHANG WHERE MAKH = @k", maKH);

                GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "KHACHHANG", maKH, "TENDONVI=" + ten, null,
                    "Xóa khách hàng " + ten);
            });
        }

        private static void ChayTheoKhachHang(SqlConnection conn, SqlTransaction tran, string sql, int maKH)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@k", maKH);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Đổi trạng thái giao dịch (HOAT_DONG | NGUNG_GIAO_DICH).</summary>
        public static void DoiTrangThai(int maKH, string trangThai, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ten, cu;
                using (SqlCommand cmd = new SqlCommand("SELECT TENDONVI, TRANGTHAI FROM KHACHHANG WHERE MAKH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maKH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        ten = rd.GetString(0);
                        cu = rd.GetString(1);
                    }
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE KHACHHANG SET TRANGTHAI = @t WHERE MAKH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@t", trangThai);
                    cmd.Parameters.AddWithValue("@id", maKH);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "KHACHHANG", maKH,
                    "TRANGTHAI=" + cu, "TRANGTHAI=" + trangThai,
                    "Đổi trạng thái giao dịch của khách hàng " + ten);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  GHI NGƯỜI LIÊN HỆ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Thêm / sửa người liên hệ. Đặt làm liên hệ chính thì bỏ cờ chính của người cũ (chỉ cho phép 1 người chính / khách hàng);
        /// người liên hệ đầu tiên của khách hàng luôn là liên hệ chính.
        /// </summary>
        public static int LuuNguoiLienHe(NguoiLienHeInput lh, int? nguoiThucHien)
        {
            int ma = lh.MaNguoiLienHe;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                int soKhac;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM NGUOILIENHE WHERE MAKH = @k AND MANGUOILIENHE <> @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@k", lh.MaKH);
                    cmd.Parameters.AddWithValue("@id", lh.MaNguoiLienHe);
                    soKhac = Convert.ToInt32(cmd.ExecuteScalar());
                }

                bool chinh = lh.LaLienHeChinh || soKhac == 0;
                if (chinh && soKhac > 0)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE NGUOILIENHE SET LALIENHECHINH = 0 " +
                        "WHERE MAKH = @k AND MANGUOILIENHE <> @id AND LALIENHECHINH = 1", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@k", lh.MaKH);
                        cmd.Parameters.AddWithValue("@id", lh.MaNguoiLienHe);
                        cmd.ExecuteNonQuery();
                    }
                }

                if (lh.MaNguoiLienHe == 0)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO NGUOILIENHE (MAKH, HOTEN, CHUCVU, SDT, EMAIL, LALIENHECHINH, GHICHU) " +
                        "OUTPUT inserted.MANGUOILIENHE " +
                        "VALUES (@k, @ht, @cv, @sdt, @em, @chinh, @gc)", conn, tran))
                    {
                        GanThamSoLienHe(cmd, lh, chinh);
                        ma = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE NGUOILIENHE SET HOTEN = @ht, CHUCVU = @cv, SDT = @sdt, EMAIL = @em, " +
                        "LALIENHECHINH = @chinh, GHICHU = @gc " +
                        "WHERE MANGUOILIENHE = @id AND MAKH = @k", conn, tran))
                    {
                        GanThamSoLienHe(cmd, lh, chinh);
                        cmd.Parameters.AddWithValue("@id", lh.MaNguoiLienHe);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Không tìm thấy người liên hệ. Hãy làm mới danh sách.");
                    }
                }

                GhiNhatKy(conn, tran, nguoiThucHien, lh.MaNguoiLienHe == 0 ? "THEM" : "SUA", "NGUOILIENHE", ma, null, null,
                    (lh.MaNguoiLienHe == 0 ? "Thêm" : "Sửa") + " người liên hệ " + lh.HoTen + " của khách hàng #" + lh.MaKH);
            });
            return ma;
        }

        public static void XoaNguoiLienHe(int maKH, int maNguoiLienHe, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string hoTen;
                bool chinh;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT HOTEN, LALIENHECHINH FROM NGUOILIENHE WHERE MANGUOILIENHE = @id AND MAKH = @k", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNguoiLienHe);
                    cmd.Parameters.AddWithValue("@k", maKH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                            throw new InvalidOperationException("Không tìm thấy người liên hệ. Hãy làm mới danh sách.");
                        hoTen = rd.GetString(0);
                        chinh = rd.GetBoolean(1);
                    }
                }

                if (chinh)
                {
                    int soKhac;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM NGUOILIENHE WHERE MAKH = @k AND MANGUOILIENHE <> @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@k", maKH);
                        cmd.Parameters.AddWithValue("@id", maNguoiLienHe);
                        soKhac = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (soKhac > 0)
                        throw new InvalidOperationException("Hãy đặt một người liên hệ khác làm liên hệ chính trước khi xóa người này.");
                }

                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM NGUOILIENHE WHERE MANGUOILIENHE = @id AND MAKH = @k", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNguoiLienHe);
                    cmd.Parameters.AddWithValue("@k", maKH);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "NGUOILIENHE", maNguoiLienHe, null, null,
                    "Xóa người liên hệ " + hoTen + " của khách hàng #" + maKH);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private static void GanThamSoLienHe(SqlCommand cmd, NguoiLienHeInput lh, bool chinh)
        {
            cmd.Parameters.AddWithValue("@k", lh.MaKH);
            cmd.Parameters.AddWithValue("@ht", lh.HoTen);
            cmd.Parameters.AddWithValue("@cv", Gt(lh.ChucVu));
            cmd.Parameters.AddWithValue("@sdt", Gt(lh.Sdt));
            cmd.Parameters.AddWithValue("@em", Gt(lh.Email));
            cmd.Parameters.AddWithValue("@chinh", chinh);
            cmd.Parameters.AddWithValue("@gc", Gt(lh.GhiChu));
        }

        private static SqlParameter ThamSoInt(string ten, int? v)
        {
            SqlParameter p = new SqlParameter(ten, SqlDbType.Int);
            p.Value = v.HasValue ? (object)v.Value : DBNull.Value;
            return p;
        }

        /// <summary>Chuỗi rỗng / khoảng trắng → NULL của CSDL.</summary>
        internal static object Gt(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
        }

        internal static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien, string hanhDong,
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
