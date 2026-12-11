namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmThemSuaLichHen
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
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTieuDeLich = new System.Windows.Forms.Label();
            this.txtTieuDe = new System.Windows.Forms.TextBox();
            this.lblDuKien = new System.Windows.Forms.Label();
            this.dtpDuKien = new System.Windows.Forms.DateTimePicker();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblCoHoi = new System.Windows.Forms.Label();
            this.cboCoHoi = new System.Windows.Forms.ComboBox();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblNguoiThamDu = new System.Windows.Forms.Label();
            this.txtNguoiThamDu = new System.Windows.Forms.TextBox();
            this.lblHoanTat = new System.Windows.Forms.Label();
            this.dtpHoanTat = new System.Windows.Forms.DateTimePicker();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();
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
            this.lblTieuDe.Size = new System.Drawing.Size(143, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm lịch hẹn";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(512, 20);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Khách hàng: Trường THPT Ví Dụ";
            // 
            // lblLoai
            // 
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLoai.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLoai.Location = new System.Drawing.Point(24, 80);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(250, 20);
            this.lblLoai.TabIndex = 2;
            this.lblLoai.Text = "Loại hoạt động *";
            // 
            // cboLoai
            // 
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Items.AddRange(new object[] {
            "Gặp mặt",
            "Cuộc gọi",
            "Demo sản phẩm",
            "Tập huấn",
            "Khác"});
            this.cboLoai.Location = new System.Drawing.Point(24, 102);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(250, 25);
            this.cboLoai.TabIndex = 3;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTrangThai.Location = new System.Drawing.Point(286, 80);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(250, 20);
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Đã lên lịch",
            "Hoàn thành",
            "Đã hủy"});
            this.cboTrangThai.Location = new System.Drawing.Point(286, 102);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(250, 25);
            this.cboTrangThai.TabIndex = 5;
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboTrangThai_SelectedIndexChanged);
            // 
            // lblTieuDeLich
            // 
            this.lblTieuDeLich.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTieuDeLich.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTieuDeLich.Location = new System.Drawing.Point(24, 134);
            this.lblTieuDeLich.Name = "lblTieuDeLich";
            this.lblTieuDeLich.Size = new System.Drawing.Size(512, 20);
            this.lblTieuDeLich.TabIndex = 6;
            this.lblTieuDeLich.Text = "Tiêu đề *";
            // 
            // txtTieuDe
            // 
            this.txtTieuDe.Location = new System.Drawing.Point(24, 156);
            this.txtTieuDe.MaxLength = 200;
            this.txtTieuDe.Name = "txtTieuDe";
            this.txtTieuDe.Size = new System.Drawing.Size(512, 25);
            this.txtTieuDe.TabIndex = 7;
            // 
            // lblDuKien
            // 
            this.lblDuKien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDuKien.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDuKien.Location = new System.Drawing.Point(24, 188);
            this.lblDuKien.Name = "lblDuKien";
            this.lblDuKien.Size = new System.Drawing.Size(250, 20);
            this.lblDuKien.TabIndex = 8;
            this.lblDuKien.Text = "Thời gian dự kiến *";
            // 
            // dtpDuKien
            // 
            this.dtpDuKien.CustomFormat = "dd/MM/yyyy  HH:mm";
            this.dtpDuKien.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDuKien.Location = new System.Drawing.Point(24, 210);
            this.dtpDuKien.Name = "dtpDuKien";
            this.dtpDuKien.Size = new System.Drawing.Size(250, 25);
            this.dtpDuKien.TabIndex = 9;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanVien.Location = new System.Drawing.Point(286, 188);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(250, 20);
            this.lblNhanVien.TabIndex = 10;
            this.lblNhanVien.Text = "Nhân viên phụ trách *";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(286, 210);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(250, 25);
            this.cboNhanVien.TabIndex = 11;
            // 
            // lblCoHoi
            // 
            this.lblCoHoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCoHoi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCoHoi.Location = new System.Drawing.Point(24, 242);
            this.lblCoHoi.Name = "lblCoHoi";
            this.lblCoHoi.Size = new System.Drawing.Size(512, 20);
            this.lblCoHoi.TabIndex = 12;
            this.lblCoHoi.Text = "Cơ hội liên quan (không bắt buộc)";
            // 
            // cboCoHoi
            // 
            this.cboCoHoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCoHoi.FormattingEnabled = true;
            this.cboCoHoi.Location = new System.Drawing.Point(24, 264);
            this.cboCoHoi.Name = "cboCoHoi";
            this.cboCoHoi.Size = new System.Drawing.Size(512, 25);
            this.cboCoHoi.TabIndex = 13;
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNoiDung.Location = new System.Drawing.Point(24, 296);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(512, 20);
            this.lblNoiDung.TabIndex = 14;
            this.lblNoiDung.Text = "Nội dung / mục đích";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(24, 318);
            this.txtNoiDung.MaxLength = 1000;
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(512, 56);
            this.txtNoiDung.TabIndex = 15;
            // 
            // lblNguoiThamDu
            // 
            this.lblNguoiThamDu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNguoiThamDu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNguoiThamDu.Location = new System.Drawing.Point(24, 382);
            this.lblNguoiThamDu.Name = "lblNguoiThamDu";
            this.lblNguoiThamDu.Size = new System.Drawing.Size(512, 20);
            this.lblNguoiThamDu.TabIndex = 16;
            this.lblNguoiThamDu.Text = "Người tham dự";
            // 
            // txtNguoiThamDu
            // 
            this.txtNguoiThamDu.Location = new System.Drawing.Point(24, 404);
            this.txtNguoiThamDu.MaxLength = 300;
            this.txtNguoiThamDu.Name = "txtNguoiThamDu";
            this.txtNguoiThamDu.Size = new System.Drawing.Size(512, 25);
            this.txtNguoiThamDu.TabIndex = 17;
            // 
            // lblHoanTat
            // 
            this.lblHoanTat.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblHoanTat.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblHoanTat.Location = new System.Drawing.Point(24, 438);
            this.lblHoanTat.Name = "lblHoanTat";
            this.lblHoanTat.Size = new System.Drawing.Size(250, 20);
            this.lblHoanTat.TabIndex = 18;
            this.lblHoanTat.Text = "Hoàn tất lúc";
            // 
            // dtpHoanTat
            // 
            this.dtpHoanTat.CustomFormat = "dd/MM/yyyy  HH:mm";
            this.dtpHoanTat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHoanTat.Location = new System.Drawing.Point(24, 460);
            this.dtpHoanTat.Name = "dtpHoanTat";
            this.dtpHoanTat.Size = new System.Drawing.Size(250, 25);
            this.dtpHoanTat.TabIndex = 19;
            // 
            // lblKetQua
            // 
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblKetQua.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblKetQua.Location = new System.Drawing.Point(24, 492);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(512, 20);
            this.lblKetQua.TabIndex = 20;
            this.lblKetQua.Text = "Kết quả thực hiện (nhập khi hoàn thành)";
            // 
            // txtKetQua
            // 
            this.txtKetQua.Location = new System.Drawing.Point(24, 514);
            this.txtKetQua.MaxLength = 1000;
            this.txtKetQua.Multiline = true;
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKetQua.Size = new System.Drawing.Size(512, 56);
            this.txtKetQua.TabIndex = 21;
            // 
            // lblLoi
            // 
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 578);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(512, 34);
            this.lblLoi.TabIndex = 22;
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
            this.btnHuy.Location = new System.Drawing.Point(330, 616);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 24;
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
            this.btnLuu.Location = new System.Drawing.Point(436, 616);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 38);
            this.btnLuu.TabIndex = 23;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmThemSuaLichHen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(560, 666);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.dtpHoanTat);
            this.Controls.Add(this.lblHoanTat);
            this.Controls.Add(this.txtNguoiThamDu);
            this.Controls.Add(this.lblNguoiThamDu);
            this.Controls.Add(this.txtNoiDung);
            this.Controls.Add(this.lblNoiDung);
            this.Controls.Add(this.cboCoHoi);
            this.Controls.Add(this.lblCoHoi);
            this.Controls.Add(this.cboNhanVien);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.dtpDuKien);
            this.Controls.Add(this.lblDuKien);
            this.Controls.Add(this.txtTieuDe);
            this.Controls.Add(this.lblTieuDeLich);
            this.Controls.Add(this.cboTrangThai);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.cboLoai);
            this.Controls.Add(this.lblLoai);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaLichHen";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm lịch hẹn";
            this.Load += new System.EventHandler(this.FrmThemSuaLichHen_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblTieuDeLich;
        private System.Windows.Forms.TextBox txtTieuDe;
        private System.Windows.Forms.Label lblDuKien;
        private System.Windows.Forms.DateTimePicker dtpDuKien;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblCoHoi;
        private System.Windows.Forms.ComboBox cboCoHoi;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label lblNguoiThamDu;
        private System.Windows.Forms.TextBox txtNguoiThamDu;
        private System.Windows.Forms.Label lblHoanTat;
        private System.Windows.Forms.DateTimePicker dtpHoanTat;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
