using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyGoiGia (UC30 quản lý gói giá và hạn mức giảm giá):
    /// Quản lý kinh doanh thêm, sửa, ngừng áp dụng (áp dụng lại) và xóa gói giá của sản phẩm.
    ///   - Mỗi gói thuộc một sản phẩm; tên gói bắt buộc, không trùng trong cùng sản phẩm.
    ///   - Tiêu chí áp dụng: số học sinh, số giáo viên tối đa (phần mềm giải pháp), thời hạn (tháng), số Credit (gói Credit AI);
    ///     để trống là không giới hạn.
    ///   - Đơn giá không âm; hạn mức giảm giá tối đa từ 0 đến 100%.
    ///   - Gói đang áp dụng phải thuộc sản phẩm đang bán; gói đã có trong báo giá hoặc đơn hàng chuyển sang ngừng áp dụng, không xóa.
    ///   - Đổi đơn giá chỉ áp dụng cho báo giá lập sau.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class GoiGiaBUS
    {
        public const string ApDung = GoiGiaDAL.ApDung;
        public const string Ngung = GoiGiaDAL.Ngung;

        private const decimal DonGiaToiDa = 1000000000000m;      // 1.000 tỷ đồng: đủ lớn, còn xa giới hạn DECIMAL(18,2)
        private const int SoToiDa = 100000000;                   // trần hợp lý cho số học sinh, giáo viên, Credit
        private const int ThangToiDa = 1200;                     // 100 năm
        private const string KhongCoQuyen = "Chỉ Quản lý kinh doanh mới được quản lý gói giá.";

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
            return GoiGiaDAL.LayDanhSach();
        }

        /// <summary>Các sản phẩm (cột MASP, MASPNOIBO, TENSP, LOAISP, TRANGTHAI, TEN_NHOM) để lọc và chọn sản phẩm cho gói giá.</summary>
        public DataTable LaySanPham()
        {
            if (!LaQuanLyKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            return GoiGiaDAL.LaySanPham();
        }

        // ════════════════════════════════════════════════════════════
        //  THÊM / SỬA / ĐỔI TRẠNG THÁI / XÓA
        // ════════════════════════════════════════════════════════════
        public string ThemGoiGia(GoiGiaInput p, out int maMoi)
        {
            maMoi = 0;
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                if (p != null && p.MaSp <= 0) return "Hãy chọn sản phẩm của gói giá.";
                string loi = KiemTra(p);
                if (loi != null) return loi;

                maMoi = GoiGiaDAL.Them(p, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string SuaGoiGia(GoiGiaInput p)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                if (p == null || p.MaGoi <= 0) return "Không xác định được gói giá cần sửa.";
                string loi = KiemTra(p);
                if (loi != null) return loi;

                GoiGiaDAL.Sua(p, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>ngung = true: ngừng áp dụng gói; false: áp dụng lại (sản phẩm của gói phải đang bán).</summary>
        public string DoiTrangThai(int maGoi, bool ngung)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                GoiGiaDAL.DoiTrangThai(maGoi, ngung, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string XoaGoiGia(int maGoi)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return KhongCoQuyen;
                GoiGiaDAL.Xoa(maGoi, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU NHẬP
        // ════════════════════════════════════════════════════════════

        /// <summary>Chuẩn hóa (cắt khoảng trắng, làm tròn 2 số lẻ) và kiểm tra; trả về thông báo lỗi hoặc null nếu hợp lệ.
        /// Các quy tắc phụ thuộc loại sản phẩm do GoiGiaDAL kiểm tra khi lưu.</summary>
        private static string KiemTra(GoiGiaInput p)
        {
            if (p == null) return "Thiếu dữ liệu gói giá.";

            p.TenGoi = (p.TenGoi ?? string.Empty).Trim();
            p.TrangThai = (p.TrangThai ?? string.Empty).Trim();
            p.DonGia = Math.Round(p.DonGia, 2);
            p.HanMucGiamGia = Math.Round(p.HanMucGiamGia, 2);

            if (p.TenGoi.Length == 0) return "Hãy nhập tên gói giá.";
            if (p.TenGoi.Length > 100) return "Tên gói giá tối đa 100 ký tự.";
            if (p.SoHocSinhToiDa.HasValue && (p.SoHocSinhToiDa.Value <= 0 || p.SoHocSinhToiDa.Value > SoToiDa))
                return "Số học sinh tối đa phải lớn hơn 0 (hoặc để trống nếu không giới hạn).";
            if (p.SoGiaoVienToiDa.HasValue && (p.SoGiaoVienToiDa.Value <= 0 || p.SoGiaoVienToiDa.Value > SoToiDa))
                return "Số giáo viên tối đa phải lớn hơn 0 (hoặc để trống nếu không giới hạn).";
            if (p.ThoiHanThang.HasValue && (p.ThoiHanThang.Value <= 0 || p.ThoiHanThang.Value > ThangToiDa))
                return "Thời hạn phải từ 1 đến " + ThangToiDa + " tháng (hoặc để trống nếu không giới hạn).";
            if (p.SoCredit.HasValue && (p.SoCredit.Value <= 0 || p.SoCredit.Value > SoToiDa))
                return "Số Credit phải lớn hơn 0 (hoặc để trống nếu gói không có Credit).";
            if (p.DonGia < 0) return "Đơn giá không được âm.";
            if (p.DonGia > DonGiaToiDa) return "Đơn giá quá lớn (tối đa 1.000.000.000.000 đ).";
            if (p.HanMucGiamGia < 0 || p.HanMucGiamGia > 100) return "Hạn mức giảm giá phải từ 0 đến 100%.";
            if (p.TrangThai != ApDung && p.TrangThai != Ngung) return "Hãy chọn trạng thái của gói giá.";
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
