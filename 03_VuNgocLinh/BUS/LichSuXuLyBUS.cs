using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmLichSuXuLy (chỉ Nhân viên kinh doanh): xem lịch sử xử lý của từng khách hàng gồm các lần
    /// làm việc, báo giá, đơn hàng và nghiệm thu để phục vụ các lần tư vấn tiếp theo (FR21, UC46).
    /// Phạm vi dữ liệu do tài khoản đăng nhập quyết định: các khách hàng do chính nhân viên phụ trách (KHACHHANG.MANV).
    /// Trang chỉ xem, không có thao tác ghi.
    /// </summary>
    public class LichSuXuLyBUS
    {
        public const string HoatDong = LichSuXuLyDAL.HoatDong;
        public const string BaoGia = LichSuXuLyDAL.BaoGia;
        public const string DonHang = LichSuXuLyDAL.DonHang;
        public const string NghiemThu = LichSuXuLyDAL.NghiemThu;

        private const string KhongCoQuyen = "Trang này chỉ dành cho Nhân viên kinh doanh.";
        private const string KhongCoHoSo = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════
        public bool LaNhanVienKinhDoanh
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "NVKD", StringComparison.OrdinalIgnoreCase); }
        }

        private int LayMaNV()
        {
            if (!LaNhanVienKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            int maNV;
            if (!int.TryParse(Session.MaNhanVien, out maNV) || maNV <= 0) throw new InvalidOperationException(KhongCoHoSo);
            return maNV;
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Mọi sự kiện của các khách hàng do nhân viên đang đăng nhập phụ trách. Ném ngoại lệ nếu không đủ quyền hoặc không truy vấn được CSDL.</summary>
        public DataTable LayLichSu()
        {
            return LichSuXuLyDAL.LayLichSu(LayMaNV());
        }

        /// <summary>Các khách hàng do nhân viên đang đăng nhập phụ trách.</summary>
        public DataTable LayKhachHang()
        {
            return LichSuXuLyDAL.LayKhachHang(LayMaNV());
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        public static string TenLoai(string loai)
        {
            switch (loai)
            {
                case HoatDong: return "Làm việc";
                case BaoGia: return "Báo giá";
                case DonHang: return "Đơn hàng";
                case NghiemThu: return "Nghiệm thu";
                default: return loai;
            }
        }

        /// <summary>Hình thức của lần làm việc (HOATDONG.LOAIHOATDONG).</summary>
        public static string TenHinhThuc(string loaiHoatDong)
        {
            switch (loaiHoatDong)
            {
                case "GAP_MAT": return "Gặp mặt";
                case "CUOC_GOI": return "Cuộc gọi";
                case "DEMO": return "Demo";
                case "TAP_HUAN": return "Tập huấn";
                case "KHAC": return "Khác";
                default: return loaiHoatDong;
            }
        }

        /// <summary>Trạng thái hiển thị theo loại sự kiện.</summary>
        public static string TenTrangThai(string loai, string trangThai)
        {
            switch (loai)
            {
                case HoatDong:
                    switch (trangThai)
                    {
                        case "LEN_LICH": return "Đã lên lịch";
                        case "HOAN_THANH": return "Hoàn thành";
                        case "HUY": return "Đã hủy";
                    }
                    break;

                case BaoGia:
                    switch (trangThai)
                    {
                        case "NHAP": return "Nháp";
                        case "CHO_DUYET": return "Chờ duyệt";
                        case "DA_DUYET": return "Đã duyệt";
                        case "DA_GUI": return "Đã gửi khách hàng";
                        case "CHAP_NHAN": return "Khách hàng chấp nhận";
                        case "TU_CHOI": return "Khách hàng từ chối";
                        case "HET_HAN": return "Hết hạn";
                    }
                    break;

                case DonHang:
                    return QuanLyDonHangBUS.TenTrangThai(trangThai);

                case NghiemThu:
                    return QuanLyNghiemThuBUS.TenKetQua(trangThai);
            }
            return trangThai;
        }
    }
}
