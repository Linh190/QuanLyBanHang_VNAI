using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// Giao diện Tra cứu sản phẩm và gói giá (frmTraCuuSanPham): giao diện tìm kiếm riêng, chỉ xem, dùng chung cho
    /// Khách hàng và Nhân viên kinh doanh.
    ///   - Tiêu chí tìm: từ khóa (tên sản phẩm; nhân viên tìm được cả mã), nhóm giải pháp, loại sản phẩm, khoảng giá.
    ///   - Chọn một sản phẩm để xem mô tả, thuế suất và các gói giá đang áp dụng.
    ///   - Khách hàng không thấy mã sản phẩm và hạn mức giảm giá tối đa (thông tin nội bộ); nhân viên thấy đủ.
    /// Dữ liệu tải ở luồng nền; truy vấn xem TraCuuSanPhamDAL, nghiệp vụ xem TraCuuSanPhamBUS.
    /// Giao diện được dựng bằng code (không có file Designer).
    /// </summary>
    public class FrmTraCuuSanPham : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color VienNhat = Color.FromArgb(229, 231, 235);
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string TatCaMucGia = "Tất cả mức giá";

        private readonly TraCuuSanPhamBUS bus = new TraCuuSanPhamBUS();
        private readonly bool noiBo;

        private Label lblPhuDe;
        private Label lblSoKetQua;
        private Label lblKhongKetQua;
        private Label lblTenSp;
        private Label lblMoTa;
        private Label lblThongTin;
        private TextBox txtTuKhoa;
        private ComboBox cboNhom;
        private ComboBox cboLoai;
        private ComboBox cboKhoangGia;
        private NumericUpDown nudGiaTu;
        private NumericUpDown nudGiaDen;
        private Button btnTim;
        private Button btnXoaLoc;
        private DataGridView dgvSanPham;
        private DataGridView dgvGoiGia;

        private KetQuaTraCuuSanPham ketQua;
        private bool dangTai;
        private System.Windows.Forms.Timer tmrGoTu;     // chờ người dùng ngừng gõ rồi mới tìm
        private bool canTimLai;     // người dùng đổi bộ lọc khi đang tải: tìm lại ngay sau khi xong
        private bool dangNap;       // đang đổ dữ liệu vào ô lọc: bỏ qua sự kiện đổi lựa chọn

        /// <summary>Một mục của ô chọn; Ma = null nghĩa là "Tất cả".</summary>
        private sealed class MucChon
        {
            public readonly object Ma;
            public readonly string Ten;
            public MucChon(object ma, string ten) { Ma = ma; Ten = ten; }
            public override string ToString() { return Ten; }
        }

        public FrmTraCuuSanPham()
        {
            noiBo = bus.CoThongTinNoiBo;
            KhoiTaoGiaoDien();
        }

        // ════════════════════════════════════════════════════════════
        //  DỰNG GIAO DIỆN
        // ════════════════════════════════════════════════════════════
        private void KhoiTaoGiaoDien()
        {
            Text = "Tra cứu sản phẩm và gói giá";
            BackColor = Color.FromArgb(243, 244, 248);
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(24, 20, 24, 20);
            ClientSize = new Size(1200, 720);

            // ── tiêu đề ──
            Panel pnlTieuDe = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = BackColor };
            Label lblTieuDe = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 17F),
                ForeColor = Ink,
                Location = new Point(-2, 0),
                Text = "Tra cứu sản phẩm và gói giá"
            };
            lblPhuDe = new Label
            {
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Slate,
                Location = new Point(0, 34),
                Size = new Size(1100, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Text = "Nhập từ khóa hoặc chọn điều kiện để tìm sản phẩm đang kinh doanh."
            };
            pnlTieuDe.Controls.Add(lblPhuDe);
            pnlTieuDe.Controls.Add(lblTieuDe);

            // ── khung điều kiện tìm ──
            VnaiPanel pnlLoc = TaoKhung();
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Height = 122;
            pnlLoc.BackColor = BackColor;

            txtTuKhoa = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(16, 28), Size = new Size(300, 25) };
            txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
            // Tên "txtTimKiem": FrmMain.MoKetQuaTimKiem tìm ô này để điền sẵn từ khóa khi mở form từ ô tìm kiếm toàn cục
            txtTuKhoa.Name = "txtTimKiem";
            txtTuKhoa.TextChanged += txtTuKhoa_TextChanged;
            tmrGoTu = new System.Windows.Forms.Timer { Interval = 300 };
            tmrGoTu.Tick += delegate
            {
                tmrGoTu.Stop();
                if (!IsDisposed) TimKiem();
            };

            cboNhom = TaoCombo(326, 28, 230);
            cboNhom.SelectedIndexChanged += BoLocDoi;

            cboLoai = TaoCombo(566, 28, 200);
            cboLoai.Items.Add(new MucChon(null, "Tất cả loại"));
            cboLoai.Items.Add(new MucChon("GIAI_PHAP", "Phần mềm giải pháp"));
            cboLoai.Items.Add(new MucChon("CREDIT_AI", "Gói Credit AI"));
            cboLoai.Items.Add(new MucChon("DICH_VU", "Dịch vụ"));
            cboLoai.SelectedIndex = 0;
            cboLoai.SelectedIndexChanged += BoLocDoi;

            cboKhoangGia = TaoCombo(776, 28, 210);
            cboKhoangGia.Items.Add(TatCaMucGia);
            cboKhoangGia.Items.Add("Dưới 10 triệu");
            cboKhoangGia.Items.Add("Từ 10 đến 20 triệu");
            cboKhoangGia.Items.Add("Trên 20 triệu");
            cboKhoangGia.Items.Add("Tự nhập khoảng giá");
            cboKhoangGia.SelectedIndex = 0;
            cboKhoangGia.SelectedIndexChanged += cboKhoangGia_SelectedIndexChanged;

            nudGiaTu = TaoSoTien(16, 81, 140);
            nudGiaDen = TaoSoTien(166, 81, 140);

            btnTim = TaoNut("Tìm", 326, 79, 110, true);
            btnTim.Click += delegate { TimKiem(); };
            btnXoaLoc = TaoNut("Xóa điều kiện", 446, 79, 130, false);
            btnXoaLoc.Click += btnXoaLoc_Click;

            lblSoKetQua = new Label
            {
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Slate,
                Location = new Point(596, 86),
                Size = new Size(390, 22),
                Text = string.Empty
            };

            pnlLoc.Controls.Add(txtTuKhoa);
            pnlLoc.Controls.Add(NhanLoc(noiBo ? "Tên hoặc mã sản phẩm" : "Tên sản phẩm", 16, 9, 300));
            pnlLoc.Controls.Add(cboNhom);
            pnlLoc.Controls.Add(NhanLoc("Nhóm giải pháp", 326, 9, 230));
            pnlLoc.Controls.Add(cboLoai);
            pnlLoc.Controls.Add(NhanLoc("Loại sản phẩm", 566, 9, 200));
            pnlLoc.Controls.Add(cboKhoangGia);
            pnlLoc.Controls.Add(NhanLoc("Mức giá", 776, 9, 210));
            pnlLoc.Controls.Add(nudGiaTu);
            pnlLoc.Controls.Add(NhanLoc("Giá từ (đ)", 16, 62, 140));
            pnlLoc.Controls.Add(nudGiaDen);
            pnlLoc.Controls.Add(NhanLoc("Giá đến (đ)", 166, 62, 140));
            pnlLoc.Controls.Add(btnTim);
            pnlLoc.Controls.Add(btnXoaLoc);
            pnlLoc.Controls.Add(lblSoKetQua);
            CapNhatOGia();

            // ── nội dung: danh sách (trái) | chi tiết (phải) ──
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = BackColor,
                Padding = new Padding(0, 12, 0, 0)
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // khung danh sách
            VnaiPanel khungDs = TaoKhung();
            khungDs.Dock = DockStyle.Fill;
            khungDs.Margin = new Padding(0, 0, 12, 0);

            dgvSanPham = TaoLuoi();
            dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
            ThemCot(dgvSanPham, "MASPNOIBO", "Mã SP", 12F, null, false, noiBo);
            ThemCot(dgvSanPham, "TENSP", "Tên sản phẩm", 34F, null, false, true);
            ThemCot(dgvSanPham, "NHOM", "Nhóm giải pháp", 22F, null, false, true);
            ThemCot(dgvSanPham, "LOAI_TEN", "Loại", 18F, null, false, true);
            ThemCot(dgvSanPham, "GIA", "Giá (đ)", 28F, null, true, true);

            lblKhongKetQua = new Label
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Slate,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Không có sản phẩm phù hợp với điều kiện tìm.",
                Visible = false
            };
            Label lblTieuDeDs = TaoTieuDeKhung("Danh sách sản phẩm");

            khungDs.Controls.Add(lblKhongKetQua);
            khungDs.Controls.Add(dgvSanPham);
            khungDs.Controls.Add(lblTieuDeDs);

            // khung chi tiết
            VnaiPanel khungCt = TaoKhung();
            khungCt.Dock = DockStyle.Fill;
            khungCt.Margin = new Padding(0);

            dgvGoiGia = TaoLuoi();
            ThemCot(dgvGoiGia, "TENGOI", "Tên gói", 30F, null, false, true);
            ThemCot(dgvGoiGia, "SOHOCSINHTOIDA", "Học sinh tối đa", 14F, "N0", true, true);
            ThemCot(dgvGoiGia, "SOGIAOVIENTOIDA", "Giáo viên tối đa", 14F, "N0", true, true);
            ThemCot(dgvGoiGia, "THOIHANTHANG", "Thời hạn (tháng)", 13F, "N0", true, true);
            ThemCot(dgvGoiGia, "SOCREDIT", "Số Credit", 12F, "N0", true, true);
            ThemCot(dgvGoiGia, "DONGIA", "Đơn giá (đ)", 20F, "N0", true, true);
            ThemCot(dgvGoiGia, "HANMUCGIAMGIA", "Giảm tối đa", 12F, "0.##'%'", true, noiBo);

            Label lblTieuDeGoi = TaoTieuDeKhung("Các gói giá đang áp dụng");
            lblTieuDeGoi.Font = new Font("Segoe UI Semibold", 10F);
            lblTieuDeGoi.Height = 38;
            lblTieuDeGoi.Padding = new Padding(18, 8, 0, 0);

            lblThongTin = new Label
            {
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 78,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(51, 65, 85),
                Padding = new Padding(18, 4, 18, 0),
                Text = string.Empty
            };
            lblMoTa = new Label
            {
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 74,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Slate,
                Padding = new Padding(18, 0, 18, 0),
                Text = string.Empty
            };
            lblTenSp = TaoTieuDeKhung("Chọn một sản phẩm để xem chi tiết");
            lblTenSp.AutoEllipsis = true;

            khungCt.Controls.Add(dgvGoiGia);
            khungCt.Controls.Add(lblTieuDeGoi);
            khungCt.Controls.Add(lblThongTin);
            khungCt.Controls.Add(lblMoTa);
            khungCt.Controls.Add(lblTenSp);

            tlp.Controls.Add(khungDs, 0, 0);
            tlp.Controls.Add(khungCt, 1, 0);

            // thứ tự Add: control Fill trước, các control Top theo thứ tự từ dưới lên trên
            Controls.Add(tlp);
            Controls.Add(pnlLoc);
            Controls.Add(pnlTieuDe);
        }

        private static VnaiPanel TaoKhung()
        {
            return new VnaiPanel
            {
                BackColor = Color.FromArgb(243, 244, 248),
                CornerRadius = 12,
                RoundFillColor = Color.White,
                RoundBorderColor = VienNhat,
                Padding = new Padding(1)
            };
        }

        private static Label TaoTieuDeKhung(string text)
        {
            return new Label
            {
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 44,
                Font = new Font("Segoe UI Semibold", 11F),
                ForeColor = Ink,
                Padding = new Padding(18, 14, 0, 0),
                Text = text
            };
        }

        private static Label NhanLoc(string text, int x, int y, int w)
        {
            return new Label
            {
                BackColor = Color.White,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Slate,
                Location = new Point(x, y),
                Size = new Size(w, 16),
                Text = text
            };
        }

        private static ComboBox TaoCombo(int x, int y, int w)
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(x, y),
                Size = new Size(w, 25)
            };
        }

        private static NumericUpDown TaoSoTien(int x, int y, int w)
        {
            return new NumericUpDown
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(x, y),
                Size = new Size(w, 25),
                Minimum = 0,
                Maximum = 100000000000M,
                Increment = 1000000M,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };
        }

        private static Button TaoNut(string text, int x, int y, int w, bool chinh)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 32),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F),
                UseVisualStyleBackColor = false
            };
            if (chinh)
            {
                b.BackColor = Color.FromArgb(79, 70, 229);
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            }
            else
            {
                b.BackColor = Color.White;
                b.ForeColor = Ink;
                b.FlatAppearance.BorderColor = VienNhat;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 242, 255);
            }
            return b;
        }

        private static DataGridView TaoLuoi()
        {
            DataGridView g = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                Dock = DockStyle.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(241, 245, 249),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ScrollBars = ScrollBars.Both
            };
            g.RowTemplate.Height = 32;

            DataGridViewCellStyle dau = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(248, 250, 252),
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = Color.FromArgb(71, 85, 105),
                WrapMode = DataGridViewTriState.True
            };
            g.ColumnHeadersDefaultCellStyle = dau;

            DataGridViewCellStyle o = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(238, 242, 255),
                SelectionForeColor = Color.FromArgb(30, 41, 59),
                WrapMode = DataGridViewTriState.False
            };
            g.DefaultCellStyle = o;
            return g;
        }

        private static void ThemCot(DataGridView g, string ten, string tieuDe, float trongSo, string dinhDang, bool canPhai, bool hienThi)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn
            {
                Name = ten,
                DataPropertyName = ten,
                HeaderText = tieuDe,
                FillWeight = trongSo,
                MinimumWidth = 70,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic,
                Visible = hienThi
            };
            c.DefaultCellStyle.FormatProvider = ViVN;
            c.DefaultCellStyle.NullValue = "—";
            if (!string.IsNullOrEmpty(dinhDang)) c.DefaultCellStyle.Format = dinhDang;
            if (canPhai)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.DefaultCellStyle.Padding = new Padding(0, 0, 8, 0);
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.HeaderCell.Style.Padding = new Padding(0, 0, 8, 0);
            }
            g.Columns.Add(c);
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN
        // ════════════════════════════════════════════════════════════
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = "Đang tải danh mục…";
            try
            {
                DataTable nhom = await Task.Run(() => bus.LayNhom());
                if (IsDisposed) return;

                dangNap = true;
                cboNhom.Items.Clear();
                cboNhom.Items.Add(new MucChon(null, "Tất cả nhóm giải pháp"));
                foreach (DataRow r in nhom.Rows)
                    cboNhom.Items.Add(new MucChon(Convert.ToInt32(r["MANHOM"]), Convert.ToString(r["TENGIAIPHAP"])));
                cboNhom.SelectedIndex = 0;
                dangNap = false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTraCuuSanPham] " + ex);
                dangNap = false;
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được danh mục: " + Ngan(ex);
                }
                return;
            }

            TimKiem();
        }

        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            tmrGoTu.Stop();
            TimKiem();
        }

        private void txtTuKhoa_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            tmrGoTu.Stop();
            tmrGoTu.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && tmrGoTu != null) tmrGoTu.Dispose();
            base.Dispose(disposing);
        }

        private void BoLocDoi(object sender, EventArgs e)
        {
            if (dangNap) return;
            TimKiem();
        }

        private void cboKhoangGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            CapNhatOGia();
            // "Tự nhập": chờ người dùng nhập xong rồi bấm Tìm; các mức có sẵn thì tìm ngay
            if (cboKhoangGia.SelectedIndex != 4) TimKiem();
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            dangNap = true;
            txtTuKhoa.Text = string.Empty;
            if (cboNhom.Items.Count > 0) cboNhom.SelectedIndex = 0;
            cboLoai.SelectedIndex = 0;
            cboKhoangGia.SelectedIndex = 0;
            CapNhatOGia();
            dangNap = false;
            TimKiem();
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            HienChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  KHOẢNG GIÁ
        // ════════════════════════════════════════════════════════════
        /// <summary>Đặt hai ô giá theo mức đã chọn; chỉ "Tự nhập khoảng giá" cho phép sửa.</summary>
        private void CapNhatOGia()
        {
            int i = cboKhoangGia.SelectedIndex;
            nudGiaTu.Enabled = nudGiaDen.Enabled = i == 4;
            switch (i)
            {
                case 1: nudGiaTu.Value = 0; nudGiaDen.Value = 9999999; break;
                case 2: nudGiaTu.Value = 10000000; nudGiaDen.Value = 20000000; break;
                case 3: nudGiaTu.Value = 20000001; nudGiaDen.Value = 0; break;
                case 4: break;
                default: nudGiaTu.Value = 0; nudGiaDen.Value = 0; break;
            }
        }

        /// <summary>Giá trị 0 nghĩa là không giới hạn phía đó.</summary>
        private void LayKhoangGia(out decimal? giaTu, out decimal? giaDen)
        {
            giaTu = nudGiaTu.Value > 0m ? nudGiaTu.Value : (decimal?)null;
            giaDen = nudGiaDen.Value > 0m ? nudGiaDen.Value : (decimal?)null;
        }

        // ════════════════════════════════════════════════════════════
        //  TÌM KIẾM & HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        private async void TimKiem()
        {
            if (dangTai)
            {
                canTimLai = true;
                return;
            }

            string tuKhoa = txtTuKhoa.Text;
            MucChon nhom = cboNhom.SelectedItem as MucChon;
            MucChon loai = cboLoai.SelectedItem as MucChon;
            int? maNhom = nhom == null || nhom.Ma == null ? (int?)null : (int)nhom.Ma;
            string maLoai = loai == null ? null : loai.Ma as string;
            decimal? giaTu;
            decimal? giaDen;
            LayKhoangGia(out giaTu, out giaDen);

            dangTai = true;
            btnTim.Enabled = false;
            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = "Đang tìm…";

            try
            {
                KetQuaTraCuuSanPham kq = await Task.Run(() => bus.TimKiem(tuKhoa, maNhom, maLoai, giaTu, giaDen));
                if (IsDisposed) return;

                ketQua = kq;
                HienDanhSach(kq);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Giá mỗi sản phẩm là khoảng giá của các gói đang áp dụng; chọn một sản phẩm để xem từng gói.";
            }
            catch (ArgumentException ex)
            {
                // điều kiện tìm sai: giữ nguyên kết quả đang xem, báo lỗi ở dòng phụ đề
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = ex.Message;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTraCuuSanPham] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tra cứu được: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed)
                {
                    btnTim.Enabled = true;
                    if (canTimLai)
                    {
                        canTimLai = false;
                        TimKiem();
                    }
                }
            }
        }

        private void HienDanhSach(KetQuaTraCuuSanPham kq)
        {
            int soDong = kq.SanPham.Rows.Count;
            lblSoKetQua.Text = soDong == 0 ? string.Empty : "Tìm thấy " + soDong.ToString("N0", ViVN) + " sản phẩm";

            dgvSanPham.DataSource = kq.SanPham;
            dgvSanPham.Visible = soDong > 0;
            lblKhongKetQua.Visible = soDong == 0;

            if (soDong > 0)
            {
                dgvSanPham.ClearSelection();
                dgvSanPham.Rows[0].Selected = true;
                dgvSanPham.CurrentCell = dgvSanPham.Rows[0].Cells[dgvSanPham.Columns["TENSP"].Index];
            }
            HienChiTiet();
        }

        private void HienChiTiet()
        {
            DataRowView dr = dgvSanPham.CurrentRow == null ? null : dgvSanPham.CurrentRow.DataBoundItem as DataRowView;
            if (dr == null || ketQua == null)
            {
                lblTenSp.Text = "Chọn một sản phẩm để xem chi tiết";
                lblThongTin.Text = string.Empty;
                lblMoTa.Text = string.Empty;
                dgvGoiGia.DataSource = null;
                return;
            }

            lblTenSp.Text = Convert.ToString(dr["TENSP"]);

            string dvt = dr["DONVITINH"] == DBNull.Value ? "—" : Convert.ToString(dr["DONVITINH"]);
            string thue = Convert.ToDecimal(dr["THUESUAT"]).ToString("0.##", ViVN) + "%";
            string thongTin = "Nhóm giải pháp: " + Convert.ToString(dr["NHOM"]) + Environment.NewLine +
                              "Loại: " + Convert.ToString(dr["LOAI_TEN"]) + "   ·   Đơn vị tính: " + dvt + Environment.NewLine +
                              "Giá: " + Convert.ToString(dr["GIA"]) + "   ·   Thuế suất: " + thue;
            if (noiBo) thongTin = "Mã sản phẩm: " + Convert.ToString(dr["MASPNOIBO"]) + Environment.NewLine + thongTin;
            lblThongTin.Text = thongTin;
            lblThongTin.Height = noiBo ? 78 : 60;

            lblMoTa.Text = dr["MOTA"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(dr["MOTA"]))
                ? "Chưa có mô tả."
                : Convert.ToString(dr["MOTA"]);

            DataView goi = new DataView(ketQua.GoiGia);
            goi.RowFilter = "MASP = " + Convert.ToInt32(dr["MASP"]).ToString(CultureInfo.InvariantCulture);
            dgvGoiGia.DataSource = goi;
            dgvGoiGia.ClearSelection();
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
