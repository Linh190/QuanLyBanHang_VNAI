namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    partial class FrmThemSuaHoSoNhanVien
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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlChan = new _02_VuNgocLinh.VnaiPanel();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.lblNhanMa = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblNhanHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNhanNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNhanGioiTinh = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblNhanSdt = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblNhanEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblNhanDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblNhanChucVu = new System.Windows.Forms.Label();
            this.txtChucVu = new System.Windows.Forms.TextBox();
            this.lblNhanPhongBan = new System.Windows.Forms.Label();
            this.cboPhongBan = new System.Windows.Forms.ComboBox();
            this.lblNhanNgayVaoLam = new System.Windows.Forms.Label();
            this.dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblNhanTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.pnlTieuDe.SuspendLayout();
            this.pnlChan.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.White;
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(640, 66);
            this.pnlTieuDe.TabIndex = 2;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(240, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm hồ sơ nhân viên";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 40);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(592, 20);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Nhập thông tin nhân viên. Các mục có dấu * là bắt buộc.";
            // 
            // pnlChan
            // 
            this.pnlChan.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlChan.Controls.Add(this.btnHuy);
            this.pnlChan.Controls.Add(this.btnLuu);
            this.pnlChan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChan.Location = new System.Drawing.Point(0, 556);
            this.pnlChan.Name = "pnlChan";
            this.pnlChan.Size = new System.Drawing.Size(640, 64);
            this.pnlChan.TabIndex = 1;
            this.pnlChan.TopLineColor = System.Drawing.Color.FromArgb(229, 231, 235);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(460, 13);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(156, 38);
            this.btnLuu.TabIndex = 0;
            this.btnLuu.Text = "Thêm nhân viên";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnHuy.Location = new System.Drawing.Point(348, 13);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 38);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.BackColor = System.Drawing.Color.White;
            this.pnlNoiDung.Controls.Add(this.lblLoi);
            this.pnlNoiDung.Controls.Add(this.cboTrangThai);
            this.pnlNoiDung.Controls.Add(this.lblNhanTrangThai);
            this.pnlNoiDung.Controls.Add(this.dtpNgayVaoLam);
            this.pnlNoiDung.Controls.Add(this.lblNhanNgayVaoLam);
            this.pnlNoiDung.Controls.Add(this.cboPhongBan);
            this.pnlNoiDung.Controls.Add(this.lblNhanPhongBan);
            this.pnlNoiDung.Controls.Add(this.txtChucVu);
            this.pnlNoiDung.Controls.Add(this.lblNhanChucVu);
            this.pnlNoiDung.Controls.Add(this.txtDiaChi);
            this.pnlNoiDung.Controls.Add(this.lblNhanDiaChi);
            this.pnlNoiDung.Controls.Add(this.txtEmail);
            this.pnlNoiDung.Controls.Add(this.lblNhanEmail);
            this.pnlNoiDung.Controls.Add(this.txtSdt);
            this.pnlNoiDung.Controls.Add(this.lblNhanSdt);
            this.pnlNoiDung.Controls.Add(this.cboGioiTinh);
            this.pnlNoiDung.Controls.Add(this.lblNhanGioiTinh);
            this.pnlNoiDung.Controls.Add(this.dtpNgaySinh);
            this.pnlNoiDung.Controls.Add(this.lblNhanNgaySinh);
            this.pnlNoiDung.Controls.Add(this.txtHoTen);
            this.pnlNoiDung.Controls.Add(this.lblNhanHoTen);
            this.pnlNoiDung.Controls.Add(this.txtMa);
            this.pnlNoiDung.Controls.Add(this.lblNhanMa);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 66);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(640, 490);
            this.pnlNoiDung.TabIndex = 0;
            // 
            // lblNhanMa
            // 
            this.lblNhanMa.AutoSize = true;
            this.lblNhanMa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanMa.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanMa.Location = new System.Drawing.Point(24, 16);
            this.lblNhanMa.Name = "lblNhanMa";
            this.lblNhanMa.Size = new System.Drawing.Size(130, 17);
            this.lblNhanMa.TabIndex = 0;
            this.lblNhanMa.Text = "Mã nhân viên *";
            // 
            // txtMa
            // 
            this.txtMa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMa.Location = new System.Drawing.Point(24, 38);
            this.txtMa.MaxLength = 20;
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(280, 29);
            this.txtMa.TabIndex = 1;
            // 
            // lblNhanHoTen
            // 
            this.lblNhanHoTen.AutoSize = true;
            this.lblNhanHoTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanHoTen.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanHoTen.Location = new System.Drawing.Point(336, 16);
            this.lblNhanHoTen.Name = "lblNhanHoTen";
            this.lblNhanHoTen.Size = new System.Drawing.Size(90, 17);
            this.lblNhanHoTen.TabIndex = 2;
            this.lblNhanHoTen.Text = "Họ và tên *";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(336, 38);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(280, 29);
            this.txtHoTen.TabIndex = 3;
            // 
            // lblNhanNgaySinh
            // 
            this.lblNhanNgaySinh.AutoSize = true;
            this.lblNhanNgaySinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanNgaySinh.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanNgaySinh.Location = new System.Drawing.Point(24, 82);
            this.lblNhanNgaySinh.Name = "lblNhanNgaySinh";
            this.lblNhanNgaySinh.Size = new System.Drawing.Size(70, 17);
            this.lblNhanNgaySinh.TabIndex = 4;
            this.lblNhanNgaySinh.Text = "Ngày sinh";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Checked = false;
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(24, 104);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            this.dtpNgaySinh.Size = new System.Drawing.Size(280, 29);
            this.dtpNgaySinh.TabIndex = 5;
            // 
            // lblNhanGioiTinh
            // 
            this.lblNhanGioiTinh.AutoSize = true;
            this.lblNhanGioiTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanGioiTinh.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanGioiTinh.Location = new System.Drawing.Point(336, 82);
            this.lblNhanGioiTinh.Name = "lblNhanGioiTinh";
            this.lblNhanGioiTinh.Size = new System.Drawing.Size(64, 17);
            this.lblNhanGioiTinh.TabIndex = 6;
            this.lblNhanGioiTinh.Text = "Giới tính";
            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "(Chưa chọn)",
            "Nam",
            "Nữ",
            "Khác"});
            this.cboGioiTinh.Location = new System.Drawing.Point(336, 104);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(280, 29);
            this.cboGioiTinh.TabIndex = 7;
            // 
            // lblNhanSdt
            // 
            this.lblNhanSdt.AutoSize = true;
            this.lblNhanSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanSdt.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanSdt.Location = new System.Drawing.Point(24, 148);
            this.lblNhanSdt.Name = "lblNhanSdt";
            this.lblNhanSdt.Size = new System.Drawing.Size(95, 17);
            this.lblNhanSdt.TabIndex = 8;
            this.lblNhanSdt.Text = "Số điện thoại";
            // 
            // txtSdt
            // 
            this.txtSdt.Location = new System.Drawing.Point(24, 170);
            this.txtSdt.MaxLength = 20;
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(280, 29);
            this.txtSdt.TabIndex = 9;
            // 
            // lblNhanEmail
            // 
            this.lblNhanEmail.AutoSize = true;
            this.lblNhanEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanEmail.Location = new System.Drawing.Point(336, 148);
            this.lblNhanEmail.Name = "lblNhanEmail";
            this.lblNhanEmail.Size = new System.Drawing.Size(105, 17);
            this.lblNhanEmail.TabIndex = 10;
            this.lblNhanEmail.Text = "Email công việc";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(336, 170);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 29);
            this.txtEmail.TabIndex = 11;
            // 
            // lblNhanDiaChi
            // 
            this.lblNhanDiaChi.AutoSize = true;
            this.lblNhanDiaChi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanDiaChi.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanDiaChi.Location = new System.Drawing.Point(24, 214);
            this.lblNhanDiaChi.Name = "lblNhanDiaChi";
            this.lblNhanDiaChi.Size = new System.Drawing.Size(55, 17);
            this.lblNhanDiaChi.TabIndex = 12;
            this.lblNhanDiaChi.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(24, 236);
            this.txtDiaChi.MaxLength = 255;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(592, 29);
            this.txtDiaChi.TabIndex = 13;
            // 
            // lblNhanChucVu
            // 
            this.lblNhanChucVu.AutoSize = true;
            this.lblNhanChucVu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanChucVu.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanChucVu.Location = new System.Drawing.Point(24, 280);
            this.lblNhanChucVu.Name = "lblNhanChucVu";
            this.lblNhanChucVu.Size = new System.Drawing.Size(60, 17);
            this.lblNhanChucVu.TabIndex = 14;
            this.lblNhanChucVu.Text = "Chức vụ";
            // 
            // txtChucVu
            // 
            this.txtChucVu.Location = new System.Drawing.Point(24, 302);
            this.txtChucVu.MaxLength = 50;
            this.txtChucVu.Name = "txtChucVu";
            this.txtChucVu.Size = new System.Drawing.Size(280, 29);
            this.txtChucVu.TabIndex = 15;
            // 
            // lblNhanPhongBan
            // 
            this.lblNhanPhongBan.AutoSize = true;
            this.lblNhanPhongBan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanPhongBan.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanPhongBan.Location = new System.Drawing.Point(336, 280);
            this.lblNhanPhongBan.Name = "lblNhanPhongBan";
            this.lblNhanPhongBan.Size = new System.Drawing.Size(73, 17);
            this.lblNhanPhongBan.TabIndex = 16;
            this.lblNhanPhongBan.Text = "Phòng ban";
            // 
            // cboPhongBan
            // 
            this.cboPhongBan.FormattingEnabled = true;
            this.cboPhongBan.Location = new System.Drawing.Point(336, 302);
            this.cboPhongBan.MaxLength = 100;
            this.cboPhongBan.Name = "cboPhongBan";
            this.cboPhongBan.Size = new System.Drawing.Size(280, 29);
            this.cboPhongBan.TabIndex = 17;
            // 
            // lblNhanNgayVaoLam
            // 
            this.lblNhanNgayVaoLam.AutoSize = true;
            this.lblNhanNgayVaoLam.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanNgayVaoLam.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanNgayVaoLam.Location = new System.Drawing.Point(24, 346);
            this.lblNhanNgayVaoLam.Name = "lblNhanNgayVaoLam";
            this.lblNhanNgayVaoLam.Size = new System.Drawing.Size(88, 17);
            this.lblNhanNgayVaoLam.TabIndex = 18;
            this.lblNhanNgayVaoLam.Text = "Ngày vào làm";
            // 
            // dtpNgayVaoLam
            // 
            this.dtpNgayVaoLam.Checked = false;
            this.dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayVaoLam.Location = new System.Drawing.Point(24, 368);
            this.dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            this.dtpNgayVaoLam.ShowCheckBox = true;
            this.dtpNgayVaoLam.Size = new System.Drawing.Size(280, 29);
            this.dtpNgayVaoLam.TabIndex = 19;
            // 
            // lblNhanTrangThai
            // 
            this.lblNhanTrangThai.AutoSize = true;
            this.lblNhanTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanTrangThai.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNhanTrangThai.Location = new System.Drawing.Point(336, 346);
            this.lblNhanTrangThai.Name = "lblNhanTrangThai";
            this.lblNhanTrangThai.Size = new System.Drawing.Size(128, 17);
            this.lblNhanTrangThai.TabIndex = 20;
            this.lblNhanTrangThai.Text = "Trạng thái làm việc";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Đang làm việc",
            "Ngừng hoạt động"});
            this.cboTrangThai.Location = new System.Drawing.Point(336, 368);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(280, 29);
            this.cboTrangThai.TabIndex = 21;
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 410);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(592, 72);
            this.lblLoi.TabIndex = 22;
            this.lblLoi.Text = "Thông báo lỗi";
            this.lblLoi.Visible = false;
            // 
            // FrmThemSuaHoSoNhanVien
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(640, 620);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlChan);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaHoSoNhanVien";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm nhân viên";
            this.Load += new System.EventHandler(this.FrmThemSuaHoSoNhanVien_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlChan.ResumeLayout(false);
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlNoiDung.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private VnaiPanel pnlChan;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Panel pnlNoiDung;

        private System.Windows.Forms.Label lblNhanMa;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.Label lblNhanHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNhanNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblNhanGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblNhanSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblNhanEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNhanDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblNhanChucVu;
        private System.Windows.Forms.TextBox txtChucVu;
        private System.Windows.Forms.Label lblNhanPhongBan;
        private System.Windows.Forms.ComboBox cboPhongBan;
        private System.Windows.Forms.Label lblNhanNgayVaoLam;
        private System.Windows.Forms.DateTimePicker dtpNgayVaoLam;
        private System.Windows.Forms.Label lblNhanTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblLoi;
    }
}
