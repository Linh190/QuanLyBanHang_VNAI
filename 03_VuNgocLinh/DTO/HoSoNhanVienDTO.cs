using System;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu hồ sơ nhân viên (bảng NHANVIEN, CSDL QuanLyBanHang_VNAI) dùng khi thêm / sửa.
    /// Trường không bắt buộc để null khi không nhập.
    /// </summary>
    public class HoSoNhanVienDTO
    {
        /// <summary>NHANVIEN.MANVNOIBO (duy nhất, bắt buộc)</summary>
        public string MaNoiBo { get; set; }

        /// <summary>NHANVIEN.HOTEN (bắt buộc)</summary>
        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        /// <summary>Nam | Nữ | Khác | null</summary>
        public string GioiTinh { get; set; }

        public string DiaChi { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }
        public DateTime? NgayVaoLam { get; set; }
        public string ChucVu { get; set; }
        public string PhongBan { get; set; }

        /// <summary>DANG_LAM | NGUNG_HOAT_DONG</summary>
        public string TrangThai { get; set; }
    }
}
