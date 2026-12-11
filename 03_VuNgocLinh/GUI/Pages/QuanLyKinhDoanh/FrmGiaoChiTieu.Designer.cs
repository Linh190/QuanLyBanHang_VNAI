namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmGiaoChiTieu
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
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnThangNay = new System.Windows.Forms.Button();
            this.btnQuyNay = new System.Windows.Forms.Button();
            this.btnNamNay = new System.Windows.Forms.Button();
            this.lblChiTieu = new System.Windows.Forms.Label();
            this.nudChiTieu = new System.Windows.Forms.NumericUpDown();
            this.lblHienThi = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudChiTieu)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(139, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Giao chỉ tiêu";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoEllipsis = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanVien.Location = new System.Drawing.Point(24, 46);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(392, 20);
            this.lblNhanVien.TabIndex = 1;
            this.lblNhanVien.Text = "Nhân viên: ...";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTuNgay.Location = new System.Drawing.Point(24, 82);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(190, 20);
            this.lblTuNgay.TabIndex = 2;
            this.lblTuNgay.Text = "Từ ngày *";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(24, 104);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(190, 25);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDenNgay.Location = new System.Drawing.Point(226, 82);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(190, 20);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày *";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(226, 104);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(190, 25);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // btnThangNay
            // 
            this.btnThangNay.BackColor = System.Drawing.Color.White;
            this.btnThangNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThangNay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnThangNay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnThangNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThangNay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnThangNay.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnThangNay.Location = new System.Drawing.Point(24, 140);
            this.btnThangNay.Name = "btnThangNay";
            this.btnThangNay.Size = new System.Drawing.Size(124, 30);
            this.btnThangNay.TabIndex = 6;
            this.btnThangNay.Text = "Tháng này";
            this.btnThangNay.UseVisualStyleBackColor = false;
            this.btnThangNay.Click += new System.EventHandler(this.btnThangNay_Click);
            // 
            // btnQuyNay
            // 
            this.btnQuyNay.BackColor = System.Drawing.Color.White;
            this.btnQuyNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuyNay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnQuyNay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnQuyNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuyNay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuyNay.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnQuyNay.Location = new System.Drawing.Point(154, 140);
            this.btnQuyNay.Name = "btnQuyNay";
            this.btnQuyNay.Size = new System.Drawing.Size(124, 30);
            this.btnQuyNay.TabIndex = 7;
            this.btnQuyNay.Text = "Quý này";
            this.btnQuyNay.UseVisualStyleBackColor = false;
            this.btnQuyNay.Click += new System.EventHandler(this.btnQuyNay_Click);
            // 
            // btnNamNay
            // 
            this.btnNamNay.BackColor = System.Drawing.Color.White;
            this.btnNamNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNamNay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnNamNay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnNamNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNamNay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNamNay.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnNamNay.Location = new System.Drawing.Point(284, 140);
            this.btnNamNay.Name = "btnNamNay";
            this.btnNamNay.Size = new System.Drawing.Size(124, 30);
            this.btnNamNay.TabIndex = 8;
            this.btnNamNay.Text = "Năm nay";
            this.btnNamNay.UseVisualStyleBackColor = false;
            this.btnNamNay.Click += new System.EventHandler(this.btnNamNay_Click);
            // 
            // lblChiTieu
            // 
            this.lblChiTieu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblChiTieu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblChiTieu.Location = new System.Drawing.Point(24, 184);
            this.lblChiTieu.Name = "lblChiTieu";
            this.lblChiTieu.Size = new System.Drawing.Size(392, 20);
            this.lblChiTieu.TabIndex = 9;
            this.lblChiTieu.Text = "Chỉ tiêu doanh thu (đồng) *";
            // 
            // nudChiTieu
            // 
            this.nudChiTieu.Increment = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudChiTieu.Location = new System.Drawing.Point(24, 206);
            this.nudChiTieu.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.nudChiTieu.Name = "nudChiTieu";
            this.nudChiTieu.Size = new System.Drawing.Size(392, 25);
            this.nudChiTieu.TabIndex = 10;
            this.nudChiTieu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudChiTieu.ThousandsSeparator = true;
            this.nudChiTieu.ValueChanged += new System.EventHandler(this.nudChiTieu_ValueChanged);
            // 
            // lblHienThi
            // 
            this.lblHienThi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHienThi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHienThi.Location = new System.Drawing.Point(24, 234);
            this.lblHienThi.Name = "lblHienThi";
            this.lblHienThi.Size = new System.Drawing.Size(392, 20);
            this.lblHienThi.TabIndex = 11;
            this.lblHienThi.Text = "≈ 0 đ";
            this.lblHienThi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblGhiChu.Location = new System.Drawing.Point(24, 262);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(392, 20);
            this.lblGhiChu.TabIndex = 12;
            this.lblGhiChu.Text = "Ghi chú";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(24, 284);
            this.txtGhiChu.MaxLength = 500;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChu.Size = new System.Drawing.Size(392, 62);
            this.txtGhiChu.TabIndex = 13;
            // 
            // lblLoi
            // 
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 356);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(392, 34);
            this.lblLoi.TabIndex = 14;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnHuy.Location = new System.Drawing.Point(210, 396);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 16;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(316, 396);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 38);
            this.btnLuu.TabIndex = 15;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmGiaoChiTieu
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(440, 454);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.lblHienThi);
            this.Controls.Add(this.nudChiTieu);
            this.Controls.Add(this.lblChiTieu);
            this.Controls.Add(this.btnNamNay);
            this.Controls.Add(this.btnQuyNay);
            this.Controls.Add(this.btnThangNay);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.lblDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.lblTuNgay);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGiaoChiTieu";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Giao chỉ tiêu";
            this.Load += new System.EventHandler(this.FrmGiaoChiTieu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudChiTieu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThangNay;
        private System.Windows.Forms.Button btnQuyNay;
        private System.Windows.Forms.Button btnNamNay;
        private System.Windows.Forms.Label lblChiTieu;
        private System.Windows.Forms.NumericUpDown nudChiTieu;
        private System.Windows.Forms.Label lblHienThi;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
