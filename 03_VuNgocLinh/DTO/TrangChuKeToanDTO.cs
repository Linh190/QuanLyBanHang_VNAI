using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu hiển thị của trang frmTrangChuKeToan (CSDL QuanLyBanHang_VNAI).
    /// Số liệu tính trên toàn bộ hợp đồng, hóa đơn và thanh toán của công ty (bộ phận kế toán dùng chung),
    /// không giới hạn theo từng tài khoản kế toán.
    /// </summary>
    public class TrangChuKeToanDTO
    {
        /// <summary>Đơn hàng đã xác nhận nhưng chưa thuộc hợp đồng nào (kế toán cần lập hợp đồng).</summary>
        public int DonHangChoLapHopDong { get; set; }
        public decimal GiaTriDonHangChoLapHopDong { get; set; }

        /// <summary>
        /// Hợp đồng đã ký trở đi mà mọi đơn hàng của hợp đồng đều đã nghiệm thu (HOAN_THANH)
        /// nhưng tổng hóa đơn hiệu lực còn nhỏ hơn giá trị hợp đồng (kế toán cần ghi nhận thêm hóa đơn).
        /// </summary>
        public int HoaDonCanGhiNhan { get; set; }

        /// <summary>Khoản thanh toán ở trạng thái CHO_XAC_NHAN.</summary>
        public int ThanhToanChoXacNhan { get; set; }
        public decimal GiaTriThanhToanChoXacNhan { get; set; }

        /// <summary>Hợp đồng đang thực hiện.</summary>
        public int HopDongDangThucHien { get; set; }
        public decimal GiaTriHopDongDangThucHien { get; set; }

        /// <summary>
        /// Hợp đồng đang thực hiện có ngày hết hạn trong vòng <see cref="SoNgayCanhBao"/> ngày tới
        /// (gồm cả hợp đồng đã quá ngày hết hạn mà chưa được gia hạn hoặc chuyển hết hạn).
        /// </summary>
        public int HopDongSapHetHan { get; set; }

        /// <summary>Trong đó đã quá ngày hết hạn.</summary>
        public int HopDongQuaHan { get; set; }

        /// <summary>Tham số hệ thống SO_NGAY_CANH_BAO_HOP_DONG (mặc định 30 nếu chưa cấu hình).</summary>
        public int SoNgayCanhBao { get; set; }

        // ── Công nợ: tính như view VW_CONGNO_HOPDONG (hợp đồng đã duyệt xong, trừ hợp đồng hủy) ──
        /// <summary>Số hợp đồng được tính công nợ.</summary>
        public int SoHopDongTheoDoiCongNo { get; set; }

        /// <summary>Số hợp đồng còn phải thu &gt; 0.</summary>
        public int SoHopDongConCongNo { get; set; }

        public decimal TongGiaTriHopDong { get; set; }
        public decimal DaXuatHoaDon { get; set; }
        public decimal DaThu { get; set; }
        public decimal DieuChinhCongNo { get; set; }

        /// <summary>Còn phải thu = giá trị hợp đồng − đã thu (đã xác nhận) − điều chỉnh công nợ.</summary>
        public decimal CongNo { get; set; }

        /// <summary>Cột: LOAI, MOTA, DOITUONG, HAN, SOTIEN (có thể NULL), UT (1 = gấp, 2 = cần để ý).</summary>
        public DataTable ViecCanLam { get; set; }

        /// <summary>Cột: SOHOPDONG, DOITUONG, NGAYHETHAN, CON_LAI (số ngày, âm nếu đã quá hạn), GIATRI.</summary>
        public DataTable HopDongSapHetHanDanhSach { get; set; }

        /// <summary>Cột: TRANGTHAI, SO_HD, GIA_TRI (tất cả hợp đồng gom theo trạng thái).</summary>
        public DataTable HopDongTheoTrangThai { get; set; }
    }
}
