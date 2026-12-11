using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyTaiKhoan. Các thao tác ghi trả về chuỗi lỗi (null = thành công)
    /// để form hiển thị trực tiếp, không cần bắt ngoại lệ.
    /// </summary>
    public class QuanLyTaiKhoanBUS
    {
        public const string HoatDong = "HOAT_DONG";
        public const string Khoa = "KHOA";
        public const string Ngung = "NGUNG";

        public DataTable LayDanhSach() { return QuanLyTaiKhoanDAL.LayDanhSach(); }
        public DataTable LayVaiTro() { return QuanLyTaiKhoanDAL.LayVaiTro(); }
        public DataTable LayNhanVienChuaCoTaiKhoan() { return QuanLyTaiKhoanDAL.LayNhanVienChuaCoTaiKhoan(); }
        public DataTable LayKhachHangChuaCoTaiKhoan() { return QuanLyTaiKhoanDAL.LayKhachHangChuaCoTaiKhoan(); }

        // ════════════════════════════════════════════════════════════
        //  TẠO TÀI KHOẢN
        // ════════════════════════════════════════════════════════════
        public string TaoTaiKhoan(bool laNhanVien, int maChu, int maVaiTro, string tenDangNhap, string email,
                                  string matKhau, string nhapLai)
        {
            tenDangNhap = (tenDangNhap ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();

            if (maChu <= 0) return "Hãy chọn chủ tài khoản.";
            if (maVaiTro <= 0) return "Hãy chọn vai trò.";
            if (!Regex.IsMatch(tenDangNhap, @"^[A-Za-z0-9_.]{4,50}$"))
                return "Tên đăng nhập gồm 4–50 ký tự: chữ không dấu, số, dấu chấm hoặc gạch dưới.";
            if (email.Length > 100 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Email không hợp lệ.";
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 8)
                return "Mật khẩu phải có ít nhất 8 ký tự.";
            if (matKhau != nhapLai)
                return "Mật khẩu nhập lại không khớp.";

            try
            {
                string ky = LayKyHieuVaiTro(maVaiTro);
                if (ky == null) return "Vai trò không tồn tại.";

                bool vaiTroKhach = ky == "KHACHHANG";
                if (laNhanVien == vaiTroKhach)
                    return laNhanVien
                        ? "Nhân viên không thể mang vai trò Khách hàng."
                        : "Tài khoản khách hàng chỉ có vai trò Khách hàng.";

                QuanLyTaiKhoanDAL.TaoTaiKhoan(
                    maVaiTro,
                    laNhanVien ? (int?)maChu : null,
                    laNhanVien ? null : (int?)maChu,
                    tenDangNhap, email, PasswordHasher.Hash(matKhau), LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỔI TRẠNG THÁI / VAI TRÒ / MẬT KHẨU
        // ════════════════════════════════════════════════════════════
        public string DoiTrangThai(int matk, string trangThaiMoi)
        {
            try
            {
                DataTable tt = QuanLyTaiKhoanDAL.LayMotTaiKhoan(matk);
                if (tt.Rows.Count == 0) return KhongTimThay;

                string cu = Convert.ToString(tt.Rows[0]["TRANGTHAI"]);
                string ky = Convert.ToString(tt.Rows[0]["KYHIEUVAITRO"]);
                if (cu == trangThaiMoi) return null;

                int? nguoi = LayNguoiThucHien();
                if (trangThaiMoi != HoatDong)
                {
                    if (nguoi.HasValue && nguoi.Value == matk)
                        return "Không thể khóa hoặc ngừng chính tài khoản đang đăng nhập.";
                    string loi = KiemTraAdminCuoi(matk, cu, ky);
                    if (loi != null) return loi;
                }

                QuanLyTaiKhoanDAL.CapNhatTrangThai(matk, trangThaiMoi, nguoi,
                    trangThaiMoi == Khoa ? "KHOA_TAI_KHOAN" : "SUA");
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string DoiVaiTro(int matk, int maVaiTroMoi)
        {
            try
            {
                DataTable tt = QuanLyTaiKhoanDAL.LayMotTaiKhoan(matk);
                if (tt.Rows.Count == 0) return KhongTimThay;

                DataRow r = tt.Rows[0];
                if (Convert.ToInt32(r["MAVAITRO"]) == maVaiTroMoi) return null;

                string kyMoi = LayKyHieuVaiTro(maVaiTroMoi);
                if (kyMoi == null) return "Vai trò không tồn tại.";

                bool laKhach = r["MAKH"] != DBNull.Value;
                if (laKhach != (kyMoi == "KHACHHANG"))
                    return laKhach
                        ? "Tài khoản khách hàng chỉ có vai trò Khách hàng."
                        : "Tài khoản nhân viên không thể mang vai trò Khách hàng.";

                int? nguoi = LayNguoiThucHien();
                if (nguoi.HasValue && nguoi.Value == matk)
                    return "Không thể đổi vai trò của chính tài khoản đang đăng nhập.";

                string loi = KiemTraAdminCuoi(matk, Convert.ToString(r["TRANGTHAI"]), Convert.ToString(r["KYHIEUVAITRO"]));
                if (loi != null) return loi;

                QuanLyTaiKhoanDAL.DoiVaiTro(matk, maVaiTroMoi, nguoi);
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>Đặt lại mật khẩu bằng mật khẩu tạm ngẫu nhiên; mật khẩu thô chỉ trả về qua matKhauTam.</summary>
        public string DatLaiMatKhau(int matk, out string matKhauTam)
        {
            matKhauTam = null;
            try
            {
                DataTable tt = QuanLyTaiKhoanDAL.LayMotTaiKhoan(matk);
                if (tt.Rows.Count == 0) return KhongTimThay;

                string mk = SinhMatKhauTam();
                QuanLyTaiKhoanDAL.DatLaiMatKhau(matk, PasswordHasher.Hash(mk), LayNguoiThucHien());
                matKhauTam = mk;
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════════
        //  ĐỔI EMAIL / XÓA TÀI KHOẢN
        // ════════════════════════════════════════════════════════════════
        public string DoiEmail(int matk, string emailMoi)
        {
            emailMoi = (emailMoi ?? string.Empty).Trim();
            if (emailMoi.Length > 100 || !Regex.IsMatch(emailMoi, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Email không hợp lệ.";

            try
            {
                DataTable tt = QuanLyTaiKhoanDAL.LayMotTaiKhoan(matk);
                if (tt.Rows.Count == 0) return KhongTimThay;

                QuanLyTaiKhoanDAL.CapNhatEmail(matk, emailMoi, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>
        /// Xóa cứng tài khoản. Chỉ cho phép khi tài khoản chưa từng có bản ghi trong nhật ký
        /// (NHATKY là bảng con của TAIKHOAN, không có ON DELETE). Tài khoản đã hoạt động thì
        /// dùng "Ngừng sử dụng" để giữ dấu vết kiểm toán.
        /// </summary>
        public string XoaTaiKhoan(int matk)
        {
            try
            {
                DataTable tt = QuanLyTaiKhoanDAL.LayMotTaiKhoan(matk);
                if (tt.Rows.Count == 0) return KhongTimThay;

                int? nguoi = LayNguoiThucHien();
                if (nguoi.HasValue && nguoi.Value == matk)
                    return "Không thể xóa chính tài khoản đang đăng nhập.";

                string loi = KiemTraAdminCuoi(matk,
                    Convert.ToString(tt.Rows[0]["TRANGTHAI"]), Convert.ToString(tt.Rows[0]["KYHIEUVAITRO"]));
                if (loi != null) return loi;

                int soNhatKy = QuanLyTaiKhoanDAL.DemNhatKy(matk);
                if (soNhatKy > 0)
                    return "Tài khoản này đã có " + soNhatKy + " bản ghi trong nhật ký hệ thống (đã từng đăng nhập hoặc thao tác), " +
                           "nên không thể xóa để giữ dấu vết kiểm toán.\n\nHãy dùng \"Ngừng sử dụng\" thay thế.";

                QuanLyTaiKhoanDAL.XoaTaiKhoan(matk, nguoi);
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    return "Tài khoản còn dữ liệu liên quan nên không thể xóa. Hãy dùng \"Ngừng sử dụng\" thay thế.";
                return DichLoiSql(ex);
            }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private const string KhongTimThay = "Không tìm thấy tài khoản (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        /// <summary>Không cho khóa / ngừng / đổi vai trò quản trị viên đang hoạt động cuối cùng.</summary>
        private static string KiemTraAdminCuoi(int matk, string trangThaiHienTai, string kyHieuHienTai)
        {
            if (kyHieuHienTai == "ADMIN" && trangThaiHienTai == HoatDong
                && QuanLyTaiKhoanDAL.DemAdminHoatDongKhac(matk) == 0)
            {
                return "Đây là quản trị viên đang hoạt động cuối cùng. Hãy tạo hoặc kích hoạt quản trị viên khác trước.";
            }
            return null;
        }

        private static string LayKyHieuVaiTro(int maVaiTro)
        {
            foreach (DataRow r in QuanLyTaiKhoanDAL.LayVaiTro().Rows)
            {
                if (Convert.ToInt32(r["MAVAITRO"]) == maVaiTro)
                    return TaiKhoanDAL.ChuanHoaKyHieuVaiTro(
                        Convert.ToString(r["KYHIEUVAITRO"]), Convert.ToString(r["TENVAITRO"]));
            }
            return null;
        }

        /// <summary>MATK của người đang đăng nhập (để ghi nhật ký và chặn tự khóa mình).</summary>
        private static int? LayNguoiThucHien()
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id)) return id;
            return QuanLyTaiKhoanDAL.LayMaTaiKhoan(Session.UserName);
        }

        private static string DichLoiSql(SqlException ex)
        {
            string m = ex.Message ?? string.Empty;
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if (m.Contains("UQ_TAIKHOAN_TENDN")) return "Tên đăng nhập đã tồn tại.";
                if (m.Contains("UQ_TAIKHOAN_EMAIL")) return "Email đã được dùng cho tài khoản khác.";
                if (m.Contains("UX_TAIKHOAN_MANV") || m.Contains("UX_TAIKHOAN_MAKH"))
                    return "Chủ tài khoản này đã có tài khoản.";
                return "Dữ liệu bị trùng với một tài khoản khác.";
            }
            if (ex.Number == 547) return "Chủ tài khoản hoặc vai trò không hợp lệ.";
            return "Lỗi cơ sở dữ liệu: " + Ngan(ex);
        }

        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }

        // Mật khẩu tạm 10 ký tự, có ít nhất 1 chữ và 1 số, bỏ các ký tự dễ nhầm (O/0, l/1/I)
        private static string SinhMatKhauTam()
        {
            const string chu = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz";
            const string so = "23456789";
            const string tatCa = chu + so;

            char[] kq = new char[10];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                kq[0] = chu[LayInt(rng, chu.Length)];
                kq[1] = so[LayInt(rng, so.Length)];
                for (int i = 2; i < kq.Length; i++)
                    kq[i] = tatCa[LayInt(rng, tatCa.Length)];

                // xáo trộn (Fisher–Yates) để chữ và số đầu tiên không nằm cố định ở 2 vị trí đầu
                for (int i = kq.Length - 1; i > 0; i--)
                {
                    int j = LayInt(rng, i + 1);
                    char t = kq[i]; kq[i] = kq[j]; kq[j] = t;
                }
            }
            return new string(kq);
        }

        // Số ngẫu nhiên đều trong [0, max)
        private static int LayInt(RandomNumberGenerator rng, int max)
        {
            byte[] b = new byte[4];
            uint gioiHan = uint.MaxValue - (uint.MaxValue % (uint)max);
            uint v;
            do
            {
                rng.GetBytes(b);
                v = BitConverter.ToUInt32(b, 0);
            } while (v >= gioiHan);
            return (int)(v % (uint)max);
        }
    }
}
