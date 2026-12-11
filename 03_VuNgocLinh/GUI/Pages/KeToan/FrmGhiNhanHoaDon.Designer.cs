namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    partial class FrmGhiNhanHoaDon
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
            this.lblNhanKyHieu = new System.Windows.Forms.Label();
            this.txtKyHieu = new System.Windows.Forms.TextBox();
            this.lblNhanSo = new System.Windows.Forms.Label();
            this.txtSoHoaDon = new System.Windows.Forms.TextBox();
            this.lblNhanNgay = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNhanTruoc = new System.Windows.Forms.Label();
            this.txtTruocThue = new System.Windows.Forms.TextBox();
            this.lblNhanThueSuat = new System.Windows.Forms.Label();
            this.cboThueSuat = new System.Windows.Forms.ComboBox();
            this.lblNhanTienThue = new System.Windows.Forms.Label();
            this.txtTienThue = new System.Windows.Forms.TextBox();
            this.lblNhanTong = new System.Windows.Forms.Label();
            this.lblTong = new System.Windows.Forms.Label();
            this.lblNhanTep = new System.Windows.Forms.Label();
            this.txtTep = new System.Windows.Forms.TextBox();
            this.btnChonTep = new System.Windows.Forms.Button();
            this.lblGoiYTep = new System.Windows.Forms.Label();
            this.lblNhanGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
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
            this.lblTieuDe.Size = new System.Drawing.Size(230, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Ghi nhận hóa đơn điện tử";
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
            // lblNhanKyHieu
            // 
            this.lblNhanKyHieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanKyHieu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanKyHieu.Location = new System.Drawing.Point(24, 128);
            this.lblNhanKyHieu.Name = "lblNhanKyHieu";
            this.lblNhanKyHieu.Size = new System.Drawing.Size(130, 22);
            this.lblNhanKyHieu.TabIndex = 4;
            this.lblNhanKyHieu.Text = "Ký hiệu hóa đơn *";
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.Location = new System.Drawing.Point(160, 124);
            this.txtKyHieu.MaxLength = 20;
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Size = new System.Drawing.Size(336, 25);
            this.txtKyHieu.TabIndex = 5;
            // 
            // lblNhanSo
            // 
            this.lblNhanSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanSo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSo.Location = new System.Drawing.Point(24, 162);
            this.lblNhanSo.Name = "lblNhanSo";
            this.lblNhanSo.Size = new System.Drawing.Size(130, 22);
            this.lblNhanSo.TabIndex = 6;
            this.lblNhanSo.Text = "Số hóa đơn *";
            // 
            // txtSoHoaDon
            // 
            this.txtSoHoaDon.Location = new System.Drawing.Point(160, 158);
            this.txtSoHoaDon.MaxLength = 20;
            this.txtSoHoaDon.Name = "txtSoHoaDon";
            this.txtSoHoaDon.Size = new System.Drawing.Size(336, 25);
            this.txtSoHoaDon.TabIndex = 7;
            // 
            // lblNhanNgay
            // 
            this.lblNhanNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanNgay.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNgay.Location = new System.Drawing.Point(24, 196);
            this.lblNhanNgay.Name = "lblNhanNgay";
            this.lblNhanNgay.Size = new System.Drawing.Size(130, 22);
            this.lblNhanNgay.TabIndex = 8;
            this.lblNhanNgay.Text = "Ngày lập *";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayLap.Location = new System.Drawing.Point(160, 192);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(150, 25);
            this.dtpNgayLap.TabIndex = 9;
            // 
            // lblNhanTruoc
            // 
            this.lblNhanTruoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTruoc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTruoc.Location = new System.Drawing.Point(24, 230);
            this.lblNhanTruoc.Name = "lblNhanTruoc";
            this.lblNhanTruoc.Size = new System.Drawing.Size(130, 22);
            this.lblNhanTruoc.TabIndex = 10;
            this.lblNhanTruoc.Text = "Trước thuế (đ) *";
            // 
            // txtTruocThue
            // 
            this.txtTruocThue.Location = new System.Drawing.Point(160, 226);
            this.txtTruocThue.MaxLength = 24;
            this.txtTruocThue.Name = "txtTruocThue";
            this.txtTruocThue.Size = new System.Drawing.Size(336, 25);
            this.txtTruocThue.TabIndex = 11;
            this.txtTruocThue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTruocThue.TextChanged += new System.EventHandler(this.txtTruocThue_TextChanged);
            this.txtTruocThue.Leave += new System.EventHandler(this.txtTien_Leave);
            // 
            // lblNhanThueSuat
            // 
            this.lblNhanThueSuat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanThueSuat.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanThueSuat.Location = new System.Drawing.Point(24, 264);
            this.lblNhanThueSuat.Name = "lblNhanThueSuat";
            this.lblNhanThueSuat.Size = new System.Drawing.Size(130, 22);
            this.lblNhanThueSuat.TabIndex = 12;
            this.lblNhanThueSuat.Text = "Thuế suất GTGT";
            // 
            // cboThueSuat
            // 
            this.cboThueSuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThueSuat.FormattingEnabled = true;
            this.cboThueSuat.Items.AddRange(new object[] {
            "0%",
            "5%",
            "8%",
            "10%",
            "Khác (nhập tiền thuế)"});
            this.cboThueSuat.Location = new System.Drawing.Point(160, 260);
            this.cboThueSuat.Name = "cboThueSuat";
            this.cboThueSuat.Size = new System.Drawing.Size(200, 25);
            this.cboThueSuat.TabIndex = 13;
            this.cboThueSuat.SelectedIndexChanged += new System.EventHandler(this.cboThueSuat_SelectedIndexChanged);
            // 
            // lblNhanTienThue
            // 
            this.lblNhanTienThue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTienThue.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTienThue.Location = new System.Drawing.Point(24, 298);
            this.lblNhanTienThue.Name = "lblNhanTienThue";
            this.lblNhanTienThue.Size = new System.Drawing.Size(130, 22);
            this.lblNhanTienThue.TabIndex = 14;
            this.lblNhanTienThue.Text = "Tiền thuế (đ)";
            // 
            // txtTienThue
            // 
            this.txtTienThue.Location = new System.Drawing.Point(160, 294);
            this.txtTienThue.MaxLength = 24;
            this.txtTienThue.Name = "txtTienThue";
            this.txtTienThue.Size = new System.Drawing.Size(336, 25);
            this.txtTienThue.TabIndex = 15;
            this.txtTienThue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTienThue.TextChanged += new System.EventHandler(this.txtTienThue_TextChanged);
            this.txtTienThue.Leave += new System.EventHandler(this.txtTien_Leave);
            // 
            // lblNhanTong
            // 
            this.lblNhanTong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTong.Location = new System.Drawing.Point(24, 332);
            this.lblNhanTong.Name = "lblNhanTong";
            this.lblNhanTong.Size = new System.Drawing.Size(130, 22);
            this.lblNhanTong.TabIndex = 16;
            this.lblNhanTong.Text = "Tổng giá trị";
            // 
            // lblTong
            // 
            this.lblTong.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblTong.Location = new System.Drawing.Point(160, 330);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(336, 24);
            this.lblTong.TabIndex = 17;
            this.lblTong.Text = "—";
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNhanTep
            // 
            this.lblNhanTep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanTep.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTep.Location = new System.Drawing.Point(24, 368);
            this.lblNhanTep.Name = "lblNhanTep";
            this.lblNhanTep.Size = new System.Drawing.Size(130, 22);
            this.lblNhanTep.TabIndex = 18;
            this.lblNhanTep.Text = "Tệp hóa đơn";
            // 
            // txtTep
            // 
            this.txtTep.Location = new System.Drawing.Point(160, 364);
            this.txtTep.Name = "txtTep";
            this.txtTep.ReadOnly = true;
            this.txtTep.Size = new System.Drawing.Size(236, 25);
            this.txtTep.TabIndex = 19;
            // 
            // btnChonTep
            // 
            this.btnChonTep.BackColor = System.Drawing.Color.White;
            this.btnChonTep.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChonTep.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnChonTep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonTep.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnChonTep.Location = new System.Drawing.Point(402, 363);
            this.btnChonTep.Name = "btnChonTep";
            this.btnChonTep.Size = new System.Drawing.Size(94, 28);
            this.btnChonTep.TabIndex = 20;
            this.btnChonTep.Text = "Chọn tệp...";
            this.btnChonTep.UseVisualStyleBackColor = false;
            this.btnChonTep.Click += new System.EventHandler(this.btnChonTep_Click);
            // 
            // lblGoiYTep
            // 
            this.lblGoiYTep.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblGoiYTep.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGoiYTep.Location = new System.Drawing.Point(160, 394);
            this.lblGoiYTep.Name = "lblGoiYTep";
            this.lblGoiYTep.Size = new System.Drawing.Size(336, 32);
            this.lblGoiYTep.TabIndex = 21;
            // 
            // lblNhanGhiChu
            // 
            this.lblNhanGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanGhiChu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGhiChu.Location = new System.Drawing.Point(24, 432);
            this.lblNhanGhiChu.Name = "lblNhanGhiChu";
            this.lblNhanGhiChu.Size = new System.Drawing.Size(130, 22);
            this.lblNhanGhiChu.TabIndex = 22;
            this.lblNhanGhiChu.Text = "Ghi chú";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(160, 428);
            this.txtGhiChu.MaxLength = 500;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChu.Size = new System.Drawing.Size(336, 52);
            this.txtGhiChu.TabIndex = 23;
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 488);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(472, 40);
            this.lblLoi.TabIndex = 24;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(296, 536);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 36);
            this.btnLuu.TabIndex = 25;
            this.btnLuu.Text = "Lưu";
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
            this.btnHuyBo.Location = new System.Drawing.Point(402, 536);
            this.btnHuyBo.Name = "btnHuyBo";
            this.btnHuyBo.Size = new System.Drawing.Size(94, 36);
            this.btnHuyBo.TabIndex = 26;
            this.btnHuyBo.Text = "Hủy bỏ";
            this.btnHuyBo.UseVisualStyleBackColor = false;
            // 
            // FrmGhiNhanHoaDon
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuyBo;
            this.ClientSize = new System.Drawing.Size(520, 592);
            this.Controls.Add(this.btnHuyBo);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblNhanGhiChu);
            this.Controls.Add(this.lblGoiYTep);
            this.Controls.Add(this.btnChonTep);
            this.Controls.Add(this.txtTep);
            this.Controls.Add(this.lblNhanTep);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.lblNhanTong);
            this.Controls.Add(this.txtTienThue);
            this.Controls.Add(this.lblNhanTienThue);
            this.Controls.Add(this.cboThueSuat);
            this.Controls.Add(this.lblNhanThueSuat);
            this.Controls.Add(this.txtTruocThue);
            this.Controls.Add(this.lblNhanTruoc);
            this.Controls.Add(this.dtpNgayLap);
            this.Controls.Add(this.lblNhanNgay);
            this.Controls.Add(this.txtSoHoaDon);
            this.Controls.Add(this.lblNhanSo);
            this.Controls.Add(this.txtKyHieu);
            this.Controls.Add(this.lblNhanKyHieu);
            this.Controls.Add(this.lblThongTinHd);
            this.Controls.Add(this.cboHopDong);
            this.Controls.Add(this.lblNhanHopDong);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGhiNhanHoaDon";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận hóa đơn";
            this.Load += new System.EventHandler(this.FrmGhiNhanHoaDon_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNhanHopDong;
        private System.Windows.Forms.ComboBox cboHopDong;
        private System.Windows.Forms.Label lblThongTinHd;
        private System.Windows.Forms.Label lblNhanKyHieu;
        private System.Windows.Forms.TextBox txtKyHieu;
        private System.Windows.Forms.Label lblNhanSo;
        private System.Windows.Forms.TextBox txtSoHoaDon;
        private System.Windows.Forms.Label lblNhanNgay;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.Label lblNhanTruoc;
        private System.Windows.Forms.TextBox txtTruocThue;
        private System.Windows.Forms.Label lblNhanThueSuat;
        private System.Windows.Forms.ComboBox cboThueSuat;
        private System.Windows.Forms.Label lblNhanTienThue;
        private System.Windows.Forms.TextBox txtTienThue;
        private System.Windows.Forms.Label lblNhanTong;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblNhanTep;
        private System.Windows.Forms.TextBox txtTep;
        private System.Windows.Forms.Button btnChonTep;
        private System.Windows.Forms.Label lblGoiYTep;
        private System.Windows.Forms.Label lblNhanGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuyBo;
    }
}
