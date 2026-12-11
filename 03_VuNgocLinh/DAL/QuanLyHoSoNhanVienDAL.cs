using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyHoSoNhanVien (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: NHANVIEN, TAIKHOAN, VAITRO, NHATKY.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class QuanLyHoSoNhanVienDAL
    {
        public const string DangLam = "DANG_LAM";
        public const string Ngung = "NGUNG_HOAT_DONG";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Toàn bộ nhân viên kèm tài khoản (nếu có) và vai trò của tài khoản.</summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT nv.MANV, nv.MANVNOIBO, nv.HOTEN, nv.NGAYSINH, nv.GIOITINH, nv.DIACHI, nv.SDT, " +
                "       nv.EMAILCONGVIEC, nv.NGAYVAOLAM, nv.CHUCVU, nv.PHONGBAN, nv.TRANGTHAILAMVIEC, " +
                "       tk.MATK, tk.TENDANGNHAP, tk.TRANGTHAI AS TRANGTHAI_TK, vt.TENVAITRO " +
                "FROM NHANVIEN nv " +
                "LEFT JOIN TAIKHOAN tk ON tk.MANV = nv.MANV " +
                "LEFT JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "ORDER BY nv.MANVNOIBO");
        }

        /// <summary>Một nhân viên theo MANV (0 dòng nếu không có).</summary>
        public static DataTable LayMot(int manv)
        {
            return DataProvider.ExecuteQuery(
                "SELECT MANV, MANVNOIBO, HOTEN, NGAYSINH, GIOITINH, DIACHI, SDT, EMAILCONGVIEC, " +
                "       NGAYVAOLAM, CHUCVU, PHONGBAN, TRANGTHAILAMVIEC " +
                "FROM NHANVIEN WHERE MANV = @id",
                new SqlParameter("@id", manv));
        }

        /// <summary>
        /// Hồ sơ cá nhân của một nhân viên kèm tên đăng nhập và vai trò tài khoản (frmThaydoithongtin).
        /// </summary>
        public static DataTable LayHoSoCaNhan(int manv)
        {
            return DataProvider.ExecuteQuery(
                "SELECT nv.MANV, nv.MANVNOIBO, nv.HOTEN, nv.NGAYSINH, nv.GIOITINH, nv.DIACHI, nv.SDT, " +
                "       nv.EMAILCONGVIEC, nv.NGAYVAOLAM, nv.CHUCVU, nv.PHONGBAN, nv.TRANGTHAILAMVIEC, " +
                "       tk.TENDANGNHAP, vt.TENVAITRO " +
                "FROM NHANVIEN nv " +
                "LEFT JOIN TAIKHOAN tk ON tk.MANV = nv.MANV " +
                "LEFT JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "WHERE nv.MANV = @id",
                new SqlParameter("@id", manv));
        }

        /// <summary>Các phòng ban đang có trong dữ liệu (để gợi ý khi nhập).</summary>
        public static DataTable LayPhongBan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT DISTINCT PHONGBAN FROM NHANVIEN " +
                "WHERE PHONGBAN IS NOT NULL AND LTRIM(RTRIM(PHONGBAN)) <> '' " +
                "ORDER BY PHONGBAN");
        }

        /// <summary>Tên đăng nhập các tài khoản đang HOAT_DONG của nhân viên.</summary>
        public static DataTable LayTaiKhoanHoatDong(int manv)
        {
            return DataProvider.ExecuteQuery(
                "SELECT TENDANGNHAP FROM TAIKHOAN WHERE MANV = @id AND TRANGTHAI = 'HOAT_DONG'",
                new SqlParameter("@id", manv));
        }

        /// <summary>Mã nội bộ gợi ý cho nhân viên mới: NV + số lớn nhất hiện có + 1 (vd. NV005).</summary>
        public static string GoiYMaNoiBo()
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MANVNOIBO, 3, 20) AS INT)), 0) " +
                "FROM NHANVIEN WHERE MANVNOIBO LIKE 'NV%'");
            int next = Convert.ToInt32(v) + 1;
            return "NV" + next.ToString("D3");
        }

        // ════════════════════════════════════════════════════════════
        //  GHI (mỗi thao tác một giao dịch, kèm nhật ký)
        // ════════════════════════════════════════════════════════════

        /// <summary>Thêm nhân viên (luôn ở trạng thái DANG_LAM); trả về MANV mới. Ném SqlException nếu trùng mã.</summary>
        public static int Them(HoSoNhanVienDTO d, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NHANVIEN (MANVNOIBO, HOTEN, NGAYSINH, GIOITINH, DIACHI, SDT, EMAILCONGVIEC, " +
                    "                      NGAYVAOLAM, CHUCVU, PHONGBAN, TRANGTHAILAMVIEC) " +
                    "OUTPUT inserted.MANV " +
                    "VALUES (@ma, @ten, @ns, @gt, @dc, @sdt, @em, @nvl, @cv, @pb, 'DANG_LAM')", conn, tran))
                {
                    GanThamSo(cmd, d);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                d.TrangThai = DangLam;
                GhiNhatKy(conn, tran, nguoiThucHien, "THEM", maMoi, null, MoTa(d),
                    "Thêm hồ sơ nhân viên " + d.MaNoiBo);
            });
            return maMoi;
        }

        /// <summary>
        /// Nhân viên TỰ cập nhật thông tin cá nhân (frmThaydoithongtin). Chỉ ghi các trường nhân viên được tự sửa:
        /// ngày sinh, giới tính, địa chỉ, số điện thoại, email công việc. Mã nội bộ, họ tên, chức vụ, phòng ban,
        /// ngày vào làm, trạng thái làm việc do Admin quản lý (ở <see cref="CapNhat"/>) nên không đụng tới.
        /// Ghi NHATKY trong cùng giao dịch.
        /// </summary>
        public static void CapNhatThongTinCaNhan(int manv, HoSoNhanVienDTO d, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                HoSoNhanVienDTO cu = DocTrongGiaoDich(conn, tran, manv);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE NHANVIEN SET NGAYSINH = @ns, GIOITINH = @gt, DIACHI = @dc, SDT = @sdt, EMAILCONGVIEC = @em " +
                    "WHERE MANV = @id", conn, tran))
                {
                    cmd.Parameters.Add("@ns", SqlDbType.Date).Value = d.NgaySinh.HasValue ? (object)d.NgaySinh.Value.Date : DBNull.Value;
                    cmd.Parameters.Add("@gt", SqlDbType.NVarChar, 10).Value = HoacNull(d.GioiTinh);
                    cmd.Parameters.Add("@dc", SqlDbType.NVarChar, 255).Value = HoacNull(d.DiaChi);
                    cmd.Parameters.Add("@sdt", SqlDbType.VarChar, 20).Value = HoacNull(d.Sdt);
                    cmd.Parameters.Add("@em", SqlDbType.VarChar, 100).Value = HoacNull(d.Email);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = manv;
                    cmd.ExecuteNonQuery();
                }

                HoSoNhanVienDTO moi = new HoSoNhanVienDTO
                {
                    MaNoiBo = cu.MaNoiBo,
                    HoTen = cu.HoTen,
                    NgaySinh = d.NgaySinh,
                    GioiTinh = d.GioiTinh,
                    DiaChi = d.DiaChi,
                    Sdt = d.Sdt,
                    Email = d.Email,
                    NgayVaoLam = cu.NgayVaoLam,
                    ChucVu = cu.ChucVu,
                    PhongBan = cu.PhongBan,
                    TrangThai = cu.TrangThai
                };

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", manv, MoTa(cu), MoTa(moi),
                    "Nhân viên tự cập nhật thông tin cá nhân " + cu.MaNoiBo);
            });
        }

        /// <summary>Cập nhật toàn bộ thông tin hồ sơ (kể cả trạng thái làm việc).</summary>
        public static void CapNhat(int manv, HoSoNhanVienDTO d, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                HoSoNhanVienDTO cu = DocTrongGiaoDich(conn, tran, manv);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE NHANVIEN SET MANVNOIBO = @ma, HOTEN = @ten, NGAYSINH = @ns, GIOITINH = @gt, " +
                    "       DIACHI = @dc, SDT = @sdt, EMAILCONGVIEC = @em, NGAYVAOLAM = @nvl, " +
                    "       CHUCVU = @cv, PHONGBAN = @pb, TRANGTHAILAMVIEC = @tt " +
                    "WHERE MANV = @id", conn, tran))
                {
                    GanThamSo(cmd, d);
                    cmd.Parameters.Add("@tt", SqlDbType.VarChar, 20).Value = d.TrangThai;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = manv;
                    cmd.ExecuteNonQuery();
                }

                GhiNhatKy(conn, tran, nguoiThucHien, "SUA", manv, MoTa(cu), MoTa(d),
                    "Cập nhật hồ sơ nhân viên " + d.MaNoiBo);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private static void GanThamSo(SqlCommand cmd, HoSoNhanVienDTO d)
        {
            cmd.Parameters.Add("@ma", SqlDbType.VarChar, 20).Value = d.MaNoiBo;
            cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = d.HoTen;
            cmd.Parameters.Add("@ns", SqlDbType.Date).Value = d.NgaySinh.HasValue ? (object)d.NgaySinh.Value.Date : DBNull.Value;
            cmd.Parameters.Add("@gt", SqlDbType.NVarChar, 10).Value = HoacNull(d.GioiTinh);
            cmd.Parameters.Add("@dc", SqlDbType.NVarChar, 255).Value = HoacNull(d.DiaChi);
            cmd.Parameters.Add("@sdt", SqlDbType.VarChar, 20).Value = HoacNull(d.Sdt);
            cmd.Parameters.Add("@em", SqlDbType.VarChar, 100).Value = HoacNull(d.Email);
            cmd.Parameters.Add("@nvl", SqlDbType.Date).Value = d.NgayVaoLam.HasValue ? (object)d.NgayVaoLam.Value.Date : DBNull.Value;
            cmd.Parameters.Add("@cv", SqlDbType.NVarChar, 50).Value = HoacNull(d.ChucVu);
            cmd.Parameters.Add("@pb", SqlDbType.NVarChar, 100).Value = HoacNull(d.PhongBan);
        }

        private static object HoacNull(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
        }

        private static HoSoNhanVienDTO DocTrongGiaoDich(SqlConnection conn, SqlTransaction tran, int manv)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MANVNOIBO, HOTEN, NGAYSINH, GIOITINH, DIACHI, SDT, EMAILCONGVIEC, NGAYVAOLAM, " +
                "       CHUCVU, PHONGBAN, TRANGTHAILAMVIEC FROM NHANVIEN WHERE MANV = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", manv);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                        throw new InvalidOperationException("Không tìm thấy nhân viên. Hãy làm mới danh sách.");

                    return new HoSoNhanVienDTO
                    {
                        MaNoiBo = rd.GetString(0),
                        HoTen = rd.GetString(1),
                        NgaySinh = rd.IsDBNull(2) ? (DateTime?)null : rd.GetDateTime(2),
                        GioiTinh = rd.IsDBNull(3) ? null : rd.GetString(3),
                        DiaChi = rd.IsDBNull(4) ? null : rd.GetString(4),
                        Sdt = rd.IsDBNull(5) ? null : rd.GetString(5),
                        Email = rd.IsDBNull(6) ? null : rd.GetString(6),
                        NgayVaoLam = rd.IsDBNull(7) ? (DateTime?)null : rd.GetDateTime(7),
                        ChucVu = rd.IsDBNull(8) ? null : rd.GetString(8),
                        PhongBan = rd.IsDBNull(9) ? null : rd.GetString(9),
                        TrangThai = rd.GetString(10)
                    };
                }
            }
        }

        private static string MoTa(HoSoNhanVienDTO d)
        {
            Func<DateTime?, string> ngay = x => x.HasValue ? x.Value.ToString("yyyy-MM-dd") : "";
            return "MA=" + d.MaNoiBo + "; HOTEN=" + d.HoTen + "; NGAYSINH=" + ngay(d.NgaySinh) +
                   "; GIOITINH=" + d.GioiTinh + "; SDT=" + d.Sdt + "; EMAIL=" + d.Email +
                   "; DIACHI=" + d.DiaChi + "; NGAYVAOLAM=" + ngay(d.NgayVaoLam) +
                   "; CHUCVU=" + d.ChucVu + "; PHONGBAN=" + d.PhongBan + "; TRANGTHAI=" + d.TrangThai;
        }

        private static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien,
                                      string hanhDong, int manvDich, string cu, string moi, string ghiChu)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, MABANGHITACDONG, DULIEUCU, DULIEUMOI, GHICHU) " +
                "VALUES (@tk, @hd, 'NHANVIEN', @dich, @cu, @moi, @gc)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tk", nguoiThucHien.HasValue ? (object)nguoiThucHien.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@hd", hanhDong);
                cmd.Parameters.AddWithValue("@dich", (long)manvDich);
                cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cu) ? (object)DBNull.Value : cu);
                cmd.Parameters.AddWithValue("@moi", string.IsNullOrEmpty(moi) ? (object)DBNull.Value : moi);
                cmd.Parameters.AddWithValue("@gc", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
