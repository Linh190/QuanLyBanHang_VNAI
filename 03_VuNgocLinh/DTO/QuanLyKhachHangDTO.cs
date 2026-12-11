namespace _02_VuNgocLinh.DTO
{
    /// <summary>Dữ liệu nhập cho trang quản lý khách hàng (bảng KHACHHANG).</summary>
    public class KhachHangInput
    {
        public int MaKH { get; set; }                 // 0 = thêm mới
        public int MaNV { get; set; }                 // nhân viên phụ trách (chỉ dùng khi thêm mới)
        public string MaKHNoiBo { get; set; }
        public string TenDonVi { get; set; }
        public string LoaiDonVi { get; set; }         // CONG_LAP | TU_THUC
        public string CapHoc { get; set; }
        public string MaSoThue { get; set; }
        public string DiaChi { get; set; }
        public string TinhThanh { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }
        public string NguonKhachHang { get; set; }

        // Chỉ dùng khi thêm mới: người liên hệ chính (bỏ trống LienHeHoTen = không tạo)
        public string LienHeHoTen { get; set; }
        public string LienHeChucVu { get; set; }
        public string LienHeSdt { get; set; }
        public string LienHeEmail { get; set; }
    }

    /// <summary>Dữ liệu nhập cho một người liên hệ (bảng NGUOILIENHE).</summary>
    public class NguoiLienHeInput
    {
        public int MaNguoiLienHe { get; set; }        // 0 = thêm mới
        public int MaKH { get; set; }
        public string HoTen { get; set; }
        public string ChucVu { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }
        public string GhiChu { get; set; }
        public bool LaLienHeChinh { get; set; }
    }
}
