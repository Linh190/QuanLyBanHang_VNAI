namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    partial class FrmTaoDonHang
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
            System.Windows.Forms.DataGridViewCellStyle sDau = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sO = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sPhai = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblNhanBaoGia = new System.Windows.Forms.Label();
            this.cboBaoGia = new System.Windows.Forms.ComboBox();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblTieuDeDong = new System.Windows.Forms.Label();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNhanTong = new System.Windows.Forms.Label();
            this.lblTong = new System.Windows.Forms.Label();
            this.lblNhanNgayDat = new System.Windows.Forms.Label();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.lblNhanGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(150, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tạo đơn hàng";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(26, 46);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(668, 20);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Chỉ hiện báo giá do bạn lập, khách hàng đã chấp nhận và chưa có đơn hàng.";
            // 
            // lblNhanBaoGia
            // 
            this.lblNhanBaoGia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanBaoGia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanBaoGia.Location = new System.Drawing.Point(26, 80);
            this.lblNhanBaoGia.Name = "lblNhanBaoGia";
            this.lblNhanBaoGia.Size = new System.Drawing.Size(300, 18);
            this.lblNhanBaoGia.TabIndex = 2;
            this.lblNhanBaoGia.Text = "Báo giá khách đã chấp nhận";
            // 
            // cboBaoGia
            // 
            this.cboBaoGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaoGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboBaoGia.FormattingEnabled = true;
            this.cboBaoGia.Location = new System.Drawing.Point(26, 100);
            this.cboBaoGia.Name = "cboBaoGia";
            this.cboBaoGia.Size = new System.Drawing.Size(668, 25);
            this.cboBaoGia.TabIndex = 3;
            this.cboBaoGia.SelectedIndexChanged += new System.EventHandler(this.cboBaoGia_SelectedIndexChanged);
            // 
            // lblThongTin
            // 
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblThongTin.Location = new System.Drawing.Point(26, 132);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(668, 40);
            this.lblThongTin.TabIndex = 4;
            // 
            // lblTieuDeDong
            // 
            this.lblTieuDeDong.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTieuDeDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeDong.Location = new System.Drawing.Point(26, 178);
            this.lblTieuDeDong.Name = "lblTieuDeDong";
            this.lblTieuDeDong.Size = new System.Drawing.Size(400, 22);
            this.lblTieuDeDong.TabIndex = 5;
            this.lblTieuDeDong.Text = "Sản phẩm sẽ chuyển vào đơn hàng";
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.AllowUserToResizeColumns = false;
            this.dgvSanPham.AllowUserToResizeRows = false;
            this.dgvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSanPham.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSanPham.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            sDau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sDau.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            sDau.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            sDau.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            sDau.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            sDau.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            sDau.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            sDau.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSanPham.ColumnHeadersDefaultCellStyle = sDau;
            this.dgvSanPham.ColumnHeadersHeight = 30;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSanPham,
            this.colSoLuong,
            this.colDonGia,
            this.colGiam,
            this.colThue,
            this.colThanhTien});
            sO.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sO.BackColor = System.Drawing.Color.White;
            sO.Font = new System.Drawing.Font("Segoe UI", 9F);
            sO.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            sO.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            sO.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            sO.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            sO.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSanPham.DefaultCellStyle = sO;
            this.dgvSanPham.EnableHeadersVisualStyles = false;
            this.dgvSanPham.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvSanPham.Location = new System.Drawing.Point(26, 202);
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.RowTemplate.Height = 28;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(668, 190);
            this.dgvSanPham.TabIndex = 6;
            // 
            // colSanPham
            // 
            this.colSanPham.FillWeight = 38F;
            this.colSanPham.HeaderText = "Sản phẩm / gói giá";
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            // 
            // colSoLuong
            // 
            sPhai.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            sPhai.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.colSoLuong.DefaultCellStyle = sPhai;
            this.colSoLuong.FillWeight = 9F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            this.colDonGia.DefaultCellStyle = sPhai;
            this.colDonGia.FillWeight = 17F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colGiam
            // 
            this.colGiam.DefaultCellStyle = sPhai;
            this.colGiam.FillWeight = 10F;
            this.colGiam.HeaderText = "Giảm";
            this.colGiam.Name = "colGiam";
            this.colGiam.ReadOnly = true;
            // 
            // colThue
            // 
            this.colThue.DefaultCellStyle = sPhai;
            this.colThue.FillWeight = 9F;
            this.colThue.HeaderText = "Thuế";
            this.colThue.Name = "colThue";
            this.colThue.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.DefaultCellStyle = sPhai;
            this.colThanhTien.FillWeight = 19F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // lblNhanTong
            // 
            this.lblNhanTong.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblNhanTong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNhanTong.Location = new System.Drawing.Point(300, 398);
            this.lblNhanTong.Name = "lblNhanTong";
            this.lblNhanTong.Size = new System.Drawing.Size(270, 24);
            this.lblNhanTong.TabIndex = 7;
            this.lblNhanTong.Text = "Tổng giá trị đơn hàng (đã gồm thuế)";
            this.lblNhanTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTong
            // 
            this.lblTong.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblTong.Location = new System.Drawing.Point(576, 398);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(118, 24);
            this.lblTong.TabIndex = 8;
            this.lblTong.Text = "0 đ";
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNhanNgayDat
            // 
            this.lblNhanNgayDat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNgayDat.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNgayDat.Location = new System.Drawing.Point(26, 434);
            this.lblNhanNgayDat.Name = "lblNhanNgayDat";
            this.lblNhanNgayDat.Size = new System.Drawing.Size(200, 18);
            this.lblNhanNgayDat.TabIndex = 9;
            this.lblNhanNgayDat.Text = "Ngày đặt hàng";
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayDat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayDat.Location = new System.Drawing.Point(26, 454);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(190, 25);
            this.dtpNgayDat.TabIndex = 10;
            this.dtpNgayDat.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanGhiChu
            // 
            this.lblNhanGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanGhiChu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGhiChu.Location = new System.Drawing.Point(240, 434);
            this.lblNhanGhiChu.Name = "lblNhanGhiChu";
            this.lblNhanGhiChu.Size = new System.Drawing.Size(454, 18);
            this.lblNhanGhiChu.TabIndex = 11;
            this.lblNhanGhiChu.Text = "Ghi chú (không bắt buộc, tối đa 500 ký tự)";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGhiChu.Location = new System.Drawing.Point(240, 454);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChu.Size = new System.Drawing.Size(454, 64);
            this.txtGhiChu.TabIndex = 12;
            this.txtGhiChu.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(26, 528);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(668, 36);
            this.lblLoi.TabIndex = 13;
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
            this.btnLuu.Location = new System.Drawing.Point(534, 572);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(160, 38);
            this.btnLuu.TabIndex = 14;
            this.btnLuu.Text = "Tạo đơn hàng";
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
            this.btnHuy.Location = new System.Drawing.Point(434, 572);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 38);
            this.btnHuy.TabIndex = 15;
            this.btnHuy.Text = "Hủy bỏ";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmTaoDonHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(720, 630);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblNhanGhiChu);
            this.Controls.Add(this.dtpNgayDat);
            this.Controls.Add(this.lblNhanNgayDat);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.lblNhanTong);
            this.Controls.Add(this.dgvSanPham);
            this.Controls.Add(this.lblTieuDeDong);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.cboBaoGia);
            this.Controls.Add(this.lblNhanBaoGia);
            this.Controls.Add(this.lblPhuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmTaoDonHang";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo đơn hàng";
            this.Load += new System.EventHandler(this.FrmTaoDonHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblNhanBaoGia;
        private System.Windows.Forms.ComboBox cboBaoGia;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTieuDeDong;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Label lblNhanTong;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblNhanNgayDat;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.Label lblNhanGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
