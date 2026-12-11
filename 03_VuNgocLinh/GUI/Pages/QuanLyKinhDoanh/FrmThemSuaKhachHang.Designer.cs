namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmThemSuaKhachHang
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblTenDonVi = new System.Windows.Forms.Label();
            this.txtTenDonVi = new System.Windows.Forms.TextBox();
            this.lblLoaiDonVi = new System.Windows.Forms.Label();
            this.cboLoaiDonVi = new System.Windows.Forms.ComboBox();
            this.lblCapHoc = new System.Windows.Forms.Label();
            this.cboCapHoc = new System.Windows.Forms.ComboBox();
            this.lblMaSoThue = new System.Windows.Forms.Label();
            this.txtMaSoThue = new System.Windows.Forms.TextBox();
            this.lblMaKHNoiBo = new System.Windows.Forms.Label();
            this.txtMaKHNoiBo = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblTinhThanh = new System.Windows.Forms.Label();
            this.txtTinhThanh = new System.Windows.Forms.TextBox();
            this.lblSdt = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblNguon = new System.Windows.Forms.Label();
            this.cboNguon = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblLienHeTieuDe = new System.Windows.Forms.Label();
            this.vachKe = new System.Windows.Forms.Panel();
            this.lblLhHoTen = new System.Windows.Forms.Label();
            this.txtLhHoTen = new System.Windows.Forms.TextBox();
            this.lblLhChucVu = new System.Windows.Forms.Label();
            this.txtLhChucVu = new System.Windows.Forms.TextBox();
            this.lblLhSdt = new System.Windows.Forms.Label();
            this.txtLhSdt = new System.Windows.Forms.TextBox();
            this.lblLhEmail = new System.Windows.Forms.Label();
            this.txtLhEmail = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(180, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm khách hàng";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(335, 17);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Thông tin đơn vị giáo dục. Các ô có dấu * là bắt buộc.";
            // 
            // lblTenDonVi
            // 
            this.lblTenDonVi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTenDonVi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTenDonVi.Location = new System.Drawing.Point(24, 80);
            this.lblTenDonVi.Name = "lblTenDonVi";
            this.lblTenDonVi.Size = new System.Drawing.Size(512, 20);
            this.lblTenDonVi.TabIndex = 2;
            this.lblTenDonVi.Text = "Tên đơn vị *";
            // 
            // txtTenDonVi
            // 
            this.txtTenDonVi.Location = new System.Drawing.Point(24, 102);
            this.txtTenDonVi.MaxLength = 200;
            this.txtTenDonVi.Name = "txtTenDonVi";
            this.txtTenDonVi.Size = new System.Drawing.Size(512, 25);
            this.txtTenDonVi.TabIndex = 3;
            // 
            // lblLoaiDonVi
            // 
            this.lblLoaiDonVi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLoaiDonVi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLoaiDonVi.Location = new System.Drawing.Point(24, 134);
            this.lblLoaiDonVi.Name = "lblLoaiDonVi";
            this.lblLoaiDonVi.Size = new System.Drawing.Size(250, 20);
            this.lblLoaiDonVi.TabIndex = 4;
            this.lblLoaiDonVi.Text = "Loại đơn vị *";
            // 
            // cboLoaiDonVi
            // 
            this.cboLoaiDonVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDonVi.FormattingEnabled = true;
            this.cboLoaiDonVi.Items.AddRange(new object[] {
            "Công lập",
            "Tư thục"});
            this.cboLoaiDonVi.Location = new System.Drawing.Point(24, 156);
            this.cboLoaiDonVi.Name = "cboLoaiDonVi";
            this.cboLoaiDonVi.Size = new System.Drawing.Size(250, 25);
            this.cboLoaiDonVi.TabIndex = 5;
            // 
            // lblCapHoc
            // 
            this.lblCapHoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCapHoc.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCapHoc.Location = new System.Drawing.Point(286, 134);
            this.lblCapHoc.Name = "lblCapHoc";
            this.lblCapHoc.Size = new System.Drawing.Size(250, 20);
            this.lblCapHoc.TabIndex = 6;
            this.lblCapHoc.Text = "Cấp học";
            // 
            // cboCapHoc
            // 
            this.cboCapHoc.FormattingEnabled = true;
            this.cboCapHoc.Items.AddRange(new object[] {
            "Mầm non",
            "Tiểu học",
            "THCS",
            "THPT",
            "Liên cấp",
            "Trung tâm / Khác"});
            this.cboCapHoc.Location = new System.Drawing.Point(286, 156);
            this.cboCapHoc.MaxLength = 50;
            this.cboCapHoc.Name = "cboCapHoc";
            this.cboCapHoc.Size = new System.Drawing.Size(250, 25);
            this.cboCapHoc.TabIndex = 7;
            // 
            // lblMaSoThue
            // 
            this.lblMaSoThue.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMaSoThue.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblMaSoThue.Location = new System.Drawing.Point(24, 188);
            this.lblMaSoThue.Name = "lblMaSoThue";
            this.lblMaSoThue.Size = new System.Drawing.Size(250, 20);
            this.lblMaSoThue.TabIndex = 8;
            this.lblMaSoThue.Text = "Mã số thuế";
            // 
            // txtMaSoThue
            // 
            this.txtMaSoThue.Location = new System.Drawing.Point(24, 210);
            this.txtMaSoThue.MaxLength = 30;
            this.txtMaSoThue.Name = "txtMaSoThue";
            this.txtMaSoThue.Size = new System.Drawing.Size(250, 25);
            this.txtMaSoThue.TabIndex = 9;
            // 
            // lblMaKHNoiBo
            // 
            this.lblMaKHNoiBo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMaKHNoiBo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblMaKHNoiBo.Location = new System.Drawing.Point(286, 188);
            this.lblMaKHNoiBo.Name = "lblMaKHNoiBo";
            this.lblMaKHNoiBo.Size = new System.Drawing.Size(250, 20);
            this.lblMaKHNoiBo.TabIndex = 10;
            this.lblMaKHNoiBo.Text = "Mã khách hàng nội bộ (để trống = tự sinh)";
            // 
            // txtMaKHNoiBo
            // 
            this.txtMaKHNoiBo.Location = new System.Drawing.Point(286, 210);
            this.txtMaKHNoiBo.MaxLength = 20;
            this.txtMaKHNoiBo.Name = "txtMaKHNoiBo";
            this.txtMaKHNoiBo.Size = new System.Drawing.Size(250, 25);
            this.txtMaKHNoiBo.TabIndex = 11;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDiaChi.Location = new System.Drawing.Point(24, 242);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(512, 20);
            this.lblDiaChi.TabIndex = 12;
            this.lblDiaChi.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(24, 264);
            this.txtDiaChi.MaxLength = 255;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(512, 25);
            this.txtDiaChi.TabIndex = 13;
            // 
            // lblTinhThanh
            // 
            this.lblTinhThanh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTinhThanh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTinhThanh.Location = new System.Drawing.Point(24, 296);
            this.lblTinhThanh.Name = "lblTinhThanh";
            this.lblTinhThanh.Size = new System.Drawing.Size(250, 20);
            this.lblTinhThanh.TabIndex = 14;
            this.lblTinhThanh.Text = "Tỉnh / Thành phố";
            // 
            // txtTinhThanh
            // 
            this.txtTinhThanh.Location = new System.Drawing.Point(24, 318);
            this.txtTinhThanh.MaxLength = 100;
            this.txtTinhThanh.Name = "txtTinhThanh";
            this.txtTinhThanh.Size = new System.Drawing.Size(250, 25);
            this.txtTinhThanh.TabIndex = 15;
            // 
            // lblSdt
            // 
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSdt.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSdt.Location = new System.Drawing.Point(286, 296);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(250, 20);
            this.lblSdt.TabIndex = 16;
            this.lblSdt.Text = "Số điện thoại";
            // 
            // txtSdt
            // 
            this.txtSdt.Location = new System.Drawing.Point(286, 318);
            this.txtSdt.MaxLength = 20;
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(250, 25);
            this.txtSdt.TabIndex = 17;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblEmail.Location = new System.Drawing.Point(24, 350);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(250, 20);
            this.lblEmail.TabIndex = 18;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(24, 372);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 25);
            this.txtEmail.TabIndex = 19;
            // 
            // lblNguon
            // 
            this.lblNguon.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNguon.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNguon.Location = new System.Drawing.Point(286, 350);
            this.lblNguon.Name = "lblNguon";
            this.lblNguon.Size = new System.Drawing.Size(250, 20);
            this.lblNguon.TabIndex = 20;
            this.lblNguon.Text = "Nguồn khách hàng";
            // 
            // cboNguon
            // 
            this.cboNguon.FormattingEnabled = true;
            this.cboNguon.Items.AddRange(new object[] {
            "Website",
            "Hội thảo / Sự kiện",
            "Giới thiệu",
            "Gọi điện",
            "Quảng cáo",
            "Khác"});
            this.cboNguon.Location = new System.Drawing.Point(286, 372);
            this.cboNguon.MaxLength = 100;
            this.cboNguon.Name = "cboNguon";
            this.cboNguon.Size = new System.Drawing.Size(250, 25);
            this.cboNguon.TabIndex = 21;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanVien.Location = new System.Drawing.Point(24, 404);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(512, 20);
            this.lblNhanVien.TabIndex = 22;
            this.lblNhanVien.Text = "Nhân viên phụ trách *";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(24, 426);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(512, 25);
            this.cboNhanVien.TabIndex = 23;
            // 
            // lblLienHeTieuDe
            // 
            this.lblLienHeTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblLienHeTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLienHeTieuDe.Location = new System.Drawing.Point(24, 466);
            this.lblLienHeTieuDe.Name = "lblLienHeTieuDe";
            this.lblLienHeTieuDe.Size = new System.Drawing.Size(512, 22);
            this.lblLienHeTieuDe.TabIndex = 24;
            this.lblLienHeTieuDe.Text = "Người liên hệ chính (không bắt buộc)";
            // 
            // vachKe
            // 
            this.vachKe.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.vachKe.Location = new System.Drawing.Point(24, 490);
            this.vachKe.Name = "vachKe";
            this.vachKe.Size = new System.Drawing.Size(512, 1);
            this.vachKe.TabIndex = 25;
            // 
            // lblLhHoTen
            // 
            this.lblLhHoTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLhHoTen.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLhHoTen.Location = new System.Drawing.Point(24, 498);
            this.lblLhHoTen.Name = "lblLhHoTen";
            this.lblLhHoTen.Size = new System.Drawing.Size(250, 20);
            this.lblLhHoTen.TabIndex = 26;
            this.lblLhHoTen.Text = "Họ tên";
            // 
            // txtLhHoTen
            // 
            this.txtLhHoTen.Location = new System.Drawing.Point(24, 520);
            this.txtLhHoTen.MaxLength = 100;
            this.txtLhHoTen.Name = "txtLhHoTen";
            this.txtLhHoTen.Size = new System.Drawing.Size(250, 25);
            this.txtLhHoTen.TabIndex = 27;
            // 
            // lblLhChucVu
            // 
            this.lblLhChucVu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLhChucVu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLhChucVu.Location = new System.Drawing.Point(286, 498);
            this.lblLhChucVu.Name = "lblLhChucVu";
            this.lblLhChucVu.Size = new System.Drawing.Size(250, 20);
            this.lblLhChucVu.TabIndex = 28;
            this.lblLhChucVu.Text = "Chức vụ";
            // 
            // txtLhChucVu
            // 
            this.txtLhChucVu.Location = new System.Drawing.Point(286, 520);
            this.txtLhChucVu.MaxLength = 50;
            this.txtLhChucVu.Name = "txtLhChucVu";
            this.txtLhChucVu.Size = new System.Drawing.Size(250, 25);
            this.txtLhChucVu.TabIndex = 29;
            // 
            // lblLhSdt
            // 
            this.lblLhSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLhSdt.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLhSdt.Location = new System.Drawing.Point(24, 552);
            this.lblLhSdt.Name = "lblLhSdt";
            this.lblLhSdt.Size = new System.Drawing.Size(250, 20);
            this.lblLhSdt.TabIndex = 30;
            this.lblLhSdt.Text = "Số điện thoại";
            // 
            // txtLhSdt
            // 
            this.txtLhSdt.Location = new System.Drawing.Point(24, 574);
            this.txtLhSdt.MaxLength = 20;
            this.txtLhSdt.Name = "txtLhSdt";
            this.txtLhSdt.Size = new System.Drawing.Size(250, 25);
            this.txtLhSdt.TabIndex = 31;
            // 
            // lblLhEmail
            // 
            this.lblLhEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLhEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLhEmail.Location = new System.Drawing.Point(286, 552);
            this.lblLhEmail.Name = "lblLhEmail";
            this.lblLhEmail.Size = new System.Drawing.Size(250, 20);
            this.lblLhEmail.TabIndex = 32;
            this.lblLhEmail.Text = "Email";
            // 
            // txtLhEmail
            // 
            this.txtLhEmail.Location = new System.Drawing.Point(286, 574);
            this.txtLhEmail.MaxLength = 100;
            this.txtLhEmail.Name = "txtLhEmail";
            this.txtLhEmail.Size = new System.Drawing.Size(250, 25);
            this.txtLhEmail.TabIndex = 33;
            // 
            // lblLoi
            // 
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 610);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(512, 34);
            this.lblLoi.TabIndex = 34;
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnHuy.Location = new System.Drawing.Point(330, 646);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 36;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(436, 646);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 38);
            this.btnLuu.TabIndex = 35;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmThemSuaKhachHang
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(560, 696);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtLhEmail);
            this.Controls.Add(this.lblLhEmail);
            this.Controls.Add(this.txtLhSdt);
            this.Controls.Add(this.lblLhSdt);
            this.Controls.Add(this.txtLhChucVu);
            this.Controls.Add(this.lblLhChucVu);
            this.Controls.Add(this.txtLhHoTen);
            this.Controls.Add(this.lblLhHoTen);
            this.Controls.Add(this.vachKe);
            this.Controls.Add(this.lblLienHeTieuDe);
            this.Controls.Add(this.cboNhanVien);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.cboNguon);
            this.Controls.Add(this.lblNguon);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtSdt);
            this.Controls.Add(this.lblSdt);
            this.Controls.Add(this.txtTinhThanh);
            this.Controls.Add(this.lblTinhThanh);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.lblDiaChi);
            this.Controls.Add(this.txtMaKHNoiBo);
            this.Controls.Add(this.lblMaKHNoiBo);
            this.Controls.Add(this.txtMaSoThue);
            this.Controls.Add(this.lblMaSoThue);
            this.Controls.Add(this.cboCapHoc);
            this.Controls.Add(this.lblCapHoc);
            this.Controls.Add(this.cboLoaiDonVi);
            this.Controls.Add(this.lblLoaiDonVi);
            this.Controls.Add(this.txtTenDonVi);
            this.Controls.Add(this.lblTenDonVi);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaKhachHang";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm khách hàng";
            this.Load += new System.EventHandler(this.FrmThemSuaKhachHang_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblTenDonVi;
        private System.Windows.Forms.TextBox txtTenDonVi;
        private System.Windows.Forms.Label lblLoaiDonVi;
        private System.Windows.Forms.ComboBox cboLoaiDonVi;
        private System.Windows.Forms.Label lblCapHoc;
        private System.Windows.Forms.ComboBox cboCapHoc;
        private System.Windows.Forms.Label lblMaSoThue;
        private System.Windows.Forms.TextBox txtMaSoThue;
        private System.Windows.Forms.Label lblMaKHNoiBo;
        private System.Windows.Forms.TextBox txtMaKHNoiBo;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblTinhThanh;
        private System.Windows.Forms.TextBox txtTinhThanh;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNguon;
        private System.Windows.Forms.ComboBox cboNguon;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblLienHeTieuDe;
        private System.Windows.Forms.Panel vachKe;
        private System.Windows.Forms.Label lblLhHoTen;
        private System.Windows.Forms.TextBox txtLhHoTen;
        private System.Windows.Forms.Label lblLhChucVu;
        private System.Windows.Forms.TextBox txtLhChucVu;
        private System.Windows.Forms.Label lblLhSdt;
        private System.Windows.Forms.TextBox txtLhSdt;
        private System.Windows.Forms.Label lblLhEmail;
        private System.Windows.Forms.TextBox txtLhEmail;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
