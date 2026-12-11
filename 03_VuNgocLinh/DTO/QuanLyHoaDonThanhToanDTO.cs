using System;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Dữ liệu nhập để ghi nhận / cập nhật một hóa đơn điện tử (phát hành ngoài hệ thống, hệ thống chỉ ghi nhận thông tin).</summary>
    public class HoaDonInput
    {
        public int MaHoaDon;                // 0 = thêm mới
        public int MaHD;                    // hợp đồng
        public string SoHoaDon;
        public string KyHieu;
        public DateTime NgayLap;
        public decimal GiaTriTruocThue;
        public decimal TienThue;
        public string DuongDanTep;          // đường dẫn tương đối trong thư mục tailieu (đã lưu)
        public string GhiChu;

        public decimal TongGiaTri { get { return GiaTriTruocThue + TienThue; } }
    }

    /// <summary>Dữ liệu nhập để ghi nhận một khoản thanh toán của khách hàng theo hợp đồng.</summary>
    public class ThanhToanInput
    {
        public int MaHD;
        public int? MaHoaDon;               // hóa đơn liên quan (có thể không gắn)
        public decimal SoTien;
        public DateTime NgayThanhToan;
        public string PhuongThuc;           // TIEN_MAT | CHUYEN_KHOAN | KHAC
        public string MaGiaoDich;
        public string NoiDung;
        public bool XacNhanNgay;            // true: ghi nhận ở trạng thái Đã xác nhận
    }

    /// <summary>Dữ liệu nhập để điều chỉnh giảm công nợ của hợp đồng.</summary>
    public class DieuChinhCongNoInput
    {
        public int MaHD;
        public decimal SoTien;              // số tiền giảm (> 0)
        public string LyDo;
    }
}
