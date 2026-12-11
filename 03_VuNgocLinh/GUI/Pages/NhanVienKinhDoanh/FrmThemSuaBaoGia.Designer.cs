namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    partial class FrmThemSuaBaoGia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle sDau = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sO = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sPhai = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblNhanCoHoi = new System.Windows.Forms.Label();
            this.cboCoHoi = new System.Windows.Forms.ComboBox();
            this.lblNhanNgayLap = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNhanHetHan = new System.Windows.Forms.Label();
            this.dtpHetHan = new System.Windows.Forms.DateTimePicker();
            this.lblNhanGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblTieuDeDong = new System.Windows.Forms.Label();
            this.lblNhanSanPham = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblNhanGoiGia = new System.Windows.Forms.Label();
            this.cboGoiGia = new System.Windows.Forms.ComboBox();
            this.lblNhanSoLuong = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblNhanDonGia = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lblNhanGiam = new System.Windows.Forms.Label();
            this.nudGiam = new System.Windows.Forms.NumericUpDown();
            this.lblNhanMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblGoiYDong = new System.Windows.Forms.Label();
            this.btnThemDong = new System.Windows.Forms.Button();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.lblMeoDong = new System.Windows.Forms.Label();
            this.dgvDong = new System.Windows.Forms.DataGridView();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.lblNhanTruocGiam = new System.Windows.Forms.Label();
            this.lblTruocGiam = new System.Windows.Forms.Label();
            this.lblNhanTienGiam = new System.Windows.Forms.Label();
            this.lblTienGiam = new System.Windows.Forms.Label();
            this.lblNhanTienThue = new System.Windows.Forms.Label();
            this.lblTienThue = new System.Windows.Forms.Label();
            this.lblNhanTong = new System.Windows.Forms.Label();
            this.lblTong = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuuNhap = new System.Windows.Forms.Button();
            this.btnLuuGuiDuyet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(111, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Lập báo giá";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(26, 42);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(868, 20);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "—";
            // 
            // lblNhanCoHoi
            // 
            this.lblNhanCoHoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanCoHoi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanCoHoi.Location = new System.Drawing.Point(26, 74);
            this.lblNhanCoHoi.Name = "lblNhanCoHoi";
            this.lblNhanCoHoi.Size = new System.Drawing.Size(420, 18);
            this.lblNhanCoHoi.TabIndex = 2;
            this.lblNhanCoHoi.Text = "Cơ hội kinh doanh *";
            // 
            // cboCoHoi
            // 
            this.cboCoHoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCoHoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCoHoi.FormattingEnabled = true;
            this.cboCoHoi.Location = new System.Drawing.Point(26, 94);
            this.cboCoHoi.Name = "cboCoHoi";
            this.cboCoHoi.Size = new System.Drawing.Size(420, 25);
            this.cboCoHoi.TabIndex = 3;
            // 
            // lblNhanNgayLap
            // 
            this.lblNhanNgayLap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNgayLap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNgayLap.Location = new System.Drawing.Point(466, 74);
            this.lblNhanNgayLap.Name = "lblNhanNgayLap";
            this.lblNhanNgayLap.Size = new System.Drawing.Size(140, 18);
            this.lblNhanNgayLap.TabIndex = 4;
            this.lblNhanNgayLap.Text = "Ngày lập *";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayLap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayLap.Location = new System.Drawing.Point(466, 94);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(140, 25);
            this.dtpNgayLap.TabIndex = 5;
            // 
            // lblNhanHetHan
            // 
            this.lblNhanHetHan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanHetHan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanHetHan.Location = new System.Drawing.Point(626, 74);
            this.lblNhanHetHan.Name = "lblNhanHetHan";
            this.lblNhanHetHan.Size = new System.Drawing.Size(140, 18);
            this.lblNhanHetHan.TabIndex = 6;
            this.lblNhanHetHan.Text = "Hiệu lực đến *";
            // 
            // dtpHetHan
            // 
            this.dtpHetHan.CustomFormat = "dd/MM/yyyy";
            this.dtpHetHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpHetHan.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHetHan.Location = new System.Drawing.Point(626, 94);
            this.dtpHetHan.Name = "dtpHetHan";
            this.dtpHetHan.Size = new System.Drawing.Size(140, 25);
            this.dtpHetHan.TabIndex = 7;
            // 
            // lblNhanGhiChu
            // 
            this.lblNhanGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanGhiChu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGhiChu.Location = new System.Drawing.Point(26, 128);
            this.lblNhanGhiChu.Name = "lblNhanGhiChu";
            this.lblNhanGhiChu.Size = new System.Drawing.Size(420, 18);
            this.lblNhanGhiChu.TabIndex = 8;
            this.lblNhanGhiChu.Text = "Ghi chú (điều khoản, phạm vi cung cấp…)";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGhiChu.Location = new System.Drawing.Point(26, 148);
            this.txtGhiChu.MaxLength = 1000;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChu.Size = new System.Drawing.Size(868, 46);
            this.txtGhiChu.TabIndex = 9;
            // 
            // lblTieuDeDong
            // 
            this.lblTieuDeDong.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblTieuDeDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeDong.Location = new System.Drawing.Point(26, 206);
            this.lblTieuDeDong.Name = "lblTieuDeDong";
            this.lblTieuDeDong.Size = new System.Drawing.Size(420, 22);
            this.lblTieuDeDong.TabIndex = 10;
            this.lblTieuDeDong.Text = "Sản phẩm trong báo giá";
            // 
            // lblNhanSanPham
            // 
            this.lblNhanSanPham.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanSanPham.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSanPham.Location = new System.Drawing.Point(26, 232);
            this.lblNhanSanPham.Name = "lblNhanSanPham";
            this.lblNhanSanPham.Size = new System.Drawing.Size(290, 18);
            this.lblNhanSanPham.TabIndex = 11;
            this.lblNhanSanPham.Text = "Sản phẩm";
            // 
            // cboSanPham
            // 
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboSanPham.FormattingEnabled = true;
            this.cboSanPham.Location = new System.Drawing.Point(26, 252);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(290, 25);
            this.cboSanPham.TabIndex = 12;
            this.cboSanPham.SelectedIndexChanged += new System.EventHandler(this.cboSanPham_SelectedIndexChanged);
            // 
            // lblNhanGoiGia
            // 
            this.lblNhanGoiGia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanGoiGia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGoiGia.Location = new System.Drawing.Point(326, 232);
            this.lblNhanGoiGia.Name = "lblNhanGoiGia";
            this.lblNhanGoiGia.Size = new System.Drawing.Size(250, 18);
            this.lblNhanGoiGia.TabIndex = 13;
            this.lblNhanGoiGia.Text = "Gói giá";
            // 
            // cboGoiGia
            // 
            this.cboGoiGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGoiGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboGoiGia.FormattingEnabled = true;
            this.cboGoiGia.Location = new System.Drawing.Point(326, 252);
            this.cboGoiGia.Name = "cboGoiGia";
            this.cboGoiGia.Size = new System.Drawing.Size(250, 25);
            this.cboGoiGia.TabIndex = 14;
            this.cboGoiGia.SelectedIndexChanged += new System.EventHandler(this.cboGoiGia_SelectedIndexChanged);
            // 
            // lblNhanSoLuong
            // 
            this.lblNhanSoLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanSoLuong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSoLuong.Location = new System.Drawing.Point(586, 232);
            this.lblNhanSoLuong.Name = "lblNhanSoLuong";
            this.lblNhanSoLuong.Size = new System.Drawing.Size(70, 18);
            this.lblNhanSoLuong.TabIndex = 15;
            this.lblNhanSoLuong.Text = "Số lượng";
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.DecimalPlaces = 2;
            this.nudSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudSoLuong.Location = new System.Drawing.Point(586, 252);
            this.nudSoLuong.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(70, 25);
            this.nudSoLuong.TabIndex = 16;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblNhanDonGia
            // 
            this.lblNhanDonGia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanDonGia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanDonGia.Location = new System.Drawing.Point(666, 232);
            this.lblNhanDonGia.Name = "lblNhanDonGia";
            this.lblNhanDonGia.Size = new System.Drawing.Size(110, 18);
            this.lblNhanDonGia.TabIndex = 17;
            this.lblNhanDonGia.Text = "Đơn giá (từ bảng giá)";
            // 
            // txtDonGia
            // 
            this.txtDonGia.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtDonGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDonGia.Location = new System.Drawing.Point(666, 252);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.ReadOnly = true;
            this.txtDonGia.Size = new System.Drawing.Size(110, 25);
            this.txtDonGia.TabIndex = 18;
            this.txtDonGia.TabStop = false;
            this.txtDonGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblNhanGiam
            // 
            this.lblNhanGiam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanGiam.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGiam.Location = new System.Drawing.Point(786, 232);
            this.lblNhanGiam.Name = "lblNhanGiam";
            this.lblNhanGiam.Size = new System.Drawing.Size(108, 18);
            this.lblNhanGiam.TabIndex = 19;
            this.lblNhanGiam.Text = "Giảm giá (%)";
            // 
            // nudGiam
            // 
            this.nudGiam.DecimalPlaces = 2;
            this.nudGiam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudGiam.Location = new System.Drawing.Point(786, 252);
            this.nudGiam.Name = "nudGiam";
            this.nudGiam.Size = new System.Drawing.Size(108, 25);
            this.nudGiam.TabIndex = 20;
            // 
            // lblNhanMoTa
            // 
            this.lblNhanMoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanMoTa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanMoTa.Location = new System.Drawing.Point(26, 286);
            this.lblNhanMoTa.Name = "lblNhanMoTa";
            this.lblNhanMoTa.Size = new System.Drawing.Size(550, 18);
            this.lblNhanMoTa.TabIndex = 21;
            this.lblNhanMoTa.Text = "Mô tả tại thời điểm báo giá (không bắt buộc, tối đa 500 ký tự)";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMoTa.Location = new System.Drawing.Point(26, 306);
            this.txtMoTa.MaxLength = 500;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(550, 25);
            this.txtMoTa.TabIndex = 22;
            // 
            // lblGoiYDong
            // 
            this.lblGoiYDong.AutoEllipsis = true;
            this.lblGoiYDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGoiYDong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGoiYDong.Location = new System.Drawing.Point(586, 308);
            this.lblGoiYDong.Name = "lblGoiYDong";
            this.lblGoiYDong.Size = new System.Drawing.Size(308, 22);
            this.lblGoiYDong.TabIndex = 23;
            this.lblGoiYDong.Text = "—";
            this.lblGoiYDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnThemDong
            // 
            this.btnThemDong.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnThemDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemDong.FlatAppearance.BorderSize = 0;
            this.btnThemDong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnThemDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemDong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnThemDong.ForeColor = System.Drawing.Color.White;
            this.btnThemDong.Location = new System.Drawing.Point(26, 342);
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Size = new System.Drawing.Size(170, 32);
            this.btnThemDong.TabIndex = 24;
            this.btnThemDong.Text = "+  Thêm vào báo giá";
            this.btnThemDong.UseVisualStyleBackColor = false;
            this.btnThemDong.Click += new System.EventHandler(this.btnThemDong_Click);
            // 
            // btnXoaDong
            // 
            this.btnXoaDong.BackColor = System.Drawing.Color.White;
            this.btnXoaDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnXoaDong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnXoaDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaDong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnXoaDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnXoaDong.Location = new System.Drawing.Point(206, 342);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(150, 32);
            this.btnXoaDong.TabIndex = 25;
            this.btnXoaDong.Text = "Xóa dòng đã chọn";
            this.btnXoaDong.UseVisualStyleBackColor = false;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // 
            // lblMeoDong
            // 
            this.lblMeoDong.AutoEllipsis = true;
            this.lblMeoDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeoDong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMeoDong.Location = new System.Drawing.Point(368, 348);
            this.lblMeoDong.Name = "lblMeoDong";
            this.lblMeoDong.Size = new System.Drawing.Size(526, 20);
            this.lblMeoDong.TabIndex = 26;
            this.lblMeoDong.Text = "Nhấp đúp một dòng để đưa lên phía trên và sửa lại.";
            // 
            // dgvDong
            // 
            this.dgvDong.AllowUserToAddRows = false;
            this.dgvDong.AllowUserToDeleteRows = false;
            this.dgvDong.AllowUserToResizeColumns = false;
            this.dgvDong.AllowUserToResizeRows = false;
            this.dgvDong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDong.BackgroundColor = System.Drawing.Color.White;
            this.dgvDong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDong.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDong.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            sDau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sDau.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            sDau.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            sDau.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            sDau.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            sDau.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            sDau.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            sDau.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDong.ColumnHeadersDefaultCellStyle = sDau;
            this.dgvDong.ColumnHeadersHeight = 30;
            this.dgvDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSanPham,
            this.colSoLuong,
            this.colDonGia,
            this.colGiam,
            this.colThue,
            this.colThanhTien});
            sO.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sO.BackColor = System.Drawing.Color.White;
            sO.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            sO.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            sO.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            sO.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            sO.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            sO.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDong.DefaultCellStyle = sO;
            this.dgvDong.EnableHeadersVisualStyles = false;
            this.dgvDong.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvDong.Location = new System.Drawing.Point(26, 384);
            this.dgvDong.MultiSelect = false;
            this.dgvDong.Name = "dgvDong";
            this.dgvDong.ReadOnly = true;
            this.dgvDong.RowHeadersVisible = false;
            this.dgvDong.RowTemplate.Height = 28;
            this.dgvDong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDong.Size = new System.Drawing.Size(868, 184);
            this.dgvDong.TabIndex = 27;
            this.dgvDong.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDong_CellDoubleClick);
            // 
            // colSanPham
            // 
            this.colSanPham.FillWeight = 38F;
            this.colSanPham.HeaderText = "Sản phẩm / gói giá";
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            // 
            // colSoLuong
            // 
            sPhai.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            sPhai.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.colSoLuong.DefaultCellStyle = sPhai;
            this.colSoLuong.FillWeight = 9F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            this.colDonGia.DefaultCellStyle = sPhai;
            this.colDonGia.FillWeight = 17F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colGiam
            // 
            this.colGiam.DefaultCellStyle = sPhai;
            this.colGiam.FillWeight = 10F;
            this.colGiam.HeaderText = "Giảm";
            this.colGiam.Name = "colGiam";
            this.colGiam.ReadOnly = true;
            // 
            // colThue
            // 
            this.colThue.DefaultCellStyle = sPhai;
            this.colThue.FillWeight = 9F;
            this.colThue.HeaderText = "Thuế";
            this.colThue.Name = "colThue";
            this.colThue.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.DefaultCellStyle = sPhai;
            this.colThanhTien.FillWeight = 19F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // lblCanhBao
            // 
            this.lblCanhBao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCanhBao.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblCanhBao.Location = new System.Drawing.Point(26, 578);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Size = new System.Drawing.Size(450, 40);
            this.lblCanhBao.TabIndex = 28;
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(26, 622);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(450, 48);
            this.lblLoi.TabIndex = 29;
            // 
            // lblNhanTruocGiam
            // 
            this.lblNhanTruocGiam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTruocGiam.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTruocGiam.Location = new System.Drawing.Point(500, 578);
            this.lblNhanTruocGiam.Name = "lblNhanTruocGiam";
            this.lblNhanTruocGiam.Size = new System.Drawing.Size(200, 22);
            this.lblNhanTruocGiam.TabIndex = 30;
            this.lblNhanTruocGiam.Text = "Tổng tiền trước giảm";
            this.lblNhanTruocGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTruocGiam
            // 
            this.lblTruocGiam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTruocGiam.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTruocGiam.Location = new System.Drawing.Point(706, 578);
            this.lblTruocGiam.Name = "lblTruocGiam";
            this.lblTruocGiam.Size = new System.Drawing.Size(188, 22);
            this.lblTruocGiam.TabIndex = 31;
            this.lblTruocGiam.Text = "0 đ";
            this.lblTruocGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNhanTienGiam
            // 
            this.lblNhanTienGiam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTienGiam.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTienGiam.Location = new System.Drawing.Point(500, 600);
            this.lblNhanTienGiam.Name = "lblNhanTienGiam";
            this.lblNhanTienGiam.Size = new System.Drawing.Size(200, 22);
            this.lblNhanTienGiam.TabIndex = 32;
            this.lblNhanTienGiam.Text = "Giảm giá";
            this.lblNhanTienGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTienGiam
            // 
            this.lblTienGiam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTienGiam.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTienGiam.Location = new System.Drawing.Point(706, 600);
            this.lblTienGiam.Name = "lblTienGiam";
            this.lblTienGiam.Size = new System.Drawing.Size(188, 22);
            this.lblTienGiam.TabIndex = 33;
            this.lblTienGiam.Text = "0 đ";
            this.lblTienGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNhanTienThue
            // 
            this.lblNhanTienThue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTienThue.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTienThue.Location = new System.Drawing.Point(500, 622);
            this.lblNhanTienThue.Name = "lblNhanTienThue";
            this.lblNhanTienThue.Size = new System.Drawing.Size(200, 22);
            this.lblNhanTienThue.TabIndex = 34;
            this.lblNhanTienThue.Text = "Thuế (tính sau giảm)";
            this.lblNhanTienThue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTienThue
            // 
            this.lblTienThue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTienThue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTienThue.Location = new System.Drawing.Point(706, 622);
            this.lblTienThue.Name = "lblTienThue";
            this.lblTienThue.Size = new System.Drawing.Size(188, 22);
            this.lblTienThue.TabIndex = 35;
            this.lblTienThue.Text = "0 đ";
            this.lblTienThue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNhanTong
            // 
            this.lblNhanTong.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblNhanTong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNhanTong.Location = new System.Drawing.Point(500, 646);
            this.lblNhanTong.Name = "lblNhanTong";
            this.lblNhanTong.Size = new System.Drawing.Size(200, 26);
            this.lblNhanTong.TabIndex = 36;
            this.lblNhanTong.Text = "Tổng thanh toán";
            this.lblNhanTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTong
            // 
            this.lblTong.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblTong.Location = new System.Drawing.Point(706, 646);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(188, 26);
            this.lblTong.TabIndex = 37;
            this.lblTong.Text = "0 đ";
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnHuy.Location = new System.Drawing.Point(494, 684);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 38);
            this.btnHuy.TabIndex = 40;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnLuuNhap
            // 
            this.btnLuuNhap.BackColor = System.Drawing.Color.White;
            this.btnLuuNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuNhap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuuNhap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnLuuNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLuuNhap.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuuNhap.Location = new System.Drawing.Point(594, 684);
            this.btnLuuNhap.Name = "btnLuuNhap";
            this.btnLuuNhap.Size = new System.Drawing.Size(120, 38);
            this.btnLuuNhap.TabIndex = 41;
            this.btnLuuNhap.Text = "Lưu nháp";
            this.btnLuuNhap.UseVisualStyleBackColor = false;
            this.btnLuuNhap.Click += new System.EventHandler(this.btnLuuNhap_Click);
            // 
            // btnLuuGuiDuyet
            // 
            this.btnLuuGuiDuyet.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuuGuiDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuGuiDuyet.FlatAppearance.BorderSize = 0;
            this.btnLuuGuiDuyet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnLuuGuiDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuGuiDuyet.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLuuGuiDuyet.ForeColor = System.Drawing.Color.White;
            this.btnLuuGuiDuyet.Location = new System.Drawing.Point(724, 684);
            this.btnLuuGuiDuyet.Name = "btnLuuGuiDuyet";
            this.btnLuuGuiDuyet.Size = new System.Drawing.Size(170, 38);
            this.btnLuuGuiDuyet.TabIndex = 42;
            this.btnLuuGuiDuyet.Text = "Lưu và gửi duyệt";
            this.btnLuuGuiDuyet.UseVisualStyleBackColor = false;
            this.btnLuuGuiDuyet.Click += new System.EventHandler(this.btnLuuGuiDuyet_Click);
            // 
            // FrmThemSuaBaoGia
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(920, 740);
            this.Controls.Add(this.btnLuuGuiDuyet);
            this.Controls.Add(this.btnLuuNhap);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.lblNhanTong);
            this.Controls.Add(this.lblTienThue);
            this.Controls.Add(this.lblNhanTienThue);
            this.Controls.Add(this.lblTienGiam);
            this.Controls.Add(this.lblNhanTienGiam);
            this.Controls.Add(this.lblTruocGiam);
            this.Controls.Add(this.lblNhanTruocGiam);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.lblCanhBao);
            this.Controls.Add(this.dgvDong);
            this.Controls.Add(this.lblMeoDong);
            this.Controls.Add(this.btnXoaDong);
            this.Controls.Add(this.btnThemDong);
            this.Controls.Add(this.lblGoiYDong);
            this.Controls.Add(this.txtMoTa);
            this.Controls.Add(this.lblNhanMoTa);
            this.Controls.Add(this.nudGiam);
            this.Controls.Add(this.lblNhanGiam);
            this.Controls.Add(this.txtDonGia);
            this.Controls.Add(this.lblNhanDonGia);
            this.Controls.Add(this.nudSoLuong);
            this.Controls.Add(this.lblNhanSoLuong);
            this.Controls.Add(this.cboGoiGia);
            this.Controls.Add(this.lblNhanGoiGia);
            this.Controls.Add(this.cboSanPham);
            this.Controls.Add(this.lblNhanSanPham);
            this.Controls.Add(this.lblTieuDeDong);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblNhanGhiChu);
            this.Controls.Add(this.dtpHetHan);
            this.Controls.Add(this.lblNhanHetHan);
            this.Controls.Add(this.dtpNgayLap);
            this.Controls.Add(this.lblNhanNgayLap);
            this.Controls.Add(this.cboCoHoi);
            this.Controls.Add(this.lblNhanCoHoi);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaBaoGia";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lập báo giá";
            this.Load += new System.EventHandler(this.FrmThemSuaBaoGia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblNhanCoHoi;
        private System.Windows.Forms.ComboBox cboCoHoi;
        private System.Windows.Forms.Label lblNhanNgayLap;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.Label lblNhanHetHan;
        private System.Windows.Forms.DateTimePicker dtpHetHan;
        private System.Windows.Forms.Label lblNhanGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblTieuDeDong;
        private System.Windows.Forms.Label lblNhanSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblNhanGoiGia;
        private System.Windows.Forms.ComboBox cboGoiGia;
        private System.Windows.Forms.Label lblNhanSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblNhanDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lblNhanGiam;
        private System.Windows.Forms.NumericUpDown nudGiam;
        private System.Windows.Forms.Label lblNhanMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblGoiYDong;
        private System.Windows.Forms.Button btnThemDong;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.Label lblMeoDong;
        private System.Windows.Forms.DataGridView dgvDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Label lblCanhBao;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Label lblNhanTruocGiam;
        private System.Windows.Forms.Label lblTruocGiam;
        private System.Windows.Forms.Label lblNhanTienGiam;
        private System.Windows.Forms.Label lblTienGiam;
        private System.Windows.Forms.Label lblNhanTienThue;
        private System.Windows.Forms.Label lblTienThue;
        private System.Windows.Forms.Label lblNhanTong;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuuNhap;
        private System.Windows.Forms.Button btnLuuGuiDuyet;
    }
}
