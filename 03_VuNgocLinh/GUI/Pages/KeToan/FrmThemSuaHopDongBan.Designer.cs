namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    partial class FrmThemSuaHopDongBan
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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlDonHang = new System.Windows.Forms.Panel();
            this.lblNhanKhachHang = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblNhanDonHang = new System.Windows.Forms.Label();
            this.dgvDonHang = new System.Windows.Forms.DataGridView();
            this.colChon = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colSoDH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayDat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaoGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCoHoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTongDon = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.lblNhanSo = new System.Windows.Forms.Label();
            this.txtSoHopDong = new System.Windows.Forms.TextBox();
            this.lblNhanTen = new System.Windows.Forms.Label();
            this.txtTenHopDong = new System.Windows.Forms.TextBox();
            this.lblNhanGiaTri = new System.Windows.Forms.Label();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.btnDungTong = new System.Windows.Forms.Button();
            this.lblNhanHieuLuc = new System.Windows.Forms.Label();
            this.dtpNgayHieuLuc = new System.Windows.Forms.DateTimePicker();
            this.lblNhanHetHan = new System.Windows.Forms.Label();
            this.dtpNgayHetHan = new System.Windows.Forms.DateTimePicker();
            this.chkKhongThoiHan = new System.Windows.Forms.CheckBox();
            this.lblNhanDieuKhoan = new System.Windows.Forms.Label();
            this.txtDieuKhoan = new System.Windows.Forms.TextBox();
            this.lblNhanCanCu = new System.Windows.Forms.Label();
            this.txtCanCu = new System.Windows.Forms.TextBox();
            this.lblNhanGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.pnlTieuDe.SuspendLayout();
            this.pnlDonHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).BeginInit();
            this.pnlNoiDung.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(780, 52);
            this.pnlTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(20, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(172, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Soạn hợp đồng mới";
            // 
            // pnlDonHang
            // 
            this.pnlDonHang.Controls.Add(this.lblTongDon);
            this.pnlDonHang.Controls.Add(this.dgvDonHang);
            this.pnlDonHang.Controls.Add(this.lblNhanDonHang);
            this.pnlDonHang.Controls.Add(this.cboKhachHang);
            this.pnlDonHang.Controls.Add(this.lblNhanKhachHang);
            this.pnlDonHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDonHang.Location = new System.Drawing.Point(0, 52);
            this.pnlDonHang.Name = "pnlDonHang";
            this.pnlDonHang.Size = new System.Drawing.Size(780, 258);
            this.pnlDonHang.TabIndex = 1;
            // 
            // lblNhanKhachHang
            // 
            this.lblNhanKhachHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanKhachHang.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanKhachHang.Location = new System.Drawing.Point(20, 6);
            this.lblNhanKhachHang.Name = "lblNhanKhachHang";
            this.lblNhanKhachHang.Size = new System.Drawing.Size(740, 20);
            this.lblNhanKhachHang.TabIndex = 0;
            this.lblNhanKhachHang.Text = "Khách hàng";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(20, 28);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(740, 25);
            this.cboKhachHang.TabIndex = 1;
            this.cboKhachHang.SelectedIndexChanged += new System.EventHandler(this.cboKhachHang_SelectedIndexChanged);
            // 
            // lblNhanDonHang
            // 
            this.lblNhanDonHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanDonHang.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanDonHang.Location = new System.Drawing.Point(20, 62);
            this.lblNhanDonHang.Name = "lblNhanDonHang";
            this.lblNhanDonHang.Size = new System.Drawing.Size(740, 20);
            this.lblNhanDonHang.TabIndex = 2;
            this.lblNhanDonHang.Text = "Đơn hàng đã xác nhận, chưa thuộc hợp đồng nào (chọn một hoặc nhiều)";
            // 
            // dgvDonHang
            // 
            this.dgvDonHang.AllowUserToAddRows = false;
            this.dgvDonHang.AllowUserToDeleteRows = false;
            this.dgvDonHang.AllowUserToResizeRows = false;
            this.dgvDonHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDonHang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDonHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDonHang.ColumnHeadersHeight = 32;
            this.dgvDonHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDonHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colChon,
            this.colSoDH,
            this.colNgayDat,
            this.colBaoGia,
            this.colCoHoi,
            this.colTien});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDonHang.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDonHang.EnableHeadersVisualStyles = false;
            this.dgvDonHang.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvDonHang.Location = new System.Drawing.Point(20, 84);
            this.dgvDonHang.MultiSelect = false;
            this.dgvDonHang.Name = "dgvDonHang";
            this.dgvDonHang.RowHeadersVisible = false;
            this.dgvDonHang.RowTemplate.Height = 30;
            this.dgvDonHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonHang.Size = new System.Drawing.Size(740, 132);
            this.dgvDonHang.TabIndex = 3;
            this.dgvDonHang.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonHang_CellValueChanged);
            this.dgvDonHang.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDonHang_CurrentCellDirtyStateChanged);
            // 
            // colChon
            // 
            this.colChon.FillWeight = 8F;
            this.colChon.HeaderText = "Chọn";
            this.colChon.MinimumWidth = 50;
            this.colChon.Name = "colChon";
            // 
            // colSoDH
            // 
            this.colSoDH.FillWeight = 20F;
            this.colSoDH.HeaderText = "Số đơn hàng";
            this.colSoDH.MinimumWidth = 100;
            this.colSoDH.Name = "colSoDH";
            this.colSoDH.ReadOnly = true;
            // 
            // colNgayDat
            // 
            this.colNgayDat.FillWeight = 14F;
            this.colNgayDat.HeaderText = "Ngày đặt";
            this.colNgayDat.MinimumWidth = 80;
            this.colNgayDat.Name = "colNgayDat";
            this.colNgayDat.ReadOnly = true;
            // 
            // colBaoGia
            // 
            this.colBaoGia.FillWeight = 18F;
            this.colBaoGia.HeaderText = "Báo giá";
            this.colBaoGia.MinimumWidth = 90;
            this.colBaoGia.Name = "colBaoGia";
            this.colBaoGia.ReadOnly = true;
            // 
            // colCoHoi
            // 
            this.colCoHoi.FillWeight = 24F;
            this.colCoHoi.HeaderText = "Cơ hội";
            this.colCoHoi.MinimumWidth = 100;
            this.colCoHoi.Name = "colCoHoi";
            this.colCoHoi.ReadOnly = true;
            // 
            // colTien
            // 
            this.colTien.FillWeight = 16F;
            this.colTien.HeaderText = "Tổng tiền (đ)";
            this.colTien.MinimumWidth = 90;
            this.colTien.Name = "colTien";
            this.colTien.ReadOnly = true;
            // 
            // lblTongDon
            // 
            this.lblTongDon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTongDon.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblTongDon.Location = new System.Drawing.Point(20, 224);
            this.lblTongDon.Name = "lblTongDon";
            this.lblTongDon.Size = new System.Drawing.Size(740, 22);
            this.lblTongDon.TabIndex = 4;
            this.lblTongDon.Text = "Chưa chọn đơn hàng nào.";
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.AutoScroll = true;
            this.pnlNoiDung.Controls.Add(this.btnHuy);
            this.pnlNoiDung.Controls.Add(this.btnLuu);
            this.pnlNoiDung.Controls.Add(this.lblLoi);
            this.pnlNoiDung.Controls.Add(this.txtGhiChu);
            this.pnlNoiDung.Controls.Add(this.lblNhanGhiChu);
            this.pnlNoiDung.Controls.Add(this.txtCanCu);
            this.pnlNoiDung.Controls.Add(this.lblNhanCanCu);
            this.pnlNoiDung.Controls.Add(this.txtDieuKhoan);
            this.pnlNoiDung.Controls.Add(this.lblNhanDieuKhoan);
            this.pnlNoiDung.Controls.Add(this.chkKhongThoiHan);
            this.pnlNoiDung.Controls.Add(this.dtpNgayHetHan);
            this.pnlNoiDung.Controls.Add(this.lblNhanHetHan);
            this.pnlNoiDung.Controls.Add(this.dtpNgayHieuLuc);
            this.pnlNoiDung.Controls.Add(this.lblNhanHieuLuc);
            this.pnlNoiDung.Controls.Add(this.btnDungTong);
            this.pnlNoiDung.Controls.Add(this.txtGiaTri);
            this.pnlNoiDung.Controls.Add(this.lblNhanGiaTri);
            this.pnlNoiDung.Controls.Add(this.txtTenHopDong);
            this.pnlNoiDung.Controls.Add(this.lblNhanTen);
            this.pnlNoiDung.Controls.Add(this.txtSoHopDong);
            this.pnlNoiDung.Controls.Add(this.lblNhanSo);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 310);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(780, 470);
            this.pnlNoiDung.TabIndex = 2;
            // 
            // lblNhanSo
            // 
            this.lblNhanSo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanSo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanSo.Location = new System.Drawing.Point(20, 6);
            this.lblNhanSo.Name = "lblNhanSo";
            this.lblNhanSo.Size = new System.Drawing.Size(240, 20);
            this.lblNhanSo.TabIndex = 0;
            this.lblNhanSo.Text = "Số hợp đồng";
            // 
            // txtSoHopDong
            // 
            this.txtSoHopDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSoHopDong.Location = new System.Drawing.Point(20, 28);
            this.txtSoHopDong.MaxLength = 50;
            this.txtSoHopDong.Name = "txtSoHopDong";
            this.txtSoHopDong.Size = new System.Drawing.Size(240, 25);
            this.txtSoHopDong.TabIndex = 1;
            this.txtSoHopDong.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanTen
            // 
            this.lblNhanTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanTen.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanTen.Location = new System.Drawing.Point(280, 6);
            this.lblNhanTen.Name = "lblNhanTen";
            this.lblNhanTen.Size = new System.Drawing.Size(480, 20);
            this.lblNhanTen.TabIndex = 2;
            this.lblNhanTen.Text = "Tên hợp đồng";
            // 
            // txtTenHopDong
            // 
            this.txtTenHopDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenHopDong.Location = new System.Drawing.Point(280, 28);
            this.txtTenHopDong.MaxLength = 200;
            this.txtTenHopDong.Name = "txtTenHopDong";
            this.txtTenHopDong.Size = new System.Drawing.Size(480, 25);
            this.txtTenHopDong.TabIndex = 3;
            this.txtTenHopDong.TextChanged += new System.EventHandler(this.txtTenHopDong_TextChanged);
            // 
            // lblNhanGiaTri
            // 
            this.lblNhanGiaTri.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanGiaTri.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanGiaTri.Location = new System.Drawing.Point(20, 64);
            this.lblNhanGiaTri.Name = "lblNhanGiaTri";
            this.lblNhanGiaTri.Size = new System.Drawing.Size(240, 20);
            this.lblNhanGiaTri.TabIndex = 4;
            this.lblNhanGiaTri.Text = "Giá trị hợp đồng (đ)";
            // 
            // txtGiaTri
            // 
            this.txtGiaTri.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGiaTri.Location = new System.Drawing.Point(20, 86);
            this.txtGiaTri.MaxLength = 22;
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.Size = new System.Drawing.Size(150, 25);
            this.txtGiaTri.TabIndex = 5;
            this.txtGiaTri.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGiaTri.TextChanged += new System.EventHandler(this.txtGiaTri_TextChanged);
            this.txtGiaTri.Leave += new System.EventHandler(this.txtGiaTri_Leave);
            // 
            // btnDungTong
            // 
            this.btnDungTong.BackColor = System.Drawing.Color.White;
            this.btnDungTong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDungTong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnDungTong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnDungTong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDungTong.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnDungTong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnDungTong.Location = new System.Drawing.Point(176, 85);
            this.btnDungTong.Name = "btnDungTong";
            this.btnDungTong.Size = new System.Drawing.Size(92, 27);
            this.btnDungTong.TabIndex = 6;
            this.btnDungTong.Text = "= Tổng đơn";
            this.btnDungTong.UseVisualStyleBackColor = false;
            this.btnDungTong.Click += new System.EventHandler(this.btnDungTong_Click);
            // 
            // lblNhanHieuLuc
            // 
            this.lblNhanHieuLuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanHieuLuc.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanHieuLuc.Location = new System.Drawing.Point(290, 64);
            this.lblNhanHieuLuc.Name = "lblNhanHieuLuc";
            this.lblNhanHieuLuc.Size = new System.Drawing.Size(150, 20);
            this.lblNhanHieuLuc.TabIndex = 7;
            this.lblNhanHieuLuc.Text = "Ngày hiệu lực";
            // 
            // dtpNgayHieuLuc
            // 
            this.dtpNgayHieuLuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayHieuLuc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayHieuLuc.Location = new System.Drawing.Point(290, 86);
            this.dtpNgayHieuLuc.Name = "dtpNgayHieuLuc";
            this.dtpNgayHieuLuc.Size = new System.Drawing.Size(140, 25);
            this.dtpNgayHieuLuc.TabIndex = 8;
            this.dtpNgayHieuLuc.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanHetHan
            // 
            this.lblNhanHetHan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanHetHan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanHetHan.Location = new System.Drawing.Point(450, 64);
            this.lblNhanHetHan.Name = "lblNhanHetHan";
            this.lblNhanHetHan.Size = new System.Drawing.Size(150, 20);
            this.lblNhanHetHan.TabIndex = 9;
            this.lblNhanHetHan.Text = "Ngày hết hạn";
            // 
            // dtpNgayHetHan
            // 
            this.dtpNgayHetHan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayHetHan.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayHetHan.Location = new System.Drawing.Point(450, 86);
            this.dtpNgayHetHan.Name = "dtpNgayHetHan";
            this.dtpNgayHetHan.Size = new System.Drawing.Size(140, 25);
            this.dtpNgayHetHan.TabIndex = 10;
            this.dtpNgayHetHan.ValueChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // chkKhongThoiHan
            // 
            this.chkKhongThoiHan.AutoSize = true;
            this.chkKhongThoiHan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkKhongThoiHan.Location = new System.Drawing.Point(604, 88);
            this.chkKhongThoiHan.Name = "chkKhongThoiHan";
            this.chkKhongThoiHan.Size = new System.Drawing.Size(116, 21);
            this.chkKhongThoiHan.TabIndex = 11;
            this.chkKhongThoiHan.Text = "Không thời hạn";
            this.chkKhongThoiHan.UseVisualStyleBackColor = true;
            this.chkKhongThoiHan.CheckedChanged += new System.EventHandler(this.chkKhongThoiHan_CheckedChanged);
            // 
            // lblNhanDieuKhoan
            // 
            this.lblNhanDieuKhoan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanDieuKhoan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanDieuKhoan.Location = new System.Drawing.Point(20, 124);
            this.lblNhanDieuKhoan.Name = "lblNhanDieuKhoan";
            this.lblNhanDieuKhoan.Size = new System.Drawing.Size(740, 20);
            this.lblNhanDieuKhoan.TabIndex = 12;
            this.lblNhanDieuKhoan.Text = "Điều khoản thanh toán";
            // 
            // txtDieuKhoan
            // 
            this.txtDieuKhoan.AcceptsReturn = true;
            this.txtDieuKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDieuKhoan.Location = new System.Drawing.Point(20, 146);
            this.txtDieuKhoan.MaxLength = 1000;
            this.txtDieuKhoan.Multiline = true;
            this.txtDieuKhoan.Name = "txtDieuKhoan";
            this.txtDieuKhoan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDieuKhoan.Size = new System.Drawing.Size(740, 54);
            this.txtDieuKhoan.TabIndex = 13;
            this.txtDieuKhoan.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanCanCu
            // 
            this.lblNhanCanCu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanCanCu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanCanCu.Location = new System.Drawing.Point(20, 208);
            this.lblNhanCanCu.Name = "lblNhanCanCu";
            this.lblNhanCanCu.Size = new System.Drawing.Size(740, 20);
            this.lblNhanCanCu.TabIndex = 14;
            this.lblNhanCanCu.Text = "Căn cứ ký kết";
            // 
            // txtCanCu
            // 
            this.txtCanCu.AcceptsReturn = true;
            this.txtCanCu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCanCu.Location = new System.Drawing.Point(20, 230);
            this.txtCanCu.MaxLength = 500;
            this.txtCanCu.Multiline = true;
            this.txtCanCu.Name = "txtCanCu";
            this.txtCanCu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCanCu.Size = new System.Drawing.Size(740, 44);
            this.txtCanCu.TabIndex = 15;
            this.txtCanCu.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblNhanGhiChu
            // 
            this.lblNhanGhiChu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNhanGhiChu.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNhanGhiChu.Location = new System.Drawing.Point(20, 282);
            this.lblNhanGhiChu.Name = "lblNhanGhiChu";
            this.lblNhanGhiChu.Size = new System.Drawing.Size(740, 20);
            this.lblNhanGhiChu.TabIndex = 16;
            this.lblNhanGhiChu.Text = "Ghi chú (yêu cầu tùy chỉnh theo từng trường)";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.AcceptsReturn = true;
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(20, 304);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChu.Size = new System.Drawing.Size(740, 54);
            this.txtGhiChu.TabIndex = 17;
            this.txtGhiChu.TextChanged += new System.EventHandler(this.Nhap_Changed);
            // 
            // lblLoi
            // 
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.lblLoi.Location = new System.Drawing.Point(20, 366);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(740, 38);
            this.lblLoi.TabIndex = 18;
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
            this.btnLuu.Location = new System.Drawing.Point(524, 410);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(120, 38);
            this.btnLuu.TabIndex = 19;
            this.btnLuu.Text = "Lưu nháp";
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
            this.btnHuy.Location = new System.Drawing.Point(652, 410);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(108, 38);
            this.btnHuy.TabIndex = 20;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmThemSuaHopDongBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(780, 780);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlDonHang);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemSuaHopDongBan";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hợp đồng bán";
            this.Load += new System.EventHandler(this.FrmThemSuaHopDongBan_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlDonHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlNoiDung.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlDonHang;
        private System.Windows.Forms.Label lblNhanKhachHang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblNhanDonHang;
        private System.Windows.Forms.DataGridView dgvDonHang;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colChon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoDH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayDat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaoGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCoHoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
        private System.Windows.Forms.Label lblTongDon;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Label lblNhanSo;
        private System.Windows.Forms.TextBox txtSoHopDong;
        private System.Windows.Forms.Label lblNhanTen;
        private System.Windows.Forms.TextBox txtTenHopDong;
        private System.Windows.Forms.Label lblNhanGiaTri;
        private System.Windows.Forms.TextBox txtGiaTri;
        private System.Windows.Forms.Button btnDungTong;
        private System.Windows.Forms.Label lblNhanHieuLuc;
        private System.Windows.Forms.DateTimePicker dtpNgayHieuLuc;
        private System.Windows.Forms.Label lblNhanHetHan;
        private System.Windows.Forms.DateTimePicker dtpNgayHetHan;
        private System.Windows.Forms.CheckBox chkKhongThoiHan;
        private System.Windows.Forms.Label lblNhanDieuKhoan;
        private System.Windows.Forms.TextBox txtDieuKhoan;
        private System.Windows.Forms.Label lblNhanCanCu;
        private System.Windows.Forms.TextBox txtCanCu;
        private System.Windows.Forms.Label lblNhanGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
