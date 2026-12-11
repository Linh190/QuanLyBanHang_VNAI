using System;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Dữ liệu nhập khi giao / sửa chỉ tiêu kinh doanh (bảng CHITIEU_KINHDOANH).</summary>
    public class ChiTieuInput
    {
        public int MaChiTieu { get; set; }            // 0 = giao mới
        public int MaNV { get; set; }                 // nhân viên được giao chỉ tiêu
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public decimal ChiTieuDoanhThu { get; set; }
        public string GhiChu { get; set; }
    }

    /// <summary>Số bản ghi thực sự bị đổi người phụ trách sau một lần phân công (bỏ qua mục đã thuộc nhân viên đó).</summary>
    public class KetQuaPhanCong
    {
        public int SoKhachHang { get; set; }
        public int SoCoHoi { get; set; }
    }
}
