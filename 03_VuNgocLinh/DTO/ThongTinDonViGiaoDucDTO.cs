using System;
using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu hiển thị của trang frmThongTinDonViGiaoDuc (CSDL QuanLyBanHang_VNAI).
    /// Chỉ thuộc đơn vị giáo dục (KHACHHANG.MAKH) gắn với tài khoản đang đăng nhập.
    /// </summary>
    public class ThongTinDonViGiaoDucDTO
    {
        public int MaKH { get; set; }

        /// <summary>KHACHHANG.MAKHNOIBO (mã do công ty đặt, có thể rỗng).</summary>
        public string MaKHNoiBo { get; set; }

        public string TenDonVi { get; set; }

        /// <summary>CONG_LAP | TU_THUC</summary>
        public string LoaiDonVi { get; set; }

        public string CapHoc { get; set; }
        public string MaSoThue { get; set; }
        public string DiaChi { get; set; }
        public string TinhThanh { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }

        /// <summary>HOAT_DONG | NGUNG_GIAO_DICH</summary>
        public string TrangThai { get; set; }

        public DateTime NgayTao { get; set; }

        // ── Nhân viên kinh doanh phụ trách (chỉ xem) ──
        public string TenNhanVienPhuTrach { get; set; }
        public string SdtNhanVienPhuTrach { get; set; }
        public string EmailNhanVienPhuTrach { get; set; }

        /// <summary>Cột: MANGUOILIENHE, MAKH, HOTEN, CHUCVU, SDT, EMAIL, LALIENHECHINH, GHICHU.</summary>
        public DataTable NguoiLienHe { get; set; }
    }

    /// <summary>
    /// Các trường khách hàng được tự cập nhật. Tên đơn vị, loại đơn vị, mã khách hàng nội bộ, nguồn,
    /// trạng thái giao dịch và nhân viên phụ trách do công ty quản lý nên không có ở đây.
    /// </summary>
    public class CapNhatDonViInput
    {
        public string CapHoc { get; set; }
        public string MaSoThue { get; set; }
        public string DiaChi { get; set; }
        public string TinhThanh { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }
    }
}
