namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    partial class FrmNhapLyDoCongNo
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
            this.lblNhanTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblNhanSoTien = new System.Windows.Forms.Label();
            this.nudSoTien = new System.Windows.Forms.NumericUpDown();
            this.lblNhanLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(201, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Nhập lý do thao tác";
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
            // lblNhanTrangThai
            // 
            this.lblNhanTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanTrangThai.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanTrangThai.Location = new System.Drawing.Point(20, 126);
            this.lblNhanTrangThai.Name = "lblNhanTrangThai";
            this.lblNhanTrangThai.Size = new System.Drawing.Size(480, 20);
            this.lblNhanTrangThai.TabIndex = 2;
            this.lblNhanTrangThai.Text = "Trạng thái mới của hóa đơn";
            this.lblNhanTrangThai.Visible = false;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(20, 148);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(480, 25);
            this.cboTrangThai.TabIndex = 3;
            this.cboTrangThai.Visible = false;
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanSoTien
            // 
            this.lblNhanSoTien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanSoTien.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanSoTien.Location = new System.Drawing.Point(20, 126);
            this.lblNhanSoTien.Name = "lblNhanSoTien";
            this.lblNhanSoTien.Size = new System.Drawing.Size(480, 20);
            this.lblNhanSoTien.TabIndex = 4;
            this.lblNhanSoTien.Text = "Số tiền giảm (đ)";
            this.lblNhanSoTien.Visible = false;
            // 
            // nudSoTien
            // 
            this.nudSoTien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudSoTien.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudSoTien.Location = new System.Drawing.Point(20, 148);
            this.nudSoTien.Maximum = new decimal(new int[] { 1874919423, 2328306, 0, 0 });
            this.nudSoTien.Name = "nudSoTien";
            this.nudSoTien.Size = new System.Drawing.Size(220, 25);
            this.nudSoTien.TabIndex = 5;
            this.nudSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudSoTien.ThousandsSeparator = true;
            this.nudSoTien.Visible = false;
            this.nudSoTien.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanLyDo
            // 
            this.lblNhanLyDo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanLyDo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanLyDo.Location = new System.Drawing.Point(20, 186);
            this.lblNhanLyDo.Name = "lblNhanLyDo";
            this.lblNhanLyDo.Size = new System.Drawing.Size(480, 20);
            this.lblNhanLyDo.TabIndex = 6;
            this.lblNhanLyDo.Text = "Lý do (bắt buộc)";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLyDo.Location = new System.Drawing.Point(20, 208);
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLyDo.Size = new System.Drawing.Size(480, 90);
            this.txtLyDo.TabIndex = 7;
            this.txtLyDo.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(20, 306);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(480, 44);
            this.lblLoi.TabIndex = 8;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(146, 64, 14);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(222, 358);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(170, 38);
            this.btnLuu.TabIndex = 9;
            this.btnLuu.Text = "Xác nhận";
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
            this.btnHuy.Location = new System.Drawing.Point(400, 358);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 38);
            this.btnHuy.TabIndex = 10;
            this.btnHuy.Text = "Đóng";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmNhapLyDoCongNo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(520, 414);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.lblNhanLyDo);
            this.Controls.Add(this.nudSoTien);
            this.Controls.Add(this.lblNhanSoTien);
            this.Controls.Add(this.cboTrangThai);
            this.Controls.Add(this.lblNhanTrangThai);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmNhapLyDoCongNo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập lý do";
            this.Load += new System.EventHandler(this.FrmNhapLyDoCongNo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblNhanTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblNhanSoTien;
        private System.Windows.Forms.NumericUpDown nudSoTien;
        private System.Windows.Forms.Label lblNhanLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
