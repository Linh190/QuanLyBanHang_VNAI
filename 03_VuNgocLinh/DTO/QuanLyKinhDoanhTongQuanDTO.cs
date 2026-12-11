using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Dữ liệu hiển thị của trang frmQuanLyKinhDoanhTongQuan (CSDL QuanLyBanHang_VNAI).</summary>
    public class QuanLyKinhDoanhTongQuanDTO
    {
        /// <summary>Tổng thanh toán đã xác nhận trong tháng hiện tại.</summary>
        public decimal DoanhThuThangNay { get; set; }

        /// <summary>Tổng thanh toán đã xác nhận trong tháng trước (để so sánh).</summary>
        public decimal DoanhThuThangTruoc { get; set; }

        /// <summary>Tổng chỉ tiêu doanh thu của các kỳ chứa ngày hôm nay (0 nếu chưa đặt).</summary>
        public decimal ChiTieuKy { get; set; }

        /// <summary>Tổng giá trị đơn hàng (không tính đơn hủy) trong các kỳ chỉ tiêu đó.</summary>
        public decimal DoanhSoKy { get; set; }

        /// <summary>true nếu có ít nhất một chỉ tiêu &gt; 0 cho kỳ hiện tại.</summary>
        public bool CoChiTieu { get; set; }

        public int CoHoiDangMo { get; set; }
        public decimal GiaTriCoHoiDangMo { get; set; }
        public int BaoGiaChoDuyet { get; set; }
        public int HopDongChoDuyet { get; set; }
        public int LeadChuaPhanCong { get; set; }

        /// <summary>Cột: THANG (đầu tháng), DOANH_THU. 6 dòng, cũ nhất trước.</summary>
        public DataTable DoanhThu6Thang { get; set; }

        /// <summary>Cột: GIAIDOAN, SO_CH, GIA_TRI (cơ hội đang mở theo giai đoạn).</summary>
        public DataTable CoHoiTheoGiaiDoan { get; set; }

        /// <summary>Cột: LOAI, SO, KHACHHANG, GIATRI, NGAY.</summary>
        public DataTable CanXuLy { get; set; }

        /// <summary>Cột: MANVNOIBO, HOTEN, TUNGAY, DENNGAY, CHI_TIEU, THUC_HIEN (kỳ chứa hôm nay).</summary>
        public DataTable ChiTieuNhanVien { get; set; }
    }
}
