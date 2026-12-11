using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyTaiKhoan (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: TAIKHOAN, VAITRO, NHANVIEN, KHACHHANG, NHATKY.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class QuanLyTaiKhoanDAL
    {
        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Toàn bộ tài khoản kèm vai trò và chủ tài khoản (họ tên nhân viên / tên đơn vị).</summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT tk.MATK, tk.TENDANGNHAP, tk.EMAIL, tk.TRANGTHAI, tk.SOLANSAILIENTIEP, " +
                "       tk.LANDANGNHAPCUOI, tk.NGAYTAO, tk.MAVAITRO, tk.MANV, tk.MAKH, " +
                "       vt.KYHIEUVAITRO, vt.TENVAITRO, " +
                "       COALESCE(nv.HOTEN, kh.TENDONVI) AS CHU_TK, " +
                "       CASE WHEN tk.MANV IS NOT NULL THEN 'NHAN_VIEN' ELSE 'KHACH_HANG' END AS LOAI_CHU " +
                "FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = tk.MANV " +
                "LEFT JOIN KHACHHANG kh ON kh.MAKH = tk.MAKH " +
                "ORDER BY tk.TENDANGNHAP");
        }

        public static DataTable LayVaiTro()
        {
            return DataProvider.ExecuteQuery(
                "SELECT MAVAITRO, KYHIEUVAITRO, TENVAITRO FROM VAITRO ORDER BY MAVAITRO");
        }

        /// <summary>Trạng thái, vai trò và chủ của một tài khoản (dùng để kiểm tra trước khi sửa).</summary>
        public static DataTable LayMotTaiKhoan(int matk)
        {
            return DataProvider.ExecuteQuery(
                "SELECT tk.MATK, tk.TRANGTHAI, tk.MAVAITRO, tk.MANV, tk.MAKH, vt.KYHIEUVAITRO " +
                "FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "WHERE tk.MATK = @id",
                new SqlParameter("@id", matk));
        }

        /// <summary>Nhân viên đang làm việc nhưng chưa có tài khoản.</summary>
        public static DataTable LayNhanVienChuaCoTaiKhoan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT nv.MANV, nv.MANVNOIBO, nv.HOTEN, nv.EMAILCONGVIEC " +
                "FROM NHANVIEN nv " +
                "WHERE nv.TRANGTHAILAMVIEC = 'DANG_LAM' " +
                "  AND NOT EXISTS (SELECT 1 FROM TAIKHOAN tk WHERE tk.MANV = nv.MANV) " +
                "ORDER BY nv.HOTEN");
        }

        /// <summary>Khách hàng đang hoạt động nhưng chưa có tài khoản.</summary>
        public static DataTable LayKhachHangChuaCoTaiKhoan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT kh.MAKH, kh.TENDONVI, kh.EMAIL " +
                "FROM KHACHHANG kh " +
                "WHERE kh.TRANGTHAI = 'HOAT_DONG' " +
                "  AND NOT EXISTS (SELECT 1 FROM TAIKHOAN tk WHERE tk.MAKH = kh.MAKH) " +
                "ORDER BY kh.TENDONVI");
        }

        /// <summary>MATK theo tên đăng nhập; null nếu không có.</summary>
        public static int? LayMaTaiKhoan(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return null;
            object v = DataProvider.ExecuteScalar(
                "SELECT MATK FROM TAIKHOAN WHERE TENDANGNHAP = @u",
                new SqlParameter("@u", tenDangNhap));
            return v == null ? (int?)null : Convert.ToInt32(v);
        }

        /// <summary>Số tài khoản ADMIN đang hoạt động, không tính tài khoản matk.</summary>
        public static int DemAdminHoatDongKhac(int matk)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "WHERE vt.KYHIEUVAITRO = 'ADMIN' AND tk.TRANGTHAI = 'HOAT_DONG' AND tk.MATK <> @id",
                new SqlParameter("@id", matk));
            return Convert.ToInt32(v);
        }

        // ════════════════════════════════════════════════════════════
        //  GHI (mỗi thao tác một giao dịch, kèm nhật ký)
        // ════════════════════════════════════════════════════════════

        /// <summary>Tạo tài khoản; trả về MATK mới. Ném SqlException nếu vi phạm ràng buộc (trùng, sai khóa ngoại).</summary>
        public static int TaoTaiKhoan(int maVaiTro, int? maNV, int? maKH, string tenDangNhap, string email,
                                      string matKhauDaBam, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO TAIKHOAN (MAVAITRO, MANV, MAKH, TENDANGNHAP, EMAIL, MATKHAUMAHOA) " +
                    "OUTPUT inserted.MATK " +
                    "VALUES (@vt, @nv, @kh, @u, @e, @p)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@vt", maVaiTro);
                    cmd.Parameters.AddWithValue("@nv", maNV.HasValue ? (object)maNV.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@kh", maKH.HasValue ? (object)maKH.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@u", tenDangNhap);
                    cmd.Parameters.AddWithValue("@e", email);
                    cmd.Parameters.AddWithValue("@p", matKhauDaBam);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "THEM", maMoi, null,
                    "TENDANGNHAP=" + tenDangNhap, "Tạo tài khoản " + tenDangNhap);
            });
            return maMoi;
        }

        /// <summary>Đổi trạng thái (HOAT_DONG | KHOA | NGUNG). Chuyển về HOAT_DONG thì xóa bộ đếm sai mật khẩu.</summary>
        public static void CapNhatTrangThai(int matk, string trangThai, int? nguoiThucHien, string hanhDong)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                BanGhiCu cu = Doc(conn, tran, matk);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE TAIKHOAN SET TRANGTHAI = @t, " +
                    "SOLANSAILIENTIEP = CASE WHEN @t = 'HOAT_DONG' THEN 0 ELSE SOLANSAILIENTIEP END " +
                    "WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@t", trangThai);
                    cmd.Parameters.AddWithValue("@id", matk);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, hanhDong, matk,
                    "TRANGTHAI=" + cu.TrangThai, "TRANGTHAI=" + trangThai,
                    "Đổi trạng thái tài khoản " + cu.TenDangNhap);
            });
        }

        public static void DoiVaiTro(int matk, int maVaiTroMoi, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                BanGhiCu cu = Doc(conn, tran, matk);

                string tenMoi;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TENVAITRO FROM VAITRO WHERE MAVAITRO = @v", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@v", maVaiTroMoi);
                    object o = cmd.ExecuteScalar();
                    if (o == null) throw new InvalidOperationException("Vai trò không tồn tại.");
                    tenMoi = Convert.ToString(o);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE TAIKHOAN SET MAVAITRO = @v WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@v", maVaiTroMoi);
                    cmd.Parameters.AddWithValue("@id", matk);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", matk,
                    "VAITRO=" + cu.TenVaiTro, "VAITRO=" + tenMoi,
                    "Đổi vai trò tài khoản " + cu.TenDangNhap);
            });
        }

        /// <summary>Đặt mật khẩu mới (đã băm) và xóa bộ đếm sai liên tiếp. Không ghi mật khẩu vào nhật ký.</summary>
        public static void DatLaiMatKhau(int matk, string matKhauDaBam, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                BanGhiCu cu = Doc(conn, tran, matk);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE TAIKHOAN SET MATKHAUMAHOA = @p, SOLANSAILIENTIEP = 0 WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@p", matKhauDaBam);
                    cmd.Parameters.AddWithValue("@id", matk);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "DAT_LAI_MAT_KHAU", matk, null, null,
                    "Quản trị viên đặt lại mật khẩu của " + cu.TenDangNhap);
            });
        }

        /// <summary>Đổi email của tài khoản. Ném SqlException (2627) nếu email đã thuộc tài khoản khác.</summary>
        public static void CapNhatEmail(int matk, string emailMoi, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                BanGhiCu cu = Doc(conn, tran, matk);

                string emailCu;
                using (SqlCommand cmd = new SqlCommand("SELECT EMAIL FROM TAIKHOAN WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", matk);
                    emailCu = Convert.ToString(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE TAIKHOAN SET EMAIL = @e WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@e", emailMoi);
                    cmd.Parameters.AddWithValue("@id", matk);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", matk,
                    "EMAIL=" + emailCu, "EMAIL=" + emailMoi,
                    "Đổi email tài khoản " + cu.TenDangNhap);
            });
        }

        /// <summary>
        /// Số bản ghi NHATKY do tài khoản này tạo ra (đăng nhập, thao tác...).
        /// FK_NHATKY_TAIKHOAN không có ON DELETE nên &gt; 0 nghĩa là không thể xóa cứng tài khoản.
        /// </summary>
        public static int DemNhatKy(int matk)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM NHATKY WHERE MATK = @id",
                new SqlParameter("@id", matk));
            return Convert.ToInt32(v);
        }

        /// <summary>
        /// Xóa cứng tài khoản: xóa quyền riêng (TAIKHOAN_QUYEN, bảng con) rồi xóa TAIKHOAN trong cùng giao dịch.
        /// Ném SqlException (547) nếu còn bản ghi con khác tham chiếu (vd. NHATKY).
        /// </summary>
        public static void XoaTaiKhoan(int matk, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                BanGhiCu cu = Doc(conn, tran, matk);

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TAIKHOAN_QUYEN WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", matk);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TAIKHOAN WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", matk);
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "XOA", matk,
                    "TENDANGNHAP=" + cu.TenDangNhap + "; VAITRO=" + cu.TenVaiTro, null,
                    "Xóa tài khoản " + cu.TenDangNhap);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private sealed class BanGhiCu
        {
            public string TenDangNhap;
            public string TrangThai;
            public string TenVaiTro;
        }

        private static BanGhiCu Doc(SqlConnection conn, SqlTransaction tran, int matk)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT tk.TENDANGNHAP, tk.TRANGTHAI, vt.TENVAITRO " +
                "FROM TAIKHOAN tk JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "WHERE tk.MATK = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", matk);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                        throw new InvalidOperationException("Không tìm thấy tài khoản. Hãy làm mới danh sách.");
                    return new BanGhiCu
                    {
                        TenDangNhap = rd.GetString(0),
                        TrangThai = rd.GetString(1),
                        TenVaiTro = rd.GetString(2)
                    };
                }
            }
        }

        private static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien,
                                      string hanhDong, int matkDich, string cu, string moi, string ghiChu)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, MABANGHITACDONG, DULIEUCU, DULIEUMOI, GHICHU) " +
                "VALUES (@tk, @hd, 'TAIKHOAN', @dich, @cu, @moi, @gc)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tk", nguoiThucHien.HasValue ? (object)nguoiThucHien.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@hd", hanhDong);
                cmd.Parameters.AddWithValue("@dich", (long)matkDich);
                cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cu) ? (object)DBNull.Value : cu);
                cmd.Parameters.AddWithValue("@moi", string.IsNullOrEmpty(moi) ? (object)DBNull.Value : moi);
                cmd.Parameters.AddWithValue("@gc", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
