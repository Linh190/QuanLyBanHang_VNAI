namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    partial class FrmGhiNhanKyHopDong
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
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblNhanNgayKy = new System.Windows.Forms.Label();
            this.dtpNgayKy = new System.Windows.Forms.DateTimePicker();
            this.lblNhanTep = new System.Windows.Forms.Label();
            this.txtTep = new System.Windows.Forms.TextBox();
            this.btnChonTep = new System.Windows.Forms.Button();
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
            this.lblTieuDe.Location = new System.Drawing.Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(232, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Ghi nhận ký kết hợp đồng";
            // 
            // lblThongTin
            // 
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblThongTin.Location = new System.Drawing.Point(20, 52);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(480, 66);
            this.lblThongTin.TabIndex = 1;
            // 
            // lblNhanNgayKy
            // 
            this.lblNhanNgayKy.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanNgayKy.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanNgayKy.Location = new System.Drawing.Point(20, 126);
            this.lblNhanNgayKy.Name = "lblNhanNgayKy";
            this.lblNhanNgayKy.Size = new System.Drawing.Size(480, 20);
            this.lblNhanNgayKy.TabIndex = 2;
            this.lblNhanNgayKy.Text = "Ngày ký";
            // 
            // dtpNgayKy
            // 
            this.dtpNgayKy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayKy.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayKy.Location = new System.Drawing.Point(20, 148);
            this.dtpNgayKy.Name = "dtpNgayKy";
            this.dtpNgayKy.Size = new System.Drawing.Size(160, 25);
            this.dtpNgayKy.TabIndex = 3;
            this.dtpNgayKy.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanTep
            // 
            this.lblNhanTep.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanTep.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanTep.Location = new System.Drawing.Point(20, 186);
            this.lblNhanTep.Name = "lblNhanTep";
            this.lblNhanTep.Size = new System.Drawing.Size(480, 20);
            this.lblNhanTep.TabIndex = 4;
            this.lblNhanTep.Text = "Tệp hợp đồng đã ký (PDF hoặc hình ảnh)";
            // 
            // txtTep
            // 
            this.txtTep.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtTep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTep.Location = new System.Drawing.Point(20, 208);
            this.txtTep.Name = "txtTep";
            this.txtTep.ReadOnly = true;
            this.txtTep.Size = new System.Drawing.Size(376, 25);
            this.txtTep.TabIndex = 5;
            // 
            // btnChonTep
            // 
            this.btnChonTep.BackColor = System.Drawing.Color.White;
            this.btnChonTep.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChonTep.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnChonTep.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnChonTep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonTep.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnChonTep.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnChonTep.Location = new System.Drawing.Point(404, 207);
            this.btnChonTep.Name = "btnChonTep";
            this.btnChonTep.Size = new System.Drawing.Size(96, 27);
            this.btnChonTep.TabIndex = 6;
            this.btnChonTep.Text = "Chọn tệp…";
            this.btnChonTep.UseVisualStyleBackColor = false;
            this.btnChonTep.Click += new System.EventHandler(this.btnChonTep_Click);
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(20, 244);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(480, 44);
            this.lblLoi.TabIndex = 7;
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
            this.btnLuu.Location = new System.Drawing.Point(262, 296);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 38);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Ghi nhận đã ký";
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
            this.btnHuy.Location = new System.Drawing.Point(400, 296);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 38);
            this.btnHuy.TabIndex = 9;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmGhiNhanKyHopDong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(520, 352);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.btnChonTep);
            this.Controls.Add(this.txtTep);
            this.Controls.Add(this.lblNhanTep);
            this.Controls.Add(this.dtpNgayKy);
            this.Controls.Add(this.lblNhanNgayKy);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGhiNhanKyHopDong";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận ký kết";
            this.Load += new System.EventHandler(this.FrmGhiNhanKyHopDong_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblNhanNgayKy;
        private System.Windows.Forms.DateTimePicker dtpNgayKy;
        private System.Windows.Forms.Label lblNhanTep;
        private System.Windows.Forms.TextBox txtTep;
        private System.Windows.Forms.Button btnChonTep;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
