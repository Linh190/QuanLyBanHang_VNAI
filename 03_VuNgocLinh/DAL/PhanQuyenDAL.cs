using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>Thay đổi quyền của MỘT vai trò: danh sách MAQUYEN cần thêm / bỏ.</summary>
    public sealed class ThayDoiQuyenVaiTro
    {
        public int MaVaiTro;
        public List<int> Them = new List<int>();
        public List<int> Bo = new List<int>();
    }

    /// <summary>
    /// Truy vấn / thao tác cho trang frmPhanQuyen (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: QUYEN, VAITRO, VAITRO_QUYEN, TAIKHOAN, TAIKHOAN_QUYEN, NHATKY.
    ///
    /// Quy tắc quyền hiệu lực của một tài khoản:
    ///     (quyền của vai trò  VÀ  không bị thu hồi riêng)  HOẶC  (được cấp thêm riêng)
    /// trong đó TAIKHOAN_QUYEN.CHOPHEP = 1 là cấp thêm, 0 là thu hồi.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class PhanQuyenDAL
    {
        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        public static DataTable LayDanhMucQuyen()
        {
            return DataProvider.ExecuteQuery(
                "SELECT MAQUYEN, KYHIEUQUYEN, TENQUYEN, MOTA FROM QUYEN ORDER BY KYHIEUQUYEN");
        }

        /// <summary>Vai trò kèm số tài khoản đang mang vai trò và số quyền mặc định.</summary>
        public static DataTable LayVaiTro()
        {
            return DataProvider.ExecuteQuery(
                "SELECT vt.MAVAITRO, vt.KYHIEUVAITRO, vt.TENVAITRO, " +
                "       (SELECT COUNT(*) FROM TAIKHOAN tk WHERE tk.MAVAITRO = vt.MAVAITRO) AS SO_TK, " +
                "       (SELECT COUNT(*) FROM VAITRO_QUYEN vq WHERE vq.MAVAITRO = vt.MAVAITRO) AS SO_QUYEN " +
                "FROM VAITRO vt ORDER BY vt.MAVAITRO");
        }

        public static DataTable LayVaiTroQuyen()
        {
            return DataProvider.ExecuteQuery("SELECT MAVAITRO, MAQUYEN FROM VAITRO_QUYEN");
        }

        /// <summary>Tài khoản kèm vai trò, chủ tài khoản và số quyền riêng đang cấp thêm / thu hồi.</summary>
        public static DataTable LayTaiKhoan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT tk.MATK, tk.TENDANGNHAP, tk.EMAIL, tk.TRANGTHAI, tk.MAVAITRO, tk.MANV, tk.MAKH, " +
                "       vt.KYHIEUVAITRO, vt.TENVAITRO, " +
                "       COALESCE(nv.HOTEN, kh.TENDONVI) AS CHU_TK, " +
                "       (SELECT COUNT(*) FROM TAIKHOAN_QUYEN q WHERE q.MATK = tk.MATK AND q.CHOPHEP = 1) AS SO_CAP, " +
                "       (SELECT COUNT(*) FROM TAIKHOAN_QUYEN q WHERE q.MATK = tk.MATK AND q.CHOPHEP = 0) AS SO_THU " +
                "FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = tk.MANV " +
                "LEFT JOIN KHACHHANG kh ON kh.MAKH = tk.MAKH " +
                "ORDER BY tk.TENDANGNHAP");
        }

        /// <summary>Quyền riêng của một tài khoản (MAQUYEN, CHOPHEP).</summary>
        public static DataTable LayQuyenRieng(int matk)
        {
            return DataProvider.ExecuteQuery(
                "SELECT MAQUYEN, CHOPHEP FROM TAIKHOAN_QUYEN WHERE MATK = @id",
                new SqlParameter("@id", matk));
        }

        /// <summary>Danh sách quyền đang có hiệu lực của tài khoản (MAQUYEN, KYHIEUQUYEN).</summary>
        public static DataTable LayQuyenHieuLuc(int matk)
        {
            return DataProvider.ExecuteQuery(
                "SELECT q.MAQUYEN, q.KYHIEUQUYEN FROM QUYEN q " +
                "WHERE " + DieuKienHieuLuc("q.MAQUYEN") + " ORDER BY q.KYHIEUQUYEN",
                new SqlParameter("@id", matk));
        }

        /// <summary>true nếu tài khoản đang có hiệu lực quyền kyHieuQuyen.</summary>
        public static bool CoQuyen(int matk, string kyHieuQuyen)
        {
            if (string.IsNullOrWhiteSpace(kyHieuQuyen)) return false;
            object v = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM QUYEN q " +
                "WHERE q.KYHIEUQUYEN = @ky AND " + DieuKienHieuLuc("q.MAQUYEN"),
                new SqlParameter("@id", matk),
                new SqlParameter("@ky", kyHieuQuyen.Trim()));
            return Convert.ToInt32(v) > 0;
        }

        // Điều kiện "quyền maQuyenCot đang có hiệu lực với tài khoản @id"
        private static string DieuKienHieuLuc(string maQuyenCot)
        {
            return
                "( (EXISTS (SELECT 1 FROM TAIKHOAN tk JOIN VAITRO_QUYEN vq ON vq.MAVAITRO = tk.MAVAITRO " +
                "           WHERE tk.MATK = @id AND vq.MAQUYEN = " + maQuyenCot + ") " +
                "   AND NOT EXISTS (SELECT 1 FROM TAIKHOAN_QUYEN r " +
                "           WHERE r.MATK = @id AND r.MAQUYEN = " + maQuyenCot + " AND r.CHOPHEP = 0)) " +
                "  OR EXISTS (SELECT 1 FROM TAIKHOAN_QUYEN g " +
                "           WHERE g.MATK = @id AND g.MAQUYEN = " + maQuyenCot + " AND g.CHOPHEP = 1) )";
        }

        // ════════════════════════════════════════════════════════════
        //  GHI (một giao dịch, kèm nhật ký)
        // ════════════════════════════════════════════════════════════

        /// <summary>Lưu thay đổi quyền của nhiều vai trò trong MỘT giao dịch (hoặc tất cả, hoặc không gì cả).</summary>
        public static void LuuQuyenVaiTro(IList<ThayDoiQuyenVaiTro> ds, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                foreach (ThayDoiQuyenVaiTro d in ds)
                {
                    if (d.Them.Count == 0 && d.Bo.Count == 0) continue;

                    string tenVaiTro;
                    using (SqlCommand cmd = new SqlCommand("SELECT TENVAITRO FROM VAITRO WHERE MAVAITRO = @v", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@v", d.MaVaiTro);
                        object o = cmd.ExecuteScalar();
                        if (o == null) throw new InvalidOperationException("Vai trò không tồn tại. Hãy làm mới.");
                        tenVaiTro = Convert.ToString(o);
                    }

                    foreach (int q in d.Bo)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM VAITRO_QUYEN WHERE MAVAITRO = @v AND MAQUYEN = @q", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@v", d.MaVaiTro);
                            cmd.Parameters.AddWithValue("@q", q);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    foreach (int q in d.Them)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "IF NOT EXISTS (SELECT 1 FROM VAITRO_QUYEN WHERE MAVAITRO = @v AND MAQUYEN = @q) " +
                            "INSERT INTO VAITRO_QUYEN (MAVAITRO, MAQUYEN) VALUES (@v, @q)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@v", d.MaVaiTro);
                            cmd.Parameters.AddWithValue("@q", q);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "VAITRO_QUYEN", d.MaVaiTro,
                        d.Bo.Count > 0 ? "BO=" + TenQuyen(conn, tran, d.Bo) : null,
                        d.Them.Count > 0 ? "THEM=" + TenQuyen(conn, tran, d.Them) : null,
                        "Đổi quyền mặc định của vai trò " + tenVaiTro);
                }
            });
        }

        /// <summary>
        /// Áp dụng thay đổi quyền riêng của một tài khoản trong MỘT giao dịch:
        /// capThem  = đặt CHOPHEP = 1; thuHoi = đặt CHOPHEP = 0; xoa = xóa quyền riêng (về mặc định theo vai trò).
        /// </summary>
        public static void ApDungQuyenRieng(int matk, IList<int> capThem, IList<int> thuHoi, IList<int> xoa, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenDangNhap;
                using (SqlCommand cmd = new SqlCommand("SELECT TENDANGNHAP FROM TAIKHOAN WHERE MATK = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", matk);
                    object o = cmd.ExecuteScalar();
                    if (o == null) throw new InvalidOperationException("Không tìm thấy tài khoản. Hãy làm mới danh sách.");
                    tenDangNhap = Convert.ToString(o);
                }

                foreach (int q in capThem) DatQuyenRieng(conn, tran, matk, q, true);
                foreach (int q in thuHoi) DatQuyenRieng(conn, tran, matk, q, false);

                foreach (int q in xoa)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM TAIKHOAN_QUYEN WHERE MATK = @id AND MAQUYEN = @q", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", matk);
                        cmd.Parameters.AddWithValue("@q", q);
                        cmd.ExecuteNonQuery();
                    }
                }

                if (capThem.Count > 0)
                    GhiNhatKy(conn, tran, nguoiThucHien, "CAP_QUYEN", "TAIKHOAN_QUYEN", matk,
                        null, "CAP_THEM=" + TenQuyen(conn, tran, capThem), "Cấp thêm quyền cho tài khoản " + tenDangNhap);
                if (thuHoi.Count > 0)
                    GhiNhatKy(conn, tran, nguoiThucHien, "THU_HOI_QUYEN", "TAIKHOAN_QUYEN", matk,
                        null, "THU_HOI=" + TenQuyen(conn, tran, thuHoi), "Thu hồi quyền của tài khoản " + tenDangNhap);
                if (xoa.Count > 0)
                    GhiNhatKy(conn, tran, nguoiThucHien, "XOA_QUYEN_RIENG", "TAIKHOAN_QUYEN", matk,
                        "QUYEN_RIENG=" + TenQuyen(conn, tran, xoa), null, "Đưa quyền về mặc định theo vai trò cho tài khoản " + tenDangNhap);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private static void DatQuyenRieng(SqlConnection conn, SqlTransaction tran, int matk, int maQuyen, bool choPhep)
        {
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE TAIKHOAN_QUYEN SET CHOPHEP = @cp WHERE MATK = @id AND MAQUYEN = @q; " +
                "IF @@ROWCOUNT = 0 INSERT INTO TAIKHOAN_QUYEN (MATK, MAQUYEN, CHOPHEP) VALUES (@id, @q, @cp);", conn, tran))
            {
                cmd.Parameters.AddWithValue("@cp", choPhep);
                cmd.Parameters.AddWithValue("@id", matk);
                cmd.Parameters.AddWithValue("@q", maQuyen);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Ký hiệu quyền (nối bằng dấu phẩy) để ghi nhật ký. ids là int nên nối thẳng vào IN (...) là an toàn.</summary>
        private static string TenQuyen(SqlConnection conn, SqlTransaction tran, IList<int> ids)
        {
            if (ids == null || ids.Count == 0) return string.Empty;

            List<string> ds = new List<string>();
            using (SqlCommand cmd = new SqlCommand(
                "SELECT KYHIEUQUYEN FROM QUYEN WHERE MAQUYEN IN (" + string.Join(",", ids) + ") ORDER BY KYHIEUQUYEN",
                conn, tran))
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                while (rd.Read()) ds.Add(rd.GetString(0));
            }
            return string.Join(",", ds);
        }

        private static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien,
                                      string hanhDong, string doiTuong, long maDoiTuong,
                                      string cu, string moi, string ghiChu)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, MABANGHITACDONG, DULIEUCU, DULIEUMOI, GHICHU) " +
                "VALUES (@tk, @hd, @dt, @ma, @cu, @moi, @gc)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tk", nguoiThucHien.HasValue ? (object)nguoiThucHien.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@hd", hanhDong);
                cmd.Parameters.AddWithValue("@dt", doiTuong);
                cmd.Parameters.AddWithValue("@ma", maDoiTuong);
                cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cu) ? (object)DBNull.Value : cu);
                cmd.Parameters.AddWithValue("@moi", string.IsNullOrEmpty(moi) ? (object)DBNull.Value : moi);
                cmd.Parameters.AddWithValue("@gc", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
