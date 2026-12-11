namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    partial class FrmCapNhatThongTinDonVi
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
            this.lblCapHoc = new System.Windows.Forms.Label();
            this.cboCapHoc = new System.Windows.Forms.ComboBox();
            this.lblMaSoThue = new System.Windows.Forms.Label();
            this.txtMaSoThue = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblTinhThanh = new System.Windows.Forms.Label();
            this.txtTinhThanh = new System.Windows.Forms.TextBox();
            this.lblSdt = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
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
            this.lblTieuDe.Size = new System.Drawing.Size(266, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Cập nhật thông tin đơn vị";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(432, 20);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Đơn vị: Trường THPT Ví Dụ";
            // 
            // lblCapHoc
            // 
            this.lblCapHoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCapHoc.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCapHoc.Location = new System.Drawing.Point(24, 80);
            this.lblCapHoc.Name = "lblCapHoc";
            this.lblCapHoc.Size = new System.Drawing.Size(210, 20);
            this.lblCapHoc.TabIndex = 2;
            this.lblCapHoc.Text = "Cấp học";
            // 
            // cboCapHoc
            // 
            this.cboCapHoc.FormattingEnabled = true;
            this.cboCapHoc.Items.AddRange(new object[] {
            "Mầm non",
            "Tiểu học",
            "THCS",
            "THPT",
            "Liên cấp",
            "Trung tâm / Khác"});
            this.cboCapHoc.Location = new System.Drawing.Point(24, 102);
            this.cboCapHoc.MaxLength = 50;
            this.cboCapHoc.Name = "cboCapHoc";
            this.cboCapHoc.Size = new System.Drawing.Size(210, 25);
            this.cboCapHoc.TabIndex = 3;
            // 
            // lblMaSoThue
            // 
            this.lblMaSoThue.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMaSoThue.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblMaSoThue.Location = new System.Drawing.Point(246, 80);
            this.lblMaSoThue.Name = "lblMaSoThue";
            this.lblMaSoThue.Size = new System.Drawing.Size(210, 20);
            this.lblMaSoThue.TabIndex = 4;
            this.lblMaSoThue.Text = "Mã số thuế";
            // 
            // txtMaSoThue
            // 
            this.txtMaSoThue.Location = new System.Drawing.Point(246, 102);
            this.txtMaSoThue.MaxLength = 14;
            this.txtMaSoThue.Name = "txtMaSoThue";
            this.txtMaSoThue.Size = new System.Drawing.Size(210, 25);
            this.txtMaSoThue.TabIndex = 5;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDiaChi.Location = new System.Drawing.Point(24, 134);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(432, 20);
            this.lblDiaChi.TabIndex = 6;
            this.lblDiaChi.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(24, 156);
            this.txtDiaChi.MaxLength = 255;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(432, 25);
            this.txtDiaChi.TabIndex = 7;
            // 
            // lblTinhThanh
            // 
            this.lblTinhThanh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTinhThanh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTinhThanh.Location = new System.Drawing.Point(24, 188);
            this.lblTinhThanh.Name = "lblTinhThanh";
            this.lblTinhThanh.Size = new System.Drawing.Size(210, 20);
            this.lblTinhThanh.TabIndex = 8;
            this.lblTinhThanh.Text = "Tỉnh / Thành phố";
            // 
            // txtTinhThanh
            // 
            this.txtTinhThanh.Location = new System.Drawing.Point(24, 210);
            this.txtTinhThanh.MaxLength = 100;
            this.txtTinhThanh.Name = "txtTinhThanh";
            this.txtTinhThanh.Size = new System.Drawing.Size(210, 25);
            this.txtTinhThanh.TabIndex = 9;
            // 
            // lblSdt
            // 
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSdt.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSdt.Location = new System.Drawing.Point(246, 188);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(210, 20);
            this.lblSdt.TabIndex = 10;
            this.lblSdt.Text = "Số điện thoại";
            // 
            // txtSdt
            // 
            this.txtSdt.Location = new System.Drawing.Point(246, 210);
            this.txtSdt.MaxLength = 20;
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(210, 25);
            this.txtSdt.TabIndex = 11;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblEmail.Location = new System.Drawing.Point(24, 242);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(432, 20);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(24, 264);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(432, 25);
            this.txtEmail.TabIndex = 13;
            // 
            // lblLoi
            // 
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 300);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(432, 34);
            this.lblLoi.TabIndex = 14;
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
            this.btnHuy.Location = new System.Drawing.Point(250, 338);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 16;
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
            this.btnLuu.Location = new System.Drawing.Point(356, 338);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 38);
            this.btnLuu.TabIndex = 15;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmCapNhatThongTinDonVi
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(480, 392);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtSdt);
            this.Controls.Add(this.lblSdt);
            this.Controls.Add(this.txtTinhThanh);
            this.Controls.Add(this.lblTinhThanh);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.lblDiaChi);
            this.Controls.Add(this.txtMaSoThue);
            this.Controls.Add(this.lblMaSoThue);
            this.Controls.Add(this.cboCapHoc);
            this.Controls.Add(this.lblCapHoc);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmCapNhatThongTinDonVi";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cập nhật thông tin đơn vị";
            this.Load += new System.EventHandler(this.FrmCapNhatThongTinDonVi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblCapHoc;
        private System.Windows.Forms.ComboBox cboCapHoc;
        private System.Windows.Forms.Label lblMaSoThue;
        private System.Windows.Forms.TextBox txtMaSoThue;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblTinhThanh;
        private System.Windows.Forms.TextBox txtTinhThanh;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
