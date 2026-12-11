namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu nhập của một nhóm giải pháp (hộp thoại FrmThemSuaNhomGiaiPhap → NhomGiaiPhapBUS → NhomGiaiPhapDAL).
    /// MaNhom = 0 khi thêm mới. TrangThai: DANG_KINH_DOANH hoặc NGUNG.
    /// </summary>
    public class NhomGiaiPhapInput
    {
        public int MaNhom { get; set; }
        public string MaNoiBo { get; set; }
        public string TenGiaiPhap { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; }
    }
}
