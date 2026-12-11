namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmDongCoHoi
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
            this.lblTenCoHoi = new System.Windows.Forms.Label();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.rdoThanhCong = new System.Windows.Forms.RadioButton();
            this.rdoThatBai = new System.Windows.Forms.RadioButton();
            this.rdoDaDong = new System.Windows.Forms.RadioButton();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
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
            this.lblTieuDe.Text = "Đóng cơ hội";
            // 
            // lblTenCoHoi
            // 
            this.lblTenCoHoi.AutoEllipsis = true;
            this.lblTenCoHoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenCoHoi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTenCoHoi.Location = new System.Drawing.Point(24, 46);
            this.lblTenCoHoi.Name = "lblTenCoHoi";
            this.lblTenCoHoi.Size = new System.Drawing.Size(392, 20);
            this.lblTenCoHoi.TabIndex = 1;
            this.lblTenCoHoi.Text = "Tên cơ hội";
            // 
            // lblKetQua
            // 
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblKetQua.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblKetQua.Location = new System.Drawing.Point(24, 80);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(392, 20);
            this.lblKetQua.TabIndex = 2;
            this.lblKetQua.Text = "Kết quả *";
            // 
            // rdoThanhCong
            // 
            this.rdoThanhCong.AutoSize = true;
            this.rdoThanhCong.Location = new System.Drawing.Point(26, 104);
            this.rdoThanhCong.Name = "rdoThanhCong";
            this.rdoThanhCong.Size = new System.Drawing.Size(279, 23);
            this.rdoThanhCong.TabIndex = 3;
            this.rdoThanhCong.Text = "Thành công — khách hàng đồng ý mua";
            this.rdoThanhCong.UseVisualStyleBackColor = true;
            this.rdoThanhCong.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // rdoThatBai
            // 
            this.rdoThatBai.AutoSize = true;
            this.rdoThatBai.Location = new System.Drawing.Point(26, 134);
            this.rdoThatBai.Name = "rdoThatBai";
            this.rdoThatBai.Size = new System.Drawing.Size(231, 23);
            this.rdoThatBai.TabIndex = 4;
            this.rdoThatBai.Text = "Thất bại — không chốt được";
            this.rdoThatBai.UseVisualStyleBackColor = true;
            this.rdoThatBai.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // rdoDaDong
            // 
            this.rdoDaDong.AutoSize = true;
            this.rdoDaDong.Location = new System.Drawing.Point(26, 164);
            this.rdoDaDong.Name = "rdoDaDong";
            this.rdoDaDong.Size = new System.Drawing.Size(333, 23);
            this.rdoDaDong.TabIndex = 5;
            this.rdoDaDong.Text = "Đóng — không theo dõi nữa (không thắng / thua)";
            this.rdoDaDong.UseVisualStyleBackColor = true;
            this.rdoDaDong.CheckedChanged += new System.EventHandler(this.rdoKetQua_CheckedChanged);
            // 
            // lblLyDo
            // 
            this.lblLyDo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLyDo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLyDo.Location = new System.Drawing.Point(24, 202);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.Size = new System.Drawing.Size(392, 20);
            this.lblLyDo.TabIndex = 6;
            this.lblLyDo.Text = "Ghi chú (không bắt buộc)";
            // 
            // txtLyDo
            // 
            this.txtLyDo.AcceptsReturn = true;
            this.txtLyDo.Location = new System.Drawing.Point(24, 224);
            this.txtLyDo.MaxLength = 480;
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLyDo.Size = new System.Drawing.Size(392, 90);
            this.txtLyDo.TabIndex = 7;
            // 
            // lblLoi
            // 
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 326);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(392, 34);
            this.lblLoi.TabIndex = 8;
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
            this.btnHuy.Location = new System.Drawing.Point(190, 366);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 10;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(296, 366);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(120, 38);
            this.btnXacNhan.TabIndex = 9;
            this.btnXacNhan.Text = "Đóng cơ hội";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // FrmDongCoHoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(440, 424);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.lblLyDo);
            this.Controls.Add(this.rdoDaDong);
            this.Controls.Add(this.rdoThatBai);
            this.Controls.Add(this.rdoThanhCong);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.lblTenCoHoi);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDongCoHoi";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đóng cơ hội";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTenCoHoi;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.RadioButton rdoThanhCong;
        private System.Windows.Forms.RadioButton rdoThatBai;
        private System.Windows.Forms.RadioButton rdoDaDong;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXacNhan;
    }
}
