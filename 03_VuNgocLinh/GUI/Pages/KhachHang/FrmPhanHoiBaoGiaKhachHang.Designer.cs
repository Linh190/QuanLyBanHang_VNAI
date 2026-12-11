namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    partial class FrmPhanHoiBaoGiaKhachHang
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
            this.lblNhanLoai = new System.Windows.Forms.Label();
            this.rdoChapNhan = new System.Windows.Forms.RadioButton();
            this.rdoDieuChinh = new System.Windows.Forms.RadioButton();
            this.rdoTuChoi = new System.Windows.Forms.RadioButton();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblLuuY = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnGui = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(234, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Gửi phản hồi báo giá";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(452, 20);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Báo giá BG-2026-0001";
            // 
            // lblNhanLoai
            // 
            this.lblNhanLoai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanLoai.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanLoai.Location = new System.Drawing.Point(24, 82);
            this.lblNhanLoai.Name = "lblNhanLoai";
            this.lblNhanLoai.Size = new System.Drawing.Size(452, 20);
            this.lblNhanLoai.TabIndex = 2;
            this.lblNhanLoai.Text = "Phản hồi của đơn vị";
            // 
            // rdoChapNhan
            // 
            this.rdoChapNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoChapNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoChapNhan.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.rdoChapNhan.Location = new System.Drawing.Point(24, 106);
            this.rdoChapNhan.Name = "rdoChapNhan";
            this.rdoChapNhan.Size = new System.Drawing.Size(452, 26);
            this.rdoChapNhan.TabIndex = 3;
            this.rdoChapNhan.Text = "Chấp nhận báo giá";
            this.rdoChapNhan.UseVisualStyleBackColor = true;
            this.rdoChapNhan.CheckedChanged += new System.EventHandler(this.rdoLoai_CheckedChanged);
            // 
            // rdoDieuChinh
            // 
            this.rdoDieuChinh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDieuChinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoDieuChinh.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.rdoDieuChinh.Location = new System.Drawing.Point(24, 134);
            this.rdoDieuChinh.Name = "rdoDieuChinh";
            this.rdoDieuChinh.Size = new System.Drawing.Size(452, 26);
            this.rdoDieuChinh.TabIndex = 4;
            this.rdoDieuChinh.Text = "Đề nghị điều chỉnh (sản phẩm, số lượng, giá, điều kiện…)";
            this.rdoDieuChinh.UseVisualStyleBackColor = true;
            this.rdoDieuChinh.CheckedChanged += new System.EventHandler(this.rdoLoai_CheckedChanged);
            // 
            // rdoTuChoi
            // 
            this.rdoTuChoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTuChoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoTuChoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.rdoTuChoi.Location = new System.Drawing.Point(24, 162);
            this.rdoTuChoi.Name = "rdoTuChoi";
            this.rdoTuChoi.Size = new System.Drawing.Size(452, 26);
            this.rdoTuChoi.TabIndex = 5;
            this.rdoTuChoi.Text = "Từ chối báo giá";
            this.rdoTuChoi.UseVisualStyleBackColor = true;
            this.rdoTuChoi.CheckedChanged += new System.EventHandler(this.rdoLoai_CheckedChanged);
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNoiDung.Location = new System.Drawing.Point(24, 202);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(452, 20);
            this.lblNoiDung.TabIndex = 6;
            this.lblNoiDung.Text = "Nội dung phản hồi";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.AcceptsReturn = true;
            this.txtNoiDung.Location = new System.Drawing.Point(24, 226);
            this.txtNoiDung.MaxLength = 1000;
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(452, 100);
            this.txtNoiDung.TabIndex = 7;
            // 
            // lblLuuY
            // 
            this.lblLuuY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLuuY.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLuuY.Location = new System.Drawing.Point(24, 332);
            this.lblLuuY.Name = "lblLuuY";
            this.lblLuuY.Size = new System.Drawing.Size(452, 38);
            this.lblLuuY.TabIndex = 8;
            this.lblLuuY.Text = "Phản hồi trên hệ thống là kênh hỗ trợ: nhân viên phụ trách sẽ xác nhận lại với nhà trường. " +
    "Mỗi báo giá chỉ gửi được một phản hồi.";
            // 
            // lblLoi
            // 
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 374);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(452, 34);
            this.lblLoi.TabIndex = 9;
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
            this.btnHuy.Location = new System.Drawing.Point(270, 414);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 38);
            this.btnHuy.TabIndex = 11;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnGui
            // 
            this.btnGui.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGui.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnGui.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGui.FlatAppearance.BorderSize = 0;
            this.btnGui.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnGui.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGui.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnGui.ForeColor = System.Drawing.Color.White;
            this.btnGui.Location = new System.Drawing.Point(376, 414);
            this.btnGui.Name = "btnGui";
            this.btnGui.Size = new System.Drawing.Size(100, 38);
            this.btnGui.TabIndex = 10;
            this.btnGui.Text = "Gửi";
            this.btnGui.UseVisualStyleBackColor = false;
            this.btnGui.Click += new System.EventHandler(this.btnGui_Click);
            // 
            // FrmPhanHoiBaoGiaKhachHang
            // 
            this.AcceptButton = this.btnGui;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(500, 466);
            this.Controls.Add(this.btnGui);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.lblLuuY);
            this.Controls.Add(this.txtNoiDung);
            this.Controls.Add(this.lblNoiDung);
            this.Controls.Add(this.rdoTuChoi);
            this.Controls.Add(this.rdoDieuChinh);
            this.Controls.Add(this.rdoChapNhan);
            this.Controls.Add(this.lblNhanLoai);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPhanHoiBaoGiaKhachHang";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gửi phản hồi báo giá";
            this.Load += new System.EventHandler(this.FrmPhanHoiBaoGiaKhachHang_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblNhanLoai;
        private System.Windows.Forms.RadioButton rdoChapNhan;
        private System.Windows.Forms.RadioButton rdoDieuChinh;
        private System.Windows.Forms.RadioButton rdoTuChoi;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label lblLuuY;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnGui;
    }
}
