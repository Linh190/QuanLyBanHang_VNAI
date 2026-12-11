using System;
using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu hiển thị của trang frmTrangChuKhachHang (CSDL QuanLyBanHang_VNAI).
    /// Mọi số liệu chỉ thuộc đơn vị giáo dục (KHACHHANG.MAKH) gắn với tài khoản đang đăng nhập.
    /// Hợp đồng nháp, chờ duyệt, đã duyệt (chưa ký) và đã hủy là việc nội bộ của công ty nên không đưa vào trang này.
    /// </summary>
    public class TrangChuKhachHangDTO
    {
        /// <summary>KHACHHANG.TENDONVI của đơn vị.</summary>
        public string TenDonVi { get; set; }

        // ── Báo giá ──
        /// <summary>Báo giá đã gửi, chưa phản hồi và còn hạn (TRANGTHAI = DA_GUI, LOAIPHANHOI rỗng, NGAYHETHAN từ hôm nay).</summary>
        public int BaoGiaChoPhanHoi { get; set; }

        /// <summary>Hạn sớm nhất trong các báo giá chờ phản hồi (null nếu không có).</summary>
        public DateTime? BaoGiaHanSomNhat { get; set; }

        // ── Đơn hàng ──
        /// <summary>Đơn hàng chưa hoàn thành và chưa hủy (MOI, DA_XAC_NHAN, DANG_TRIEN_KHAI).</summary>
        public int DonHangDangTrienKhai { get; set; }
        public decimal GiaTriDonHangDangTrienKhai { get; set; }

        // ── Hợp đồng ──
        /// <summary>Hợp đồng đã ký hoặc đang thực hiện (DA_KY, DANG_THUC_HIEN).</summary>
        public int HopDongHieuLuc { get; set; }
        public decimal GiaTriHopDongHieuLuc { get; set; }

        /// <summary>Hợp đồng đang thực hiện có ngày hết hạn trong <see cref="SoNgayCanhBao"/> ngày tới (gồm cả đã quá hạn).</summary>
        public int HopDongSapHetHan { get; set; }

        /// <summary>Trong đó đã quá ngày hết hạn.</summary>
        public int HopDongQuaHan { get; set; }

        /// <summary>Tham số hệ thống SO_NGAY_CANH_BAO_HOP_DONG (mặc định 30 nếu chưa cấu hình).</summary>
        public int SoNgayCanhBao { get; set; }

        // ── Thanh toán và công nợ: tính như view VW_CONGNO_HOPDONG ──
        /// <summary>Số hợp đồng được theo dõi thanh toán (loại NHAP, CHO_DUYET, DA_DUYET, HUY).</summary>
        public int SoHopDongTheoDoi { get; set; }

        /// <summary>Số hợp đồng còn phải thanh toán &gt; 0.</summary>
        public int SoHopDongConCongNo { get; set; }

        public decimal TongGiaTriHopDong { get; set; }
        public decimal DaXuatHoaDon { get; set; }

        /// <summary>Tổng khoản thanh toán đã được kế toán xác nhận (THANHTOAN.TRANGTHAI = DA_XAC_NHAN).</summary>
        public decimal DaThanhToan { get; set; }
        public int SoKhoanDaThanhToan { get; set; }

        /// <summary>Tổng khoản thanh toán đã ghi nhận nhưng kế toán chưa xác nhận (CHO_XAC_NHAN).</summary>
        public decimal ChoXacNhan { get; set; }

        public decimal DieuChinhCongNo { get; set; }

        /// <summary>Còn phải thanh toán = giá trị hợp đồng − đã thanh toán (đã xác nhận) − điều chỉnh công nợ.</summary>
        public decimal CongNo { get; set; }

        // ── Danh sách ──
        /// <summary>Cột: LOAI, MOTA, HAN, SOTIEN (có thể NULL), UT (1 = gấp, 2 = cần để ý).</summary>
        public DataTable ViecCanXuLy { get; set; }

        /// <summary>Cột: SODH, NGAYDATHANG, TONGTIEN, TRANGTHAI, NGHIEMTHU (KETQUA nghiệm thu mới nhất, có thể NULL).</summary>
        public DataTable DonHang { get; set; }

        /// <summary>Cột: TRANGTHAI, SO_HD, GIA_TRI (hợp đồng đã ký trở đi, gom theo trạng thái).</summary>
        public DataTable HopDongTheoTrangThai { get; set; }
    }
}
