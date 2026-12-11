using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmThongTinDonViGiaoDuc (UC98 - Xem và cập nhật thông tin đơn vị giáo dục).
    /// Khách hàng chỉ xem và sửa dữ liệu của CHÍNH đơn vị mình: mã đơn vị luôn lấy từ tài khoản đăng nhập
    /// (TrangChuKhachHangBUS.TimMaKhachHang), form không truyền mã đơn vị vào các hàm ghi.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class ThongTinDonViGiaoDucBUS
    {
        private const string ChuaGanDonVi = "Tài khoản này chưa gắn với đơn vị khách hàng nào.";

        /// <summary>Mã đơn vị khách hàng của tài khoản đang đăng nhập; null nếu tài khoản không gắn với đơn vị nào.</summary>
        public int? TimMaKhachHang()
        {
            return new TrangChuKhachHangBUS().TimMaKhachHang();
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>Thông tin đơn vị và người liên hệ; null nếu không có đơn vị. Ném lỗi nếu không truy vấn được CSDL.</summary>
        public ThongTinDonViGiaoDucDTO LayDuLieu(int maKh)
        {
            DataTable dt = ThongTinDonViGiaoDucDAL.LayDonVi(maKh);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            ThongTinDonViGiaoDucDTO d = new ThongTinDonViGiaoDucDTO();
            d.MaKH = Convert.ToInt32(r["MAKH"]);
            d.MaKHNoiBo = Chuoi(r, "MAKHNOIBO");
            d.TenDonVi = Chuoi(r, "TENDONVI");
            d.LoaiDonVi = Chuoi(r, "LOAIDONVI");
            d.CapHoc = Chuoi(r, "CAPHOC");
            d.MaSoThue = Chuoi(r, "MASOTHUE");
            d.DiaChi = Chuoi(r, "DIACHI");
            d.TinhThanh = Chuoi(r, "TINHTHANH");
            d.Sdt = Chuoi(r, "SDT");
            d.Email = Chuoi(r, "EMAIL");
            d.TrangThai = Chuoi(r, "TRANGTHAI");
            d.NgayTao = Convert.ToDateTime(r["NGAYTAO"]);
            d.TenNhanVienPhuTrach = Chuoi(r, "TEN_NV");
            d.SdtNhanVienPhuTrach = Chuoi(r, "SDT_NV");
            d.EmailNhanVienPhuTrach = Chuoi(r, "EMAIL_NV");
            d.NguoiLienHe = QuanLyKhachHangDAL.LayNguoiLienHe(maKh);
            return d;
        }

        // ════════════════════════════════════════════════════════════
        //  ĐƠN VỊ
        // ════════════════════════════════════════════════════════════
        public string CapNhatDonVi(CapNhatDonViInput d)
        {
            try
            {
                int? maKh = TimMaKhachHang();
                if (!maKh.HasValue) return ChuaGanDonVi;

                d.CapHoc = Cat(d.CapHoc);
                d.MaSoThue = Cat(d.MaSoThue);
                d.DiaChi = Cat(d.DiaChi);
                d.TinhThanh = Cat(d.TinhThanh);
                d.Sdt = Cat(d.Sdt);
                d.Email = Cat(d.Email);

                string loi = QuaDai(d.CapHoc, 50, "Cấp học") ?? QuaDai(d.DiaChi, 255, "Địa chỉ")
                             ?? QuaDai(d.TinhThanh, 100, "Tỉnh / Thành phố");
                if (loi != null) return loi;

                if (d.MaSoThue.Length > 0 && !Regex.IsMatch(d.MaSoThue, @"^\d{10}(-\d{3})?$"))
                    return "Mã số thuế gồm 10 chữ số, hoặc 10 chữ số kèm -XXX (ví dụ 0312345678-001).";

                loi = QuanLyKhachHangBUS.KiemTraSdtEmail(d.Sdt, d.Email);
                if (loi != null) return loi;

                ThongTinDonViGiaoDucDAL.CapNhatDonVi(maKh.Value, d, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  NGƯỜI LIÊN HỆ
        // ════════════════════════════════════════════════════════════
        /// <summary>Thêm (MaNguoiLienHe = 0) hoặc sửa người liên hệ của đơn vị đang đăng nhập; MaKH do BUS gán.</summary>
        public string LuuNguoiLienHe(NguoiLienHeInput lh)
        {
            try
            {
                int? maKh = TimMaKhachHang();
                if (!maKh.HasValue) return ChuaGanDonVi;
                lh.MaKH = maKh.Value;

                lh.HoTen = Cat(lh.HoTen);
                lh.ChucVu = Cat(lh.ChucVu);
                lh.Sdt = Cat(lh.Sdt);
                lh.Email = Cat(lh.Email);
                lh.GhiChu = Cat(lh.GhiChu);

                if (lh.HoTen.Length == 0) return "Hãy nhập họ tên người liên hệ.";
                string loi = QuaDai(lh.HoTen, 100, "Họ tên") ?? QuaDai(lh.ChucVu, 50, "Chức vụ")
                             ?? QuaDai(lh.GhiChu, 500, "Ghi chú") ?? QuanLyKhachHangBUS.KiemTraSdtEmail(lh.Sdt, lh.Email);
                if (loi != null) return loi;

                QuanLyKhachHangDAL.LuuNguoiLienHe(lh, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>Xóa người liên hệ của đơn vị đang đăng nhập. Người liên hệ chính chỉ xóa được khi không còn ai khác.</summary>
        public string XoaNguoiLienHe(int maNguoiLienHe)
        {
            try
            {
                int? maKh = TimMaKhachHang();
                if (!maKh.HasValue) return ChuaGanDonVi;

                QuanLyKhachHangDAL.XoaNguoiLienHe(maKh.Value, maNguoiLienHe, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string Chuoi(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
        }

        private static string Cat(string s)
        {
            return (s ?? string.Empty).Trim();
        }

        private static string QuaDai(string s, int toiDa, string ten)
        {
            return s.Length > toiDa ? ten + " tối đa " + toiDa + " ký tự." : null;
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
