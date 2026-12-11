using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyKhachHang, dùng chung cho Quản lý kinh doanh và Nhân viên kinh doanh:
    ///   QLKD : xem / sửa mọi khách hàng, ngừng giao dịch hoặc kích hoạt lại, chọn nhân viên phụ trách khi thêm.
    ///   NVKD : chỉ xem / sửa khách hàng do mình phụ trách; khách mới thêm luôn thuộc về mình; không đổi trạng thái giao dịch.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyKhachHangBUS
    {
        public const string HoatDong = "HOAT_DONG";
        public const string NgungGiaoDich = "NGUNG_GIAO_DICH";

        private const string QuyenNvkd = "Bạn chỉ được thao tác với khách hàng do mình phụ trách.";

        // ════════════════════════════════════════════════════════════
        //  PHẠM VI THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════
        public bool LaNhanVienKinhDoanh
        {
            get { return string.Equals(Session.KyHieuVaiTro, "NVKD", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>MANV của nhân viên kinh doanh đang đăng nhập; null nếu là Quản lý kinh doanh (xem được tất cả).</summary>
        public int? MaNhanVienPhamVi
        {
            get
            {
                if (!LaNhanVienKinhDoanh) return null;
                int id;
                if (int.TryParse(Session.MaNhanVien, out id)) return id;
                throw new InvalidOperationException("Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.");
            }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhSach() { return QuanLyKhachHangDAL.LayDanhSach(MaNhanVienPhamVi); }
        public DataTable LayNguoiLienHe(int maKH) { return QuanLyKhachHangDAL.LayNguoiLienHe(maKH); }
        public DataTable LayNhanVienPhuTrach() { return QuanLyKhachHangDAL.LayNhanVienPhuTrach(); }

        // ════════════════════════════════════════════════════════════
        //  KHÁCH HÀNG
        // ════════════════════════════════════════════════════════════
        public string ThemKhachHang(KhachHangInput kh, out int maMoi)
        {
            maMoi = 0;
            try
            {
                int? phamVi = MaNhanVienPhamVi;
                if (phamVi.HasValue) kh.MaNV = phamVi.Value;     // NVKD luôn phụ trách khách do mình tạo

                string loi = KiemTra(kh, true);
                if (loi != null) return loi;

                maMoi = QuanLyKhachHangDAL.ThemKhachHang(kh, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string SuaKhachHang(KhachHangInput kh)
        {
            try
            {
                string loi = KiemTraQuyen(kh.MaKH);
                if (loi != null) return loi;

                loi = KiemTra(kh, false);
                if (loi != null) return loi;

                QuanLyKhachHangDAL.SuaKhachHang(kh, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>
        /// Xóa khách hàng chưa phát sinh giao dịch (chưa có cơ hội, hợp đồng, tài khoản đăng nhập).
        /// Quản lý kinh doanh xóa được mọi khách hàng; nhân viên kinh doanh chỉ xóa khách hàng do mình phụ trách.
        /// Khách hàng đã có giao dịch thì dùng "Ngừng giao dịch" để giữ lại lịch sử.
        /// </summary>
        public string XoaKhachHang(int maKH)
        {
            try
            {
                string loi = KiemTraQuyen(maKH);
                if (loi != null) return loi;

                DataRow rb = QuanLyKhachHangDAL.DemRangBuocXoa(maKH);
                int soCoHoi = Convert.ToInt32(rb["SO_COHOI"]);
                int soHopDong = Convert.ToInt32(rb["SO_HOPDONG"]);
                int soTaiKhoan = Convert.ToInt32(rb["SO_TAIKHOAN"]);

                if (soCoHoi + soHopDong + soTaiKhoan > 0)
                {
                    System.Collections.Generic.List<string> ds = new System.Collections.Generic.List<string>();
                    if (soCoHoi > 0) ds.Add(soCoHoi + " cơ hội");
                    if (soHopDong > 0) ds.Add(soHopDong + " hợp đồng");
                    if (soTaiKhoan > 0) ds.Add(soTaiKhoan + " tài khoản đăng nhập");

                    return "Không thể xóa vì khách hàng còn " + string.Join(", ", ds) + ".\n\n"
                           + (LaNhanVienKinhDoanh
                               ? "Hãy nhờ Quản lý kinh doanh chuyển khách hàng sang trạng thái ngừng giao dịch."
                               : "Hãy dùng “Ngừng giao dịch” để giữ lại lịch sử và không phát sinh giao dịch mới.");
                }

                QuanLyKhachHangDAL.XoaKhachHang(maKH, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    return "Khách hàng còn dữ liệu liên quan nên không thể xóa. Hãy dùng “Ngừng giao dịch”.";
                return DichLoiSql(ex);
            }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>Ngừng giao dịch / kích hoạt lại: chỉ Quản lý kinh doanh. Không ngừng khi còn hợp đồng chưa kết thúc.</summary>
        public string DoiTrangThai(int maKH, string trangThaiMoi)
        {
            try
            {
                if (LaNhanVienKinhDoanh)
                    return "Chỉ Quản lý kinh doanh được ngừng giao dịch hoặc kích hoạt lại khách hàng.";

                if (trangThaiMoi == NgungGiaoDich)
                {
                    int soHd = QuanLyKhachHangDAL.DemHopDongChuaKetThuc(maKH);
                    if (soHd > 0)
                        return "Khách hàng còn " + soHd + " hợp đồng chưa kết thúc nên chưa thể ngừng giao dịch.";
                }

                QuanLyKhachHangDAL.DoiTrangThai(maKH, trangThaiMoi, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  NGƯỜI LIÊN HỆ
        // ════════════════════════════════════════════════════════════
        public string LuuNguoiLienHe(NguoiLienHeInput lh)
        {
            try
            {
                string loi = KiemTraQuyen(lh.MaKH);
                if (loi != null) return loi;

                lh.HoTen = Cat(lh.HoTen);
                lh.ChucVu = Cat(lh.ChucVu);
                lh.Sdt = Cat(lh.Sdt);
                lh.Email = Cat(lh.Email);
                lh.GhiChu = Cat(lh.GhiChu);

                if (lh.HoTen.Length == 0) return "Hãy nhập họ tên người liên hệ.";
                loi = QuaDai(lh.HoTen, 100, "Họ tên") ?? QuaDai(lh.ChucVu, 50, "Chức vụ")
                      ?? QuaDai(lh.GhiChu, 500, "Ghi chú") ?? KiemTraSdtEmail(lh.Sdt, lh.Email);
                if (loi != null) return loi;

                QuanLyKhachHangDAL.LuuNguoiLienHe(lh, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string XoaNguoiLienHe(int maKH, int maNguoiLienHe)
        {
            try
            {
                string loi = KiemTraQuyen(maKH);
                if (loi != null) return loi;

                QuanLyKhachHangDAL.XoaNguoiLienHe(maKH, maNguoiLienHe, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        internal static string KiemTra(KhachHangInput kh, bool laThem)
        {
            kh.TenDonVi = Cat(kh.TenDonVi);
            kh.MaKHNoiBo = Cat(kh.MaKHNoiBo);
            kh.CapHoc = Cat(kh.CapHoc);
            kh.MaSoThue = Cat(kh.MaSoThue);
            kh.DiaChi = Cat(kh.DiaChi);
            kh.TinhThanh = Cat(kh.TinhThanh);
            kh.Sdt = Cat(kh.Sdt);
            kh.Email = Cat(kh.Email);
            kh.NguonKhachHang = Cat(kh.NguonKhachHang);
            kh.LienHeHoTen = Cat(kh.LienHeHoTen);
            kh.LienHeChucVu = Cat(kh.LienHeChucVu);
            kh.LienHeSdt = Cat(kh.LienHeSdt);
            kh.LienHeEmail = Cat(kh.LienHeEmail);

            if (kh.TenDonVi.Length == 0) return "Hãy nhập tên đơn vị.";
            if (kh.LoaiDonVi != "CONG_LAP" && kh.LoaiDonVi != "TU_THUC") return "Hãy chọn loại đơn vị (công lập hoặc tư thục).";
            if (laThem && kh.MaNV <= 0) return "Hãy chọn nhân viên phụ trách.";

            string loi = QuaDai(kh.TenDonVi, 200, "Tên đơn vị") ?? QuaDai(kh.CapHoc, 50, "Cấp học")
                         ?? QuaDai(kh.DiaChi, 255, "Địa chỉ") ?? QuaDai(kh.TinhThanh, 100, "Tỉnh / Thành phố")
                         ?? QuaDai(kh.NguonKhachHang, 100, "Nguồn khách hàng");
            if (loi != null) return loi;

            if (kh.MaKHNoiBo.Length > 0 && !Regex.IsMatch(kh.MaKHNoiBo, @"^[A-Za-z0-9_.\-]{1,20}$"))
                return "Mã khách hàng nội bộ tối đa 20 ký tự: chữ không dấu, số, dấu chấm, gạch ngang hoặc gạch dưới.";
            if (kh.MaSoThue.Length > 0 && !Regex.IsMatch(kh.MaSoThue, @"^\d{10}(-\d{3})?$"))
                return "Mã số thuế gồm 10 chữ số, hoặc 10 chữ số kèm -XXX (ví dụ 0312345678-001).";

            loi = KiemTraSdtEmail(kh.Sdt, kh.Email);
            if (loi != null) return loi;

            if (laThem && kh.LienHeHoTen.Length > 0)
            {
                loi = QuaDai(kh.LienHeHoTen, 100, "Họ tên người liên hệ") ?? QuaDai(kh.LienHeChucVu, 50, "Chức vụ người liên hệ")
                      ?? KiemTraSdtEmail(kh.LienHeSdt, kh.LienHeEmail);
                if (loi != null) return loi;
            }
            return null;
        }

        internal static string KiemTraSdtEmail(string sdt, string email)
        {
            if (sdt.Length > 0 && !Regex.IsMatch(sdt, @"^[0-9+\-\s().]{8,20}$"))
                return "Số điện thoại không hợp lệ (8–20 ký tự: chữ số, khoảng trắng, + - ( ) .).";
            if (email.Length > 0 && (email.Length > 100 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
                return "Email không hợp lệ.";
            return null;
        }

        private static string QuaDai(string s, int toiDa, string ten)
        {
            return s.Length > toiDa ? ten + " tối đa " + toiDa + " ký tự." : null;
        }

        private static string Cat(string s)
        {
            return (s ?? string.Empty).Trim();
        }

        /// <summary>Nhân viên kinh doanh chỉ được thao tác trên khách hàng do mình phụ trách.</summary>
        public string KiemTraQuyen(int maKH)
        {
            int? phamVi = MaNhanVienPhamVi;
            if (phamVi.HasValue && !QuanLyKhachHangDAL.ThuocNhanVien(maKH, phamVi.Value))
                return QuyenNvkd;
            return null;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        /// <summary>MATK của người đang đăng nhập (để ghi nhật ký).</summary>
        internal static int? LayNguoiThucHien()
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id)) return id;
            return QuanLyKhachHangDAL.LayMaTaiKhoan(Session.UserName);
        }

        internal static string DichLoiSql(SqlException ex)
        {
            string m = ex.Message ?? string.Empty;
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if (m.Contains("UX_KHACHHANG_MASOTHUE")) return "Mã số thuế đã thuộc về một khách hàng khác.";
                if (m.Contains("UX_KHACHHANG_MAKHNOIBO")) return "Mã khách hàng nội bộ đã tồn tại.";
                if (m.Contains("UX_NGUOILIENHE_CHINH")) return "Khách hàng đã có người liên hệ chính.";
                return "Dữ liệu bị trùng với một khách hàng khác.";
            }
            if (ex.Number == 547) return "Nhân viên phụ trách hoặc dữ liệu tham chiếu không hợp lệ.";
            return "Lỗi cơ sở dữ liệu: " + Ngan(ex);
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
