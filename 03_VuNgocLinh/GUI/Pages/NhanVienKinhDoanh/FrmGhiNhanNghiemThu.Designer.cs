namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    partial class FrmGhiNhanNghiemThu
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
            this.lblNhanDonHang = new System.Windows.Forms.Label();
            this.cboDonHang = new System.Windows.Forms.ComboBox();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblNhanBanGiao = new System.Windows.Forms.Label();
            this.dtpNgayBanGiao = new System.Windows.Forms.DateTimePicker();
            this.lblNhanNghiemThu = new System.Windows.Forms.Label();
            this.dtpNgayNghiemThu = new System.Windows.Forms.DateTimePicker();
            this.lblNhanKetQua = new System.Windows.Forms.Label();
            this.rdoDat = new System.Windows.Forms.RadioButton();
            this.rdoChuaChapNhan = new System.Windows.Forms.RadioButton();
            this.lblNhanNoiDung = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblNhanLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblNhanTep = new System.Windows.Forms.Label();
            this.txtTep = new System.Windows.Forms.TextBox();
            this.btnChonTep = new System.Windows.Forms.Button();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNhanDonHang
            // 
            this.lblNhanDonHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanDonHang.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanDonHang.Location = new System.Drawing.Point(16, 14);
            this.lblNhanDonHang.Name = "lblNhanDonHang";
            this.lblNhanDonHang.Size = new System.Drawing.Size(528, 20);
            this.lblNhanDonHang.TabIndex = 0;
            this.lblNhanDonHang.Text = "Đơn hàng cần nghiệm thu";
            // 
            // cboDonHang
            // 
            this.cboDonHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDonHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboDonHang.FormattingEnabled = true;
            this.cboDonHang.Location = new System.Drawing.Point(16, 36);
            this.cboDonHang.Name = "cboDonHang";
            this.cboDonHang.Size = new System.Drawing.Size(528, 25);
            this.cboDonHang.TabIndex = 1;
            this.cboDonHang.SelectedIndexChanged += new System.EventHandler(this.cboDonHang_SelectedIndexChanged);
            // 
            // lblThongTin
            // 
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblThongTin.Location = new System.Drawing.Point(16, 66);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(528, 38);
            this.lblThongTin.TabIndex = 2;
            // 
            // lblNhanBanGiao
            // 
            this.lblNhanBanGiao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanBanGiao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanBanGiao.Location = new System.Drawing.Point(16, 110);
            this.lblNhanBanGiao.Name = "lblNhanBanGiao";
            this.lblNhanBanGiao.Size = new System.Drawing.Size(250, 20);
            this.lblNhanBanGiao.TabIndex = 3;
            this.lblNhanBanGiao.Text = "Ngày bàn giao";
            // 
            // dtpNgayBanGiao
            // 
            this.dtpNgayBanGiao.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayBanGiao.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgayBanGiao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayBanGiao.Location = new System.Drawing.Point(16, 132);
            this.dtpNgayBanGiao.Name = "dtpNgayBanGiao";
            this.dtpNgayBanGiao.Size = new System.Drawing.Size(250, 25);
            this.dtpNgayBanGiao.TabIndex = 4;
            this.dtpNgayBanGiao.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanNghiemThu
            // 
            this.lblNhanNghiemThu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNghiemThu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNghiemThu.Location = new System.Drawing.Point(294, 110);
            this.lblNhanNghiemThu.Name = "lblNhanNghiemThu";
            this.lblNhanNghiemThu.Size = new System.Drawing.Size(250, 20);
            this.lblNhanNghiemThu.TabIndex = 5;
            this.lblNhanNghiemThu.Text = "Ngày nghiệm thu (khi kết quả là Đạt)";
            // 
            // dtpNgayNghiemThu
            // 
            this.dtpNgayNghiemThu.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNghiemThu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgayNghiemThu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNghiemThu.Location = new System.Drawing.Point(294, 132);
            this.dtpNgayNghiemThu.Name = "dtpNgayNghiemThu";
            this.dtpNgayNghiemThu.Size = new System.Drawing.Size(250, 25);
            this.dtpNgayNghiemThu.TabIndex = 6;
            this.dtpNgayNghiemThu.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanKetQua
            // 
            this.lblNhanKetQua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanKetQua.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanKetQua.Location = new System.Drawing.Point(16, 172);
            this.lblNhanKetQua.Name = "lblNhanKetQua";
            this.lblNhanKetQua.Size = new System.Drawing.Size(528, 20);
            this.lblNhanKetQua.TabIndex = 7;
            this.lblNhanKetQua.Text = "Kết quả nghiệm thu";
            // 
            // rdoDat
            // 
            this.rdoDat.AutoSize = true;
            this.rdoDat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoDat.Location = new System.Drawing.Point(16, 196);
            this.rdoDat.Name = "rdoDat";
            this.rdoDat.Size = new System.Drawing.Size(226, 23);
            this.rdoDat.TabIndex = 8;
            this.rdoDat.Text = "Đạt (nhà trường chấp nhận)";
            this.rdoDat.UseVisualStyleBackColor = true;
            this.rdoDat.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // rdoChuaChapNhan
            // 
            this.rdoChuaChapNhan.AutoSize = true;
            this.rdoChuaChapNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoChuaChapNhan.Location = new System.Drawing.Point(294, 196);
            this.rdoChuaChapNhan.Name = "rdoChuaChapNhan";
            this.rdoChuaChapNhan.Size = new System.Drawing.Size(138, 23);
            this.rdoChuaChapNhan.TabIndex = 9;
            this.rdoChuaChapNhan.Text = "Chưa chấp nhận";
            this.rdoChuaChapNhan.UseVisualStyleBackColor = true;
            this.rdoChuaChapNhan.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // lblNhanNoiDung
            // 
            this.lblNhanNoiDung.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNoiDung.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNoiDung.Location = new System.Drawing.Point(16, 232);
            this.lblNhanNoiDung.Name = "lblNhanNoiDung";
            this.lblNhanNoiDung.Size = new System.Drawing.Size(528, 20);
            this.lblNhanNoiDung.TabIndex = 10;
            this.lblNhanNoiDung.Text = "Nội dung bàn giao, nghiệm thu";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNoiDung.Location = new System.Drawing.Point(16, 254);
            this.txtNoiDung.MaxLength = 1000;
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(528, 78);
            this.txtNoiDung.TabIndex = 11;
            this.txtNoiDung.TextChanged += new System.EventHandler(this.txtNoiDung_TextChanged);
            // 
            // lblNhanLyDo
            // 
            this.lblNhanLyDo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanLyDo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanLyDo.Location = new System.Drawing.Point(16, 342);
            this.lblNhanLyDo.Name = "lblNhanLyDo";
            this.lblNhanLyDo.Size = new System.Drawing.Size(528, 20);
            this.lblNhanLyDo.TabIndex = 12;
            this.lblNhanLyDo.Text = "Lý do nhà trường chưa chấp nhận (khi kết quả là Chưa chấp nhận)";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLyDo.Location = new System.Drawing.Point(16, 364);
            this.txtLyDo.MaxLength = 500;
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLyDo.Size = new System.Drawing.Size(528, 62);
            this.txtLyDo.TabIndex = 13;
            this.txtLyDo.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanTep
            // 
            this.lblNhanTep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanTep.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTep.Location = new System.Drawing.Point(16, 438);
            this.lblNhanTep.Name = "lblNhanTep";
            this.lblNhanTep.Size = new System.Drawing.Size(528, 20);
            this.lblNhanTep.TabIndex = 14;
            this.lblNhanTep.Text = "Biên bản đã ký (PDF, PNG hoặc JPG, tối đa 10 MB)";
            // 
            // txtTep
            // 
            this.txtTep.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTep.Location = new System.Drawing.Point(16, 460);
            this.txtTep.Name = "txtTep";
            this.txtTep.ReadOnly = true;
            this.txtTep.Size = new System.Drawing.Size(400, 25);
            this.txtTep.TabIndex = 15;
            // 
            // btnChonTep
            // 
            this.btnChonTep.BackColor = System.Drawing.Color.White;
            this.btnChonTep.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChonTep.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnChonTep.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnChonTep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonTep.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnChonTep.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnChonTep.Location = new System.Drawing.Point(424, 458);
            this.btnChonTep.Name = "btnChonTep";
            this.btnChonTep.Size = new System.Drawing.Size(120, 29);
            this.btnChonTep.TabIndex = 16;
            this.btnChonTep.Text = "Chọn tệp…";
            this.btnChonTep.UseVisualStyleBackColor = false;
            this.btnChonTep.Click += new System.EventHandler(this.btnChonTep_Click);
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(16, 496);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(528, 44);
            this.lblLoi.TabIndex = 17;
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
            this.btnLuu.Location = new System.Drawing.Point(296, 548);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(150, 38);
            this.btnLuu.TabIndex = 18;
            this.btnLuu.Text = "Ghi nhận";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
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
            this.btnHuy.Location = new System.Drawing.Point(454, 548);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 38);
            this.btnHuy.TabIndex = 19;
            this.btnHuy.Text = "Hủy bỏ";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmGhiNhanNghiemThu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(560, 602);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.btnChonTep);
            this.Controls.Add(this.txtTep);
            this.Controls.Add(this.lblNhanTep);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.lblNhanLyDo);
            this.Controls.Add(this.txtNoiDung);
            this.Controls.Add(this.lblNhanNoiDung);
            this.Controls.Add(this.rdoChuaChapNhan);
            this.Controls.Add(this.rdoDat);
            this.Controls.Add(this.lblNhanKetQua);
            this.Controls.Add(this.dtpNgayNghiemThu);
            this.Controls.Add(this.lblNhanNghiemThu);
            this.Controls.Add(this.dtpNgayBanGiao);
            this.Controls.Add(this.lblNhanBanGiao);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.cboDonHang);
            this.Controls.Add(this.lblNhanDonHang);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGhiNhanNghiemThu";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận nghiệm thu";
            this.Load += new System.EventHandler(this.FrmGhiNhanNghiemThu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNhanDonHang;
        private System.Windows.Forms.ComboBox cboDonHang;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblNhanBanGiao;
        private System.Windows.Forms.DateTimePicker dtpNgayBanGiao;
        private System.Windows.Forms.Label lblNhanNghiemThu;
        private System.Windows.Forms.DateTimePicker dtpNgayNghiemThu;
        private System.Windows.Forms.Label lblNhanKetQua;
        private System.Windows.Forms.RadioButton rdoDat;
        private System.Windows.Forms.RadioButton rdoChuaChapNhan;
        private System.Windows.Forms.Label lblNhanNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label lblNhanLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblNhanTep;
        private System.Windows.Forms.TextBox txtTep;
        private System.Windows.Forms.Button btnChonTep;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
