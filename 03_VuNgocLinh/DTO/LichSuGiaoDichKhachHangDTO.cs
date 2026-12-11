using System;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Một dòng trong lịch sử giao dịch của đơn vị giáo dục, dùng cho trang frmLichSuGiaoDich (Khách hàng).
    /// Gồm hóa đơn đang hiệu lực, khoản thanh toán (đã xác nhận hoặc chờ xác nhận) và điều chỉnh công nợ
    /// của các hợp đồng từ khi đã ký. Không chứa ghi chú nội bộ, lý do điều chỉnh công nợ hay lý do hủy.
    /// </summary>
    public class GiaoDichKhachHangDTO
    {
        /// <summary>HOA_DON | THANH_TOAN | DIEU_CHINH (xem hằng số trong LichSuGiaoDichKhachHangBUS).</summary>
        public string Loai { get; set; } = string.Empty;

        /// <summary>Ngày lập hóa đơn, ngày thanh toán hoặc ngày điều chỉnh công nợ.</summary>
        public DateTime Ngay { get; set; }

        /// <summary>Thời điểm công ty ghi nhận vào hệ thống; dùng để sắp xếp các giao dịch cùng ngày.</summary>
        public DateTime NgayGhiNhan { get; set; }

        public int MaHD { get; set; }
        public string SoHopDong { get; set; } = string.Empty;

        /// <summary>Số hóa đơn (không kèm ký hiệu); với khoản thanh toán là hóa đơn mà khoản đó thuộc về, rỗng nếu chưa gắn hóa đơn.</summary>
        public string SoHoaDon { get; set; } = string.Empty;
        public string KyHieu { get; set; } = string.Empty;

        public decimal SoTien { get; set; }

        /// <summary>Hóa đơn: HIEU_LUC. Thanh toán: DA_XAC_NHAN | CHO_XAC_NHAN. Điều chỉnh công nợ: rỗng.</summary>
        public string TrangThai { get; set; } = string.Empty;

        /// <summary>Chỉ dùng cho khoản thanh toán: CHUYEN_KHOAN | TIEN_MAT | KHAC.</summary>
        public string PhuongThuc { get; set; } = string.Empty;
        public string MaGiaoDich { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
    }
}
