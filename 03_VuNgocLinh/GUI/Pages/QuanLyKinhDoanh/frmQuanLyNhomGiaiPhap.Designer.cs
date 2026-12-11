namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    partial class FrmQuanLyNhomGiaiPhap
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
            this.lblSoKetQua = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.dgvNhom = new System.Windows.Forms.DataGridView();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuDeDanhSach = new System.Windows.Forms.Label();
            this.pnlGiua = new System.Windows.Forms.Panel();
            this.khungChiTiet = new System.Windows.Forms.Panel();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblTenNhom = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblNhanMa = new System.Windows.Forms.Label();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblNhanSanPham = new System.Windows.Forms.Label();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.lblNhanBaoGia = new System.Windows.Forms.Label();
            this.lblBaoGia = new System.Windows.Forms.Label();
            this.lblNhanNgayTao = new System.Windows.Forms.Label();
            this.lblNgayTao = new System.Windows.Forms.Label();
            this.lblNhanMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblLuuY = new System.Windows.Forms.Label();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnNgung = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lblChuaChon = new System.Windows.Forms.Label();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhom)).BeginInit();
            this.khungChiTiet.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.Controls.Add(this.btnThem);
            this.pnlTieuDe.Controls.Add(this.btnLamMoi);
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
            this.lblTieuDe.Size = new System.Drawing.Size(268, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý nhóm giải pháp";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(2, 38);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(364, 17);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Thêm, sửa, ngừng kinh doanh các nhóm giải pháp của AISAVA.";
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
            this.btnThem.Location = new System.Drawing.Point(922, 8);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(130, 40);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm nhóm";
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
            this.btnLamMoi.Location = new System.Drawing.Point(1062, 8);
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
            "Đang kinh doanh",
            "Ngừng kinh doanh"});
            this.cboTrangThaiLoc.Location = new System.Drawing.Point(312, 14);
            this.cboTrangThaiLoc.Name = "cboTrangThaiLoc";
            this.cboTrangThaiLoc.Size = new System.Drawing.Size(180, 25);
            this.cboTrangThaiLoc.TabIndex = 1;
            this.cboTrangThaiLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblSoKetQua
            // 
            this.lblSoKetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoKetQua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoKetQua.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSoKetQua.Location = new System.Drawing.Point(912, 17);
            this.lblSoKetQua.Name = "lblSoKetQua";
            this.lblSoKetQua.Size = new System.Drawing.Size(240, 22);
            this.lblSoKetQua.TabIndex = 2;
            this.lblSoKetQua.Text = "0 / 0 nhóm";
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
            this.pnlDanhSach.Controls.Add(this.dgvNhom);
            this.pnlDanhSach.Controls.Add(this.lblTieuDeDanhSach);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 0);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Padding = new System.Windows.Forms.Padding(1);
            this.pnlDanhSach.Size = new System.Drawing.Size(716, 562);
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
            this.lblTieuDeDanhSach.Size = new System.Drawing.Size(714, 38);
            this.lblTieuDeDanhSach.TabIndex = 1;
            this.lblTieuDeDanhSach.Text = "Danh sách nhóm giải pháp";
            this.lblTieuDeDanhSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvNhom
            // 
            this.dgvNhom.AllowUserToAddRows = false;
            this.dgvNhom.AllowUserToDeleteRows = false;
            this.dgvNhom.AllowUserToResizeRows = false;
            this.dgvNhom.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhom.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNhom.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNhom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNhom.ColumnHeadersHeight = 36;
            this.dgvNhom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNhom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colTen,
            this.colSoSanPham,
            this.colTrangThai});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNhom.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhom.EnableHeadersVisualStyles = false;
            this.dgvNhom.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvNhom.Location = new System.Drawing.Point(1, 39);
            this.dgvNhom.MultiSelect = false;
            this.dgvNhom.Name = "dgvNhom";
            this.dgvNhom.ReadOnly = true;
            this.dgvNhom.RowHeadersVisible = false;
            this.dgvNhom.RowTemplate.Height = 36;
            this.dgvNhom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhom.Size = new System.Drawing.Size(714, 522);
            this.dgvNhom.TabIndex = 0;
            this.dgvNhom.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhom_CellDoubleClick);
            this.dgvNhom.SelectionChanged += new System.EventHandler(this.dgvNhom_SelectionChanged);
            // 
            // colMa
            // 
            this.colMa.FillWeight = 22F;
            this.colMa.HeaderText = "Mã nhóm";
            this.colMa.MinimumWidth = 90;
            this.colMa.Name = "colMa";
            this.colMa.ReadOnly = true;
            // 
            // colTen
            // 
            this.colTen.FillWeight = 42F;
            this.colTen.HeaderText = "Tên nhóm giải pháp";
            this.colTen.MinimumWidth = 160;
            this.colTen.Name = "colTen";
            this.colTen.ReadOnly = true;
            // 
            // colSoSanPham
            // 
            this.colSoSanPham.FillWeight = 14F;
            this.colSoSanPham.HeaderText = "Sản phẩm";
            this.colSoSanPham.MinimumWidth = 70;
            this.colSoSanPham.Name = "colSoSanPham";
            this.colSoSanPham.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.FillWeight = 22F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 110;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // pnlGiua
            // 
            this.pnlGiua.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGiua.Location = new System.Drawing.Point(716, 0);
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
            this.khungChiTiet.Location = new System.Drawing.Point(732, 0);
            this.khungChiTiet.Name = "khungChiTiet";
            this.khungChiTiet.Size = new System.Drawing.Size(420, 562);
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
            this.lblChuaChon.Size = new System.Drawing.Size(420, 562);
            this.lblChuaChon.TabIndex = 1;
            this.lblChuaChon.Text = "Chọn một nhóm giải pháp trong danh sách để xem chi tiết và thao tác.";
            this.lblChuaChon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.AutoScroll = true;
            this.pnlChiTiet.Controls.Add(this.btnXoa);
            this.pnlChiTiet.Controls.Add(this.btnNgung);
            this.pnlChiTiet.Controls.Add(this.btnSua);
            this.pnlChiTiet.Controls.Add(this.lblLuuY);
            this.pnlChiTiet.Controls.Add(this.txtMoTa);
            this.pnlChiTiet.Controls.Add(this.lblNhanMoTa);
            this.pnlChiTiet.Controls.Add(this.lblNgayTao);
            this.pnlChiTiet.Controls.Add(this.lblNhanNgayTao);
            this.pnlChiTiet.Controls.Add(this.lblBaoGia);
            this.pnlChiTiet.Controls.Add(this.lblNhanBaoGia);
            this.pnlChiTiet.Controls.Add(this.lblSanPham);
            this.pnlChiTiet.Controls.Add(this.lblNhanSanPham);
            this.pnlChiTiet.Controls.Add(this.lblMa);
            this.pnlChiTiet.Controls.Add(this.lblNhanMa);
            this.pnlChiTiet.Controls.Add(this.lblTrangThai);
            this.pnlChiTiet.Controls.Add(this.lblTenNhom);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTiet.Location = new System.Drawing.Point(0, 0);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(420, 562);
            this.pnlChiTiet.TabIndex = 0;
            // 
            // lblTenNhom
            // 
            this.lblTenNhom.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTenNhom.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTenNhom.Location = new System.Drawing.Point(18, 14);
            this.lblTenNhom.Name = "lblTenNhom";
            this.lblTenNhom.Size = new System.Drawing.Size(384, 44);
            this.lblTenNhom.TabIndex = 0;
            this.lblTenNhom.Text = "Tên nhóm giải pháp";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblTrangThai.Location = new System.Drawing.Point(18, 60);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(384, 20);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblNhanMa
            // 
            this.lblNhanMa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanMa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanMa.Location = new System.Drawing.Point(18, 90);
            this.lblNhanMa.Name = "lblNhanMa";
            this.lblNhanMa.Size = new System.Drawing.Size(96, 22);
            this.lblNhanMa.TabIndex = 2;
            this.lblNhanMa.Text = "Mã nhóm";
            // 
            // lblMa
            // 
            this.lblMa.AutoEllipsis = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblMa.Location = new System.Drawing.Point(118, 90);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(284, 22);
            this.lblMa.TabIndex = 3;
            this.lblMa.Text = "—";
            // 
            // lblNhanSanPham
            // 
            this.lblNhanSanPham.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanSanPham.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSanPham.Location = new System.Drawing.Point(18, 116);
            this.lblNhanSanPham.Name = "lblNhanSanPham";
            this.lblNhanSanPham.Size = new System.Drawing.Size(96, 22);
            this.lblNhanSanPham.TabIndex = 4;
            this.lblNhanSanPham.Text = "Sản phẩm";
            // 
            // lblSanPham
            // 
            this.lblSanPham.AutoEllipsis = true;
            this.lblSanPham.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSanPham.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSanPham.Location = new System.Drawing.Point(118, 116);
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.Size = new System.Drawing.Size(284, 22);
            this.lblSanPham.TabIndex = 5;
            this.lblSanPham.Text = "—";
            // 
            // lblNhanBaoGia
            // 
            this.lblNhanBaoGia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanBaoGia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanBaoGia.Location = new System.Drawing.Point(18, 142);
            this.lblNhanBaoGia.Name = "lblNhanBaoGia";
            this.lblNhanBaoGia.Size = new System.Drawing.Size(96, 22);
            this.lblNhanBaoGia.TabIndex = 6;
            this.lblNhanBaoGia.Text = "Báo giá";
            // 
            // lblBaoGia
            // 
            this.lblBaoGia.AutoEllipsis = true;
            this.lblBaoGia.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblBaoGia.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaoGia.Location = new System.Drawing.Point(118, 142);
            this.lblBaoGia.Name = "lblBaoGia";
            this.lblBaoGia.Size = new System.Drawing.Size(284, 22);
            this.lblBaoGia.TabIndex = 7;
            this.lblBaoGia.Text = "—";
            // 
            // lblNhanNgayTao
            // 
            this.lblNhanNgayTao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNgayTao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNgayTao.Location = new System.Drawing.Point(18, 168);
            this.lblNhanNgayTao.Name = "lblNhanNgayTao";
            this.lblNhanNgayTao.Size = new System.Drawing.Size(96, 22);
            this.lblNhanNgayTao.TabIndex = 8;
            this.lblNhanNgayTao.Text = "Ngày tạo";
            // 
            // lblNgayTao
            // 
            this.lblNgayTao.AutoEllipsis = true;
            this.lblNgayTao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNgayTao.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNgayTao.Location = new System.Drawing.Point(118, 168);
            this.lblNgayTao.Name = "lblNgayTao";
            this.lblNgayTao.Size = new System.Drawing.Size(284, 22);
            this.lblNgayTao.TabIndex = 9;
            this.lblNgayTao.Text = "—";
            // 
            // lblNhanMoTa
            // 
            this.lblNhanMoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanMoTa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanMoTa.Location = new System.Drawing.Point(18, 200);
            this.lblNhanMoTa.Name = "lblNhanMoTa";
            this.lblNhanMoTa.Size = new System.Drawing.Size(384, 18);
            this.lblNhanMoTa.TabIndex = 10;
            this.lblNhanMoTa.Text = "Mô tả";
            // 
            // txtMoTa
            // 
            this.txtMoTa.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMoTa.Location = new System.Drawing.Point(18, 220);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.ReadOnly = true;
            this.txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMoTa.Size = new System.Drawing.Size(384, 120);
            this.txtMoTa.TabIndex = 11;
            // 
            // lblLuuY
            // 
            this.lblLuuY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLuuY.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLuuY.Location = new System.Drawing.Point(18, 350);
            this.lblLuuY.Name = "lblLuuY";
            this.lblLuuY.Size = new System.Drawing.Size(384, 54);
            this.lblLuuY.TabIndex = 12;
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
            this.btnSua.Location = new System.Drawing.Point(18, 412);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 36);
            this.btnSua.TabIndex = 13;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnNgung
            // 
            this.btnNgung.BackColor = System.Drawing.Color.White;
            this.btnNgung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNgung.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(253, 230, 138);
            this.btnNgung.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnNgung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNgung.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnNgung.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.btnNgung.Location = new System.Drawing.Point(126, 412);
            this.btnNgung.Name = "btnNgung";
            this.btnNgung.Size = new System.Drawing.Size(150, 36);
            this.btnNgung.TabIndex = 14;
            this.btnNgung.Text = "Ngừng kinh doanh";
            this.btnNgung.UseVisualStyleBackColor = false;
            this.btnNgung.Click += new System.EventHandler(this.btnNgung_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(254, 205, 211);
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 241, 242);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.btnXoa.Location = new System.Drawing.Point(284, 412);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 36);
            this.btnXoa.TabIndex = 15;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // FrmQuanLyNhomGiaiPhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmQuanLyNhomGiaiPhap";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.Text = "Quản lý nhóm giải pháp";
            this.Load += new System.EventHandler(this.FrmQuanLyNhomGiaiPhap_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhom)).EndInit();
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
        private System.Windows.Forms.Label lblSoKetQua;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlDanhSach;
        private System.Windows.Forms.Label lblTieuDeDanhSach;
        private System.Windows.Forms.DataGridView dgvNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Panel pnlGiua;
        private System.Windows.Forms.Panel khungChiTiet;
        private System.Windows.Forms.Label lblChuaChon;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblTenNhom;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblNhanMa;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblNhanSanPham;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.Label lblNhanBaoGia;
        private System.Windows.Forms.Label lblBaoGia;
        private System.Windows.Forms.Label lblNhanNgayTao;
        private System.Windows.Forms.Label lblNgayTao;
        private System.Windows.Forms.Label lblNhanMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblLuuY;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnNgung;
        private System.Windows.Forms.Button btnXoa;
    }
}
