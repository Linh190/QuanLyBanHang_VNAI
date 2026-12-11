using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmDuyetBaoGia: Quản lý kinh doanh duyệt hoặc từ chối báo giá do nhân viên kinh doanh gửi duyệt.
    ///   Duyệt   : CHO_DUYET → DA_DUYET. Báo giá có dòng giảm vượt hạn mức gói giá bắt buộc ghi lý do chấp thuận.
    ///   Từ chối : CHO_DUYET → NHAP, bắt buộc ghi lý do để nhân viên chỉnh sửa và gửi duyệt lại.
    /// Không duyệt báo giá do chính mình lập; không duyệt báo giá đã hết hạn hoặc của khách hàng đã ngừng giao dịch.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class DuyetBaoGiaBUS
    {
        public const string Nhap = DuyetBaoGiaDAL.Nhap;
        public const string ChoDuyet = DuyetBaoGiaDAL.ChoDuyet;
        public const string DaDuyet = DuyetBaoGiaDAL.DaDuyet;

        private const int DoDaiYKienToiDa = 500;
        private const string KhongCoQuyen = "Chỉ Quản lý kinh doanh mới được duyệt hoặc từ chối báo giá.";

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
            return DuyetBaoGiaDAL.LayDanhSach();
        }

        /// <summary>Các dòng sản phẩm của mọi báo giá trong danh sách (lọc theo cột MABG ở form).</summary>
        public DataTable LayChiTiet()
        {
            if (!LaQuanLyKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            return DuyetBaoGiaDAL.LayChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  DUYỆT / TỪ CHỐI
        // ════════════════════════════════════════════════════════════
        public string Duyet(int maBG, string yKien)
        {
            return XuLy(maBG, true, yKien);
        }

        public string TuChoi(int maBG, string lyDo)
        {
            return XuLy(maBG, false, lyDo);
        }

        private string XuLy(int maBG, bool duyet, string yKien)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;

                int maNvDuyet;
                if (!int.TryParse(Session.MaNhanVien, out maNvDuyet) || maNvDuyet <= 0)
                    return "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

                yKien = (yKien ?? string.Empty).Trim();
                if (!duyet && yKien.Length == 0) return "Hãy nhập lý do từ chối để nhân viên kinh doanh biết cần sửa gì.";
                if (yKien.Length > DoDaiYKienToiDa)
                    return (duyet ? "Ý kiến duyệt" : "Lý do từ chối") + " tối đa " + DoDaiYKienToiDa + " ký tự.";

                // Quy tắc vượt hạn mức giảm giá được kiểm tra trong giao dịch ở DAL (dữ liệu mới nhất, có khóa dòng)
                DuyetBaoGiaDAL.XuLy(maBG, maNvDuyet, duyet, yKien, QuanLyKhachHangBUS.LayNguoiThucHien());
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
