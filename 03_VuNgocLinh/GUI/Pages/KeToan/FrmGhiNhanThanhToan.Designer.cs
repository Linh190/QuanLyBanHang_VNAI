namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    partial class FrmGhiNhanThanhToan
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
            this.lblNhanHopDong = new System.Windows.Forms.Label();
            this.cboHopDong = new System.Windows.Forms.ComboBox();
            this.lblThongTinHd = new System.Windows.Forms.Label();
            this.lblNhanHoaDon = new System.Windows.Forms.Label();
            this.cboHoaDon = new System.Windows.Forms.ComboBox();
            this.lblNhanNgay = new System.Windows.Forms.Label();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.lblNhanSoTien = new System.Windows.Forms.Label();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.lblNhanPhuongThuc = new System.Windows.Forms.Label();
            this.cboPhuongThuc = new System.Windows.Forms.ComboBox();
            this.lblNhanMaGd = new System.Windows.Forms.Label();
            this.txtMaGiaoDich = new System.Windows.Forms.TextBox();
            this.lblNhanNoiDung = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.chkXacNhanNgay = new System.Windows.Forms.CheckBox();
            this.lblGoiYXacNhan = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuyBo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(188, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Ghi nhận thanh toán";
            // 
            // lblNhanHopDong
            // 
            this.lblNhanHopDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanHopDong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanHopDong.Location = new System.Drawing.Point(24, 58);
            this.lblNhanHopDong.Name = "lblNhanHopDong";
            this.lblNhanHopDong.Size = new System.Drawing.Size(130, 22);
            this.lblNhanHopDong.TabIndex = 1;
            this.lblNhanHopDong.Text = "Hợp đồng *";
            // 
            // cboHopDong
            // 
            this.cboHopDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHopDong.FormattingEnabled = true;
            this.cboHopDong.Location = new System.Drawing.Point(160, 54);
            this.cboHopDong.Name = "cboHopDong";
            this.cboHopDong.Size = new System.Drawing.Size(336, 25);
            this.cboHopDong.TabIndex = 2;
            this.cboHopDong.SelectedIndexChanged += new System.EventHandler(this.cboHopDong_SelectedIndexChanged);
            // 
            // lblThongTinHd
            // 
            this.lblThongTinHd.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblThongTinHd.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblThongTinHd.Location = new System.Drawing.Point(160, 84);
            this.lblThongTinHd.Name = "lblThongTinHd";
            this.lblThongTinHd.Size = new System.Drawing.Size(336, 34);
            this.lblThongTinHd.TabIndex = 3;
            // 
            // lblNhanHoaDon
            // 
            this.lblNhanHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanHoaDon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanHoaDon.Location = new System.Drawing.Point(24, 128);
            this.lblNhanHoaDon.Name = "lblNhanHoaDon";
            this.lblNhanHoaDon.Size = new System.Drawing.Size(130, 22);
            this.lblNhanHoaDon.TabIndex = 4;
            this.lblNhanHoaDon.Text = "Hóa đơn liên quan";
            // 
            // cboHoaDon
            // 
            this.cboHoaDon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHoaDon.FormattingEnabled = true;
            this.cboHoaDon.Location = new System.Drawing.Point(160, 124);
            this.cboHoaDon.Name = "cboHoaDon";
            this.cboHoaDon.Size = new System.Drawing.Size(336, 25);
            this.cboHoaDon.TabIndex = 5;
            this.cboHoaDon.SelectedIndexChanged += new System.EventHandler(this.cboHoaDon_SelectedIndexChanged);
            // 
            // lblNhanNgay
            // 
            this.lblNhanNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanNgay.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNgay.Location = new System.Drawing.Point(24, 162);
            this.lblNhanNgay.Name = "lblNhanNgay";
            this.lblNhanNgay.Size = new System.Drawing.Size(130, 22);
            this.lblNhanNgay.TabIndex = 6;
            this.lblNhanNgay.Text = "Ngày thanh toán *";
            // 
            // dtpNgay
            // 
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgay.Location = new System.Drawing.Point(160, 158);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(150, 25);
            this.dtpNgay.TabIndex = 7;
            // 
            // lblNhanSoTien
            // 
            this.lblNhanSoTien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanSoTien.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSoTien.Location = new System.Drawing.Point(24, 196);
            this.lblNhanSoTien.Name = "lblNhanSoTien";
            this.lblNhanSoTien.Size = new System.Drawing.Size(130, 22);
            this.lblNhanSoTien.TabIndex = 8;
            this.lblNhanSoTien.Text = "Số tiền (đ) *";
            // 
            // txtSoTien
            // 
            this.txtSoTien.Location = new System.Drawing.Point(160, 192);
            this.txtSoTien.MaxLength = 24;
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.Size = new System.Drawing.Size(336, 25);
            this.txtSoTien.TabIndex = 9;
            this.txtSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSoTien.Leave += new System.EventHandler(this.txtSoTien_Leave);
            // 
            // lblNhanPhuongThuc
            // 
            this.lblNhanPhuongThuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanPhuongThuc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanPhuongThuc.Location = new System.Drawing.Point(24, 230);
            this.lblNhanPhuongThuc.Name = "lblNhanPhuongThuc";
            this.lblNhanPhuongThuc.Size = new System.Drawing.Size(130, 22);
            this.lblNhanPhuongThuc.TabIndex = 10;
            this.lblNhanPhuongThuc.Text = "Phương thức *";
            // 
            // cboPhuongThuc
            // 
            this.cboPhuongThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhuongThuc.FormattingEnabled = true;
            this.cboPhuongThuc.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản",
            "Khác"});
            this.cboPhuongThuc.Location = new System.Drawing.Point(160, 226);
            this.cboPhuongThuc.Name = "cboPhuongThuc";
            this.cboPhuongThuc.Size = new System.Drawing.Size(200, 25);
            this.cboPhuongThuc.TabIndex = 11;
            // 
            // lblNhanMaGd
            // 
            this.lblNhanMaGd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanMaGd.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanMaGd.Location = new System.Drawing.Point(24, 264);
            this.lblNhanMaGd.Name = "lblNhanMaGd";
            this.lblNhanMaGd.Size = new System.Drawing.Size(130, 22);
            this.lblNhanMaGd.TabIndex = 12;
            this.lblNhanMaGd.Text = "Mã giao dịch";
            // 
            // txtMaGiaoDich
            // 
            this.txtMaGiaoDich.Location = new System.Drawing.Point(160, 260);
            this.txtMaGiaoDich.MaxLength = 50;
            this.txtMaGiaoDich.Name = "txtMaGiaoDich";
            this.txtMaGiaoDich.Size = new System.Drawing.Size(336, 25);
            this.txtMaGiaoDich.TabIndex = 13;
            // 
            // lblNhanNoiDung
            // 
            this.lblNhanNoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanNoiDung.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNoiDung.Location = new System.Drawing.Point(24, 298);
            this.lblNhanNoiDung.Name = "lblNhanNoiDung";
            this.lblNhanNoiDung.Size = new System.Drawing.Size(130, 22);
            this.lblNhanNoiDung.TabIndex = 14;
            this.lblNhanNoiDung.Text = "Nội dung";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(160, 294);
            this.txtNoiDung.MaxLength = 1000;
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(336, 62);
            this.txtNoiDung.TabIndex = 15;
            // 
            // chkXacNhanNgay
            // 
            this.chkXacNhanNgay.AutoSize = true;
            this.chkXacNhanNgay.Checked = true;
            this.chkXacNhanNgay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkXacNhanNgay.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.chkXacNhanNgay.Location = new System.Drawing.Point(160, 368);
            this.chkXacNhanNgay.Name = "chkXacNhanNgay";
            this.chkXacNhanNgay.Size = new System.Drawing.Size(236, 21);
            this.chkXacNhanNgay.TabIndex = 16;
            this.chkXacNhanNgay.Text = "Đã nhận tiền, xác nhận ngay";
            this.chkXacNhanNgay.UseVisualStyleBackColor = true;
            // 
            // lblGoiYXacNhan
            // 
            this.lblGoiYXacNhan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblGoiYXacNhan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGoiYXacNhan.Location = new System.Drawing.Point(160, 392);
            this.lblGoiYXacNhan.Name = "lblGoiYXacNhan";
            this.lblGoiYXacNhan.Size = new System.Drawing.Size(336, 34);
            this.lblGoiYXacNhan.TabIndex = 17;
            this.lblGoiYXacNhan.Text = "Bỏ chọn nếu chưa đối chiếu được: khoản này ở trạng thái chờ xác nhận và chưa tính vào số đã thu.";
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 434);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(472, 40);
            this.lblLoi.TabIndex = 18;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(296, 482);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 36);
            this.btnLuu.TabIndex = 19;
            this.btnLuu.Text = "Ghi nhận";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuyBo
            // 
            this.btnHuyBo.BackColor = System.Drawing.Color.White;
            this.btnHuyBo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyBo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuyBo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnHuyBo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyBo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnHuyBo.Location = new System.Drawing.Point(402, 482);
            this.btnHuyBo.Name = "btnHuyBo";
            this.btnHuyBo.Size = new System.Drawing.Size(94, 36);
            this.btnHuyBo.TabIndex = 20;
            this.btnHuyBo.Text = "Hủy bỏ";
            this.btnHuyBo.UseVisualStyleBackColor = false;
            // 
            // FrmGhiNhanThanhToan
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuyBo;
            this.ClientSize = new System.Drawing.Size(520, 538);
            this.Controls.Add(this.btnHuyBo);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.lblGoiYXacNhan);
            this.Controls.Add(this.chkXacNhanNgay);
            this.Controls.Add(this.txtNoiDung);
            this.Controls.Add(this.lblNhanNoiDung);
            this.Controls.Add(this.txtMaGiaoDich);
            this.Controls.Add(this.lblNhanMaGd);
            this.Controls.Add(this.cboPhuongThuc);
            this.Controls.Add(this.lblNhanPhuongThuc);
            this.Controls.Add(this.txtSoTien);
            this.Controls.Add(this.lblNhanSoTien);
            this.Controls.Add(this.dtpNgay);
            this.Controls.Add(this.lblNhanNgay);
            this.Controls.Add(this.cboHoaDon);
            this.Controls.Add(this.lblNhanHoaDon);
            this.Controls.Add(this.lblThongTinHd);
            this.Controls.Add(this.cboHopDong);
            this.Controls.Add(this.lblNhanHopDong);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGhiNhanThanhToan";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận thanh toán";
            this.Load += new System.EventHandler(this.FrmGhiNhanThanhToan_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNhanHopDong;
        private System.Windows.Forms.ComboBox cboHopDong;
        private System.Windows.Forms.Label lblThongTinHd;
        private System.Windows.Forms.Label lblNhanHoaDon;
        private System.Windows.Forms.ComboBox cboHoaDon;
        private System.Windows.Forms.Label lblNhanNgay;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.Label lblNhanSoTien;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.Label lblNhanPhuongThuc;
        private System.Windows.Forms.ComboBox cboPhuongThuc;
        private System.Windows.Forms.Label lblNhanMaGd;
        private System.Windows.Forms.TextBox txtMaGiaoDich;
        private System.Windows.Forms.Label lblNhanNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.CheckBox chkXacNhanNgay;
        private System.Windows.Forms.Label lblGoiYXacNhan;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuyBo;
    }
}
