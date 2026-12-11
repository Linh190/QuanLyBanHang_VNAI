using System;
using System.Data;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyNghiemThu của Kế toán (UC79, UC83): xem lại biên bản nghiệm thu của mọi đơn hàng
    /// và đối chiếu công nợ hợp đồng để thu khoản thanh toán theo đợt nghiệm thu (quy trình 3.1.2.9, bước 4).
    /// Trang chỉ đọc: việc ghi nhận bàn giao, nghiệm thu thuộc Nhân viên kinh doanh (QuanLyNghiemThuBUS).
    /// Việc mở tệp biên bản dùng chung hàm của QuanLyNghiemThuBUS.
    /// </summary>
    public class QuanLyNghiemThuKeToanBUS
    {
        public const string Dat = QuanLyNghiemThuBUS.Dat;
        public const string ChuaChapNhan = QuanLyNghiemThuBUS.ChuaChapNhan;

        private const string KhongCoQuyen = "Trang này chỉ dành cho Kế toán.";

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════
        public bool LaKeToan
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "KETOAN", StringComparison.OrdinalIgnoreCase); }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Mọi biên bản nghiệm thu kèm công nợ hợp đồng. Ném ngoại lệ nếu không phải Kế toán hoặc không truy vấn được CSDL.</summary>
        public DataTable LayDanhSach()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyNghiemThuKeToanDAL.LayDanhSach();
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ & TỆP BIÊN BẢN
        // ════════════════════════════════════════════════════════════
        public static string TenKetQua(string ketQua)
        {
            return QuanLyNghiemThuBUS.TenKetQua(ketQua);
        }

        public static string TenTrangThaiDonHang(string tt)
        {
            return QuanLyThanhLyHopDongBUS.TenTrangThaiDonHang(tt);
        }

        public static string TenTrangThaiHopDong(string tt)
        {
            return QuanLyThanhLyHopDongBUS.TenTrangThai(tt);
        }

        public static bool TepTonTai(string tuongDoi)
        {
            return QuanLyNghiemThuBUS.TepTonTai(tuongDoi);
        }

        /// <summary>Mở tệp biên bản bằng phần mềm mặc định của Windows. Trả về chuỗi lỗi (null = thành công).</summary>
        public static string MoTep(string tuongDoi)
        {
            return QuanLyNghiemThuBUS.MoTep(tuongDoi);
        }
    }
}
