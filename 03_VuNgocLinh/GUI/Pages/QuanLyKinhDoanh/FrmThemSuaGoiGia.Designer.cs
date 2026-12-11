namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmThemSuaGoiGia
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
            this.lblSanPham = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblHocSinh = new System.Windows.Forms.Label();
            this.txtHocSinh = new System.Windows.Forms.TextBox();
            this.lblGiaoVien = new System.Windows.Forms.Label();
            this.txtGiaoVien = new System.Windows.Forms.TextBox();
            this.lblThoiHan = new System.Windows.Forms.Label();
            this.txtThoiHan = new System.Windows.Forms.TextBox();
            this.lblCredit = new System.Windows.Forms.Label();
            this.txtCredit = new System.Windows.Forms.TextBox();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.nudDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblHanMuc = new System.Windows.Forms.Label();
            this.nudHanMuc = new System.Windows.Forms.NumericUpDown();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblHuongDan = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHanMuc)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(142, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm gói giá";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(380, 17);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Gói giá thuộc một sản phẩm đang bán. Ô có dấu * là bắt buộc.";
            // 
            // lblSanPham
            // 
            this.lblSanPham.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSanPham.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSanPham.Location = new System.Drawing.Point(24, 80);
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.Size = new System.Drawing.Size(512, 20);
            this.lblSanPham.TabIndex = 2;
            this.lblSanPham.Text = "Sản phẩm *";
            // 
            // cboSanPham
            // 
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.FormattingEnabled = true;
            this.cboSanPham.Location = new System.Drawing.Point(24, 102);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(512, 25);
            this.cboSanPham.TabIndex = 3;
            this.cboSanPham.SelectedIndexChanged += new System.EventHandler(this.cboSanPham_SelectedIndexChanged);
            // 
            // lblTen
            // 
            this.lblTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTen.Location = new System.Drawing.Point(24, 134);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(512, 20);
            this.lblTen.TabIndex = 4;
            this.lblTen.Text = "Tên gói giá *";
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(24, 156);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(512, 25);
            this.txtTen.TabIndex = 5;
            // 
            // lblHocSinh
            // 
            this.lblHocSinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblHocSinh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblHocSinh.Location = new System.Drawing.Point(24, 188);
            this.lblHocSinh.Name = "lblHocSinh";
            this.lblHocSinh.Size = new System.Drawing.Size(160, 20);
            this.lblHocSinh.TabIndex = 6;
            this.lblHocSinh.Text = "Số học sinh tối đa";
            // 
            // txtHocSinh
            // 
            this.txtHocSinh.Location = new System.Drawing.Point(24, 210);
            this.txtHocSinh.MaxLength = 11;
            this.txtHocSinh.Name = "txtHocSinh";
            this.txtHocSinh.Size = new System.Drawing.Size(160, 25);
            this.txtHocSinh.TabIndex = 7;
            this.txtHocSinh.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblGiaoVien
            // 
            this.lblGiaoVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblGiaoVien.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblGiaoVien.Location = new System.Drawing.Point(196, 188);
            this.lblGiaoVien.Name = "lblGiaoVien";
            this.lblGiaoVien.Size = new System.Drawing.Size(190, 20);
            this.lblGiaoVien.TabIndex = 8;
            this.lblGiaoVien.Text = "Số giáo viên tối đa";
            // 
            // txtGiaoVien
            // 
            this.txtGiaoVien.Location = new System.Drawing.Point(196, 210);
            this.txtGiaoVien.MaxLength = 11;
            this.txtGiaoVien.Name = "txtGiaoVien";
            this.txtGiaoVien.Size = new System.Drawing.Size(190, 25);
            this.txtGiaoVien.TabIndex = 9;
            this.txtGiaoVien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblThoiHan
            // 
            this.lblThoiHan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblThoiHan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblThoiHan.Location = new System.Drawing.Point(398, 188);
            this.lblThoiHan.Name = "lblThoiHan";
            this.lblThoiHan.Size = new System.Drawing.Size(138, 20);
            this.lblThoiHan.TabIndex = 10;
            this.lblThoiHan.Text = "Thời hạn (tháng)";
            // 
            // txtThoiHan
            // 
            this.txtThoiHan.Location = new System.Drawing.Point(398, 210);
            this.txtThoiHan.MaxLength = 5;
            this.txtThoiHan.Name = "txtThoiHan";
            this.txtThoiHan.Size = new System.Drawing.Size(138, 25);
            this.txtThoiHan.TabIndex = 11;
            this.txtThoiHan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCredit
            // 
            this.lblCredit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCredit.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCredit.Location = new System.Drawing.Point(24, 242);
            this.lblCredit.Name = "lblCredit";
            this.lblCredit.Size = new System.Drawing.Size(160, 20);
            this.lblCredit.TabIndex = 12;
            this.lblCredit.Text = "Số Credit của gói";
            // 
            // txtCredit
            // 
            this.txtCredit.Location = new System.Drawing.Point(24, 264);
            this.txtCredit.MaxLength = 11;
            this.txtCredit.Name = "txtCredit";
            this.txtCredit.Size = new System.Drawing.Size(160, 25);
            this.txtCredit.TabIndex = 13;
            this.txtCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDonGia
            // 
            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDonGia.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDonGia.Location = new System.Drawing.Point(196, 242);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(190, 20);
            this.lblDonGia.TabIndex = 14;
            this.lblDonGia.Text = "Đơn giá (đ) *";
            // 
            // nudDonGia
            // 
            this.nudDonGia.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudDonGia.Location = new System.Drawing.Point(196, 264);
            this.nudDonGia.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.nudDonGia.Name = "nudDonGia";
            this.nudDonGia.Size = new System.Drawing.Size(190, 25);
            this.nudDonGia.TabIndex = 15;
            this.nudDonGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudDonGia.ThousandsSeparator = true;
            // 
            // lblHanMuc
            // 
            this.lblHanMuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblHanMuc.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblHanMuc.Location = new System.Drawing.Point(398, 242);
            this.lblHanMuc.Name = "lblHanMuc";
            this.lblHanMuc.Size = new System.Drawing.Size(138, 20);
            this.lblHanMuc.TabIndex = 16;
            this.lblHanMuc.Text = "Giảm tối đa (%) *";
            // 
            // nudHanMuc
            // 
            this.nudHanMuc.DecimalPlaces = 2;
            this.nudHanMuc.Location = new System.Drawing.Point(398, 264);
            this.nudHanMuc.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudHanMuc.Name = "nudHanMuc";
            this.nudHanMuc.Size = new System.Drawing.Size(138, 25);
            this.nudHanMuc.TabIndex = 17;
            this.nudHanMuc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTrangThai.Location = new System.Drawing.Point(24, 296);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(250, 20);
            this.lblTrangThai.TabIndex = 18;
            this.lblTrangThai.Text = "Trạng thái *";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Đang áp dụng",
            "Ngừng áp dụng"});
            this.cboTrangThai.Location = new System.Drawing.Point(24, 318);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(250, 25);
            this.cboTrangThai.TabIndex = 19;
            // 
            // lblHuongDan
            // 
            this.lblHuongDan.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHuongDan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHuongDan.Location = new System.Drawing.Point(286, 296);
            this.lblHuongDan.Name = "lblHuongDan";
            this.lblHuongDan.Size = new System.Drawing.Size(250, 60);
            this.lblHuongDan.TabIndex = 20;
            this.lblHuongDan.Text = "Để trống ô nào nghĩa là không giới hạn. Đổi đơn giá chỉ áp dụng cho báo giá lập sau.";
            // 
            // lblLoi
            // 
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 364);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(512, 40);
            this.lblLoi.TabIndex = 21;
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
            this.btnHuy.Location = new System.Drawing.Point(330, 412);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 23;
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
            this.btnLuu.Location = new System.Drawing.Point(436, 412);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 38);
            this.btnLuu.TabIndex = 22;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmThemSuaGoiGia
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(560, 466);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.lblHuongDan);
            this.Controls.Add(this.cboTrangThai);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.nudHanMuc);
            this.Controls.Add(this.lblHanMuc);
            this.Controls.Add(this.nudDonGia);
            this.Controls.Add(this.lblDonGia);
            this.Controls.Add(this.txtCredit);
            this.Controls.Add(this.lblCredit);
            this.Controls.Add(this.txtThoiHan);
            this.Controls.Add(this.lblThoiHan);
            this.Controls.Add(this.txtGiaoVien);
            this.Controls.Add(this.lblGiaoVien);
            this.Controls.Add(this.txtHocSinh);
            this.Controls.Add(this.lblHocSinh);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.cboSanPham);
            this.Controls.Add(this.lblSanPham);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaGoiGia";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm gói giá";
            this.Load += new System.EventHandler(this.FrmThemSuaGoiGia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHanMuc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblHocSinh;
        private System.Windows.Forms.TextBox txtHocSinh;
        private System.Windows.Forms.Label lblGiaoVien;
        private System.Windows.Forms.TextBox txtGiaoVien;
        private System.Windows.Forms.Label lblThoiHan;
        private System.Windows.Forms.TextBox txtThoiHan;
        private System.Windows.Forms.Label lblCredit;
        private System.Windows.Forms.TextBox txtCredit;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown nudDonGia;
        private System.Windows.Forms.Label lblHanMuc;
        private System.Windows.Forms.NumericUpDown nudHanMuc;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblHuongDan;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
