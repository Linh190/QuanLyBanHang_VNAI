namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmThemSuaCoHoi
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
            this.lblTenCoHoi = new System.Windows.Forms.Label();
            this.txtTenCoHoi = new System.Windows.Forms.TextBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblNguon = new System.Windows.Forms.Label();
            this.cboNguon = new System.Windows.Forms.ComboBox();
            this.lblGiaiDoan = new System.Windows.Forms.Label();
            this.cboGiaiDoan = new System.Windows.Forms.ComboBox();
            this.lblTyLe = new System.Windows.Forms.Label();
            this.nudTyLe = new System.Windows.Forms.NumericUpDown();
            this.lblGiaTri = new System.Windows.Forms.Label();
            this.nudGiaTri = new System.Windows.Forms.NumericUpDown();
            this.lblNgayChot = new System.Windows.Forms.Label();
            this.dtpNgayChot = new System.Windows.Forms.DateTimePicker();
            this.lblNhuCau = new System.Windows.Forms.Label();
            this.txtNhuCau = new System.Windows.Forms.TextBox();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.clbSanPham = new System.Windows.Forms.CheckedListBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudTyLe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaTri)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(131, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tạo cơ hội";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 46);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(344, 17);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Cơ hội kinh doanh với một khách hàng. Ô có dấu * là bắt buộc.";
            // 
            // lblTenCoHoi
            // 
            this.lblTenCoHoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTenCoHoi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTenCoHoi.Location = new System.Drawing.Point(24, 76);
            this.lblTenCoHoi.Name = "lblTenCoHoi";
            this.lblTenCoHoi.Size = new System.Drawing.Size(512, 20);
            this.lblTenCoHoi.TabIndex = 2;
            this.lblTenCoHoi.Text = "Tên cơ hội *";
            // 
            // txtTenCoHoi
            // 
            this.txtTenCoHoi.Location = new System.Drawing.Point(24, 98);
            this.txtTenCoHoi.MaxLength = 200;
            this.txtTenCoHoi.Name = "txtTenCoHoi";
            this.txtTenCoHoi.Size = new System.Drawing.Size(512, 25);
            this.txtTenCoHoi.TabIndex = 3;
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblKhachHang.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblKhachHang.Location = new System.Drawing.Point(24, 130);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(512, 20);
            this.lblKhachHang.TabIndex = 4;
            this.lblKhachHang.Text = "Khách hàng * (gõ để tìm)";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboKhachHang.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(24, 152);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(512, 25);
            this.cboKhachHang.TabIndex = 5;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanVien.Location = new System.Drawing.Point(24, 184);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(250, 20);
            this.lblNhanVien.TabIndex = 6;
            this.lblNhanVien.Text = "Nhân viên phụ trách *";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(24, 206);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(250, 25);
            this.cboNhanVien.TabIndex = 7;
            // 
            // lblNguon
            // 
            this.lblNguon.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNguon.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNguon.Location = new System.Drawing.Point(286, 184);
            this.lblNguon.Name = "lblNguon";
            this.lblNguon.Size = new System.Drawing.Size(250, 20);
            this.lblNguon.TabIndex = 8;
            this.lblNguon.Text = "Nguồn cơ hội";
            // 
            // cboNguon
            // 
            this.cboNguon.FormattingEnabled = true;
            this.cboNguon.Items.AddRange(new object[] {
            "Khách hàng hiện hữu",
            "Lead chuyển đổi",
            "Giới thiệu",
            "Hội thảo / Sự kiện",
            "Website",
            "Gọi điện",
            "Khác"});
            this.cboNguon.Location = new System.Drawing.Point(286, 206);
            this.cboNguon.MaxLength = 100;
            this.cboNguon.Name = "cboNguon";
            this.cboNguon.Size = new System.Drawing.Size(250, 25);
            this.cboNguon.TabIndex = 9;
            // 
            // lblGiaiDoan
            // 
            this.lblGiaiDoan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblGiaiDoan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblGiaiDoan.Location = new System.Drawing.Point(24, 238);
            this.lblGiaiDoan.Name = "lblGiaiDoan";
            this.lblGiaiDoan.Size = new System.Drawing.Size(250, 20);
            this.lblGiaiDoan.TabIndex = 10;
            this.lblGiaiDoan.Text = "Giai đoạn";
            // 
            // cboGiaiDoan
            // 
            this.cboGiaiDoan.FormattingEnabled = true;
            this.cboGiaiDoan.Items.AddRange(new object[] {
            "Tiếp cận",
            "Tìm hiểu nhu cầu",
            "Demo / Trình bày giải pháp",
            "Báo giá",
            "Thương lượng",
            "Chốt hợp đồng"});
            this.cboGiaiDoan.Location = new System.Drawing.Point(24, 260);
            this.cboGiaiDoan.MaxLength = 50;
            this.cboGiaiDoan.Name = "cboGiaiDoan";
            this.cboGiaiDoan.Size = new System.Drawing.Size(250, 25);
            this.cboGiaiDoan.TabIndex = 11;
            // 
            // lblTyLe
            // 
            this.lblTyLe.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTyLe.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTyLe.Location = new System.Drawing.Point(286, 238);
            this.lblTyLe.Name = "lblTyLe";
            this.lblTyLe.Size = new System.Drawing.Size(250, 20);
            this.lblTyLe.TabIndex = 12;
            this.lblTyLe.Text = "Tỷ lệ thành công (%)";
            // 
            // nudTyLe
            // 
            this.nudTyLe.Location = new System.Drawing.Point(286, 260);
            this.nudTyLe.Name = "nudTyLe";
            this.nudTyLe.Size = new System.Drawing.Size(250, 25);
            this.nudTyLe.TabIndex = 13;
            this.nudTyLe.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudTyLe.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblGiaTri
            // 
            this.lblGiaTri.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblGiaTri.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblGiaTri.Location = new System.Drawing.Point(24, 292);
            this.lblGiaTri.Name = "lblGiaTri";
            this.lblGiaTri.Size = new System.Drawing.Size(250, 20);
            this.lblGiaTri.TabIndex = 14;
            this.lblGiaTri.Text = "Giá trị dự kiến (đồng) *";
            // 
            // nudGiaTri
            // 
            this.nudGiaTri.Increment = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudGiaTri.Location = new System.Drawing.Point(24, 314);
            this.nudGiaTri.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.nudGiaTri.Name = "nudGiaTri";
            this.nudGiaTri.Size = new System.Drawing.Size(250, 25);
            this.nudGiaTri.TabIndex = 15;
            this.nudGiaTri.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudGiaTri.ThousandsSeparator = true;
            // 
            // lblNgayChot
            // 
            this.lblNgayChot.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNgayChot.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNgayChot.Location = new System.Drawing.Point(286, 292);
            this.lblNgayChot.Name = "lblNgayChot";
            this.lblNgayChot.Size = new System.Drawing.Size(250, 20);
            this.lblNgayChot.TabIndex = 16;
            this.lblNgayChot.Text = "Ngày dự kiến chốt (tích để đặt)";
            // 
            // dtpNgayChot
            // 
            this.dtpNgayChot.Checked = false;
            this.dtpNgayChot.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayChot.Location = new System.Drawing.Point(286, 314);
            this.dtpNgayChot.Name = "dtpNgayChot";
            this.dtpNgayChot.ShowCheckBox = true;
            this.dtpNgayChot.Size = new System.Drawing.Size(250, 25);
            this.dtpNgayChot.TabIndex = 17;
            // 
            // lblNhuCau
            // 
            this.lblNhuCau.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhuCau.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhuCau.Location = new System.Drawing.Point(24, 346);
            this.lblNhuCau.Name = "lblNhuCau";
            this.lblNhuCau.Size = new System.Drawing.Size(512, 20);
            this.lblNhuCau.TabIndex = 18;
            this.lblNhuCau.Text = "Nhu cầu của khách hàng";
            // 
            // txtNhuCau
            // 
            this.txtNhuCau.AcceptsReturn = true;
            this.txtNhuCau.Location = new System.Drawing.Point(24, 368);
            this.txtNhuCau.MaxLength = 1000;
            this.txtNhuCau.Multiline = true;
            this.txtNhuCau.Name = "txtNhuCau";
            this.txtNhuCau.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNhuCau.Size = new System.Drawing.Size(512, 56);
            this.txtNhuCau.TabIndex = 19;
            // 
            // lblSanPham
            // 
            this.lblSanPham.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSanPham.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSanPham.Location = new System.Drawing.Point(24, 432);
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.Size = new System.Drawing.Size(512, 20);
            this.lblSanPham.TabIndex = 20;
            this.lblSanPham.Text = "Sản phẩm / giải pháp quan tâm (tích chọn)";
            // 
            // clbSanPham
            // 
            this.clbSanPham.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbSanPham.CheckOnClick = true;
            this.clbSanPham.FormattingEnabled = true;
            this.clbSanPham.IntegralHeight = false;
            this.clbSanPham.Location = new System.Drawing.Point(24, 454);
            this.clbSanPham.Name = "clbSanPham";
            this.clbSanPham.Size = new System.Drawing.Size(512, 96);
            this.clbSanPham.TabIndex = 21;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblGhiChu.Location = new System.Drawing.Point(24, 558);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(512, 20);
            this.lblGhiChu.TabIndex = 22;
            this.lblGhiChu.Text = "Ghi chú";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(24, 580);
            this.txtGhiChu.MaxLength = 500;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(512, 25);
            this.txtGhiChu.TabIndex = 23;
            // 
            // lblLoi
            // 
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 612);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(512, 34);
            this.lblLoi.TabIndex = 24;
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
            this.btnHuy.Location = new System.Drawing.Point(330, 650);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 26;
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
            this.btnLuu.Location = new System.Drawing.Point(436, 650);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 38);
            this.btnLuu.TabIndex = 25;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmThemSuaCoHoi
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(560, 706);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.clbSanPham);
            this.Controls.Add(this.lblSanPham);
            this.Controls.Add(this.txtNhuCau);
            this.Controls.Add(this.lblNhuCau);
            this.Controls.Add(this.dtpNgayChot);
            this.Controls.Add(this.lblNgayChot);
            this.Controls.Add(this.nudGiaTri);
            this.Controls.Add(this.lblGiaTri);
            this.Controls.Add(this.nudTyLe);
            this.Controls.Add(this.lblTyLe);
            this.Controls.Add(this.cboGiaiDoan);
            this.Controls.Add(this.lblGiaiDoan);
            this.Controls.Add(this.cboNguon);
            this.Controls.Add(this.lblNguon);
            this.Controls.Add(this.cboNhanVien);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.cboKhachHang);
            this.Controls.Add(this.lblKhachHang);
            this.Controls.Add(this.txtTenCoHoi);
            this.Controls.Add(this.lblTenCoHoi);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaCoHoi";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo cơ hội";
            this.Load += new System.EventHandler(this.FrmThemSuaCoHoi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTyLe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaTri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblTenCoHoi;
        private System.Windows.Forms.TextBox txtTenCoHoi;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblNguon;
        private System.Windows.Forms.ComboBox cboNguon;
        private System.Windows.Forms.Label lblGiaiDoan;
        private System.Windows.Forms.ComboBox cboGiaiDoan;
        private System.Windows.Forms.Label lblTyLe;
        private System.Windows.Forms.NumericUpDown nudTyLe;
        private System.Windows.Forms.Label lblGiaTri;
        private System.Windows.Forms.NumericUpDown nudGiaTri;
        private System.Windows.Forms.Label lblNgayChot;
        private System.Windows.Forms.DateTimePicker dtpNgayChot;
        private System.Windows.Forms.Label lblNhuCau;
        private System.Windows.Forms.TextBox txtNhuCau;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.CheckedListBox clbSanPham;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
