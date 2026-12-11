namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    partial class FrmPhanHoiBaoGia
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
            this.lblBaoGia = new System.Windows.Forms.Label();
            this.rdoChapNhan = new System.Windows.Forms.RadioButton();
            this.rdoDieuChinh = new System.Windows.Forms.RadioButton();
            this.rdoTuChoi = new System.Windows.Forms.RadioButton();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.chkTraiNghiem = new System.Windows.Forms.CheckBox();
            this.lblNhanNoiDung = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblNhanThamKhao = new System.Windows.Forms.Label();
            this.txtThamKhao = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(335, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Ghi nhận phản hồi của nhà trường";
            // 
            // lblBaoGia
            // 
            this.lblBaoGia.AutoEllipsis = true;
            this.lblBaoGia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBaoGia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBaoGia.Location = new System.Drawing.Point(26, 46);
            this.lblBaoGia.Name = "lblBaoGia";
            this.lblBaoGia.Size = new System.Drawing.Size(470, 20);
            this.lblBaoGia.TabIndex = 1;
            this.lblBaoGia.Text = "—";
            // 
            // rdoChapNhan
            // 
            this.rdoChapNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoChapNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoChapNhan.Location = new System.Drawing.Point(26, 80);
            this.rdoChapNhan.Name = "rdoChapNhan";
            this.rdoChapNhan.Size = new System.Drawing.Size(470, 26);
            this.rdoChapNhan.TabIndex = 2;
            this.rdoChapNhan.Text = "Nhà trường chấp nhận báo giá";
            this.rdoChapNhan.UseVisualStyleBackColor = true;
            this.rdoChapNhan.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // rdoDieuChinh
            // 
            this.rdoDieuChinh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDieuChinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoDieuChinh.Location = new System.Drawing.Point(26, 108);
            this.rdoDieuChinh.Name = "rdoDieuChinh";
            this.rdoDieuChinh.Size = new System.Drawing.Size(470, 26);
            this.rdoDieuChinh.TabIndex = 3;
            this.rdoDieuChinh.Text = "Nhà trường đề nghị điều chỉnh báo giá";
            this.rdoDieuChinh.UseVisualStyleBackColor = true;
            this.rdoDieuChinh.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // rdoTuChoi
            // 
            this.rdoTuChoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTuChoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoTuChoi.Location = new System.Drawing.Point(26, 136);
            this.rdoTuChoi.Name = "rdoTuChoi";
            this.rdoTuChoi.Size = new System.Drawing.Size(470, 26);
            this.rdoTuChoi.TabIndex = 4;
            this.rdoTuChoi.Text = "Nhà trường từ chối báo giá";
            this.rdoTuChoi.UseVisualStyleBackColor = true;
            this.rdoTuChoi.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // lblGoiY
            // 
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGoiY.Location = new System.Drawing.Point(26, 168);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(470, 38);
            this.lblGoiY.TabIndex = 5;
            this.lblGoiY.Text = "Hãy chọn kết quả phản hồi chính thức của nhà trường (email, điện thoại hoặc công văn).";
            // 
            // chkTraiNghiem
            // 
            this.chkTraiNghiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkTraiNghiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkTraiNghiem.Location = new System.Drawing.Point(26, 210);
            this.chkTraiNghiem.Name = "chkTraiNghiem";
            this.chkTraiNghiem.Size = new System.Drawing.Size(470, 40);
            this.chkTraiNghiem.TabIndex = 6;
            this.chkTraiNghiem.Text = "Nhà trường đã tập huấn, trải nghiệm AISAVA và thống nhất giao dịch";
            this.chkTraiNghiem.UseVisualStyleBackColor = true;
            this.chkTraiNghiem.Visible = false;
            // 
            // lblNhanNoiDung
            // 
            this.lblNhanNoiDung.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNoiDung.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNoiDung.Location = new System.Drawing.Point(26, 256);
            this.lblNhanNoiDung.Name = "lblNhanNoiDung";
            this.lblNhanNoiDung.Size = new System.Drawing.Size(470, 20);
            this.lblNhanNoiDung.TabIndex = 7;
            this.lblNhanNoiDung.Text = "Nội dung phản hồi chính thức * (số công văn, ngày nhận, điều khoản cần điều chỉnh…)";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNoiDung.Location = new System.Drawing.Point(26, 278);
            this.txtNoiDung.MaxLength = 1000;
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(470, 104);
            this.txtNoiDung.TabIndex = 8;
            this.txtNoiDung.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanThamKhao
            // 
            this.lblNhanThamKhao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanThamKhao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanThamKhao.Location = new System.Drawing.Point(26, 392);
            this.lblNhanThamKhao.Name = "lblNhanThamKhao";
            this.lblNhanThamKhao.Size = new System.Drawing.Size(470, 20);
            this.lblNhanThamKhao.TabIndex = 9;
            this.lblNhanThamKhao.Text = "Phản hồi nhà trường gửi trên hệ thống (chỉ để tham khảo, hãy xác nhận lại với nhà trường)";
            this.lblNhanThamKhao.Visible = false;
            // 
            // txtThamKhao
            // 
            this.txtThamKhao.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtThamKhao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtThamKhao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtThamKhao.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtThamKhao.Location = new System.Drawing.Point(26, 414);
            this.txtThamKhao.Multiline = true;
            this.txtThamKhao.Name = "txtThamKhao";
            this.txtThamKhao.ReadOnly = true;
            this.txtThamKhao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtThamKhao.Size = new System.Drawing.Size(470, 52);
            this.txtThamKhao.TabIndex = 10;
            this.txtThamKhao.Visible = false;
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(26, 472);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(470, 40);
            this.lblLoi.TabIndex = 11;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(336, 520);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(160, 38);
            this.btnLuu.TabIndex = 12;
            this.btnLuu.Text = "Ghi nhận phản hồi";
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
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnHuy.Location = new System.Drawing.Point(236, 520);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 38);
            this.btnHuy.TabIndex = 13;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmPhanHoiBaoGia
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(520, 578);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtThamKhao);
            this.Controls.Add(this.lblNhanThamKhao);
            this.Controls.Add(this.txtNoiDung);
            this.Controls.Add(this.lblNhanNoiDung);
            this.Controls.Add(this.chkTraiNghiem);
            this.Controls.Add(this.lblGoiY);
            this.Controls.Add(this.rdoTuChoi);
            this.Controls.Add(this.rdoDieuChinh);
            this.Controls.Add(this.rdoChapNhan);
            this.Controls.Add(this.lblBaoGia);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPhanHoiBaoGia";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận phản hồi báo giá";
            this.Load += new System.EventHandler(this.FrmPhanHoiBaoGia_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblBaoGia;
        private System.Windows.Forms.RadioButton rdoChapNhan;
        private System.Windows.Forms.RadioButton rdoDieuChinh;
        private System.Windows.Forms.RadioButton rdoTuChoi;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.CheckBox chkTraiNghiem;
        private System.Windows.Forms.Label lblNhanNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label lblNhanThamKhao;
        private System.Windows.Forms.TextBox txtThamKhao;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
