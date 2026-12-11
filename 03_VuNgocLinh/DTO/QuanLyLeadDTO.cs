namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu nhập cho trang quản lý lead (bảng LEAD).
    /// LoaiDonVi: CONG_LAP | TU_THUC.
    /// TrangThai khi thêm / sửa: MOI_TIEP_NHAN | DANG_TU_VAN | TIEM_NANG | KHONG_PHU_HOP
    /// (DA_CHUYEN_DOI chỉ được đặt khi chuyển lead thành khách hàng).
    /// </summary>
    public class LeadInput
    {
        public int MaLead { get; set; }               // 0 = thêm mới
        public int? MaNV { get; set; }                // nhân viên phụ trách; null = chưa phân công
        public string TenDonVi { get; set; }
        public string LoaiDonVi { get; set; }
        public string HoTenNguoiLienHe { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }
        public string NguonLead { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
    }
}
