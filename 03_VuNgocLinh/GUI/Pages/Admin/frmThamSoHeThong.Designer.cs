namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    partial class FrmThamSoHeThong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle stTieuDe = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stO = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.khoangTren = new System.Windows.Forms.Panel();
            this.khungSaiMK = new _02_VuNgocLinh.VnaiPanel();
            this.btnMacDinhSaiMK = new System.Windows.Forms.Button();
            this.lblThongTinSaiMK = new System.Windows.Forms.Label();
            this.lblDonViSaiMK = new System.Windows.Forms.Label();
            this.nudSaiMK = new System.Windows.Forms.NumericUpDown();
            this.lblNhanSaiMK = new System.Windows.Forms.Label();
            this.lblMoTaSaiMK = new System.Windows.Forms.Label();
            this.lblTieuDeSaiMK = new System.Windows.Forms.Label();
            this.khoangGiua1 = new System.Windows.Forms.Panel();
            this.khungHopDong = new _02_VuNgocLinh.VnaiPanel();
            this.btnMacDinhHopDong = new System.Windows.Forms.Button();
            this.lblThongTinHopDong = new System.Windows.Forms.Label();
            this.lblDonViHopDong = new System.Windows.Forms.Label();
            this.nudHopDong = new System.Windows.Forms.NumericUpDown();
            this.lblNhanHopDong = new System.Windows.Forms.Label();
            this.lblMoTaHopDong = new System.Windows.Forms.Label();
            this.lblTieuDeHopDong = new System.Windows.Forms.Label();
            this.khoangGiua2 = new System.Windows.Forms.Panel();
            this.khungBang = new _02_VuNgocLinh.VnaiPanel();
            this.dgvThamSo = new System.Windows.Forms.DataGridView();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaTri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuDeBang = new System.Windows.Forms.Label();
            this.pnlTieuDe.SuspendLayout();
            this.khungSaiMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSaiMK)).BeginInit();
            this.khungHopDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHopDong)).BeginInit();
            this.khungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThamSo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.pnlTieuDe.Controls.Add(this.btnLuu);
            this.pnlTieuDe.Controls.Add(this.btnLamMoi);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1440, 72);
            this.pnlTieuDe.TabIndex = 0;
            //
            // btnLuu
            //
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(165, 180, 252);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(55, 48, 163);
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(1264, 14);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(176, 45);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "✓  Lưu thay đổi";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnLamMoi.Location = new System.Drawing.Point(1102, 14);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(148, 45);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "⟳  Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // lblPhuDe
            //
            this.lblPhuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(2, 42);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1084, 24);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Các tham số vận hành chung của hệ thống. Thay đổi được ghi vào nhật ký hệ thống.";
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 4);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(240, 38);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tham số hệ thống";
            //
            // khoangTren
            //
            this.khoangTren.BackColor = System.Drawing.Color.Transparent;
            this.khoangTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.khoangTren.Name = "khoangTren";
            this.khoangTren.Size = new System.Drawing.Size(1440, 12);
            this.khoangTren.TabIndex = 1;
            //
            // khungSaiMK
            //
            this.khungSaiMK.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungSaiMK.Controls.Add(this.btnMacDinhSaiMK);
            this.khungSaiMK.Controls.Add(this.lblThongTinSaiMK);
            this.khungSaiMK.Controls.Add(this.lblDonViSaiMK);
            this.khungSaiMK.Controls.Add(this.nudSaiMK);
            this.khungSaiMK.Controls.Add(this.lblNhanSaiMK);
            this.khungSaiMK.Controls.Add(this.lblMoTaSaiMK);
            this.khungSaiMK.Controls.Add(this.lblTieuDeSaiMK);
            this.khungSaiMK.CornerRadius = 12;
            this.khungSaiMK.Dock = System.Windows.Forms.DockStyle.Top;
            this.khungSaiMK.Name = "khungSaiMK";
            this.khungSaiMK.Padding = new System.Windows.Forms.Padding(1);
            this.khungSaiMK.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungSaiMK.RoundFillColor = System.Drawing.Color.White;
            this.khungSaiMK.Size = new System.Drawing.Size(1440, 160);
            this.khungSaiMK.TabIndex = 2;
            //
            // lblTieuDeSaiMK
            //
            this.lblTieuDeSaiMK.AutoSize = true;
            this.lblTieuDeSaiMK.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTieuDeSaiMK.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeSaiMK.Location = new System.Drawing.Point(20, 14);
            this.lblTieuDeSaiMK.Name = "lblTieuDeSaiMK";
            this.lblTieuDeSaiMK.Size = new System.Drawing.Size(170, 26);
            this.lblTieuDeSaiMK.TabIndex = 0;
            this.lblTieuDeSaiMK.Text = "Bảo mật đăng nhập";
            //
            // lblMoTaSaiMK
            //
            this.lblMoTaSaiMK.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMoTaSaiMK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMoTaSaiMK.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMoTaSaiMK.Location = new System.Drawing.Point(20, 46);
            this.lblMoTaSaiMK.Name = "lblMoTaSaiMK";
            this.lblMoTaSaiMK.Size = new System.Drawing.Size(1400, 46);
            this.lblMoTaSaiMK.TabIndex = 1;
            this.lblMoTaSaiMK.Text = "Số lần nhập sai mật khẩu liên tiếp tối đa trước khi tài khoản bị khóa. Khi bị khóa, chỉ quản trị viên mới mở khóa được. Giá trị áp dụng ngay cho lần đăng nhập kế tiếp.";
            //
            // lblNhanSaiMK
            //
            this.lblNhanSaiMK.AutoSize = true;
            this.lblNhanSaiMK.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblNhanSaiMK.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNhanSaiMK.Location = new System.Drawing.Point(20, 112);
            this.lblNhanSaiMK.Name = "lblNhanSaiMK";
            this.lblNhanSaiMK.Size = new System.Drawing.Size(140, 23);
            this.lblNhanSaiMK.TabIndex = 2;
            this.lblNhanSaiMK.Text = "Số lần sai tối đa";
            //
            // nudSaiMK
            //
            this.nudSaiMK.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.nudSaiMK.Location = new System.Drawing.Point(210, 108);
            this.nudSaiMK.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudSaiMK.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            this.nudSaiMK.Name = "nudSaiMK";
            this.nudSaiMK.Size = new System.Drawing.Size(90, 30);
            this.nudSaiMK.TabIndex = 3;
            this.nudSaiMK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudSaiMK.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudSaiMK.ValueChanged += new System.EventHandler(this.nud_ValueChanged);
            //
            // lblDonViSaiMK
            //
            this.lblDonViSaiMK.AutoSize = true;
            this.lblDonViSaiMK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDonViSaiMK.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDonViSaiMK.Location = new System.Drawing.Point(308, 112);
            this.lblDonViSaiMK.Name = "lblDonViSaiMK";
            this.lblDonViSaiMK.Size = new System.Drawing.Size(34, 23);
            this.lblDonViSaiMK.TabIndex = 4;
            this.lblDonViSaiMK.Text = "lần";
            //
            // lblThongTinSaiMK
            //
            this.lblThongTinSaiMK.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblThongTinSaiMK.AutoEllipsis = true;
            this.lblThongTinSaiMK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongTinSaiMK.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblThongTinSaiMK.Location = new System.Drawing.Point(366, 112);
            this.lblThongTinSaiMK.Name = "lblThongTinSaiMK";
            this.lblThongTinSaiMK.Size = new System.Drawing.Size(860, 24);
            this.lblThongTinSaiMK.TabIndex = 5;
            //
            // btnMacDinhSaiMK
            //
            this.btnMacDinhSaiMK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMacDinhSaiMK.BackColor = System.Drawing.Color.White;
            this.btnMacDinhSaiMK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMacDinhSaiMK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnMacDinhSaiMK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnMacDinhSaiMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMacDinhSaiMK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnMacDinhSaiMK.Location = new System.Drawing.Point(1240, 106);
            this.btnMacDinhSaiMK.Name = "btnMacDinhSaiMK";
            this.btnMacDinhSaiMK.Size = new System.Drawing.Size(180, 34);
            this.btnMacDinhSaiMK.TabIndex = 6;
            this.btnMacDinhSaiMK.Text = "Đặt về mặc định";
            this.btnMacDinhSaiMK.UseVisualStyleBackColor = false;
            this.btnMacDinhSaiMK.Click += new System.EventHandler(this.btnMacDinhSaiMK_Click);
            //
            // khoangGiua1
            //
            this.khoangGiua1.BackColor = System.Drawing.Color.Transparent;
            this.khoangGiua1.Dock = System.Windows.Forms.DockStyle.Top;
            this.khoangGiua1.Name = "khoangGiua1";
            this.khoangGiua1.Size = new System.Drawing.Size(1440, 12);
            this.khoangGiua1.TabIndex = 3;
            //
            // khungHopDong
            //
            this.khungHopDong.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungHopDong.Controls.Add(this.btnMacDinhHopDong);
            this.khungHopDong.Controls.Add(this.lblThongTinHopDong);
            this.khungHopDong.Controls.Add(this.lblDonViHopDong);
            this.khungHopDong.Controls.Add(this.nudHopDong);
            this.khungHopDong.Controls.Add(this.lblNhanHopDong);
            this.khungHopDong.Controls.Add(this.lblMoTaHopDong);
            this.khungHopDong.Controls.Add(this.lblTieuDeHopDong);
            this.khungHopDong.CornerRadius = 12;
            this.khungHopDong.Dock = System.Windows.Forms.DockStyle.Top;
            this.khungHopDong.Name = "khungHopDong";
            this.khungHopDong.Padding = new System.Windows.Forms.Padding(1);
            this.khungHopDong.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungHopDong.RoundFillColor = System.Drawing.Color.White;
            this.khungHopDong.Size = new System.Drawing.Size(1440, 160);
            this.khungHopDong.TabIndex = 4;
            //
            // lblTieuDeHopDong
            //
            this.lblTieuDeHopDong.AutoSize = true;
            this.lblTieuDeHopDong.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTieuDeHopDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeHopDong.Location = new System.Drawing.Point(20, 14);
            this.lblTieuDeHopDong.Name = "lblTieuDeHopDong";
            this.lblTieuDeHopDong.Size = new System.Drawing.Size(110, 26);
            this.lblTieuDeHopDong.TabIndex = 0;
            this.lblTieuDeHopDong.Text = "Hợp đồng";
            //
            // lblMoTaHopDong
            //
            this.lblMoTaHopDong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMoTaHopDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMoTaHopDong.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMoTaHopDong.Location = new System.Drawing.Point(20, 46);
            this.lblMoTaHopDong.Name = "lblMoTaHopDong";
            this.lblMoTaHopDong.Size = new System.Drawing.Size(1400, 46);
            this.lblMoTaHopDong.TabIndex = 1;
            this.lblMoTaHopDong.Text = "Hợp đồng đang thực hiện được đưa vào danh sách cảnh báo khi còn không quá số ngày này tới ngày hết hạn, để kế toán và quản lý kinh doanh kịp gia hạn hoặc thanh lý.";
            //
            // lblNhanHopDong
            //
            this.lblNhanHopDong.AutoSize = true;
            this.lblNhanHopDong.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblNhanHopDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNhanHopDong.Location = new System.Drawing.Point(20, 112);
            this.lblNhanHopDong.Name = "lblNhanHopDong";
            this.lblNhanHopDong.Size = new System.Drawing.Size(170, 23);
            this.lblNhanHopDong.TabIndex = 2;
            this.lblNhanHopDong.Text = "Số ngày cảnh báo";
            //
            // nudHopDong
            //
            this.nudHopDong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.nudHopDong.Location = new System.Drawing.Point(210, 108);
            this.nudHopDong.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.nudHopDong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudHopDong.Name = "nudHopDong";
            this.nudHopDong.Size = new System.Drawing.Size(90, 30);
            this.nudHopDong.TabIndex = 3;
            this.nudHopDong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudHopDong.Value = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudHopDong.ValueChanged += new System.EventHandler(this.nud_ValueChanged);
            //
            // lblDonViHopDong
            //
            this.lblDonViHopDong.AutoSize = true;
            this.lblDonViHopDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDonViHopDong.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDonViHopDong.Location = new System.Drawing.Point(308, 112);
            this.lblDonViHopDong.Name = "lblDonViHopDong";
            this.lblDonViHopDong.Size = new System.Drawing.Size(52, 23);
            this.lblDonViHopDong.TabIndex = 4;
            this.lblDonViHopDong.Text = "ngày";
            //
            // lblThongTinHopDong
            //
            this.lblThongTinHopDong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblThongTinHopDong.AutoEllipsis = true;
            this.lblThongTinHopDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongTinHopDong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblThongTinHopDong.Location = new System.Drawing.Point(376, 112);
            this.lblThongTinHopDong.Name = "lblThongTinHopDong";
            this.lblThongTinHopDong.Size = new System.Drawing.Size(850, 24);
            this.lblThongTinHopDong.TabIndex = 5;
            //
            // btnMacDinhHopDong
            //
            this.btnMacDinhHopDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMacDinhHopDong.BackColor = System.Drawing.Color.White;
            this.btnMacDinhHopDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMacDinhHopDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnMacDinhHopDong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnMacDinhHopDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMacDinhHopDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnMacDinhHopDong.Location = new System.Drawing.Point(1240, 106);
            this.btnMacDinhHopDong.Name = "btnMacDinhHopDong";
            this.btnMacDinhHopDong.Size = new System.Drawing.Size(180, 34);
            this.btnMacDinhHopDong.TabIndex = 6;
            this.btnMacDinhHopDong.Text = "Đặt về mặc định";
            this.btnMacDinhHopDong.UseVisualStyleBackColor = false;
            this.btnMacDinhHopDong.Click += new System.EventHandler(this.btnMacDinhHopDong_Click);
            //
            // khoangGiua2
            //
            this.khoangGiua2.BackColor = System.Drawing.Color.Transparent;
            this.khoangGiua2.Dock = System.Windows.Forms.DockStyle.Top;
            this.khoangGiua2.Name = "khoangGiua2";
            this.khoangGiua2.Size = new System.Drawing.Size(1440, 12);
            this.khoangGiua2.TabIndex = 5;
            //
            // khungBang
            //
            this.khungBang.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungBang.Controls.Add(this.dgvThamSo);
            this.khungBang.Controls.Add(this.lblTieuDeBang);
            this.khungBang.CornerRadius = 12;
            this.khungBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khungBang.Name = "khungBang";
            this.khungBang.Padding = new System.Windows.Forms.Padding(1);
            this.khungBang.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungBang.RoundFillColor = System.Drawing.Color.White;
            this.khungBang.Size = new System.Drawing.Size(1440, 300);
            this.khungBang.TabIndex = 6;
            //
            // lblTieuDeBang
            //
            this.lblTieuDeBang.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeBang.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTieuDeBang.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeBang.Name = "lblTieuDeBang";
            this.lblTieuDeBang.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.lblTieuDeBang.Size = new System.Drawing.Size(1438, 46);
            this.lblTieuDeBang.TabIndex = 1;
            this.lblTieuDeBang.Text = "Tham số đang lưu trong cơ sở dữ liệu";
            this.lblTieuDeBang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvThamSo
            //
            this.dgvThamSo.AllowUserToAddRows = false;
            this.dgvThamSo.AllowUserToDeleteRows = false;
            this.dgvThamSo.AllowUserToResizeColumns = false;
            this.dgvThamSo.AllowUserToResizeRows = false;
            this.dgvThamSo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThamSo.BackgroundColor = System.Drawing.Color.White;
            this.dgvThamSo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvThamSo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvThamSo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            stTieuDe.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            stTieuDe.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            stTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            stTieuDe.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            stTieuDe.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            stTieuDe.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            stTieuDe.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.dgvThamSo.ColumnHeadersDefaultCellStyle = stTieuDe;
            this.dgvThamSo.ColumnHeadersHeight = 36;
            this.dgvThamSo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvThamSo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTen, this.colGiaTri, this.colMoTa});
            stO.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            stO.BackColor = System.Drawing.Color.White;
            stO.Font = new System.Drawing.Font("Segoe UI", 10F);
            stO.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            stO.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            stO.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            stO.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvThamSo.DefaultCellStyle = stO;
            this.dgvThamSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThamSo.EnableHeadersVisualStyles = false;
            this.dgvThamSo.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvThamSo.MultiSelect = false;
            this.dgvThamSo.Name = "dgvThamSo";
            this.dgvThamSo.ReadOnly = true;
            this.dgvThamSo.RowHeadersVisible = false;
            this.dgvThamSo.RowTemplate.Height = 36;
            this.dgvThamSo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThamSo.Size = new System.Drawing.Size(1438, 252);
            this.dgvThamSo.TabIndex = 0;
            //
            // cột
            //
            this.colTen.FillWeight = 32F;
            this.colTen.HeaderText = "Tên tham số";
            this.colTen.Name = "colTen";
            this.colTen.ReadOnly = true;
            this.colGiaTri.FillWeight = 10F;
            this.colGiaTri.HeaderText = "Giá trị";
            this.colGiaTri.Name = "colGiaTri";
            this.colGiaTri.ReadOnly = true;
            this.colMoTa.FillWeight = 58F;
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;
            //
            // FrmThamSoHeThong
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.ClientSize = new System.Drawing.Size(1500, 800);
            this.Controls.Add(this.khungBang);
            this.Controls.Add(this.khoangGiua2);
            this.Controls.Add(this.khungHopDong);
            this.Controls.Add(this.khoangGiua1);
            this.Controls.Add(this.khungSaiMK);
            this.Controls.Add(this.khoangTren);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmThamSoHeThong";
            this.Padding = new System.Windows.Forms.Padding(30, 25, 30, 20);
            this.Text = "Tham số hệ thống";
            this.Load += new System.EventHandler(this.FrmThamSoHeThong_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.khungSaiMK.ResumeLayout(false);
            this.khungSaiMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSaiMK)).EndInit();
            this.khungHopDong.ResumeLayout(false);
            this.khungHopDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHopDong)).EndInit();
            this.khungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThamSo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel khoangTren;
        private _02_VuNgocLinh.VnaiPanel khungSaiMK;
        private System.Windows.Forms.Button btnMacDinhSaiMK;
        private System.Windows.Forms.Label lblThongTinSaiMK;
        private System.Windows.Forms.Label lblDonViSaiMK;
        private System.Windows.Forms.NumericUpDown nudSaiMK;
        private System.Windows.Forms.Label lblNhanSaiMK;
        private System.Windows.Forms.Label lblMoTaSaiMK;
        private System.Windows.Forms.Label lblTieuDeSaiMK;
        private System.Windows.Forms.Panel khoangGiua1;
        private _02_VuNgocLinh.VnaiPanel khungHopDong;
        private System.Windows.Forms.Button btnMacDinhHopDong;
        private System.Windows.Forms.Label lblThongTinHopDong;
        private System.Windows.Forms.Label lblDonViHopDong;
        private System.Windows.Forms.NumericUpDown nudHopDong;
        private System.Windows.Forms.Label lblNhanHopDong;
        private System.Windows.Forms.Label lblMoTaHopDong;
        private System.Windows.Forms.Label lblTieuDeHopDong;
        private System.Windows.Forms.Panel khoangGiua2;
        private _02_VuNgocLinh.VnaiPanel khungBang;
        private System.Windows.Forms.DataGridView dgvThamSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaTri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private System.Windows.Forms.Label lblTieuDeBang;
    }
}
