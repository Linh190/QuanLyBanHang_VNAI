using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_VuNgocLinh
{
    /// <summary>
    /// Simple application session holder used across forms (login, role, user id).
    /// Kept minimal — extend later if you need more session data (e.g., token, expiry).
    /// </summary>
    public static class Session
    {
        public static string UserName { get; set; }
        public static string Role { get; set; }

        /// <summary>
        /// MAKH hoặc MANV (dạng chuỗi của số nguyên) — giữ lại cho code cũ.
        /// Không phân biệt nhân viên / khách hàng: dùng MaNhanVien / MaKhachHang bên dưới khi cần.
        /// </summary>
        public static string UserID { get; set; }

        // ── CSDL VNAI ────────────────────────────────────────────
        /// <summary>TAIKHOAN.MATK</summary>
        public static string MaTaiKhoan { get; set; }

        /// <summary>TAIKHOAN.MANV (null nếu là tài khoản khách hàng)</summary>
        public static string MaNhanVien { get; set; }

        /// <summary>TAIKHOAN.MAKH (null nếu là tài khoản nhân viên)</summary>
        public static string MaKhachHang { get; set; }

        /// <summary>VAITRO.KYHIEUVAITRO: ADMIN | QLKD | NVKD | KETOAN | KHACHHANG</summary>
        public static string KyHieuVaiTro { get; set; }

        public static void Clear()
        {
            UserName = null;
            Role = null;
            UserID = null;
            MaTaiKhoan = null;
            MaNhanVien = null;
            MaKhachHang = null;
            KyHieuVaiTro = null;
        }
    }
}
