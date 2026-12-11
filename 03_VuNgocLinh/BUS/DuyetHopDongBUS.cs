using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmDuyetHopDong: Quản lý kinh doanh duyệt hoặc từ chối hợp đồng do kế toán soạn và gửi duyệt.
    ///   Duyệt   : CHO_DUYET → DA_DUYET (ý kiến không bắt buộc); kế toán ghi nhận ký kết ở trang Hợp đồng bán.
    ///   Từ chối : CHO_DUYET → NHAP, bắt buộc ghi lý do để kế toán sửa và gửi duyệt lại.
    /// Không duyệt hợp đồng do chính mình soạn; không duyệt hợp đồng của khách hàng đã ngừng giao dịch.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class DuyetHopDongBUS
    {
        public const string Nhap = DuyetHopDongDAL.Nhap;
        public const string ChoDuyet = DuyetHopDongDAL.ChoDuyet;
        public const string DaDuyet = DuyetHopDongDAL.DaDuyet;

        private const int DoDaiYKienToiDa = 500;
        private const string KhongCoQuyen = "Chỉ Quản lý kinh doanh mới được duyệt hoặc từ chối hợp đồng.";

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════
        public bool LaQuanLyKinhDoanh
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "QLKD", StringComparison.OrdinalIgnoreCase); }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhSach()
        {
            if (!LaQuanLyKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            return DuyetHopDongDAL.LayDanhSach();
        }

        // ════════════════════════════════════════════════════════════
        //  DUYỆT / TỪ CHỐI
        // ════════════════════════════════════════════════════════════
        public string Duyet(int maHD, string yKien)
        {
            return XuLy(maHD, true, yKien);
        }

        public string TuChoi(int maHD, string lyDo)
        {
            return XuLy(maHD, false, lyDo);
        }

        private string XuLy(int maHD, bool duyet, string yKien)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;

                int maNvDuyet;
                if (!int.TryParse(Session.MaNhanVien, out maNvDuyet) || maNvDuyet <= 0)
                    return "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

                yKien = (yKien ?? string.Empty).Trim();
                if (!duyet && yKien.Length == 0) return "Hãy nhập lý do từ chối để kế toán biết cần sửa gì.";
                if (yKien.Length > DoDaiYKienToiDa)
                    return (duyet ? "Ý kiến duyệt" : "Lý do từ chối") + " tối đa " + DoDaiYKienToiDa + " ký tự.";

                DuyetHopDongDAL.XuLy(maHD, maNvDuyet, duyet, yKien, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
