using System;
using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Một đơn hàng của đơn vị giáo dục, dùng cho trang frmTheoDoiDonHang (UC100 / FR59).
    /// Chỉ chứa phần khách hàng được phép thấy: không có ghi chú nội bộ của đơn hàng (DONHANG.GHICHU),
    /// không có đường dẫn tệp và không có thông tin hợp đồng còn là việc nội bộ (nháp, chờ duyệt, đã hủy).
    /// </summary>
    public class DonHangKhachHangDTO
    {
        public int MaDH { get; set; }
        public string SoDH { get; set; } = string.Empty;
        public DateTime NgayDatHang { get; set; }
        public decimal TongTien { get; set; }

        /// <summary>MOI | DA_XAC_NHAN | DANG_TRIEN_KHAI | HOAN_THANH | HUY (xem hằng số trong DonHangKhachHangBUS).</summary>
        public string TrangThai { get; set; } = string.Empty;

        /// <summary>Số báo giá mà đơn hàng được lập từ đó (BAOGIA.SOBG).</summary>
        public string SoBG { get; set; } = string.Empty;

        /// <summary>Tên cơ hội kinh doanh của báo giá (COHOI.TENCOHOI).</summary>
        public string TenCoHoi { get; set; } = string.Empty;

        /// <summary>Số hợp đồng gắn với đơn hàng; rỗng nếu chưa có hợp đồng hoặc hợp đồng chưa được ký.</summary>
        public string SoHopDong { get; set; } = string.Empty;

        /// <summary>Trạng thái hợp đồng gắn với đơn hàng (chỉ từ DA_KY trở đi); rỗng nếu SoHopDong rỗng.</summary>
        public string TrangThaiHopDong { get; set; } = string.Empty;

        // Nhân viên kinh doanh phụ trách đơn hàng (liên hệ khi cần hỏi tiến độ)
        public string TenNhanVien { get; set; } = string.Empty;
        public string SdtNhanVien { get; set; } = string.Empty;
        public string EmailNhanVien { get; set; } = string.Empty;

        public List<ChiTietDonHangKhachHangDTO> ChiTiet { get; } = new List<ChiTietDonHangKhachHangDTO>();
        public List<NghiemThuKhachHangDTO> NghiemThu { get; } = new List<NghiemThuKhachHangDTO>();

        /// <summary>Kết quả của biên bản nghiệm thu gần nhất (DAT | CHUA_CHAP_NHAN); null nếu chưa có biên bản.</summary>
        public string KetQuaNghiemThuGanNhat
        {
            get { return NghiemThu.Count == 0 ? null : NghiemThu[NghiemThu.Count - 1].KetQua; }
        }
    }

    /// <summary>Một dòng sản phẩm của đơn hàng (CHITIETDONHANG).</summary>
    public class ChiTietDonHangKhachHangDTO
    {
        public string TenSP { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;

        /// <summary>Tên gói giá (GOIGIA.TENGOI); rỗng nếu dòng không gắn gói giá.</summary>
        public string TenGoi { get; set; } = string.Empty;

        /// <summary>Mô tả sản phẩm tại thời điểm đặt hàng (CHITIETDONHANG.MOTATAITHOIDIEM).</summary>
        public string MoTa { get; set; } = string.Empty;

        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }

        /// <summary>Tỷ lệ giảm giá (%).</summary>
        public decimal TyLeGiam { get; set; }

        /// <summary>Thuế suất (%).</summary>
        public decimal ThueSuat { get; set; }
        public decimal ThanhTien { get; set; }
    }

    /// <summary>Một lần bàn giao / nghiệm thu của đơn hàng (NGHIEMTHU).</summary>
    public class NghiemThuKhachHangDTO
    {
        public DateTime? NgayBanGiao { get; set; }
        public DateTime? NgayNghiemThu { get; set; }
        public string NoiDung { get; set; } = string.Empty;

        /// <summary>DAT | CHUA_CHAP_NHAN.</summary>
        public string KetQua { get; set; } = string.Empty;

        /// <summary>Lý do nhà trường chưa chấp nhận (chỉ có khi KetQua = CHUA_CHAP_NHAN).</summary>
        public string LyDoChuaChapNhan { get; set; } = string.Empty;
    }
}
