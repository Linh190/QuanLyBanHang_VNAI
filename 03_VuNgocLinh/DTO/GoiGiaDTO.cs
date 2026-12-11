namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu nhập của một gói giá (hộp thoại FrmThemSuaGoiGia → GoiGiaBUS → GoiGiaDAL).
    /// MaGoi = 0 khi thêm mới; khi sửa, MaSp lấy theo gói đang lưu (không đổi sản phẩm của gói).
    /// SoHocSinhToiDa / SoGiaoVienToiDa chỉ dùng cho sản phẩm phần mềm giải pháp, SoCredit chỉ dùng cho gói Credit AI;
    /// các số để trống (null) nghĩa là không giới hạn / không áp dụng.
    /// TrangThai: AP_DUNG hoặc NGUNG.
    /// </summary>
    public class GoiGiaInput
    {
        public int MaGoi { get; set; }
        public int MaSp { get; set; }
        public string TenGoi { get; set; }
        public int? SoHocSinhToiDa { get; set; }
        public int? SoGiaoVienToiDa { get; set; }
        public int? ThoiHanThang { get; set; }
        public int? SoCredit { get; set; }
        public decimal DonGia { get; set; }
        public decimal HanMucGiamGia { get; set; }
        public string TrangThai { get; set; }
    }
}
