using System;
using System.Data;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmCoHoiKinhDoanh (chỉ Nhân viên kinh doanh): xem, tìm và lọc các cơ hội do chính mình phụ trách
    /// để làm cơ sở lập báo giá (FR25). Việc tạo, cập nhật giai đoạn, đóng hoặc xóa cơ hội thuộc Quản lý kinh doanh
    /// (xem QuanLyCoHoiBUS / frmQuanLyCoHoi).
    /// Phạm vi dữ liệu do tài khoản đăng nhập quyết định: chỉ lấy cơ hội có COHOI.MANV_PHUTRACH là nhân viên đang đăng nhập.
    /// </summary>
    public class CoHoiKinhDoanhBUS
    {
        public const string DangMo = QuanLyCoHoiBUS.DangMo;
        public const string ThanhCong = QuanLyCoHoiBUS.ThanhCong;
        public const string ThatBai = QuanLyCoHoiBUS.ThatBai;
        public const string DaDong = QuanLyCoHoiBUS.DaDong;

        private const string KhongCoQuyen = "Trang này chỉ dành cho Nhân viên kinh doanh.";
        private const string KhongCoHoSo = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

        public bool LaNhanVienKinhDoanh
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "NVKD", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>
        /// Cơ hội do nhân viên đang đăng nhập phụ trách (đang mở trước, hạn chốt gần nhất trước).
        /// Ném ngoại lệ nếu không đủ quyền hoặc không truy vấn được CSDL; form hiển thị lỗi tải dữ liệu.
        /// </summary>
        public DataTable LayDanhSach()
        {
            if (!LaNhanVienKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);

            int maNV;
            if (!int.TryParse(Session.MaNhanVien, out maNV)) throw new InvalidOperationException(KhongCoHoSo);

            return CoHoiKinhDoanhDAL.LayDanhSach(maNV);
        }
    }
}
