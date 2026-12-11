using _02_VuNgocLinh.GUI.Pages.Admin;
using _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh;
using _02_VuNgocLinh.GUI.Popups;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace _02_VuNgocLinh
{
    public static class GlobalPages
    {
        // ── ADMIN ──────────────────────────────────────────────────
        public static Form KetNoiCSDL { get; set; } = null;
        public static Form QuanLyTaiKhoan { get; set; } = null;
        public static Form Log { get; set; } = null;
        public static Form SaoluuPhucHoi { get; set; } = null;


        // ── BÁN HÀNG ──────────────────────────────────────────────
        public static Form DonHang { get; set; } = null;
        public static Form KhachHang { get; set; } = null;
        public static Form SalesDashboard { get; set; } = null;

        // ── KHÁCH HÀNG ────────────────────────────────────────────
        public static Form TrangChu { get; set; } = null;
        public static Form LichSuDonHang { get; set; } = null;

        // ── OWNER / ADMIN DASHBOARD ───────────────────────────────
        public static Form DanhMuc { get; set; } = null;
        public static Form OwnerDashboard { get; set; } = null;
        public static Form NhanVien { get; set; } = null; // NEW: FrmNhanVien

        public static Form ThongTinTrungTam { get; set; } = null; // FIX: was never loaded → NULL crash

        // NOTE: BaoCaoChuSieuThi đã xóa — dead code, không bao giờ được dùng

        // ── VĂN PHÒNG (đã xóa) ────────────────────────────────────
        // Các form văn phòng cũ (FrmChungTu, FrmDonHangVanPhong, FrmOfficeDashboard) đã bị xóa khỏi project.
        // Trang Kế toán mới nằm ở GUI\Pages\KeToan và do FrmMain.Navigate dựng trực tiếp.
        public static Form DonHangOffice { get; set; } = null;
        public static Form OfficeDashboard { get; set; } = null;

        // ── TRỢ GIÚP ──────────────────────────────────────────────
        public static Form TrangMoDau { get; set; } = null;
        public static Form ThongTinPhanMem { get; set; } = null;

        // ── POPUP DÙNG CHUNG ──────────────────────────────────────
        public static Form DoiMatKhau { get; set; } = null;

        /// <summary>
        /// Các trang không khởi tạo được ở lần LoadEssentialPages gần nhất
        /// (thường do form còn truy vấn bảng của CSDL cũ). Định dạng: "Tên trang: thông báo lỗi".
        /// </summary>
        public static List<string> TrangLoiKhoiTao { get; } = new List<string>();

        // ──────────────────────────────────────────────────────────
        /// <summary>
        /// Khởi tạo tất cả pages cần thiết sau khi session/role được xác định.
        /// Gọi từ FrmMain sau khi đăng nhập thành công.
        /// Mỗi trang được tạo trong try/catch riêng: một form lỗi (chưa chuyển sang CSDL VNAI)
        /// không làm hỏng việc vào màn hình chính; trang đó giữ null và được ghi vào TrangLoiKhoiTao.
        /// </summary>
        public static void LoadEssentialPages()
        {
            TrangLoiKhoiTao.Clear();

            // TRỢ GIÚP: FrmTrangMoDau, FrmThongTinPhanMem thuộc CSDL cũ và không còn trong project: TrangMoDau, ThongTinPhanMem giữ null.

            // DÙNG CHUNG
            if (DoiMatKhau == null)
                DoiMatKhau = TaoTrang("Đổi mật khẩu", () => new FrmDoimatkhau(""));

            // ADMIN / OWNER
            if (KetNoiCSDL == null)
                KetNoiCSDL = TaoTrang("Kết nối CSDL", () => new FrmCauHinhKetNoi());

            // FrmTaiKhoan, FrmLog thuộc CSDL cũ và không còn trong project: QuanLyTaiKhoan, Log giữ null.
            // Menu mới do FrmMain.Navigate dựng trực tiếp, không dùng GlobalPages.

            // DanhMuc, OwnerDashboard, ThongTinTrungTam, NhanVien: form của CSDL cũ (thư mục Owner)
            // không còn trong project nên giữ null. Trang Quản lý kinh doanh mới nằm ở GUI\Pages\QuanLyKinhDoanh
            // và do FrmMain.Navigate dựng trực tiếp.

            // BÁN HÀNG
            // KHÁCH HÀNG: FrmTrangChu, FrmLichSuDonHang thuộc CSDL cũ và không còn trong project: TrangChu, LichSuDonHang giữ null.

            // VĂN PHÒNG: DonHangOffice, OfficeDashboard giữ null (form cũ đã xóa).
        }

        /// <summary>
        /// Giải phóng tất cả pages khi đăng xuất,
        /// để lần đăng nhập sau load lại đúng role.
        /// </summary>
        public static void DisposeAllPages()
        {
            Form[] all = {
                KetNoiCSDL, QuanLyTaiKhoan, Log, ThongTinTrungTam, NhanVien,
                DonHang, KhachHang, SalesDashboard,
                TrangChu, LichSuDonHang,
                DanhMuc, OwnerDashboard,
                DonHangOffice, OfficeDashboard,
                TrangMoDau, ThongTinPhanMem,
                DoiMatKhau
            };
            foreach (var f in all)
            {
                if (f != null && !f.IsDisposed) f.Dispose();
            }
            KetNoiCSDL = QuanLyTaiKhoan = Log = ThongTinTrungTam = NhanVien =
            DonHang = KhachHang = SalesDashboard =
            TrangChu = LichSuDonHang =
            DanhMuc = OwnerDashboard =
            DonHangOffice = OfficeDashboard =
            TrangMoDau = ThongTinPhanMem =
            DoiMatKhau = null;
        }

        private static Form TaoTrang(string tenTrang, Func<Form> factory)
        {
            try
            {
                return CreatePage(factory());
            }
            catch (Exception ex)
            {
                Exception goc = ex.InnerException ?? ex;
                System.Diagnostics.Debug.WriteLine("[GlobalPages] " + tenTrang + ": " + ex);

                string msg = goc.Message ?? string.Empty;
                int nl = msg.IndexOfAny(new[] { '\r', '\n' });
                if (nl >= 0) msg = msg.Substring(0, nl);
                TrangLoiKhoiTao.Add(tenTrang + ": " + msg);
                return null;
            }
        }

        private static Form CreatePage(Form form)
        {
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            return form;
        }
    }
}
