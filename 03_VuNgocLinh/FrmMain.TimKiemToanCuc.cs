using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;
using _02_VuNgocLinh.GUI.Popups;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02_VuNgocLinh
{
    /// <summary>
    /// Tìm kiếm toàn cục ở thanh tiêu đề (pnlTop): gõ từ khóa, hệ thống gom kết quả theo từng phân hệ nghiệp vụ
    /// mà vai trò đang đăng nhập được xem, kèm thông tin tóm tắt (mã, tên, khách hàng / vị trí, số tiền…).
    /// Chọn một kết quả (chuột hoặc ↑ ↓ + Enter) sẽ mở đúng màn hình trong menu và lọc sẵn theo đối tượng đó.
    ///
    /// Ô tìm kiếm và hộp kết quả được tạo bằng code (không nằm trong FrmMain.Designer.cs) để không làm hỏng Designer.
    ///   Phím tắt: Ctrl + K.     Esc: đóng hộp kết quả / xóa từ khóa.
    ///   Dữ liệu: TimKiemToanCucBUS → TimKiemToanCucDAL (truy vấn tham số, bỏ dấu tiếng Việt, TOP 5 mỗi nhóm).
    /// Ô "Tìm mục trong menu…" ở thanh bên (txtSearch) giữ nguyên chức năng lọc menu.
    /// </summary>
    public partial class FrmMain
    {
        private const int OTimRong = 340;
        private const int OTimCao = 38;
        private const int PopupRong = 460;
        private const int DoTreGoMs = 300;

        private static readonly Color OTimNen = Color.FromArgb(243, 244, 246);
        private static readonly Color OTimVien = Color.FromArgb(229, 231, 235);
        private static readonly Color OTimVienFocus = Color.FromArgb(99, 102, 241);

        private VnaiPanel pnlTimToanCuc;
        private TextBox txtTimToanCuc;
        private Label lblXoaTimToanCuc;
        private KetQuaTimKiemPopup popupTim;
        private System.Windows.Forms.Timer tmrTim;
        private readonly TimKiemToanCucBUS timBus = new TimKiemToanCucBUS();
        private int soThuTuTim;            // tăng mỗi lần tìm / đóng hộp: bỏ qua kết quả của lần tìm đã cũ
        private bool dangDatTextTim;       // true: đang gán Text bằng code, không kích hoạt tìm kiếm
        private LocBamNgoaiHopTim locBamNgoai;

        // ════════════════════════════════════════════════════════════
        //  KHỞI TẠO GIAO DIỆN
        // ════════════════════════════════════════════════════════════
        private void KhoiTaoTimKiemToanCuc()
        {
            pnlTimToanCuc = new VnaiPanel
            {
                Name = "pnlTimToanCuc",
                Size = new Size(OTimRong, OTimCao),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White,
                CornerRadius = 10,
                RoundFillColor = OTimNen,
                RoundBorderColor = OTimVien
            };
            // Nằm ngay bên trái nhãn người dùng (lblTopUser), căn giữa theo chiều cao thanh tiêu đề
            pnlTimToanCuc.Location = new Point(
                lblTopUser.Left - 12 - OTimRong,
                Math.Max(4, (pnlTop.Height - OTimCao) / 2));

            Label lblIcon = new Label
            {
                Name = "lblIconTimToanCuc",
                Text = "\U0001F50D",
                Font = new Font("Segoe UI Emoji", 10F),
                ForeColor = Color.FromArgb(107, 114, 128),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(30, OTimCao),
                Location = new Point(8, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.IBeam
            };

            txtTimToanCuc = new TextBox
            {
                Name = "txtTimToanCuc",
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10F),
                BackColor = OTimNen,
                ForeColor = Color.FromArgb(15, 23, 42),
                MaxLength = 100,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Width = OTimRong - 38 - 34
            };
            txtTimToanCuc.Location = new Point(38, Math.Max(0, (OTimCao - txtTimToanCuc.Height) / 2));

            lblXoaTimToanCuc = new Label
            {
                Name = "lblXoaTimToanCuc",
                Text = "\u00D7",
                Font = new Font("Segoe UI", 13F),
                ForeColor = Color.FromArgb(107, 114, 128),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(28, OTimCao),
                Location = new Point(OTimRong - 32, 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Visible = false
            };

            pnlTimToanCuc.Controls.Add(lblIcon);
            pnlTimToanCuc.Controls.Add(txtTimToanCuc);
            pnlTimToanCuc.Controls.Add(lblXoaTimToanCuc);
            pnlTop.Controls.Add(pnlTimToanCuc);

            tmrTim = new System.Windows.Forms.Timer { Interval = DoTreGoMs };
            tmrTim.Tick += TmrTim_Tick;

            // Chữ gợi ý (placeholder), cùng cách với ô tìm menu
            txtTimToanCuc.HandleCreated += delegate
            {
                SendMessage(txtTimToanCuc.Handle, EM_SETCUEBANNER, (IntPtr)1, "Tìm kiếm toàn hệ thống…  (Ctrl+K)");
            };

            lblIcon.Click += delegate { txtTimToanCuc.Focus(); };
            lblXoaTimToanCuc.Click += delegate
            {
                DatTextTimToanCuc(string.Empty);
                AnPopupTim();
                txtTimToanCuc.Focus();
            };

            txtTimToanCuc.TextChanged += TxtTimToanCuc_TextChanged;
            txtTimToanCuc.KeyDown += TxtTimToanCuc_KeyDown;
            txtTimToanCuc.Enter += delegate { DoVienOTim(true); };
            txtTimToanCuc.Leave += delegate { DoVienOTim(false); AnPopupTim(); };

            // Thu hẹp tiêu đề trang khi cửa sổ nhỏ để không đè lên ô tìm kiếm
            pnlTop.SizeChanged += delegate { CanChinhTieuDeTheoOTim(); };
            CanChinhTieuDeTheoOTim();

            // Đóng hộp kết quả khi cửa sổ bị ẩn / di chuyển / mất kích hoạt / đóng
            this.Deactivate += delegate { AnPopupTim(); };
            this.LocationChanged += delegate { AnPopupTim(); };
            this.SizeChanged += delegate { AnPopupTim(); };
            this.VisibleChanged += delegate { if (!this.Visible) AnPopupTim(); };
            this.FormClosed += delegate
            {
                AnPopupTim();
                if (tmrTim != null) tmrTim.Dispose();
                if (popupTim != null) popupTim.Dispose();
            };
        }

        /// <summary>Gọi mỗi lần nạp lại giao diện (đăng nhập mới): xóa từ khóa và đóng hộp kết quả của phiên trước.</summary>
        private void DatLaiTimKiemToanCuc()
        {
            if (txtTimToanCuc == null) return;
            AnPopupTim();
            DatTextTimToanCuc(string.Empty);
        }

        private void CanChinhTieuDeTheoOTim()
        {
            // Phần bề ngang dành cho nhãn người dùng + ô tìm kiếm ở bên phải; phần còn lại thuộc về tiêu đề trang
            int cho = pnlTop.ClientSize.Width - lblPageTitle.Left - (30 + lblTopUser.Width + 12 + OTimRong + 16);
            int rong = Math.Max(120, Math.Min(575, cho));
            lblPageTitle.Width = rong;
            lblPageSub.Width = rong;
        }

        private void DoVienOTim(bool dangFocus)
        {
            if (pnlTimToanCuc == null) return;
            pnlTimToanCuc.RoundFillColor = dangFocus ? Color.White : OTimNen;
            pnlTimToanCuc.RoundBorderColor = dangFocus ? OTimVienFocus : OTimVien;
            txtTimToanCuc.BackColor = dangFocus ? Color.White : OTimNen;
        }

        private void DatTextTimToanCuc(string s)
        {
            dangDatTextTim = true;
            try
            {
                txtTimToanCuc.Text = s ?? string.Empty;
                lblXoaTimToanCuc.Visible = txtTimToanCuc.Text.Length > 0;
            }
            finally
            {
                dangDatTextTim = false;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PHÍM TẮT / NHẬP LIỆU
        // ════════════════════════════════════════════════════════════
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.K) && txtTimToanCuc != null && this.Visible)
            {
                txtTimToanCuc.Focus();
                txtTimToanCuc.SelectAll();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void TxtTimToanCuc_TextChanged(object sender, EventArgs e)
        {
            if (dangDatTextTim) return;

            lblXoaTimToanCuc.Visible = txtTimToanCuc.Text.Length > 0;

            // Debounce: chờ người dùng ngừng gõ rồi mới truy vấn
            tmrTim.Stop();
            if (txtTimToanCuc.Text.Trim().Length == 0)
            {
                AnPopupTim();
                return;
            }
            tmrTim.Start();
        }

        private void TxtTimToanCuc_KeyDown(object sender, KeyEventArgs e)
        {
            bool hopDangHien = popupTim != null && popupTim.Visible;

            switch (e.KeyCode)
            {
                case Keys.Down:
                case Keys.Up:
                case Keys.PageDown:
                case Keys.PageUp:
                    if (hopDangHien)
                        popupTim.XuLyPhim(e.KeyCode);
                    else if (e.KeyCode == Keys.Down && txtTimToanCuc.Text.Trim().Length > 0)
                        ChayTimKiemNgay();   // mở lại hộp kết quả
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Enter:
                    if (hopDangHien)
                        popupTim.XuLyPhim(Keys.Enter);
                    else if (txtTimToanCuc.Text.Trim().Length > 0)
                        ChayTimKiemNgay();
                    e.Handled = true;
                    e.SuppressKeyPress = true;   // tránh tiếng bíp của TextBox một dòng
                    break;

                case Keys.Escape:
                    if (hopDangHien) AnPopupTim();
                    else DatTextTimToanCuc(string.Empty);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TRUY VẤN (chạy nền để giao diện không bị đứng)
        // ════════════════════════════════════════════════════════════
        private void TmrTim_Tick(object sender, EventArgs e)
        {
            tmrTim.Stop();
            ChayTimKiemNgay();
        }

        private void ChayTimKiemNgay()
        {
            tmrTim.Stop();

            string tk = txtTimToanCuc.Text.Trim();
            if (tk.Length == 0)
            {
                AnPopupTim();
                return;
            }

            KhoiTaoPopupTim();

            if (tk.Length < TimKiemToanCucBUS.DoDaiToiThieu)
            {
                soThuTuTim++;
                popupTim.HienThongBao("Nhập ít nhất " + TimKiemToanCucBUS.DoDaiToiThieu + " ký tự để tìm kiếm.");
                HienPopupTim();
                return;
            }

            int so = ++soThuTuTim;
            string vaiTro = VaiTroTimKiem();

            // Đang có kết quả cũ trên màn hình thì giữ nguyên, tránh nhấp nháy giữa các lần gõ
            if (!popupTim.Visible)
            {
                popupTim.HienThongBao("Đang tìm “" + tk + "”…");
                HienPopupTim();
            }

            Task.Run(() =>
            {
                string loi = null;
                List<NhomKetQuaTimKiemDTO> ds = null;
                try
                {
                    ds = timBus.TimKiem(tk, vaiTro, out loi);
                }
                catch (Exception ex)
                {
                    loi = ex.Message;
                }
                return Tuple.Create(ds, loi);
            }).ContinueWith(t =>
            {
                try
                {
                    if (this.IsDisposed || !this.IsHandleCreated) return;
                    Tuple<List<NhomKetQuaTimKiemDTO>, string> kq = t.Result;
                    this.BeginInvoke(new Action(() => HienKetQuaTim(so, kq.Item1, kq.Item2)));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("[TimKiemToanCuc] " + ex.Message);
                }
            });
        }

        private string VaiTroTimKiem()
        {
            return (Session.KyHieuVaiTro ?? (currentUser != null ? currentUser.KyHieuVaiTro : null) ?? string.Empty)
                .Trim().ToUpperInvariant();
        }

        private void HienKetQuaTim(int soThuTu, List<NhomKetQuaTimKiemDTO> ds, string loi)
        {
            // Bỏ qua kết quả của lần tìm đã cũ, hoặc khi hộp đã bị đóng
            if (soThuTu != soThuTuTim || this.IsDisposed) return;
            if (popupTim == null) return;

            popupTim.HienKetQua(ds, loi);
            HienPopupTim();
        }

        // ════════════════════════════════════════════════════════════
        //  HỘP KẾT QUẢ
        // ════════════════════════════════════════════════════════════
        private void KhoiTaoPopupTim()
        {
            if (popupTim != null) return;
            popupTim = new KetQuaTimKiemPopup();
            popupTim.ChonKetQua += MoKetQuaTimKiem;
        }

        private void HienPopupTim()
        {
            KhoiTaoPopupTim();

            popupTim.Width = PopupRong;
            Point goc = pnlTimToanCuc.PointToScreen(new Point(pnlTimToanCuc.Width - PopupRong, pnlTimToanCuc.Height + 4));
            Rectangle vung = Screen.FromControl(this).WorkingArea;
            if (goc.X < vung.Left + 4) goc.X = vung.Left + 4;
            if (goc.X + PopupRong > vung.Right - 4) goc.X = vung.Right - 4 - PopupRong;
            popupTim.Location = goc;

            if (!popupTim.Visible)
            {
                popupTim.Show(this);
                if (locBamNgoai == null)
                {
                    locBamNgoai = new LocBamNgoaiHopTim(this);
                    Application.AddMessageFilter(locBamNgoai);
                }
            }
        }

        private void AnPopupTim()
        {
            soThuTuTim++;   // kết quả đang chờ (nếu có) sẽ bị bỏ qua
            if (tmrTim != null) tmrTim.Stop();

            if (locBamNgoai != null)
            {
                Application.RemoveMessageFilter(locBamNgoai);
                locBamNgoai = null;
            }
            if (popupTim != null && popupTim.Visible) popupTim.Hide();
        }

        /// <summary>true nếu control c nằm trong ô tìm kiếm hoặc trong hộp kết quả (bấm vào đó không đóng hộp).</summary>
        private bool ThuocVungTimKiem(Control c)
        {
            if (c == null) return false;
            if (pnlTimToanCuc != null && (c == pnlTimToanCuc || pnlTimToanCuc.Contains(c))) return true;
            if (popupTim != null && !popupTim.IsDisposed && (c == popupTim || popupTim.Contains(c))) return true;
            return false;
        }

        /// <summary>Bắt mọi lần bấm chuột trong ứng dụng; bấm ra ngoài ô tìm kiếm và hộp kết quả thì đóng hộp.</summary>
        private sealed class LocBamNgoaiHopTim : IMessageFilter
        {
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_RBUTTONDOWN = 0x0204;
            private const int WM_MBUTTONDOWN = 0x0207;
            private const int WM_NCLBUTTONDOWN = 0x00A1;

            private readonly FrmMain frm;

            public LocBamNgoaiHopTim(FrmMain f) { frm = f; }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MBUTTONDOWN || m.Msg == WM_NCLBUTTONDOWN)
                {
                    Control c = Control.FromHandle(m.HWnd);
                    if (!frm.ThuocVungTimKiem(c))
                        frm.BeginInvoke(new Action(frm.AnPopupTim));   // đóng sau khi thông điệp bấm chuột được xử lý xong
                }
                return false;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  CHỌN KẾT QUẢ → MỞ MÀN HÌNH VÀ LỌC SẴN
        // ════════════════════════════════════════════════════════════
        private void MoKetQuaTimKiem(NhomKetQuaTimKiemDTO nhom, KetQuaTimKiemDTO kq)
        {
            // Dòng "Xem tất cả": lọc theo chính từ khóa đã gõ; kết quả cụ thể: lọc theo mã / tên của đối tượng
            string loc = kq != null && !string.IsNullOrEmpty(kq.TuKhoaLoc)
                ? kq.TuKhoaLoc
                : txtTimToanCuc.Text.Trim();

            VnaiMenuItem muc = menuItems.FirstOrDefault(m =>
                !m.IsDialog && string.Equals(m.Key, nhom.KeyForm, StringComparison.OrdinalIgnoreCase));

            AnPopupTim();

            if (muc == null)
            {
                MessageBox.Show("Không tìm thấy màn hình \"" + nhom.Ten + "\" trong menu của vai trò hiện tại.",
                    "Tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DatTextTimToanCuc(string.Empty);
            Navigate(muc);

            // Điền từ khóa vào ô tìm kiếm của màn hình đích. Làm sau khi trang nạp xong (hàng đợi giao diện)
            // để không bị các sự kiện Load / Shown của trang đó xóa mất.
            Form trang = trangHienTai;
            this.BeginInvoke(new Action(() =>
            {
                if (trang == null || trang.IsDisposed || !ReferenceEquals(trang, trangHienTai)) return;

                TextBox o = trang.Controls.Find("txtTimKiem", true).OfType<TextBox>().FirstOrDefault();
                if (o != null)
                {
                    o.Text = loc;
                    o.SelectionStart = o.Text.Length;
                }
            }));
        }
    }
}
