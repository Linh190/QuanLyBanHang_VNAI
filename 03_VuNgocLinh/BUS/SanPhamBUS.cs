using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLySanPham (UC28 thêm, UC29 sửa, UC31 xem, UC32 tìm sản phẩm):
    /// Quản lý kinh doanh thêm, sửa, ngừng bán (bán lại) và xóa sản phẩm.
    ///   - Mã sản phẩm bắt buộc, không trùng (chữ, số, "-", "_", "."); tên bắt buộc; mỗi sản phẩm thuộc một nhóm giải pháp.
    ///   - Loại: phần mềm giải pháp (GIAI_PHAP), gói Credit AI (CREDIT_AI) hoặc dịch vụ (DICH_VU).
    ///   - Đơn giá mặc định không âm; thuế suất từ 0 đến 100%.
    ///   - Sản phẩm đang bán phải thuộc nhóm đang kinh doanh; sản phẩm không còn bán chuyển sang ngừng bán, không xóa
    ///     nếu đã có gói giá, cơ hội, báo giá hoặc đơn hàng.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class SanPhamBUS
    {
        public const string DangBan = SanPhamDAL.DangBan;
        public const string NgungBan = SanPhamDAL.NgungBan;

        public const string LoaiGiaiPhap = "GIAI_PHAP";
        public const string LoaiCreditAi = "CREDIT_AI";
        public const string LoaiDichVu = "DICH_VU";

        private const decimal DonGiaToiDa = 1000000000000m;      // 1.000 tỷ đồng: đủ lớn, còn xa giới hạn DECIMAL(18,2)
        private const string KhongCoQuyen = "Chỉ Quản lý kinh doanh mới được quản lý sản phẩm.";
        private static readonly Regex MauMa = new Regex("^[A-Za-z0-9_.\\-]+$", RegexOptions.Compiled);

        /// <summary>Tên hiển thị của loại sản phẩm theo mã (mã lạ thì trả lại chính mã đó).</summary>
        public static string TenLoai(string loai)
        {
            switch (loai)
            {
                case LoaiGiaiPhap: return "Phần mềm giải pháp";
                case LoaiCreditAi: return "Gói Credit AI";
                case LoaiDichVu: return "Dịch vụ";
                default: return loai ?? string.Empty;
            }
        }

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
            return SanPhamDAL.LayDanhSach();
        }

        /// <summary>Các nhóm giải pháp (cột MANHOM, MAGIAIPHAPNOIBO, TENGIAIPHAP, TRANGTHAI) để lọc và chọn nhóm cho sản phẩm.</summary>
        public DataTable LayNhom()
        {
            if (!LaQuanLyKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            return SanPhamDAL.LayNhom();
        }

        // ════════════════════════════════════════════════════════════
        //  THÊM / SỬA / ĐỔI TRẠNG THÁI / XÓA
        // ════════════════════════════════════════════════════════════
        public string ThemSanPham(SanPhamInput p, out int maMoi)
        {
            maMoi = 0;
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                string loi = KiemTra(p);
                if (loi != null) return loi;

                maMoi = SanPhamDAL.Them(p, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string SuaSanPham(SanPhamInput p)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                if (p == null || p.MaSp <= 0) return "Không xác định được sản phẩm cần sửa.";
                string loi = KiemTra(p);
                if (loi != null) return loi;

                SanPhamDAL.Sua(p, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>ngungBan = true: ngừng bán sản phẩm; false: bán lại (nhóm của sản phẩm phải đang kinh doanh).</summary>
        public string DoiTrangThai(int maSp, bool ngungBan)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                SanPhamDAL.DoiTrangThai(maSp, ngungBan, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string XoaSanPham(int maSp)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                SanPhamDAL.Xoa(maSp, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU NHẬP
        // ════════════════════════════════════════════════════════════

        /// <summary>Chuẩn hóa (cắt khoảng trắng, làm tròn 2 số lẻ) và kiểm tra; trả về thông báo lỗi hoặc null nếu hợp lệ.</summary>
        private static string KiemTra(SanPhamInput p)
        {
            if (p == null) return "Thiếu dữ liệu sản phẩm.";

            p.MaNoiBo = (p.MaNoiBo ?? string.Empty).Trim();
            p.TenSp = (p.TenSp ?? string.Empty).Trim();
            p.MoTa = (p.MoTa ?? string.Empty).Trim();
            p.DonViTinh = (p.DonViTinh ?? string.Empty).Trim();
            p.Loai = (p.Loai ?? string.Empty).Trim();
            p.TrangThai = (p.TrangThai ?? string.Empty).Trim();
            p.DonGiaMacDinh = Math.Round(p.DonGiaMacDinh, 2);
            p.ThueSuat = Math.Round(p.ThueSuat, 2);

            if (p.MaNhom <= 0) return "Hãy chọn nhóm giải pháp của sản phẩm.";
            if (p.Loai != LoaiGiaiPhap && p.Loai != LoaiCreditAi && p.Loai != LoaiDichVu) return "Hãy chọn loại sản phẩm.";
            if (p.MaNoiBo.Length == 0) return "Hãy nhập mã sản phẩm.";
            if (p.MaNoiBo.Length > 30) return "Mã sản phẩm tối đa 30 ký tự.";
            if (!MauMa.IsMatch(p.MaNoiBo)) return "Mã sản phẩm chỉ gồm chữ, số, dấu gạch ngang, gạch dưới hoặc dấu chấm (không có khoảng trắng).";
            if (p.TenSp.Length == 0) return "Hãy nhập tên sản phẩm.";
            if (p.TenSp.Length > 200) return "Tên sản phẩm tối đa 200 ký tự.";
            if (p.MoTa.Length > 500) return "Mô tả tối đa 500 ký tự.";
            if (p.DonViTinh.Length > 50) return "Đơn vị tính tối đa 50 ký tự.";
            if (p.DonGiaMacDinh < 0) return "Đơn giá mặc định không được âm.";
            if (p.DonGiaMacDinh > DonGiaToiDa) return "Đơn giá mặc định quá lớn (tối đa 1.000.000.000.000 đ).";
            if (p.ThueSuat < 0 || p.ThueSuat > 100) return "Thuế suất phải từ 0 đến 100%.";
            if (p.TrangThai != DangBan && p.TrangThai != NgungBan) return "Hãy chọn trạng thái của sản phẩm.";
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
