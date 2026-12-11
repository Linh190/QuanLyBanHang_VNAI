namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmQuanLyLead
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
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboTrangThaiLoc = new System.Windows.Forms.ComboBox();
            this.cboLoaiLoc = new System.Windows.Forms.ComboBox();
            this.cboNhanVienLoc = new System.Windows.Forms.ComboBox();
            this.lblSoKetQua = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.dgvLead = new System.Windows.Forms.DataGridView();
            this.colTenDonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguoiLienHe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayTao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuDeDanhSach = new System.Windows.Forms.Label();
            this.pnlGiua = new System.Windows.Forms.Panel();
            this.khungChiTiet = new System.Windows.Forms.Panel();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblTenDonVi = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblNhanLoai = new System.Windows.Forms.Label();
            this.lblLoai = new System.Windows.Forms.Label();
            this.lblNhanNguoiLienHe = new System.Windows.Forms.Label();
            this.lblNguoiLienHe = new System.Windows.Forms.Label();
            this.lblNhanSdt = new System.Windows.Forms.Label();
            this.lblSdt = new System.Windows.Forms.Label();
            this.lblNhanEmail = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblNhanNguon = new System.Windows.Forms.Label();
            this.lblNguon = new System.Windows.Forms.Label();
            this.lblNhanPhuTrach = new System.Windows.Forms.Label();
            this.lblPhuTrach = new System.Windows.Forms.Label();
            this.lblNhanNgayTao = new System.Windows.Forms.Label();
            this.lblNgayTao = new System.Windows.Forms.Label();
            this.lblNhanHoatDong = new System.Windows.Forms.Label();
            this.lblHoatDong = new System.Windows.Forms.Label();
            this.lblNhanKhachHang = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblNhanGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChuChiTiet = new System.Windows.Forms.TextBox();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnChuyenDoi = new System.Windows.Forms.Button();
            this.lblChuaChon = new System.Windows.Forms.Label();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLead)).BeginInit();
            this.khungChiTiet.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.Controls.Add(this.btnLamMoi);
            this.pnlTieuDe.Controls.Add(this.btnThem);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(24, 20);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1152, 62);
            this.pnlTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(150, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý Lead";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(2, 38);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(325, 17);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Tiếp nhận, tư vấn và chuyển đổi lead thành khách hàng.";
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(1012, 8);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(140, 40);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm lead";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnLamMoi.Location = new System.Drawing.Point(912, 8);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 40);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // pnlLoc
            // 
            this.pnlLoc.Controls.Add(this.lblSoKetQua);
            this.pnlLoc.Controls.Add(this.cboNhanVienLoc);
            this.pnlLoc.Controls.Add(this.cboLoaiLoc);
            this.pnlLoc.Controls.Add(this.cboTrangThaiLoc);
            this.pnlLoc.Controls.Add(this.txtTimKiem);
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(24, 82);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1152, 56);
            this.pnlLoc.TabIndex = 1;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(0, 14);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(300, 25);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // cboTrangThaiLoc
            // 
            this.cboTrangThaiLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiLoc.FormattingEnabled = true;
            this.cboTrangThaiLoc.Items.AddRange(new object[] {
            "Tất cả trạng thái",
            "Mới tiếp nhận",
            "Đang tư vấn",
            "Tiềm năng",
            "Không phù hợp",
            "Đã chuyển đổi"});
            this.cboTrangThaiLoc.Location = new System.Drawing.Point(312, 14);
            this.cboTrangThaiLoc.Name = "cboTrangThaiLoc";
            this.cboTrangThaiLoc.Size = new System.Drawing.Size(170, 25);
            this.cboTrangThaiLoc.TabIndex = 1;
            this.cboTrangThaiLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // cboLoaiLoc
            // 
            this.cboLoaiLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiLoc.FormattingEnabled = true;
            this.cboLoaiLoc.Items.AddRange(new object[] {
            "Tất cả loại đơn vị",
            "Công lập",
            "Tư thục"});
            this.cboLoaiLoc.Location = new System.Drawing.Point(492, 14);
            this.cboLoaiLoc.Name = "cboLoaiLoc";
            this.cboLoaiLoc.Size = new System.Drawing.Size(160, 25);
            this.cboLoaiLoc.TabIndex = 2;
            this.cboLoaiLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // cboNhanVienLoc
            // 
            this.cboNhanVienLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVienLoc.FormattingEnabled = true;
            this.cboNhanVienLoc.Items.AddRange(new object[] {
            "Tất cả nhân viên"});
            this.cboNhanVienLoc.Location = new System.Drawing.Point(662, 14);
            this.cboNhanVienLoc.Name = "cboNhanVienLoc";
            this.cboNhanVienLoc.Size = new System.Drawing.Size(200, 25);
            this.cboNhanVienLoc.TabIndex = 3;
            this.cboNhanVienLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblSoKetQua
            // 
            this.lblSoKetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoKetQua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoKetQua.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSoKetQua.Location = new System.Drawing.Point(912, 17);
            this.lblSoKetQua.Name = "lblSoKetQua";
            this.lblSoKetQua.Size = new System.Drawing.Size(240, 22);
            this.lblSoKetQua.TabIndex = 4;
            this.lblSoKetQua.Text = "0 / 0 lead";
            this.lblSoKetQua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.Controls.Add(this.pnlDanhSach);
            this.pnlNoiDung.Controls.Add(this.pnlGiua);
            this.pnlNoiDung.Controls.Add(this.khungChiTiet);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(24, 138);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(1152, 562);
            this.pnlNoiDung.TabIndex = 2;
            // 
            // pnlDanhSach
            // 
            this.pnlDanhSach.BackColor = System.Drawing.Color.White;
            this.pnlDanhSach.Controls.Add(this.dgvLead);
            this.pnlDanhSach.Controls.Add(this.lblTieuDeDanhSach);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 0);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Padding = new System.Windows.Forms.Padding(1);
            this.pnlDanhSach.Size = new System.Drawing.Size(756, 562);
            this.pnlDanhSach.TabIndex = 0;
            // 
            // lblTieuDeDanhSach
            // 
            this.lblTieuDeDanhSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeDanhSach.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblTieuDeDanhSach.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeDanhSach.Location = new System.Drawing.Point(1, 1);
            this.lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
            this.lblTieuDeDanhSach.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblTieuDeDanhSach.Size = new System.Drawing.Size(754, 38);
            this.lblTieuDeDanhSach.TabIndex = 1;
            this.lblTieuDeDanhSach.Text = "Danh sách lead";
            this.lblTieuDeDanhSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvLead
            // 
            this.dgvLead.AllowUserToAddRows = false;
            this.dgvLead.AllowUserToDeleteRows = false;
            this.dgvLead.AllowUserToResizeRows = false;
            this.dgvLead.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLead.BackgroundColor = System.Drawing.Color.White;
            this.dgvLead.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLead.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLead.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLead.ColumnHeadersHeight = 36;
            this.dgvLead.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLead.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenDonVi,
            this.colLoai,
            this.colNguoiLienHe,
            this.colNguon,
            this.colNhanVien,
            this.colTrangThai,
            this.colNgayTao});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLead.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLead.EnableHeadersVisualStyles = false;
            this.dgvLead.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvLead.Location = new System.Drawing.Point(1, 39);
            this.dgvLead.MultiSelect = false;
            this.dgvLead.Name = "dgvLead";
            this.dgvLead.ReadOnly = true;
            this.dgvLead.RowHeadersVisible = false;
            this.dgvLead.RowTemplate.Height = 36;
            this.dgvLead.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLead.Size = new System.Drawing.Size(754, 522);
            this.dgvLead.TabIndex = 0;
            this.dgvLead.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLead_CellDoubleClick);
            this.dgvLead.SelectionChanged += new System.EventHandler(this.dgvLead_SelectionChanged);
            // 
            // colTenDonVi
            // 
            this.colTenDonVi.FillWeight = 32F;
            this.colTenDonVi.HeaderText = "Đơn vị";
            this.colTenDonVi.MinimumWidth = 140;
            this.colTenDonVi.Name = "colTenDonVi";
            this.colTenDonVi.ReadOnly = true;
            // 
            // colLoai
            // 
            this.colLoai.FillWeight = 10F;
            this.colLoai.HeaderText = "Loại";
            this.colLoai.MinimumWidth = 64;
            this.colLoai.Name = "colLoai";
            this.colLoai.ReadOnly = true;
            // 
            // colNguoiLienHe
            // 
            this.colNguoiLienHe.FillWeight = 16F;
            this.colNguoiLienHe.HeaderText = "Người liên hệ";
            this.colNguoiLienHe.MinimumWidth = 90;
            this.colNguoiLienHe.Name = "colNguoiLienHe";
            this.colNguoiLienHe.ReadOnly = true;
            // 
            // colNguon
            // 
            this.colNguon.FillWeight = 12F;
            this.colNguon.HeaderText = "Nguồn";
            this.colNguon.MinimumWidth = 70;
            this.colNguon.Name = "colNguon";
            this.colNguon.ReadOnly = true;
            // 
            // colNhanVien
            // 
            this.colNhanVien.FillWeight = 16F;
            this.colNhanVien.HeaderText = "Phụ trách";
            this.colNhanVien.MinimumWidth = 90;
            this.colNhanVien.Name = "colNhanVien";
            this.colNhanVien.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.FillWeight = 14F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 90;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // colNgayTao
            // 
            this.colNgayTao.FillWeight = 12F;
            this.colNgayTao.HeaderText = "Ngày tạo";
            this.colNgayTao.MinimumWidth = 80;
            this.colNgayTao.Name = "colNgayTao";
            this.colNgayTao.ReadOnly = true;
            // 
            // pnlGiua
            // 
            this.pnlGiua.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGiua.Location = new System.Drawing.Point(756, 0);
            this.pnlGiua.Name = "pnlGiua";
            this.pnlGiua.Size = new System.Drawing.Size(16, 562);
            this.pnlGiua.TabIndex = 1;
            // 
            // khungChiTiet
            // 
            this.khungChiTiet.BackColor = System.Drawing.Color.White;
            this.khungChiTiet.Controls.Add(this.pnlChiTiet);
            this.khungChiTiet.Controls.Add(this.lblChuaChon);
            this.khungChiTiet.Dock = System.Windows.Forms.DockStyle.Right;
            this.khungChiTiet.Location = new System.Drawing.Point(772, 0);
            this.khungChiTiet.Name = "khungChiTiet";
            this.khungChiTiet.Size = new System.Drawing.Size(380, 562);
            this.khungChiTiet.TabIndex = 2;
            // 
            // lblChuaChon
            // 
            this.lblChuaChon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChuaChon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChuaChon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblChuaChon.Location = new System.Drawing.Point(0, 0);
            this.lblChuaChon.Name = "lblChuaChon";
            this.lblChuaChon.Padding = new System.Windows.Forms.Padding(24);
            this.lblChuaChon.Size = new System.Drawing.Size(380, 562);
            this.lblChuaChon.TabIndex = 1;
            this.lblChuaChon.Text = "Chọn một lead trong danh sách để xem chi tiết và thao tác.";
            this.lblChuaChon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.AutoScroll = true;
            this.pnlChiTiet.Controls.Add(this.btnChuyenDoi);
            this.pnlChiTiet.Controls.Add(this.btnSua);
            this.pnlChiTiet.Controls.Add(this.txtGhiChuChiTiet);
            this.pnlChiTiet.Controls.Add(this.lblNhanGhiChu);
            this.pnlChiTiet.Controls.Add(this.lblKhachHang);
            this.pnlChiTiet.Controls.Add(this.lblNhanKhachHang);
            this.pnlChiTiet.Controls.Add(this.lblHoatDong);
            this.pnlChiTiet.Controls.Add(this.lblNhanHoatDong);
            this.pnlChiTiet.Controls.Add(this.lblNgayTao);
            this.pnlChiTiet.Controls.Add(this.lblNhanNgayTao);
            this.pnlChiTiet.Controls.Add(this.lblPhuTrach);
            this.pnlChiTiet.Controls.Add(this.lblNhanPhuTrach);
            this.pnlChiTiet.Controls.Add(this.lblNguon);
            this.pnlChiTiet.Controls.Add(this.lblNhanNguon);
            this.pnlChiTiet.Controls.Add(this.lblEmail);
            this.pnlChiTiet.Controls.Add(this.lblNhanEmail);
            this.pnlChiTiet.Controls.Add(this.lblSdt);
            this.pnlChiTiet.Controls.Add(this.lblNhanSdt);
            this.pnlChiTiet.Controls.Add(this.lblNguoiLienHe);
            this.pnlChiTiet.Controls.Add(this.lblNhanNguoiLienHe);
            this.pnlChiTiet.Controls.Add(this.lblLoai);
            this.pnlChiTiet.Controls.Add(this.lblNhanLoai);
            this.pnlChiTiet.Controls.Add(this.lblTrangThai);
            this.pnlChiTiet.Controls.Add(this.lblTenDonVi);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTiet.Location = new System.Drawing.Point(0, 0);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(380, 562);
            this.pnlChiTiet.TabIndex = 0;
            // 
            // lblTenDonVi
            // 
            this.lblTenDonVi.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTenDonVi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTenDonVi.Location = new System.Drawing.Point(18, 16);
            this.lblTenDonVi.Name = "lblTenDonVi";
            this.lblTenDonVi.Size = new System.Drawing.Size(344, 28);
            this.lblTenDonVi.TabIndex = 0;
            this.lblTenDonVi.Text = "Tên đơn vị";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblTrangThai.Location = new System.Drawing.Point(18, 44);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(344, 20);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblNhanLoai
            // 
            this.lblNhanLoai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanLoai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanLoai.Location = new System.Drawing.Point(18, 78);
            this.lblNhanLoai.Name = "lblNhanLoai";
            this.lblNhanLoai.Size = new System.Drawing.Size(110, 22);
            this.lblNhanLoai.TabIndex = 2;
            this.lblNhanLoai.Text = "Loại đơn vị";
            // 
            // lblLoai
            // 
            this.lblLoai.AutoEllipsis = true;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblLoai.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLoai.Location = new System.Drawing.Point(134, 78);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(228, 22);
            this.lblLoai.TabIndex = 3;
            this.lblLoai.Text = "—";
            // 
            // lblNhanNguoiLienHe
            // 
            this.lblNhanNguoiLienHe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNguoiLienHe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNguoiLienHe.Location = new System.Drawing.Point(18, 106);
            this.lblNhanNguoiLienHe.Name = "lblNhanNguoiLienHe";
            this.lblNhanNguoiLienHe.Size = new System.Drawing.Size(110, 22);
            this.lblNhanNguoiLienHe.TabIndex = 4;
            this.lblNhanNguoiLienHe.Text = "Người liên hệ";
            // 
            // lblNguoiLienHe
            // 
            this.lblNguoiLienHe.AutoEllipsis = true;
            this.lblNguoiLienHe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNguoiLienHe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNguoiLienHe.Location = new System.Drawing.Point(134, 106);
            this.lblNguoiLienHe.Name = "lblNguoiLienHe";
            this.lblNguoiLienHe.Size = new System.Drawing.Size(228, 22);
            this.lblNguoiLienHe.TabIndex = 5;
            this.lblNguoiLienHe.Text = "—";
            // 
            // lblNhanSdt
            // 
            this.lblNhanSdt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanSdt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSdt.Location = new System.Drawing.Point(18, 134);
            this.lblNhanSdt.Name = "lblNhanSdt";
            this.lblNhanSdt.Size = new System.Drawing.Size(110, 22);
            this.lblNhanSdt.TabIndex = 6;
            this.lblNhanSdt.Text = "Điện thoại";
            // 
            // lblSdt
            // 
            this.lblSdt.AutoEllipsis = true;
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSdt.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSdt.Location = new System.Drawing.Point(134, 134);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(228, 22);
            this.lblSdt.TabIndex = 7;
            this.lblSdt.Text = "—";
            // 
            // lblNhanEmail
            // 
            this.lblNhanEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanEmail.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanEmail.Location = new System.Drawing.Point(18, 162);
            this.lblNhanEmail.Name = "lblNhanEmail";
            this.lblNhanEmail.Size = new System.Drawing.Size(110, 22);
            this.lblNhanEmail.TabIndex = 8;
            this.lblNhanEmail.Text = "Email";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoEllipsis = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblEmail.Location = new System.Drawing.Point(134, 162);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(228, 22);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "—";
            // 
            // lblNhanNguon
            // 
            this.lblNhanNguon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNguon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNguon.Location = new System.Drawing.Point(18, 190);
            this.lblNhanNguon.Name = "lblNhanNguon";
            this.lblNhanNguon.Size = new System.Drawing.Size(110, 22);
            this.lblNhanNguon.TabIndex = 10;
            this.lblNhanNguon.Text = "Nguồn lead";
            // 
            // lblNguon
            // 
            this.lblNguon.AutoEllipsis = true;
            this.lblNguon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNguon.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNguon.Location = new System.Drawing.Point(134, 190);
            this.lblNguon.Name = "lblNguon";
            this.lblNguon.Size = new System.Drawing.Size(228, 22);
            this.lblNguon.TabIndex = 11;
            this.lblNguon.Text = "—";
            // 
            // lblNhanPhuTrach
            // 
            this.lblNhanPhuTrach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanPhuTrach.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanPhuTrach.Location = new System.Drawing.Point(18, 218);
            this.lblNhanPhuTrach.Name = "lblNhanPhuTrach";
            this.lblNhanPhuTrach.Size = new System.Drawing.Size(110, 22);
            this.lblNhanPhuTrach.TabIndex = 12;
            this.lblNhanPhuTrach.Text = "Phụ trách";
            // 
            // lblPhuTrach
            // 
            this.lblPhuTrach.AutoEllipsis = true;
            this.lblPhuTrach.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblPhuTrach.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPhuTrach.Location = new System.Drawing.Point(134, 218);
            this.lblPhuTrach.Name = "lblPhuTrach";
            this.lblPhuTrach.Size = new System.Drawing.Size(228, 22);
            this.lblPhuTrach.TabIndex = 13;
            this.lblPhuTrach.Text = "—";
            // 
            // lblNhanNgayTao
            // 
            this.lblNhanNgayTao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNgayTao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNgayTao.Location = new System.Drawing.Point(18, 246);
            this.lblNhanNgayTao.Name = "lblNhanNgayTao";
            this.lblNhanNgayTao.Size = new System.Drawing.Size(110, 22);
            this.lblNhanNgayTao.TabIndex = 14;
            this.lblNhanNgayTao.Text = "Ngày tạo";
            // 
            // lblNgayTao
            // 
            this.lblNgayTao.AutoEllipsis = true;
            this.lblNgayTao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNgayTao.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNgayTao.Location = new System.Drawing.Point(134, 246);
            this.lblNgayTao.Name = "lblNgayTao";
            this.lblNgayTao.Size = new System.Drawing.Size(228, 22);
            this.lblNgayTao.TabIndex = 15;
            this.lblNgayTao.Text = "—";
            // 
            // lblNhanHoatDong
            // 
            this.lblNhanHoatDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanHoatDong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanHoatDong.Location = new System.Drawing.Point(18, 274);
            this.lblNhanHoatDong.Name = "lblNhanHoatDong";
            this.lblNhanHoatDong.Size = new System.Drawing.Size(110, 22);
            this.lblNhanHoatDong.TabIndex = 16;
            this.lblNhanHoatDong.Text = "Hoạt động đã ghi";
            // 
            // lblHoatDong
            // 
            this.lblHoatDong.AutoEllipsis = true;
            this.lblHoatDong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblHoatDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHoatDong.Location = new System.Drawing.Point(134, 274);
            this.lblHoatDong.Name = "lblHoatDong";
            this.lblHoatDong.Size = new System.Drawing.Size(228, 22);
            this.lblHoatDong.TabIndex = 17;
            this.lblHoatDong.Text = "0";
            // 
            // lblNhanKhachHang
            // 
            this.lblNhanKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanKhachHang.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanKhachHang.Location = new System.Drawing.Point(18, 302);
            this.lblNhanKhachHang.Name = "lblNhanKhachHang";
            this.lblNhanKhachHang.Size = new System.Drawing.Size(110, 22);
            this.lblNhanKhachHang.TabIndex = 18;
            this.lblNhanKhachHang.Text = "Khách hàng";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoEllipsis = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblKhachHang.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKhachHang.Location = new System.Drawing.Point(134, 302);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(228, 22);
            this.lblKhachHang.TabIndex = 19;
            this.lblKhachHang.Text = "—";
            // 
            // lblNhanGhiChu
            // 
            this.lblNhanGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanGhiChu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGhiChu.Location = new System.Drawing.Point(18, 338);
            this.lblNhanGhiChu.Name = "lblNhanGhiChu";
            this.lblNhanGhiChu.Size = new System.Drawing.Size(344, 20);
            this.lblNhanGhiChu.TabIndex = 20;
            this.lblNhanGhiChu.Text = "Ghi chú";
            // 
            // txtGhiChuChiTiet
            // 
            this.txtGhiChuChiTiet.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtGhiChuChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGhiChuChiTiet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChuChiTiet.Location = new System.Drawing.Point(18, 360);
            this.txtGhiChuChiTiet.Multiline = true;
            this.txtGhiChuChiTiet.Name = "txtGhiChuChiTiet";
            this.txtGhiChuChiTiet.ReadOnly = true;
            this.txtGhiChuChiTiet.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChuChiTiet.Size = new System.Drawing.Size(344, 118);
            this.txtGhiChuChiTiet.TabIndex = 21;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnSua.Location = new System.Drawing.Point(18, 492);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(110, 40);
            this.btnSua.TabIndex = 22;
            this.btnSua.Text = "Sửa lead";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnChuyenDoi
            // 
            this.btnChuyenDoi.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnChuyenDoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChuyenDoi.FlatAppearance.BorderSize = 0;
            this.btnChuyenDoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.btnChuyenDoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenDoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnChuyenDoi.ForeColor = System.Drawing.Color.White;
            this.btnChuyenDoi.Location = new System.Drawing.Point(136, 492);
            this.btnChuyenDoi.Name = "btnChuyenDoi";
            this.btnChuyenDoi.Size = new System.Drawing.Size(226, 40);
            this.btnChuyenDoi.TabIndex = 23;
            this.btnChuyenDoi.Text = "Chuyển thành khách hàng";
            this.btnChuyenDoi.UseVisualStyleBackColor = false;
            this.btnChuyenDoi.Click += new System.EventHandler(this.btnChuyenDoi_Click);
            // 
            // FrmQuanLyLead
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmQuanLyLead";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.Text = "Quản lý Lead";
            this.Load += new System.EventHandler(this.FrmQuanLyLead_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLead)).EndInit();
            this.khungChiTiet.ResumeLayout(false);
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboTrangThaiLoc;
        private System.Windows.Forms.ComboBox cboLoaiLoc;
        private System.Windows.Forms.ComboBox cboNhanVienLoc;
        private System.Windows.Forms.Label lblSoKetQua;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlDanhSach;
        private System.Windows.Forms.Label lblTieuDeDanhSach;
        private System.Windows.Forms.DataGridView dgvLead;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDonVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNguoiLienHe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNguon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayTao;
        private System.Windows.Forms.Panel pnlGiua;
        private System.Windows.Forms.Panel khungChiTiet;
        private System.Windows.Forms.Label lblChuaChon;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblTenDonVi;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblNhanLoai;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.Label lblNhanNguoiLienHe;
        private System.Windows.Forms.Label lblNguoiLienHe;
        private System.Windows.Forms.Label lblNhanSdt;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.Label lblNhanEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblNhanNguon;
        private System.Windows.Forms.Label lblNguon;
        private System.Windows.Forms.Label lblNhanPhuTrach;
        private System.Windows.Forms.Label lblPhuTrach;
        private System.Windows.Forms.Label lblNhanNgayTao;
        private System.Windows.Forms.Label lblNgayTao;
        private System.Windows.Forms.Label lblNhanHoatDong;
        private System.Windows.Forms.Label lblHoatDong;
        private System.Windows.Forms.Label lblNhanKhachHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblNhanGhiChu;
        private System.Windows.Forms.TextBox txtGhiChuChiTiet;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnChuyenDoi;
    }
}
