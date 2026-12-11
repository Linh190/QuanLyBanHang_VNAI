using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;
using _02_VuNgocLinh.GUI.Pages.Admin;
using _02_VuNgocLinh.GUI.Popups;
using NVKD = _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh;
using KT = _02_VuNgocLinh.GUI.Pages.KeToan;
using KH = _02_VuNgocLinh.GUI.Pages.KhachHang;
using QLKD = _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace _02_VuNgocLinh
{
    /// <summary>
    /// Khung chính của ứng dụng VNAI: menu dọc bên trái (thay đổi theo vai trò) + vùng nội dung bên phải.
    /// Vai trò lấy từ VAITRO.KYHIEUVAITRO: ADMIN | QLKD | NVKD | KETOAN | KHACHHANG.
    ///
    /// Giao diện nằm trong FrmMain.Designer.cs (mở FrmMain.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlSidebar  : pnlBrand (logo + vai trò), pnlUser (avatar + tên), pnlSearch (ô tìm menu),
    ///                 pnlMenu (danh sách menu), pnlFooter (Thay đổi thông tin / Đổi mật khẩu / Đăng xuất)
    ///   pnlMain     : pnlTop (tiêu đề trang + người dùng), pnlWorkspace (nơi nhúng form chức năng)
    ///
    /// Lưu ý: các mục trong pnlMenu (lblMenuMau, btnMenuMau1, btnMenuMau2) chỉ là MẪU để xem / chỉnh giao diện
    /// trong Designer. Khi chạy, RebuildMenu() xóa chúng và tạo lại menu theo vai trò đăng nhập
    /// (xem BuildMenu, TaoNhanNhom, TaoNut). Muốn đổi kiểu dáng chung của nhóm / nút menu lúc chạy,
    /// sửa trong TaoNhanNhom và TaoNut (hoặc VnaiSidebarButton trong VnaiControls.cs).
    /// </summary>
    public partial class FrmMain : Form
    {
        // ── Màu sắc dùng khi dựng menu lúc chạy ──────────────────────
        private static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);

        private static readonly Color CIndigo = Color.FromArgb(99, 102, 241);
        private static readonly Color CSky = Color.FromArgb(14, 165, 233);
        private static readonly Color CEmerald = Color.FromArgb(16, 185, 129);
        private static readonly Color CAmber = Color.FromArgb(245, 158, 11);
        private static readonly Color CRose = Color.FromArgb(244, 63, 94);
        private static readonly Color CViolet = Color.FromArgb(139, 92, 246);
        private static readonly Color CTeal = Color.FromArgb(20, 184, 166);
        private static readonly Color COrange = Color.FromArgb(249, 115, 22);
        private static readonly Color CPink = Color.FromArgb(236, 72, 153);
        private static readonly Color CSlate = Color.FromArgb(100, 116, 139);

        // ── Biểu tượng (emoji, vẽ bằng font Segoe UI Emoji) ─────────
        private static class Ico
        {
            public const string Home = "\U0001F3E0";
            public const string User = "\U0001F464";
            public const string Users = "\U0001F465";
            public const string Key = "\U0001F511";
            public const string Log = "\U0001F4DC";
            public const string Gear = "\u2699";
            public const string Save = "\U0001F4BE";
            public const string Plug = "\U0001F50C";
            public const string Clip = "\U0001F4CB";
            public const string Chart = "\U0001F4C8";
            public const string Hand = "\U0001F91D";
            public const string Target = "\U0001F3AF";
            public const string Box = "\U0001F4E6";
            public const string Tag = "\U0001F3F7";
            public const string Check = "\u2705";
            public const string Note = "\U0001F4DD";
            public const string Cart = "\U0001F6D2";
            public const string Doc = "\U0001F4C4";
            public const string Money = "\U0001F4B0";
            public const string Building = "\U0001F3E2";
            public const string Stats = "\U0001F4CA";
            public const string Clock = "\U0001F558";
            public const string Door = "\U0001F6AA";
            public const string School = "\U0001F3EB";
            public const string Folder = "\U0001F5C2";
            public const string Shield = "\U0001F6E1";
        }

        // ── P/Invoke: chữ gợi ý (placeholder) cho ô tìm kiếm ────────
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        // ── Trạng thái ───────────────────────────────────────────────
        private TaiKhoanDTO currentUser;
        private List<VnaiMenuItem> menuItems = new List<VnaiMenuItem>();
        private VnaiMenuItem activeItem;
        private Form trangHienTai;
        private string tenVaiTroHienTai = string.Empty;
        private bool nutThongTinDaAn;   // true: btnThongTin đang bị ẩn (vai trò KHACHHANG)

        public FrmMain()
        {
            InitializeComponent();
            Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("vi-VN");
            this.WindowState = FormWindowState.Maximized;

            // Ô tìm kiếm toàn cục ở thanh tiêu đề (xem FrmMain.TimKiemToanCuc.cs)
            KhoiTaoTimKiemToanCuc();

            // Chữ gợi ý (placeholder) của ô tìm kiếm: Designer không đặt được nên gán bằng code
            txtSearch.HandleCreated += delegate
            {
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)1, "Tìm mục trong menu…");
            };

            // Kích hoạt lại lịch tự động sao lưu (nếu người dùng đã bật trước đó)
            try
            {
                _02_VuNgocLinh.GUI.Pages.Admin.FrmSaoLuuPhucHoi.KhoiTaoLichTuFileCauHinh();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmMain] KhoiTaoLichTuFileCauHinh: " + ex.Message);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RebuildMenu();
        }

        private void btnThongTin_Click(object sender, EventArgs e)
        {
            MoThayDoiThongTin();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            MoDoiMatKhau();
        }

        // ════════════════════════════════════════════════════════════
        //  MENU THEO VAI TRÒ  (tên form theo tài liệu thiết kế)
        // ════════════════════════════════════════════════════════════
        private static VnaiMenuItem Mi(string section, string text, string key, string icon, Color color,
                                       Func<Form> factory, bool dialog = false)
        {
            return new VnaiMenuItem
            {
                Section = section,
                Text = text,
                Key = key,
                Icon = icon,
                IconColor = color,
                Factory = factory,
                IsDialog = dialog
            };
        }

        private static string TenVaiTro(string ky)
        {
            switch (ky)
            {
                case "ADMIN": return "Quản trị viên hệ thống";
                case "QLKD": return "Quản lý kinh doanh";
                case "NVKD": return "Nhân viên kinh doanh";
                case "KETOAN": return "Kế toán";
                default: return "Khách hàng";
            }
        }

        private List<VnaiMenuItem> BuildMenu(string ky)
        {
            switch (ky)
            {
                // ───────── 1.1.5 Quản trị viên hệ thống ─────────
                case "ADMIN":
                    return new List<VnaiMenuItem>
                    {
                        Mi("TỔNG QUAN", "Tổng quan", "frmAdminTongQuan", Ico.Home, CIndigo, () => new FrmAdminTongQuan()),

                        Mi("TÀI KHOẢN & PHÂN QUYỀN", "Quản lý tài khoản", "frmQuanLyTaiKhoan", Ico.User, CSky, () => new FrmQuanLyTaiKhoan()),
                        Mi("TÀI KHOẢN & PHÂN QUYỀN", "Quản lý hồ sơ nhân viên", "frmQuanLyHoSoNhanVien", Ico.Users, CTeal, () => new FrmQuanLyHoSoNhanVien()),
                        Mi("TÀI KHOẢN & PHÂN QUYỀN", "Phân quyền", "frmPhanQuyen", Ico.Shield, CViolet, () => new FrmPhanQuyen()),

                        Mi("HỆ THỐNG", "Nhật ký hệ thống", "frmNhatKyHeThong", Ico.Log, COrange, () => new FrmNhatKyHeThong()),
                        Mi("HỆ THỐNG", "Tham số hệ thống", "frmThamSoHeThong", Ico.Gear, CSlate, () => new FrmThamSoHeThong()),
                        Mi("HỆ THỐNG", "Sao lưu & phục hồi", "frmSaoLuuPhucHoi", Ico.Save, CEmerald, () => new FrmSaoLuuPhucHoi(), true),
                        Mi("HỆ THỐNG", "Cấu hình kết nối", "frmCauHinhKetNoi", Ico.Plug, CPink, () => new FrmCauHinhKetNoi(), true)
                    };

                // ───────── 1.1.6 Quản lý kinh doanh ─────────
                case "QLKD":
                    return new List<VnaiMenuItem>
                    {
                        Mi("TỔNG QUAN", "Tổng quan", "frmQuanLyKinhDoanhTongQuan", Ico.Home, CIndigo, () => new QLKD.FrmQuanLyKinhDoanhTongQuan()),

                        Mi("KHÁCH HÀNG & BÁN HÀNG", "Quản lý khách hàng", "frmQuanLyKhachHang", Ico.Building, CSky, () => new QLKD.FrmQuanLyKhachHang()),
                        Mi("KHÁCH HÀNG & BÁN HÀNG", "Nhân viên kinh doanh", "frmQuanLyNhanVienKinhDoanh", Ico.Users, CTeal, () => new QLKD.FrmQuanLyNhanVienKinhDoanh()),
                        Mi("KHÁCH HÀNG & BÁN HÀNG", "Quản lý Lead", "frmQuanLyLead", Ico.Target, CRose, () => new QLKD.FrmQuanLyLead()),
                        Mi("KHÁCH HÀNG & BÁN HÀNG", "Quản lý cơ hội", "frmQuanLyCoHoi", Ico.Hand, CAmber, () => new QLKD.FrmQuanLyCoHoi()),

                        Mi("PHÊ DUYỆT", "Duyệt báo giá", "frmDuyetBaoGia", Ico.Check, CEmerald, () => new QLKD.FrmDuyetBaoGia()),
                        Mi("PHÊ DUYỆT", "Duyệt hợp đồng", "frmDuyetHopDong", Ico.Clip, COrange, () => new QLKD.FrmDuyetHopDong()),

                        Mi("DANH MỤC SẢN PHẨM", "Nhóm giải pháp", "frmQuanLyNhomGiaiPhap", Ico.Folder, CIndigo, () => new QLKD.FrmQuanLyNhomGiaiPhap()),
                        Mi("DANH MỤC SẢN PHẨM", "Sản phẩm", "frmQuanLySanPham", Ico.Box, CSky, () => new QLKD.FrmQuanLySanPham()),
                        Mi("DANH MỤC SẢN PHẨM", "Gói giá", "frmQuanLyGoiGia", Ico.Tag, CPink, () => new QLKD.FrmQuanLyGoiGia()),

                        Mi("BÁO CÁO", "Báo cáo thống kê", "frmBaoCaoThongKe", Ico.Stats, CViolet, () => new QLKD.FrmBaoCaoThongKe())
                    };

                // ───────── 1.1.7 Nhân viên kinh doanh ─────────
                case "NVKD":
                    return new List<VnaiMenuItem>
                    {
                        Mi("TỔNG QUAN", "Trang chủ", "frmTrangChuNhanVienKinhDoanh", Ico.Home, CIndigo, () => new NVKD.FrmTrangChuNhanVienKinhDoanh()),

                        Mi("KHÁCH HÀNG & CƠ HỘI", "Quản lý Lead", "frmQuanLyLead", Ico.Target, CRose, () => new QLKD.FrmQuanLyLead()),
                        Mi("KHÁCH HÀNG & CƠ HỘI", "Quản lý khách hàng", "frmQuanLyKhachHang", Ico.Building, CSky, () => new QLKD.FrmQuanLyKhachHang()),
                        Mi("KHÁCH HÀNG & CƠ HỘI", "Cơ hội kinh doanh", "frmCoHoiKinhDoanh", Ico.Hand, CAmber, () => new NVKD.FrmCoHoiKinhDoanh()),

                        Mi("TRA CỨU", "Tra cứu sản phẩm và gói giá", "frmTraCuuSanPham", Ico.Box, CSky, () => new KH.FrmTraCuuSanPham()),

                        Mi("BÁN HÀNG", "Báo giá", "frmQuanLyBaoGia", Ico.Note, CViolet, () => new NVKD.FrmQuanLyBaoGia()),
                        Mi("BÁN HÀNG", "Đơn hàng", "frmQuanLyDonHang", Ico.Cart, CTeal, () => new NVKD.FrmQuanLyDonHang()),
                        Mi("BÁN HÀNG", "Nghiệm thu", "frmQuanLyNghiemThu", Ico.Check, CEmerald, () => new NVKD.FrmQuanLyNghiemThu()),

                        Mi("THEO DÕI", "Lịch sử xử lý", "frmLichSuXuLy", Ico.Clock, CSlate, () => new NVKD.FrmLichSuXuLy())
                    };

                // ───────── 1.1.8 Kế toán ─────────
                case "KETOAN":
                    return new List<VnaiMenuItem>
                    {
                        Mi("TỔNG QUAN", "Trang chủ", "frmTrangChuKeToan", Ico.Home, CIndigo, () => new KT.FrmTrangChuKeToan()),

                        Mi("HỢP ĐỒNG & TÀI CHÍNH", "Hợp đồng bán", "frmQuanLyHopDongBan", Ico.Clip, COrange, () => new KT.FrmQuanLyHopDongBan()),
                        Mi("HỢP ĐỒNG & TÀI CHÍNH", "Hóa đơn, thanh toán, công nợ", "frmQuanLyHoaDonThanhToanCongNo", Ico.Money, CEmerald, () => new KT.FrmQuanLyHoaDonThanhToanCongNo()),
                        Mi("HỢP ĐỒNG & TÀI CHÍNH", "Thanh lý hợp đồng", "frmQuanLyThanhLyHopDong", Ico.Doc, CRose, () => new KT.FrmQuanLyThanhLyHopDong()),

                        Mi("NGHIỆM THU", "Nghiệm thu", "frmQuanLyNghiemThu", Ico.Check, CTeal, () => new KT.FrmQuanLyNghiemThu()),

                        Mi("BÁO CÁO", "Hợp đồng và công nợ", "frmBaoCaoThongKe", Ico.Stats, CViolet, () => new QLKD.FrmBaoCaoThongKe())
                    };

                // ───────── 1.1.9 Khách hàng ─────────
                default:
                    return new List<VnaiMenuItem>
                    {
                        Mi("TỔNG QUAN", "Trang chủ", "frmTrangChuKhachHang", Ico.Home, CIndigo, () => new KH.FrmTrangChuKhachHang()),

                        Mi("ĐƠN VỊ", "Thông tin đơn vị giáo dục", "frmThongTinDonViGiaoDuc", Ico.School, CSky, () => new KH.FrmThongTinDonViGiaoDuc()),

                        Mi("SẢN PHẨM", "Tra cứu sản phẩm và gói giá", "frmTraCuuSanPham", Ico.Box, CTeal, () => new KH.FrmTraCuuSanPham()),

                        Mi("GIAO DỊCH", "Báo giá", "frmBaoGiaKhachHang", Ico.Note, CViolet, () => new KH.FrmBaoGiaKhachHang()),
                        Mi("GIAO DỊCH", "Theo dõi đơn hàng", "frmTheoDoiDonHang", Ico.Cart, CTeal, () => new KH.FrmTheoDoiDonHang()),
                        Mi("GIAO DỊCH", "Theo dõi hợp đồng", "frmTheoDoiHopDong", Ico.Clip, COrange, () => new KH.FrmTheoDoiHopDong()),
                        Mi("GIAO DỊCH", "Lịch sử giao dịch", "frmLichSuGiaoDich", Ico.Clock, CSlate, () => new KH.FrmLichSuGiaoDich())
                    };
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HIỂN THỊ MENU / ĐIỀU HƯỚNG
        // ════════════════════════════════════════════════════════════
        private void RebuildMenu()
        {
            string loc = Bo(txtSearch.Text.Trim());
            List<VnaiMenuItem> hien = menuItems
                .Where(m => loc.Length == 0 || Bo(m.Text).Contains(loc) || Bo(m.Key).Contains(loc))
                .ToList();

            pnlMenu.SuspendLayout();

            // Xóa cả các mục MẪU đặt trong Designer lẫn menu của lần dựng trước
            foreach (Control c in pnlMenu.Controls.Cast<Control>().ToList())
            {
                pnlMenu.Controls.Remove(c);
                c.Dispose();
            }

            // Thứ tự hiển thị từ trên xuống
            List<Control> ds = new List<Control>();
            string nhom = null;
            foreach (VnaiMenuItem m in hien)
            {
                if (!string.IsNullOrEmpty(m.Section) && m.Section != nhom)
                {
                    nhom = m.Section;
                    ds.Add(TaoNhanNhom(nhom));
                }
                ds.Add(TaoNut(m));
            }

            // Control Dock = Top: add từ dưới lên để control đầu tiên nằm trên cùng
            for (int i = ds.Count - 1; i >= 0; i--)
                pnlMenu.Controls.Add(ds[i]);

            pnlMenu.ResumeLayout(true);
        }

        private Label TaoNhanNhom(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 38,
                AutoSize = false,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(22, 0, 0, 6),
                Font = new Font("Segoe UI Semibold", 8F),
                ForeColor = CSlate,
                BackColor = SidebarBg
            };
        }

        private VnaiSidebarButton TaoNut(VnaiMenuItem m)
        {
            VnaiSidebarButton b = new VnaiSidebarButton
            {
                Text = m.Text,
                Icon = m.Icon,
                IconColor = m.IconColor,
                Dock = DockStyle.Top,
                Height = 42,
                Tag = m,
                Active = ReferenceEquals(m, activeItem)
            };
            b.Click += delegate { Navigate(m); };
            return b;
        }

        private void CapNhatTrangThaiNut()
        {
            foreach (Control c in pnlMenu.Controls)
            {
                VnaiSidebarButton b = c as VnaiSidebarButton;
                if (b != null) b.Active = ReferenceEquals(b.Tag, activeItem);
            }
        }

        private void Navigate(VnaiMenuItem item)
        {
            if (item == null) return;

            if (item.IsDialog)
            {
                DialogResult kq = MoHopThoai(item.Factory, item.Text);

                // Đã đổi kết nối CSDL: phiên làm việc hiện tại thuộc CSDL cũ nên phải đăng nhập lại
                if (kq == DialogResult.OK && item.Key == "frmCauHinhKetNoi")
                {
                    MessageBox.Show("Đã thay đổi kết nối cơ sở dữ liệu. Vui lòng đăng nhập lại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KetThucPhienVaDangNhapLai();
                }
                return;
            }

            Form page;
            try
            {
                page = item.Factory();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Navigate] " + item.Key + ": " + ex);
                MessageBox.Show("Không mở được trang \"" + item.Text + "\".\n\n" + Ngan(ex),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            activeItem = item;
            CapNhatTrangThaiNut();
            lblPageTitle.Text = item.Text;
            lblPageSub.Text = tenVaiTroHienTai;

            Form cu = trangHienTai;
            Exception loi;
            if (!TryLoadPage(page, out loi))
            {
                page.Dispose();
                MessageBox.Show("Không mở được trang \"" + item.Text + "\".\n\n" + Ngan(loi),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            trangHienTai = page;

            if (cu != null && !ReferenceEquals(cu, page) && !cu.IsDisposed)
                cu.Dispose();
        }

        private bool TryLoadPage(Form form, out Exception loi)
        {
            loi = null;
            if (form == null || form.IsDisposed) return false;

            try
            {
                pnlWorkspace.Controls.Clear();

                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;

                pnlWorkspace.Controls.Add(form);
                form.Show();
                form.BringToFront();
                return true;
            }
            catch (Exception ex)
            {
                // Form chưa chuyển sang CSDL VNAI có thể ném lỗi khi Load: không làm sập ứng dụng
                Debug.WriteLine("[LoadPage] " + form.GetType().Name + ": " + ex);
                loi = ex;
                pnlWorkspace.Controls.Remove(form);
                return false;
            }
        }

        /// <summary>
        /// Nhúng một form vào vùng nội dung (giữ lại để các form khác có thể gọi).
        /// Trả về false và hiện thông báo nếu form không mở được.
        /// </summary>
        public bool LoadPage(Form form)
        {
            if (form == null) return false;

            Exception loi;
            if (TryLoadPage(form, out loi)) return true;

            MessageBox.Show("Không mở được trang \"" + form.GetType().Name + "\".\n\n" + Ngan(loi),
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private DialogResult MoHopThoai(Func<Form> factory, string ten)
        {
            try
            {
                using (Form f = factory())
                {
                    return f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Dialog] " + ten + ": " + ex);
                MessageBox.Show("Không mở được \"" + ten + "\".\n\n" + Ngan(ex),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return DialogResult.None;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  CHÂN MENU: THAY ĐỔI THÔNG TIN / ĐỔI MẬT KHẨU / ĐĂNG XUẤT
        // ════════════════════════════════════════════════════════════
        private void MoDoiMatKhau()
        {
            MoHopThoai(() => new FrmDoimatkhau(Session.UserName), "Đổi mật khẩu");
        }

        /// <summary>
        /// Nhân viên (quản trị, quản lý, nhân viên kinh doanh, kế toán): FrmThaydoithongtin (1.1.4).
        /// Khách hàng không có nút này (btnThongTin bị ẩn trong LoadGiaoDien): thông tin đơn vị được xem và
        /// cập nhật ở menu "Thông tin đơn vị giáo dục" (frmThongTinDonViGiaoDuc + FrmCapNhatThongTinDonVi).
        /// </summary>
        private void MoThayDoiThongTin()
        {
            if (string.Equals(Session.KyHieuVaiTro, "KHACHHANG", StringComparison.OrdinalIgnoreCase))
                return;

            string maNV = Session.MaNhanVien;
            if (string.IsNullOrWhiteSpace(maNV))
            {
                MessageBox.Show("Không tìm thấy hồ sơ nhân viên của tài khoản này.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoHopThoai(() => new FrmThaydoithongtin(maNV), "Thay đổi thông tin");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            KetThucPhienVaDangNhapLai();
        }

        /// <summary>Xóa phiên làm việc hiện tại rồi hiện lại màn hình đăng nhập.</summary>
        private void KetThucPhienVaDangNhapLai()
        {
            currentUser = null;
            Session.Clear();

            pnlWorkspace.Controls.Clear();
            if (trangHienTai != null && !trangHienTai.IsDisposed) trangHienTai.Dispose();
            trangHienTai = null;
            activeItem = null;

            this.Hide();
            Login();
        }

        // ════════════════════════════════════════════════════════════
        //  ĐĂNG NHẬP / NẠP GIAO DIỆN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════
        public void LoadGiaoDien()
        {
            string kyGoc = (Session.KyHieuVaiTro ?? (currentUser != null ? currentUser.KyHieuVaiTro : null) ?? string.Empty)
                .Trim().ToUpperInvariant();
            string ky = kyGoc;

            // Vai trò không thuộc 5 ký hiệu chuẩn: báo rõ giá trị thật trong CSDL, rồi dùng quyền thấp nhất (Khách hàng)
            if (ky != "ADMIN" && ky != "QLKD" && ky != "NVKD" && ky != "KETOAN" && ky != "KHACHHANG")
            {
                MessageBox.Show(
                    "Không nhận diện được vai trò \"" + kyGoc + "\" của tài khoản " + Session.UserName + ".\n\n" +
                    "Hệ thống tạm dùng giao diện Khách hàng (quyền thấp nhất).\n" +
                    "Hãy kiểm tra bảng VAITRO: cột KYHIEUVAITRO cần là ADMIN, QLKD, NVKD, KETOAN hoặc KHACHHANG, " +
                    "và MAVAITRO của tài khoản phải trỏ đúng dòng đó.",
                    "Vai trò không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ky = "KHACHHANG";
            }

            tenVaiTroHienTai = TenVaiTro(ky);

            // Khách hàng không dùng nút "Thay đổi thông tin" (đã có menu "Thông tin đơn vị giáo dục").
            // Các nút chân menu xếp theo Dock = Top nên ẩn nút xong phải thu thấp panel để không chừa khoảng trống.
            // Không so sánh với btnThongTin.Visible: lúc này FrmMain đang bị ẩn nên Visible luôn trả về false.
            bool anNutThongTin = ky == "KHACHHANG";
            if (nutThongTinDaAn != anNutThongTin)
            {
                nutThongTinDaAn = anNutThongTin;
                btnThongTin.Visible = !anNutThongTin;
                pnlFooter.Height += anNutThongTin ? -btnThongTin.Height : btnThongTin.Height;
            }

            string ten = null;
            try { ten = new TaiKhoanBUS().GetDisplayName(Session.UserName); }
            catch (Exception ex) { Debug.WriteLine("[LoadGiaoDien] " + ex.Message); }
            if (string.IsNullOrWhiteSpace(ten)) ten = Session.UserName ?? string.Empty;

            lblBrandTitle.Text = tenVaiTroHienTai;
            lblBrandSub.Text = "VNAI · Quản lý bán hàng";
            badgeAvatar.Text = VietTat(ten);
            lblUserName.Text = ten;
            lblUserSub.Text = "@" + Session.UserName;
            lblTopUser.Text = ten + "  ·  " + tenVaiTroHienTai;

            menuItems = BuildMenu(ky);
            activeItem = null;
            txtSearch.Text = string.Empty;
            DatLaiTimKiemToanCuc();
            RebuildMenu();

            // Mở trang đầu tiên (Tổng quan / Trang chủ)
            Navigate(menuItems.FirstOrDefault(m => !m.IsDialog));

            this.WindowState = FormWindowState.Maximized;
        }

        public void Login()
        {
            using (FrmLogin frmLogin = new FrmLogin())
            {
                if (frmLogin.ShowDialog(this) == DialogResult.OK)
                {
                    currentUser = frmLogin.Tag as TaiKhoanDTO;
                    if (currentUser != null)
                    {
                        LoadGiaoDien();
                        this.Show();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Hide();
            Login();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 220 ? m : m.Substring(0, 219) + "…";
        }

        /// <summary>Chữ viết tắt cho avatar: chữ cái đầu của từ đầu và từ cuối (hoặc 2 chữ đầu nếu chỉ có 1 từ).</summary>
        private static string VietTat(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "?";
            string[] p = ten.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string s;
            if (p.Length == 1)
                s = p[0].Length > 1 ? p[0].Substring(0, 2) : p[0];
            else
                s = p[0].Substring(0, 1) + p[p.Length - 1].Substring(0, 1);
            return s.ToUpperInvariant();
        }

        /// <summary>Bỏ dấu tiếng Việt + chữ thường, để tìm kiếm menu không phân biệt dấu.</summary>
        private static string Bo(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string d = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().ToLowerInvariant().Replace('đ', 'd');
        }
    }

    /// <summary>Một mục menu: form (hoặc hộp thoại) mở ra khi bấm.</summary>
    internal sealed class VnaiMenuItem
    {
        public string Section { get; set; }      // tiêu đề nhóm hiển thị phía trên
        public string Text { get; set; }         // tên hiển thị
        public string Key { get; set; }          // tên form theo thiết kế, vd. frmAdminTongQuan
        public string Icon { get; set; }
        public Color IconColor { get; set; }
        public Func<Form> Factory { get; set; }
        public bool IsDialog { get; set; }       // true: mở bằng ShowDialog, không đổi trang đang xem
    }
}
