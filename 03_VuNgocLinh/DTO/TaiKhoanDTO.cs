using System;

namespace _02_VuNgocLinh.DTO
{
    public class TaiKhoanDTO
    {
        public string MaTaiKhoan { get; set; }    // MATK
        public string TenDangNhap { get; set; }   // TENDANGNHAP
        public string Email { get; set; }         // EMAIL

        // Giá trị lưu trong cột MATKHAUMAHOA (dạng PBKDF2$...); tên giữ nguyên để code cũ không vỡ
        public string MatKhauHash { get; set; }

        // Backwards-compatible alias: allow code to set MatKhau (plain or hashed)
        public string MatKhau
        {
            get => MatKhauHash;
            set => MatKhauHash = value;
        }

        // Vai trò theo CSDL mới (bảng VAITRO): ADMIN | QLKD | NVKD | KETOAN | KHACHHANG
        public string KyHieuVaiTro { get; set; }
        public string TenVaiTro { get; set; }

        // Tên vai trò theo quy ước cũ mà FrmMain.PhanQuyen() đang dùng để chọn tab giao diện
        // (được DAL quy đổi từ KyHieuVaiTro).
        public string LoaiTaiKhoan { get; set; }
        public string TrangThai { get; set; }     // TRANGTHAI: HOAT_DONG | KHOA | NGUNG

        public string MaKhachHang { get; set; }
        public string MaNhanVien { get; set; } = string.Empty;

        public string VaiTro
        {
            get => LoaiTaiKhoan;
            set => LoaiTaiKhoan = value;
        }

    }
}
