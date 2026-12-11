using System;
using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Mức cảnh báo về thời hạn của hợp đồng (do HopDongKhachHangBUS tính khi tải dữ liệu).</summary>
    public enum MucThoiHanHopDong
    {
        /// <summary>Chưa tới thời điểm cảnh báo, hoặc hợp đồng không ghi ngày hết hạn.</summary>
        ConHan,
        /// <summary>Đang thực hiện và còn không quá số ngày cảnh báo (tham số SO_NGAY_CANH_BAO_HOP_DONG).</summary>
        SapHet,
        /// <summary>Đang thực hiện nhưng đã quá ngày hết hạn.</summary>
        QuaHan,
        /// <summary>Hợp đồng đã hết hạn hoặc đã thanh lý.</summary>
        DaKetThuc
    }

    /// <summary>
    /// Một hợp đồng của đơn vị giáo dục, dùng cho trang frmTheoDoiHopDong (Khách hàng).
    /// Chỉ chứa phần khách hàng được phép thấy: không có ghi chú nội bộ (HOPDONG.GHICHU), ý kiến duyệt,
    /// lý do hủy, đường dẫn tệp hợp đồng / biên bản thanh lý; và chỉ gồm hợp đồng từ khi đã ký
    /// (không gồm NHAP, CHO_DUYET, DA_DUYET, HUY là việc nội bộ).
    /// </summary>
    public class HopDongKhachHangDTO
    {
        public int MaHD { get; set; }
        public string SoHopDong { get; set; } = string.Empty;
        public string TenHopDong { get; set; } = string.Empty;

        /// <summary>MOI (hợp đồng chính) | PHU_LUC (phụ lục mua bổ sung) | GIA_HAN (gia hạn hợp đồng).</summary>
        public string LoaiHopDong { get; set; } = string.Empty;

        /// <summary>Số hợp đồng gốc của phụ lục / gia hạn; rỗng nếu là hợp đồng chính.</summary>
        public string SoHopDongGoc { get; set; } = string.Empty;

        public decimal GiaTri { get; set; }
        public DateTime? NgayKy { get; set; }
        public DateTime NgayHieuLuc { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public DateTime? NgayThanhLy { get; set; }
        public string DieuKhoanThanhToan { get; set; } = string.Empty;

        /// <summary>DA_KY | DANG_THUC_HIEN | HET_HAN | THANH_LY (xem hằng số trong HopDongKhachHangBUS).</summary>
        public string TrangThai { get; set; } = string.Empty;

        // Kế toán phụ trách hợp đồng (liên hệ khi cần hỏi về thanh toán, công nợ)
        public string TenNhanVien { get; set; } = string.Empty;
        public string SdtNhanVien { get; set; } = string.Empty;
        public string EmailNhanVien { get; set; } = string.Empty;

        // Tình hình thanh toán (cùng công thức view VW_CONGNO_HOPDONG)
        /// <summary>Tổng hóa đơn đang hiệu lực đã xuất cho hợp đồng.</summary>
        public decimal DaXuatHoaDon { get; set; }

        /// <summary>Tổng các khoản thanh toán công ty đã xác nhận.</summary>
        public decimal DaThanhToan { get; set; }

        /// <summary>Tổng các khoản đã ghi nhận nhưng công ty chưa xác nhận.</summary>
        public decimal ChoXacNhan { get; set; }

        /// <summary>Tổng điều chỉnh giảm công nợ.</summary>
        public decimal DieuChinh { get; set; }

        // Do BUS tính khi tải dữ liệu
        /// <summary>Số ngày còn lại đến ngày hết hạn (âm nếu đã quá hạn); null nếu hợp đồng không ghi ngày hết hạn.</summary>
        public int? SoNgayConLai { get; set; }
        public MucThoiHanHopDong ThoiHan { get; set; } = MucThoiHanHopDong.ConHan;

        public List<HoaDonHopDongKhachHangDTO> HoaDon { get; } = new List<HoaDonHopDongKhachHangDTO>();
        public List<ThanhToanHopDongKhachHangDTO> ThanhToan { get; } = new List<ThanhToanHopDongKhachHangDTO>();

        /// <summary>Hợp đồng đã ký và còn đang thực hiện (DA_KY hoặc DANG_THUC_HIEN).</summary>
        public bool DangHieuLuc
        {
            get { return TrangThai == "DA_KY" || TrangThai == "DANG_THUC_HIEN"; }
        }

        /// <summary>Còn phải thanh toán = giá trị − đã thanh toán − điều chỉnh (không âm).</summary>
        public decimal ConPhaiThanhToan
        {
            get
            {
                decimal v = GiaTri - DaThanhToan - DieuChinh;
                return v < 0m ? 0m : v;
            }
        }

        public bool ConCongNo
        {
            get { return ConPhaiThanhToan > 0m; }
        }

        /// <summary>Tỷ lệ giá trị hợp đồng đã được thanh toán hoặc điều chỉnh, từ 0 đến 1.</summary>
        public double TyLeDaThanhToan
        {
            get
            {
                if (GiaTri <= 0m) return 0d;
                double v = (double)((DaThanhToan + DieuChinh) / GiaTri);
                return v < 0d ? 0d : (v > 1d ? 1d : v);
            }
        }

        /// <summary>Tỷ lệ giá trị hợp đồng đã ghi nhận nhưng chờ xác nhận (không vượt phần còn lại của thanh tiến độ).</summary>
        public double TyLeChoXacNhan
        {
            get
            {
                if (GiaTri <= 0m) return 0d;
                double v = (double)(ChoXacNhan / GiaTri);
                double toiDa = 1d - TyLeDaThanhToan;
                return v < 0d ? 0d : (v > toiDa ? toiDa : v);
            }
        }
    }

    /// <summary>Một hóa đơn đang hiệu lực của hợp đồng (HOADON, TRANGTHAI = HIEU_LUC).</summary>
    public class HoaDonHopDongKhachHangDTO
    {
        public string SoHoaDon { get; set; } = string.Empty;
        public string KyHieu { get; set; } = string.Empty;
        public DateTime NgayLap { get; set; }
        public decimal GiaTriTruocThue { get; set; }
        public decimal TienThue { get; set; }
        public decimal TongGiaTri { get; set; }
    }

    /// <summary>Một khoản thanh toán của hợp đồng (THANHTOAN, đã xác nhận hoặc chờ xác nhận).</summary>
    public class ThanhToanHopDongKhachHangDTO
    {
        public DateTime NgayThanhToan { get; set; }
        public decimal SoTien { get; set; }

        /// <summary>CHUYEN_KHOAN | TIEN_MAT | KHAC.</summary>
        public string PhuongThuc { get; set; } = string.Empty;
        public string MaGiaoDich { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;

        /// <summary>DA_XAC_NHAN | CHO_XAC_NHAN.</summary>
        public string TrangThai { get; set; } = string.Empty;

        /// <summary>Số hóa đơn mà khoản thanh toán thuộc về; rỗng nếu chưa gắn hóa đơn.</summary>
        public string SoHoaDon { get; set; } = string.Empty;
    }
}
