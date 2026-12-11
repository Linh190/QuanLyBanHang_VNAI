using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;
using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _02_VuNgocLinh.GUI.Popups
{
    /// <summary>
    /// Màn hình đăng nhập VNAI.
    /// Giao diện: nền gradient bên trái + thẻ đăng nhập bên phải (2 tab: "Tài khoản VNAI" / "Admin hệ thống").
    /// Xác thực với bảng TAIKHOAN (CSDL QuanLyBanHang_VNAI), mật khẩu băm PBKDF2.
    /// </summary>
    public partial class FrmLogin : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public FrmLogin()
        {
            InitializeComponent();

            // Chỉ khởi tạo nội dung Custom Control khi chạy chương trình,
            // không thực hiện trong Windows Forms Designer.
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                ApplyContent();
            }

            pnlRight.Resize += delegate { CenterCard(); };

            // Đổi tab -> xoá thông báo lỗi của lần thử trước
            tabLoai.SelectedIndexChanged += delegate
            {
                lblNotification.Text = string.Empty;
            };

            // Form không viền -> cho phép kéo cửa sổ bằng nền
            pnlBrand.MouseDown += DragWindow;
            pnlRight.MouseDown += DragWindow;
            pnlCard.MouseDown += DragWindow;
        }

        // Các nội dung gán bằng code (không để trong Designer vì thuộc tính tự vẽ không được serialize)
        private void ApplyContent()
        {
            pnlBrand.BrandTitle = "VNAI";
            pnlBrand.BrandSubtitle = "Hệ thống thông tin quản lý bán hàng";
            pnlBrand.FeatureTitles = new[]
            {
                "Khách hàng & cơ hội",
                "Báo giá & hợp đồng",
                "Thanh toán & công nợ"
            };
            pnlBrand.FeatureDescriptions = new[]
            {
                "Quản lý lead, khách hàng và cơ hội kinh doanh",
                "Soạn, duyệt và theo dõi báo giá, hợp đồng",
                "Theo dõi hóa đơn, thanh toán và công nợ"
            };

            tabLoai.Items = new[] { "Tài khoản VNAI", "Admin hệ thống" };
            tabLoai.Glyphs = new[] { LoginGlyph.Building, LoginGlyph.UserCog };
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            lblNotification.Text = string.Empty;
            CenterCard();

            // Chỉ ghi nhớ TÊN ĐĂNG NHẬP, không lưu mật khẩu
            chkSave.Checked = Properties.Settings.Default.RememberMe;
            if (chkSave.Checked)
                txtUsername.Text = Properties.Settings.Default.Username ?? string.Empty;

            BeginInvoke(new Action(() =>
            {
                if (txtUsername.Text.Length > 0) txtPassword.FocusInput();
                else txtUsername.FocusInput();
            }));
        }

        private void CenterCard()
        {
            pnlCard.Location = new Point(
                Math.Max(0, (pnlRight.ClientSize.Width - pnlCard.Width) / 2),
                Math.Max(0, (pnlRight.ClientSize.Height - pnlCard.Height) / 2));
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HT_CAPTION, IntPtr.Zero);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ==================== ĐĂNG NHẬP ====================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;   // không Trim mật khẩu

            if (username.Length == 0 || password.Length == 0)
            {
                ShowError("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                if (username.Length == 0) txtUsername.FocusInput(); else txtPassword.FocusInput();
                return;
            }

            bool isAdminTab = tabLoai.SelectedIndex == 1;

            SetBusy(true);
            try
            {
                LoginResult rs = new TaiKhoanBUS().TryLogin(username, password, isAdminTab);

                switch (rs.Status)
                {
                    case LoginStatus.Success:
                        OnLoginSuccess(rs.Account, username);
                        return;

                    case LoginStatus.Locked:
                        ShowError("Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.");
                        break;

                    case LoginStatus.Disabled:
                        ShowError("Tài khoản đã ngừng hoạt động.");
                        break;

                    case LoginStatus.WrongPortal:
                        ShowError(isAdminTab
                            ? "Tài khoản này không phải Admin hệ thống. Hãy chọn tab \"Tài khoản VNAI\"."
                            : "Đây là tài khoản Admin hệ thống. Hãy chọn tab \"Admin hệ thống\".");
                        break;

                    default:
                        {
                            string msg = "Sai tên đăng nhập hoặc mật khẩu.";
                            if (rs.RemainingAttempts.HasValue && rs.RemainingAttempts.Value <= 2)
                                msg += " Còn " + rs.RemainingAttempts.Value + " lần thử trước khi tài khoản bị khóa.";
                            ShowError(msg);
                            txtPassword.SelectAllText();
                            txtPassword.FocusInput();
                            break;
                        }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("[Login] " + ex);
                ShowError(BuildDbError(ex));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Login] " + ex);
                ShowError("Lỗi đăng nhập: " + Shorten(ex.Message, 90));
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void OnLoginSuccess(TaiKhoanDTO tk, string username)
        {
            Session.UserName = tk.TenDangNhap;
            Session.Role = tk.VaiTro;
            Session.UserID = new TaiKhoanBUS().GetUserID(tk.TenDangNhap);
            Session.MaTaiKhoan = tk.MaTaiKhoan;
            Session.MaNhanVien = string.IsNullOrWhiteSpace(tk.MaNhanVien) ? null : tk.MaNhanVien;
            Session.MaKhachHang = string.IsNullOrWhiteSpace(tk.MaKhachHang) ? null : tk.MaKhachHang;
            Session.KyHieuVaiTro = tk.KyHieuVaiTro;

            try
            {
                Properties.Settings.Default.RememberMe = chkSave.Checked;
                Properties.Settings.Default.Username = chkSave.Checked ? username : string.Empty;
                Properties.Settings.Default.Save();
            }
            catch
            {
                // không để lỗi lưu cấu hình chặn việc đăng nhập
            }

            this.Tag = tk;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void SetBusy(bool busy)
        {
            btnLogin.Enabled = !busy;
            btnLogin.Text = busy ? "Đang đăng nhập..." : "Đăng nhập";
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            if (busy) btnLogin.Update();
        }

        private void ShowError(string message)
        {
            lblNotification.ForeColor = Color.FromArgb(220, 38, 38);
            lblNotification.Text = message;
        }

        private static string BuildDbError(SqlException ex)
        {
            string server = "?";
            string db = "?";
            try
            {
                var b = new SqlConnectionStringBuilder(DataProvider.ConnectionString);
                server = b.DataSource;
                db = b.InitialCatalog;
            }
            catch
            {
                // giữ "?"
            }
            return "Lỗi CSDL (" + server + " / " + db + "): " + Shorten(ex.Message, 70);
        }

        private static string Shorten(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            int nl = s.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) s = s.Substring(0, nl);
            return s.Length <= max ? s : s.Substring(0, max - 1) + "…";
        }

        // ==================== QUÊN MẬT KHẨU ====================
        private void lnkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Vui lòng nhập tên đăng nhập trước khi lấy lại mật khẩu.");
                txtUsername.FocusInput();
                return;
            }

            using (FrmQuenmatkhau frm = new FrmQuenmatkhau(txtUsername.Text.Trim()))
            {
                frm.ShowDialog(this);
            }
        }

        // ==================== HƯỚNG DẪN SỬ DỤNG ====================
        private void lnkHuongDan_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "HƯỚNG DẪN ĐĂNG NHẬP VNAI\n\n" +
                "• Tab \"Tài khoản VNAI\": dành cho quản lý kinh doanh, nhân viên kinh doanh, kế toán và khách hàng.\n" +
                "• Tab \"Admin hệ thống\": dành cho quản trị viên (quản lý tài khoản, phân quyền, nhật ký, sao lưu).\n" +
                "• Nhập tên đăng nhập và mật khẩu rồi nhấn \"Đăng nhập\" (hoặc Enter). Nhập sai liên tiếp nhiều lần, tài khoản sẽ bị khóa.\n" +
                "• Quên mật khẩu: nhấn \"Quên mật khẩu?\" để nhận mã xác minh qua email đã đăng ký.\n" +
                "• Tài khoản bị khóa hoặc chưa có tài khoản: liên hệ quản trị viên VNAI.",
                "Hướng dẫn sử dụng - VNAI",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
