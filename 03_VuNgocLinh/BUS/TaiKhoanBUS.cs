using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;
using System;

namespace _02_VuNgocLinh.BUS
{
    public class TaiKhoanBUS
    {
        public TaiKhoanDTO Login(string tenDangNhap, string matKhau)
        {
            return TaiKhoanDAL.Login(tenDangNhap, matKhau);
        }

        /// <summary>
        /// Đăng nhập kèm lý do thất bại (sai thông tin / bị khóa / ngừng hoạt động).
        /// Có thể ném SqlException nếu không kết nối được CSDL - nơi gọi cần bắt.
        /// chiAdmin: true = chỉ cho tài khoản ADMIN (tab "Admin hệ thống"); false = mọi vai trò trừ ADMIN
        /// (tab "Tài khoản VNAI"); null = không kiểm tra cổng đăng nhập.
        /// </summary>
        public LoginResult TryLogin(string tenDangNhap, string matKhau, bool? chiAdmin = null)
        {
            return TaiKhoanDAL.TryLogin(tenDangNhap, matKhau, chiAdmin);
        }

        /// <summary>
        /// Return the associated user id (MAKH or MANV) for a username, or null when not found.
        /// Used by UI code: new TaiKhoanBUS().GetUserID(username)
        /// </summary>
        public string GetUserID(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return null;
            try
            {
                return TaiKhoanDAL.GetUserId(tenDangNhap);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Họ tên nhân viên / tên đơn vị khách hàng / tên đăng nhập (fallback).</summary>
        public string GetDisplayName(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return null;
            try
            {
                return TaiKhoanDAL.GetDisplayName(tenDangNhap);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool UpdatePassword(string tenDangNhap, string matKhauHash)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhauHash)) return false;
            return TaiKhoanDAL.UpdatePassword(tenDangNhap, matKhauHash);
        }

        public bool DangKyTaiKhoan(
            TaiKhoanDTO tk,
            KhachHangDTO kh)
        {
            if (tk == null || kh == null)
                return false;

            var result = TaiKhoanDAL.DangKyTaiKhoan(tk, kh);
            return result.Success;
        }
        public string GenerateNewMaKhachHang()
        {
            return TaiKhoanDAL.GenerateNewMaKhachHang();
        }
    }
}
