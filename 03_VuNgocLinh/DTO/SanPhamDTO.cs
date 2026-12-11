namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu nhập của một sản phẩm (hộp thoại FrmThemSuaSanPham → SanPhamBUS → SanPhamDAL).
    /// MaSp = 0 khi thêm mới. Loai: GIAI_PHAP, CREDIT_AI hoặc DICH_VU. TrangThai: DANG_BAN hoặc NGUNG_BAN.
    /// </summary>
    public class SanPhamInput
    {
        public int MaSp { get; set; }
        public int MaNhom { get; set; }
        public string MaNoiBo { get; set; }
        public string TenSp { get; set; }
        public string Loai { get; set; }
        public string MoTa { get; set; }
        public string DonViTinh { get; set; }
        public decimal DonGiaMacDinh { get; set; }
        public decimal ThueSuat { get; set; }
        public string TrangThai { get; set; }
    }
}
