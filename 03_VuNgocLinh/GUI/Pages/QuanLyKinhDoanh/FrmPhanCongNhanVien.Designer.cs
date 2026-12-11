namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmPhanCongNhanVien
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboLoc = new System.Windows.Forms.ComboBox();
            this.lblDaChon = new System.Windows.Forms.Label();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.colChon = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCot1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCot2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCot3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCot4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnChonHienThi = new System.Windows.Forms.Button();
            this.btnBoChon = new System.Windows.Forms.Button();
            this.chkKemCoHoi = new System.Windows.Forms.CheckBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnPhanCong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(207, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Phân công khách hàng";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(712, 22);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Chọn khách hàng để giao cho: ...";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(24, 82);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(300, 25);
            this.txtTimKiem.TabIndex = 2;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // cboLoc
            // 
            this.cboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoc.FormattingEnabled = true;
            this.cboLoc.Items.AddRange(new object[] {
            "Tất cả",
            "Chưa thuộc nhân viên này"});
            this.cboLoc.Location = new System.Drawing.Point(336, 82);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(230, 25);
            this.cboLoc.TabIndex = 3;
            this.cboLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblDaChon
            // 
            this.lblDaChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDaChon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDaChon.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblDaChon.Location = new System.Drawing.Point(574, 84);
            this.lblDaChon.Name = "lblDaChon";
            this.lblDaChon.Size = new System.Drawing.Size(162, 22);
            this.lblDaChon.TabIndex = 4;
            this.lblDaChon.Text = "Đã chọn 0";
            this.lblDaChon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvDanhSach
            // 
            this.dgvDanhSach.AllowUserToAddRows = false;
            this.dgvDanhSach.AllowUserToDeleteRows = false;
            this.dgvDanhSach.AllowUserToResizeColumns = false;
            this.dgvDanhSach.AllowUserToResizeRows = false;
            this.dgvDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSach.BackgroundColor = System.Drawing.Color.White;
            this.dgvDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDanhSach.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDanhSach.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDanhSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDanhSach.ColumnHeadersHeight = 32;
            this.dgvDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDanhSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colChon,
            this.colCot1,
            this.colCot2,
            this.colCot3,
            this.colCot4});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDanhSach.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDanhSach.EnableHeadersVisualStyles = false;
            this.dgvDanhSach.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvDanhSach.Location = new System.Drawing.Point(24, 120);
            this.dgvDanhSach.MultiSelect = false;
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.RowHeadersVisible = false;
            this.dgvDanhSach.RowTemplate.Height = 32;
            this.dgvDanhSach.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSach.Size = new System.Drawing.Size(712, 330);
            this.dgvDanhSach.TabIndex = 5;
            this.dgvDanhSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSach_CellClick);
            this.dgvDanhSach.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSach_CellValueChanged);
            this.dgvDanhSach.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDanhSach_CurrentCellDirtyStateChanged);
            // 
            // colChon
            // 
            this.colChon.FillWeight = 7F;
            this.colChon.HeaderText = "";
            this.colChon.Name = "colChon";
            // 
            // colCot1
            // 
            this.colCot1.FillWeight = 34F;
            this.colCot1.HeaderText = "Tên";
            this.colCot1.Name = "colCot1";
            this.colCot1.ReadOnly = true;
            // 
            // colCot2
            // 
            this.colCot2.FillWeight = 26F;
            this.colCot2.HeaderText = "Thông tin";
            this.colCot2.Name = "colCot2";
            this.colCot2.ReadOnly = true;
            // 
            // colCot3
            // 
            this.colCot3.FillWeight = 20F;
            this.colCot3.HeaderText = "Đang do";
            this.colCot3.Name = "colCot3";
            this.colCot3.ReadOnly = true;
            // 
            // colCot4
            // 
            this.colCot4.FillWeight = 14F;
            this.colCot4.HeaderText = "Ghi chú";
            this.colCot4.Name = "colCot4";
            this.colCot4.ReadOnly = true;
            // 
            // btnChonHienThi
            // 
            this.btnChonHienThi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnChonHienThi.BackColor = System.Drawing.Color.White;
            this.btnChonHienThi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChonHienThi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnChonHienThi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnChonHienThi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonHienThi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnChonHienThi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnChonHienThi.Location = new System.Drawing.Point(24, 462);
            this.btnChonHienThi.Name = "btnChonHienThi";
            this.btnChonHienThi.Size = new System.Drawing.Size(190, 32);
            this.btnChonHienThi.TabIndex = 6;
            this.btnChonHienThi.Text = "Chọn các dòng đang hiện";
            this.btnChonHienThi.UseVisualStyleBackColor = false;
            this.btnChonHienThi.Click += new System.EventHandler(this.btnChonHienThi_Click);
            // 
            // btnBoChon
            // 
            this.btnBoChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoChon.BackColor = System.Drawing.Color.White;
            this.btnBoChon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBoChon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnBoChon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnBoChon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoChon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBoChon.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnBoChon.Location = new System.Drawing.Point(222, 462);
            this.btnBoChon.Name = "btnBoChon";
            this.btnBoChon.Size = new System.Drawing.Size(120, 32);
            this.btnBoChon.TabIndex = 7;
            this.btnBoChon.Text = "Bỏ chọn tất cả";
            this.btnBoChon.UseVisualStyleBackColor = false;
            this.btnBoChon.Click += new System.EventHandler(this.btnBoChon_Click);
            // 
            // chkKemCoHoi
            // 
            this.chkKemCoHoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkKemCoHoi.AutoSize = true;
            this.chkKemCoHoi.Checked = true;
            this.chkKemCoHoi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkKemCoHoi.Location = new System.Drawing.Point(356, 467);
            this.chkKemCoHoi.Name = "chkKemCoHoi";
            this.chkKemCoHoi.Size = new System.Drawing.Size(311, 23);
            this.chkKemCoHoi.TabIndex = 8;
            this.chkKemCoHoi.Text = "Chuyển cả cơ hội đang mở của khách hàng";
            this.chkKemCoHoi.UseVisualStyleBackColor = true;
            // 
            // lblLoi
            // 
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(24, 502);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(712, 26);
            this.lblLoi.TabIndex = 9;
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnDong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnDong.Location = new System.Drawing.Point(500, 540);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(96, 38);
            this.btnDong.TabIndex = 11;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            // 
            // btnPhanCong
            // 
            this.btnPhanCong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPhanCong.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnPhanCong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPhanCong.FlatAppearance.BorderSize = 0;
            this.btnPhanCong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnPhanCong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhanCong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnPhanCong.ForeColor = System.Drawing.Color.White;
            this.btnPhanCong.Location = new System.Drawing.Point(606, 540);
            this.btnPhanCong.Name = "btnPhanCong";
            this.btnPhanCong.Size = new System.Drawing.Size(130, 38);
            this.btnPhanCong.TabIndex = 10;
            this.btnPhanCong.Text = "Phân công";
            this.btnPhanCong.UseVisualStyleBackColor = false;
            this.btnPhanCong.Click += new System.EventHandler(this.btnPhanCong_Click);
            // 
            // FrmPhanCongNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(760, 592);
            this.Controls.Add(this.btnPhanCong);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.chkKemCoHoi);
            this.Controls.Add(this.btnBoChon);
            this.Controls.Add(this.btnChonHienThi);
            this.Controls.Add(this.dgvDanhSach);
            this.Controls.Add(this.lblDaChon);
            this.Controls.Add(this.cboLoc);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(720, 560);
            this.Name = "FrmPhanCongNhanVien";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phân công";
            this.Load += new System.EventHandler(this.FrmPhanCongNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboLoc;
        private System.Windows.Forms.Label lblDaChon;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colChon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCot1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCot2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCot3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCot4;
        private System.Windows.Forms.Button btnChonHienThi;
        private System.Windows.Forms.Button btnBoChon;
        private System.Windows.Forms.CheckBox chkKemCoHoi;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnPhanCong;
    }
}
