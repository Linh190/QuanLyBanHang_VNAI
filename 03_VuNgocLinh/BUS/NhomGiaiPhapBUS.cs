using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyNhomGiaiPhap (UC27): Quản lý kinh doanh thêm, sửa, ngừng kinh doanh, xóa nhóm giải pháp.
    ///   - Mã nhóm bắt buộc, không trùng (chữ, số, "-", "_", "."); tên bắt buộc; mô tả tối đa 500 ký tự.
    ///   - Nhóm không còn kinh doanh chuyển sang NGUNG (kéo theo ngừng bán các sản phẩm đang bán của nhóm).
    ///   - Chỉ xóa được nhóm chưa có sản phẩm nào.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class NhomGiaiPhapBUS
    {
        public const string DangKinhDoanh = NhomGiaiPhapDAL.DangKinhDoanh;
        public const string Ngung = NhomGiaiPhapDAL.Ngung;

        private const string KhongCoQuyen = "Chỉ Quản lý kinh doanh mới được quản lý nhóm giải pháp.";
        private static readonly Regex MauMa = new Regex("^[A-Za-z0-9_.\\-]+$", RegexOptions.Compiled);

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
            return NhomGiaiPhapDAL.LayDanhSach();
        }

        // ════════════════════════════════════════════════════════════
        //  THÊM / SỬA / ĐỔI TRẠNG THÁI / XÓA
        // ════════════════════════════════════════════════════════════
        public string ThemNhom(NhomGiaiPhapInput n, out int maMoi)
        {
            maMoi = 0;
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                string loi = KiemTra(n);
                if (loi != null) return loi;

                maMoi = NhomGiaiPhapDAL.Them(n, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string SuaNhom(NhomGiaiPhapInput n)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                if (n == null || n.MaNhom <= 0) return "Không xác định được nhóm giải pháp cần sửa.";
                string loi = KiemTra(n);
                if (loi != null) return loi;

                NhomGiaiPhapDAL.Sua(n, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>ngung = true: ngừng kinh doanh nhóm (và ngừng bán sản phẩm đang bán của nhóm); false: kinh doanh lại.</summary>
        public string DoiTrangThai(int maNhom, bool ngung)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                NhomGiaiPhapDAL.DoiTrangThai(maNhom, ngung, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string XoaNhom(int maNhom)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                NhomGiaiPhapDAL.Xoa(maNhom, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU NHẬP
        // ════════════════════════════════════════════════════════════

        /// <summary>Chuẩn hóa (cắt khoảng trắng) và kiểm tra; trả về thông báo lỗi hoặc null nếu hợp lệ.</summary>
        private static string KiemTra(NhomGiaiPhapInput n)
        {
            if (n == null) return "Thiếu dữ liệu nhóm giải pháp.";

            n.MaNoiBo = (n.MaNoiBo ?? string.Empty).Trim();
            n.TenGiaiPhap = (n.TenGiaiPhap ?? string.Empty).Trim();
            n.MoTa = (n.MoTa ?? string.Empty).Trim();
            n.TrangThai = (n.TrangThai ?? string.Empty).Trim();

            if (n.MaNoiBo.Length == 0) return "Hãy nhập mã nhóm giải pháp.";
            if (n.MaNoiBo.Length > 30) return "Mã nhóm giải pháp tối đa 30 ký tự.";
            if (!MauMa.IsMatch(n.MaNoiBo)) return "Mã nhóm giải pháp chỉ gồm chữ, số, dấu gạch ngang, gạch dưới hoặc dấu chấm (không có khoảng trắng).";
            if (n.TenGiaiPhap.Length == 0) return "Hãy nhập tên nhóm giải pháp.";
            if (n.TenGiaiPhap.Length > 100) return "Tên nhóm giải pháp tối đa 100 ký tự.";
            if (n.MoTa.Length > 500) return "Mô tả tối đa 500 ký tự.";
            if (n.TrangThai != DangKinhDoanh && n.TrangThai != Ngung) return "Hãy chọn trạng thái của nhóm giải pháp.";
            return null;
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
