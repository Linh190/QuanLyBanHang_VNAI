using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyLead, dùng chung cho Quản lý kinh doanh và Nhân viên kinh doanh:
    ///   QLKD : xem / thêm / sửa mọi lead, chọn nhân viên phụ trách (hoặc để chưa phân công), chuyển lead thành khách hàng.
    ///   NVKD : chỉ xem / sửa / chuyển đổi lead do mình phụ trách; lead mới thêm luôn thuộc về mình.
    /// Lead đã chuyển thành khách hàng (DA_CHUYEN_DOI) bị khóa: thông tin tiếp tục được quản lý ở trang khách hàng.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyLeadBUS
    {
        public const string MoiTiepNhan = "MOI_TIEP_NHAN";
        public const string DangTuVan = "DANG_TU_VAN";
        public const string TiemNang = "TIEM_NANG";
        public const string KhongPhuHop = "KHONG_PHU_HOP";
        public const string DaChuyenDoi = "DA_CHUYEN_DOI";

        private const string QuyenNvkd = "Bạn chỉ được thao tác với lead do mình phụ trách.";
        private const string KhongTimThay = "Không tìm thấy lead (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string LeadDaChuyenDoi =
            "Lead này đã được chuyển thành khách hàng. Hãy cập nhật thông tin ở trang Quản lý khách hàng.";
        private const string LeadKhongPhuHop =
            "Lead đang ở trạng thái Không phù hợp. Hãy sửa lead và đổi sang Đang tư vấn hoặc Tiềm năng trước khi chuyển đổi.";

        // Các trạng thái được chọn khi thêm / sửa (DA_CHUYEN_DOI chỉ được đặt bởi thao tác chuyển đổi)
        private static readonly string[] CacTrangThaiNhap = { MoiTiepNhan, DangTuVan, TiemNang, KhongPhuHop };

        private readonly QuanLyKhachHangBUS khBus = new QuanLyKhachHangBUS();

        // ════════════════════════════════════════════════════════════
        //  PHẠM VI THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════
        public bool LaNhanVienKinhDoanh
        {
            get { return khBus.LaNhanVienKinhDoanh; }
        }

        /// <summary>MANV của nhân viên kinh doanh đang đăng nhập; null nếu là Quản lý kinh doanh (xem được tất cả).</summary>
        public int? MaNhanVienPhamVi
        {
            get { return khBus.MaNhanVienPhamVi; }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhSach() { return QuanLyLeadDAL.LayDanhSach(MaNhanVienPhamVi); }
        public DataTable LayNhanVienPhuTrach() { return khBus.LayNhanVienPhuTrach(); }

        // ════════════════════════════════════════════════════════════
        //  THÊM / SỬA
        // ════════════════════════════════════════════════════════════
        public string ThemLead(LeadInput lead, out int maMoi)
        {
            maMoi = 0;
            try
            {
                int? phamVi = MaNhanVienPhamVi;
                if (phamVi.HasValue) lead.MaNV = phamVi.Value;      // NVKD luôn phụ trách lead do mình tạo

                string loi = KiemTra(lead);
                if (loi != null) return loi;

                maMoi = QuanLyLeadDAL.Them(lead, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string SuaLead(LeadInput lead)
        {
            try
            {
                string loi;
                DataRow goc = LayLeadDuocPhep(lead.MaLead, out loi);
                if (goc == null) return loi;
                if (Convert.ToString(goc["TRANGTHAI"]) == DaChuyenDoi) return LeadDaChuyenDoi;

                int? phamVi = MaNhanVienPhamVi;
                if (phamVi.HasValue) lead.MaNV = phamVi.Value;      // NVKD không chuyển lead của mình cho người khác

                loi = KiemTra(lead);
                if (loi != null) return loi;

                QuanLyLeadDAL.Sua(lead, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  CHUYỂN LEAD THÀNH KHÁCH HÀNG
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Tạo khách hàng từ lead (kh là thông tin khách hàng đã được bổ sung: mã số thuế, địa chỉ, người liên hệ chính...).
        /// Chỉ chuyển được lead đang xử lý (Mới tiếp nhận, Đang tư vấn, Tiềm năng); mỗi lead chuyển một lần.
        /// maKH là MAKH vừa tạo.
        /// </summary>
        public string ChuyenThanhKhachHang(int maLead, KhachHangInput kh, out int maKH)
        {
            maKH = 0;
            try
            {
                string loi;
                DataRow goc = LayLeadDuocPhep(maLead, out loi);
                if (goc == null) return loi;

                string tt = Convert.ToString(goc["TRANGTHAI"]);
                if (tt == DaChuyenDoi) return LeadDaChuyenDoi;
                if (tt == KhongPhuHop) return LeadKhongPhuHop;

                int? phamVi = MaNhanVienPhamVi;
                if (phamVi.HasValue) kh.MaNV = phamVi.Value;        // NVKD phụ trách khách hàng do chính mình chuyển đổi
                kh.MaKH = 0;

                loi = QuanLyKhachHangBUS.KiemTra(kh, true);
                if (loi != null) return loi;

                maKH = QuanLyLeadDAL.ChuyenDoi(maLead, kh, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex)
            {
                if ((ex.Number == 2627 || ex.Number == 2601) && (ex.Message ?? string.Empty).Contains("UX_KHACHHANG_MALEAD"))
                    return "Lead này đã được chuyển thành khách hàng. Hãy làm mới danh sách.";
                return QuanLyKhachHangBUS.DichLoiSql(ex);
            }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private static string KiemTra(LeadInput lead)
        {
            lead.TenDonVi = Cat(lead.TenDonVi);
            lead.HoTenNguoiLienHe = Cat(lead.HoTenNguoiLienHe);
            lead.Sdt = Cat(lead.Sdt);
            lead.Email = Cat(lead.Email);
            lead.NguonLead = Cat(lead.NguonLead);
            lead.GhiChu = Cat(lead.GhiChu);

            if (lead.TenDonVi.Length == 0) return "Hãy nhập tên đơn vị.";
            if (lead.LoaiDonVi != "CONG_LAP" && lead.LoaiDonVi != "TU_THUC") return "Hãy chọn loại đơn vị (công lập hoặc tư thục).";
            if (Array.IndexOf(CacTrangThaiNhap, lead.TrangThai) < 0) return "Hãy chọn trạng thái của lead.";

            string loi = QuaDai(lead.TenDonVi, 200, "Tên đơn vị") ?? QuaDai(lead.HoTenNguoiLienHe, 100, "Họ tên người liên hệ")
                         ?? QuaDai(lead.NguonLead, 100, "Nguồn lead") ?? QuaDai(lead.GhiChu, 1000, "Ghi chú");
            if (loi != null) return loi;

            loi = QuanLyKhachHangBUS.KiemTraSdtEmail(lead.Sdt, lead.Email);
            if (loi != null) return loi;

            if (lead.TrangThai == KhongPhuHop && lead.GhiChu.Length == 0)
                return "Hãy ghi lý do lead không phù hợp vào ô Ghi chú.";

            if (lead.MaNV.HasValue && lead.MaNV.Value <= 0) lead.MaNV = null;
            return null;
        }

        /// <summary>
        /// Lead cần thao tác: phải tồn tại, và nhân viên kinh doanh chỉ được thao tác lead do mình phụ trách.
        /// Trả về null kèm thông báo trong loi nếu không được phép.
        /// </summary>
        private DataRow LayLeadDuocPhep(int maLead, out string loi)
        {
            loi = null;
            DataRow r = QuanLyLeadDAL.LayLead(maLead);
            if (r == null)
            {
                loi = KhongTimThay;
                return null;
            }

            int? phamVi = MaNhanVienPhamVi;
            if (phamVi.HasValue && (r["MANV"] == DBNull.Value || Convert.ToInt32(r["MANV"]) != phamVi.Value))
            {
                loi = QuyenNvkd;
                return null;
            }
            return r;
        }

        private static string QuaDai(string s, int toiDa, string ten)
        {
            return s.Length > toiDa ? ten + " tối đa " + toiDa + " ký tự." : null;
        }

        private static string Cat(string s)
        {
            return (s ?? string.Empty).Trim();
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
