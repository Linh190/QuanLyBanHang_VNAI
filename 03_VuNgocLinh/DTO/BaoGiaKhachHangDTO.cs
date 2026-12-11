using System;
using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Một báo giá đã gửi cho đơn vị giáo dục, dùng cho trang frmBaoGiaKhachHang (UC99 / FR58).
    /// Chỉ chứa phần khách hàng được phép thấy: không có ghi chú nội bộ, người duyệt, lý do duyệt hay mức giảm tối đa của gói giá.
    /// </summary>
    public class BaoGiaKhachHangDTO
    {
        public int MaBG { get; set; }
        public string SoBG { get; set; } = string.Empty;

        /// <summary>Tên cơ hội kinh doanh mà báo giá thuộc về (COHOI.TENCOHOI).</summary>
        public string TenCoHoi { get; set; } = string.Empty;

        public DateTime NgayBaoGia { get; set; }
        public DateTime NgayHetHan { get; set; }

        public decimal TongTienTruocGiam { get; set; }
        public decimal TienGiam { get; set; }
        public decimal TienThue { get; set; }
        public decimal TongThanhToan { get; set; }

        /// <summary>Thời điểm công ty gửi báo giá cho đơn vị (BAOGIA.THOIGIANGUI).</summary>
        public DateTime? ThoiGianGui { get; set; }

        /// <summary>
        /// Tình trạng hiển thị cho khách: CHO_PHAN_HOI, DA_PHAN_HOI, CHAP_NHAN, TU_CHOI, HET_HAN
        /// (xem hằng số trong BaoGiaKhachHangBUS).
        /// </summary>
        public string TinhTrang { get; set; } = string.Empty;

        /// <summary>CHAP_NHAN | TU_CHOI | DE_NGHI_DIEU_CHINH; null nếu đơn vị chưa phản hồi.</summary>
        public string LoaiPhanHoi { get; set; }
        public string NoiDungPhanHoi { get; set; } = string.Empty;
        public DateTime? ThoiGianPhanHoi { get; set; }

        /// <summary>Số ngày còn lại đến ngày hết hạn (0 = hết hạn hôm nay, âm = đã quá hạn).</summary>
        public int SoNgayConLai { get; set; }

        /// <summary>true khi báo giá còn hiệu lực và đơn vị chưa gửi phản hồi nào.</summary>
        public bool ChoPhepPhanHoi { get; set; }

        // Nhân viên kinh doanh phụ trách (liên hệ khi cần thay đổi)
        public string TenNhanVien { get; set; } = string.Empty;
        public string SdtNhanVien { get; set; } = string.Empty;
        public string EmailNhanVien { get; set; } = string.Empty;

        public List<ChiTietBaoGiaKhachHangDTO> ChiTiet { get; } = new List<ChiTietBaoGiaKhachHangDTO>();
    }

    /// <summary>Một dòng sản phẩm của báo giá (CHITIETBAOGIA).</summary>
    public class ChiTietBaoGiaKhachHangDTO
    {
        public string TenSP { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;

        /// <summary>Tên gói giá (GOIGIA.TENGOI); rỗng nếu dòng không gắn gói giá.</summary>
        public string TenGoi { get; set; } = string.Empty;

        /// <summary>Mô tả sản phẩm tại thời điểm lập báo giá (CHITIETBAOGIA.MOTATAITHOIDIEM).</summary>
        public string MoTa { get; set; } = string.Empty;

        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }

        /// <summary>Tỷ lệ giảm giá (%).</summary>
        public decimal TyLeGiam { get; set; }

        /// <summary>Thuế suất (%).</summary>
        public decimal ThueSuat { get; set; }
        public decimal ThanhTien { get; set; }
    }

    /// <summary>Dữ liệu phản hồi do đơn vị nhập ở hộp thoại FrmPhanHoiBaoGiaKhachHang.</summary>
    public class PhanHoiBaoGiaInput
    {
        public int MaBG { get; set; }

        /// <summary>CHAP_NHAN | TU_CHOI | DE_NGHI_DIEU_CHINH.</summary>
        public string Loai { get; set; }
        public string NoiDung { get; set; }
    }
}
