using System;
using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu hiển thị của trang frmTrangChuNhanVienKinhDoanh (CSDL QuanLyBanHang_VNAI).
    /// Mọi số liệu chỉ thuộc về nhân viên đang đăng nhập (lịch hẹn, cơ hội, báo giá, lead và chỉ tiêu của chính họ).
    /// </summary>
    public class TrangChuNhanVienKinhDoanhDTO
    {
        /// <summary>Lịch hẹn / hoạt động ở trạng thái LEN_LICH diễn ra trong ngày hôm nay.</summary>
        public int LichHenHomNay { get; set; }

        /// <summary>Lịch hẹn vẫn ở trạng thái LEN_LICH nhưng đã qua ngày dự kiến (cần cập nhật kết quả hoặc hủy).</summary>
        public int LichHenQuaHan { get; set; }

        public int CoHoiDangMo { get; set; }
        public decimal GiaTriCoHoiDangMo { get; set; }

        /// <summary>Báo giá đã được quản lý duyệt, đang chờ nhân viên gửi cho khách.</summary>
        public int BaoGiaChoGui { get; set; }

        /// <summary>Báo giá khách đã chấp nhận nhưng chưa có đơn hàng.</summary>
        public int BaoGiaChoTaoDon { get; set; }

        /// <summary>Lead của nhân viên chưa chuyển đổi và chưa bị loại (mới tiếp nhận, đang tư vấn, tiềm năng).</summary>
        public int LeadDangXuLy { get; set; }

        /// <summary>Trong đó lead mới tiếp nhận (chưa tư vấn).</summary>
        public int LeadMoi { get; set; }

        /// <summary>Tổng chỉ tiêu doanh thu của các kỳ chứa ngày hôm nay (0 nếu chưa được giao).</summary>
        public decimal ChiTieuKy { get; set; }

        /// <summary>Tổng giá trị đơn hàng (không tính đơn hủy) do nhân viên lập trong các kỳ chỉ tiêu đó.</summary>
        public decimal DoanhSoKy { get; set; }

        /// <summary>true nếu có ít nhất một chỉ tiêu &gt; 0 cho kỳ hiện tại.</summary>
        public bool CoChiTieu { get; set; }

        /// <summary>Khoảng thời gian của kỳ chỉ tiêu (null nếu chưa có kỳ nào chứa hôm nay).</summary>
        public DateTime? ChiTieuTuNgay { get; set; }
        public DateTime? ChiTieuDenNgay { get; set; }

        /// <summary>Cột: LOAI, MOTA, DOITUONG, HAN. Việc cần xử lý, việc gấp trước.</summary>
        public DataTable ViecCanLam { get; set; }

        /// <summary>Cột: THOIGIAN, LOAI, TIEUDE, DOITUONG. Lịch hẹn từ hôm nay đến hết 7 ngày tới.</summary>
        public DataTable LichHenSapToi { get; set; }

        /// <summary>Cột: GIAIDOAN, SO_CH, GIA_TRI (cơ hội đang mở của nhân viên theo giai đoạn).</summary>
        public DataTable CoHoiTheoGiaiDoan { get; set; }
    }
}
