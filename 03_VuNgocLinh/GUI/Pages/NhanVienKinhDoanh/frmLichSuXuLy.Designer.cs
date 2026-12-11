namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    partial class FrmLichSuXuLy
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
            System.Windows.Forms.DataGridViewCellStyle sGiua = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlLoc = new _02_VuNgocLinh.VnaiPanel();
            this.lblSoKetQua = new System.Windows.Forms.Label();
            this.cboLoaiLoc = new System.Windows.Forms.ComboBox();
            this.lblNhanLoaiLoc = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblNhanKhachLoc = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblNhanTimKiem = new System.Windows.Forms.Label();
            this.tlpNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.khungDanhSach = new _02_VuNgocLinh.VnaiPanel();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.colThoiDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNoiDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuDeDanhSach = new System.Windows.Forms.Label();
            this.khungChiTiet = new _02_VuNgocLinh.VnaiPanel();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblTongHop = new System.Windows.Forms.Label();
            this.lblNhanTongHop = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.lblNhanKetQua = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblNhanNoiDung = new System.Windows.Forms.Label();
            this.tlpThongTin = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanKhachHang = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblNhanThoiDiem = new System.Windows.Forms.Label();
            this.lblThoiDiem = new System.Windows.Forms.Label();
            this.lblNhanNguoiXuLy = new System.Windows.Forms.Label();
            this.lblNguoiXuLy = new System.Windows.Forms.Label();
            this.lblNhanTrangThai = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblNhanHinhThuc = new System.Windows.Forms.Label();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.lblNhanThamDu = new System.Windows.Forms.Label();
            this.lblThamDu = new System.Windows.Forms.Label();
            this.lblNhanGiaTri = new System.Windows.Forms.Label();
            this.lblGiaTri = new System.Windows.Forms.Label();
            this.lblTieuDeCT = new System.Windows.Forms.Label();
            this.lblLoai = new System.Windows.Forms.Label();
            this.lblChuaChon = new System.Windows.Forms.Label();
            this.pnlThaoTac = new System.Windows.Forms.Panel();
            this.btnXemKhach = new System.Windows.Forms.Button();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.tlpNoiDung.SuspendLayout();
            this.khungDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.khungChiTiet.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            this.tlpThongTin.SuspendLayout();
            this.pnlThaoTac.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.pnlTieuDe.Controls.Add(this.btnLamMoi);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(24, 20);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1152, 58);
            this.pnlTieuDe.TabIndex = 2;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(-2, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(137, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Lịch sử xử lý";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(0, 34);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(120, 17);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Đang tải dữ liệu…";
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
            this.btnLamMoi.Location = new System.Drawing.Point(1034, 0);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(118, 36);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "⟳  Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // pnlLoc
            // 
            this.pnlLoc.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.pnlLoc.Controls.Add(this.lblSoKetQua);
            this.pnlLoc.Controls.Add(this.cboLoaiLoc);
            this.pnlLoc.Controls.Add(this.lblNhanLoaiLoc);
            this.pnlLoc.Controls.Add(this.cboKhachHang);
            this.pnlLoc.Controls.Add(this.lblNhanKhachLoc);
            this.pnlLoc.Controls.Add(this.txtTimKiem);
            this.pnlLoc.Controls.Add(this.lblNhanTimKiem);
            this.pnlLoc.CornerRadius = 12;
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(24, 78);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnlLoc.RoundFillColor = System.Drawing.Color.White;
            this.pnlLoc.Size = new System.Drawing.Size(1152, 66);
            this.pnlLoc.TabIndex = 1;
            // 
            // lblSoKetQua
            // 
            this.lblSoKetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoKetQua.BackColor = System.Drawing.Color.White;
            this.lblSoKetQua.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSoKetQua.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSoKetQua.Location = new System.Drawing.Point(952, 28);
            this.lblSoKetQua.Name = "lblSoKetQua";
            this.lblSoKetQua.Size = new System.Drawing.Size(186, 28);
            this.lblSoKetQua.TabIndex = 6;
            this.lblSoKetQua.Text = "0 / 0 sự kiện";
            this.lblSoKetQua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboLoaiLoc
            // 
            this.cboLoaiLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLoaiLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiLoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoaiLoc.FormattingEnabled = true;
            this.cboLoaiLoc.Items.AddRange(new object[] {
            "Tất cả loại sự kiện",
            "Làm việc",
            "Báo giá",
            "Đơn hàng",
            "Nghiệm thu"});
            this.cboLoaiLoc.Location = new System.Drawing.Point(772, 28);
            this.cboLoaiLoc.Name = "cboLoaiLoc";
            this.cboLoaiLoc.Size = new System.Drawing.Size(170, 25);
            this.cboLoaiLoc.TabIndex = 5;
            this.cboLoaiLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblNhanLoaiLoc
            // 
            this.lblNhanLoaiLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNhanLoaiLoc.BackColor = System.Drawing.Color.White;
            this.lblNhanLoaiLoc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNhanLoaiLoc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanLoaiLoc.Location = new System.Drawing.Point(772, 9);
            this.lblNhanLoaiLoc.Name = "lblNhanLoaiLoc";
            this.lblNhanLoaiLoc.Size = new System.Drawing.Size(170, 16);
            this.lblNhanLoaiLoc.TabIndex = 4;
            this.lblNhanLoaiLoc.Text = "Loại sự kiện";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(496, 28);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(266, 25);
            this.cboKhachHang.TabIndex = 3;
            this.cboKhachHang.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblNhanKhachLoc
            // 
            this.lblNhanKhachLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNhanKhachLoc.BackColor = System.Drawing.Color.White;
            this.lblNhanKhachLoc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNhanKhachLoc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanKhachLoc.Location = new System.Drawing.Point(496, 9);
            this.lblNhanKhachLoc.Name = "lblNhanKhachLoc";
            this.lblNhanKhachLoc.Size = new System.Drawing.Size(266, 16);
            this.lblNhanKhachLoc.TabIndex = 2;
            this.lblNhanKhachLoc.Text = "Khách hàng";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(16, 28);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(468, 25);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblNhanTimKiem
            // 
            this.lblNhanTimKiem.BackColor = System.Drawing.Color.White;
            this.lblNhanTimKiem.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNhanTimKiem.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTimKiem.Location = new System.Drawing.Point(16, 9);
            this.lblNhanTimKiem.Name = "lblNhanTimKiem";
            this.lblNhanTimKiem.Size = new System.Drawing.Size(420, 16);
            this.lblNhanTimKiem.TabIndex = 0;
            this.lblNhanTimKiem.Text = "Tìm kiếm (khách hàng, nội dung, kết quả, người xử lý, số báo giá, số đơn hàng)";
            // 
            // tlpNoiDung
            // 
            this.tlpNoiDung.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.tlpNoiDung.ColumnCount = 2;
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpNoiDung.Controls.Add(this.khungDanhSach, 0, 0);
            this.tlpNoiDung.Controls.Add(this.khungChiTiet, 1, 0);
            this.tlpNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNoiDung.Location = new System.Drawing.Point(24, 144);
            this.tlpNoiDung.Name = "tlpNoiDung";
            this.tlpNoiDung.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpNoiDung.RowCount = 1;
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.Size = new System.Drawing.Size(1152, 556);
            this.tlpNoiDung.TabIndex = 0;
            // 
            // khungDanhSach
            // 
            this.khungDanhSach.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungDanhSach.Controls.Add(this.dgvLichSu);
            this.khungDanhSach.Controls.Add(this.lblTieuDeDanhSach);
            this.khungDanhSach.CornerRadius = 12;
            this.khungDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khungDanhSach.Location = new System.Drawing.Point(0, 12);
            this.khungDanhSach.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.khungDanhSach.Name = "khungDanhSach";
            this.khungDanhSach.Padding = new System.Windows.Forms.Padding(1);
            this.khungDanhSach.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungDanhSach.RoundFillColor = System.Drawing.Color.White;
            this.khungDanhSach.Size = new System.Drawing.Size(610, 544);
            this.khungDanhSach.TabIndex = 0;
            // 
            // dgvLichSu
            // 
            this.dgvLichSu.AllowUserToAddRows = false;
            this.dgvLichSu.AllowUserToDeleteRows = false;
            this.dgvLichSu.AllowUserToResizeColumns = false;
            this.dgvLichSu.AllowUserToResizeRows = false;
            this.dgvLichSu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSu.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichSu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichSu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLichSu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            sDau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sDau.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            sDau.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            sDau.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            sDau.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            sDau.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            sDau.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            sDau.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLichSu.ColumnHeadersDefaultCellStyle = sDau;
            this.dgvLichSu.ColumnHeadersHeight = 34;
            this.dgvLichSu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLichSu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colThoiDiem,
            this.colLoai,
            this.colKhachHang,
            this.colNoiDung,
            this.colTrangThai});
            sO.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sO.BackColor = System.Drawing.Color.White;
            sO.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            sO.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            sO.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            sO.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            sO.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            sO.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLichSu.DefaultCellStyle = sO;
            this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSu.EnableHeadersVisualStyles = false;
            this.dgvLichSu.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvLichSu.Location = new System.Drawing.Point(1, 45);
            this.dgvLichSu.MultiSelect = false;
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.ReadOnly = true;
            this.dgvLichSu.RowHeadersVisible = false;
            this.dgvLichSu.RowTemplate.Height = 32;
            this.dgvLichSu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvLichSu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichSu.Size = new System.Drawing.Size(608, 498);
            this.dgvLichSu.TabIndex = 1;
            this.dgvLichSu.SelectionChanged += new System.EventHandler(this.dgvLichSu_SelectionChanged);
            // 
            // colThoiDiem
            // 
            sGiua.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colThoiDiem.FillWeight = 21F;
            this.colThoiDiem.HeaderText = "Thời điểm";
            this.colThoiDiem.Name = "colThoiDiem";
            this.colThoiDiem.ReadOnly = true;
            // 
            // colLoai
            // 
            this.colLoai.FillWeight = 13F;
            this.colLoai.HeaderText = "Loại";
            this.colLoai.Name = "colLoai";
            this.colLoai.ReadOnly = true;
            // 
            // colKhachHang
            // 
            this.colKhachHang.FillWeight = 24F;
            this.colKhachHang.HeaderText = "Khách hàng";
            this.colKhachHang.Name = "colKhachHang";
            this.colKhachHang.ReadOnly = true;
            // 
            // colNoiDung
            // 
            this.colNoiDung.FillWeight = 27F;
            this.colNoiDung.HeaderText = "Nội dung";
            this.colNoiDung.Name = "colNoiDung";
            this.colNoiDung.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.FillWeight = 17F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // lblTieuDeDanhSach
            // 
            this.lblTieuDeDanhSach.BackColor = System.Drawing.Color.White;
            this.lblTieuDeDanhSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeDanhSach.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTieuDeDanhSach.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeDanhSach.Location = new System.Drawing.Point(1, 1);
            this.lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
            this.lblTieuDeDanhSach.Padding = new System.Windows.Forms.Padding(18, 14, 0, 0);
            this.lblTieuDeDanhSach.Size = new System.Drawing.Size(608, 44);
            this.lblTieuDeDanhSach.TabIndex = 0;
            this.lblTieuDeDanhSach.Text = "Các lần làm việc, báo giá, đơn hàng, nghiệm thu";
            // 
            // khungChiTiet
            // 
            this.khungChiTiet.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungChiTiet.Controls.Add(this.pnlChiTiet);
            this.khungChiTiet.Controls.Add(this.lblChuaChon);
            this.khungChiTiet.Controls.Add(this.pnlThaoTac);
            this.khungChiTiet.CornerRadius = 12;
            this.khungChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khungChiTiet.Location = new System.Drawing.Point(622, 12);
            this.khungChiTiet.Margin = new System.Windows.Forms.Padding(0);
            this.khungChiTiet.Name = "khungChiTiet";
            this.khungChiTiet.Padding = new System.Windows.Forms.Padding(1);
            this.khungChiTiet.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungChiTiet.RoundFillColor = System.Drawing.Color.White;
            this.khungChiTiet.Size = new System.Drawing.Size(530, 544);
            this.khungChiTiet.TabIndex = 1;
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.AutoScroll = true;
            this.pnlChiTiet.BackColor = System.Drawing.Color.White;
            this.pnlChiTiet.Controls.Add(this.lblTongHop);
            this.pnlChiTiet.Controls.Add(this.lblNhanTongHop);
            this.pnlChiTiet.Controls.Add(this.txtKetQua);
            this.pnlChiTiet.Controls.Add(this.lblNhanKetQua);
            this.pnlChiTiet.Controls.Add(this.txtNoiDung);
            this.pnlChiTiet.Controls.Add(this.lblNhanNoiDung);
            this.pnlChiTiet.Controls.Add(this.tlpThongTin);
            this.pnlChiTiet.Controls.Add(this.lblTieuDeCT);
            this.pnlChiTiet.Controls.Add(this.lblLoai);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTiet.Location = new System.Drawing.Point(1, 1);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
            this.pnlChiTiet.Size = new System.Drawing.Size(528, 484);
            this.pnlChiTiet.TabIndex = 0;
            // 
            // lblLoai
            // 
            this.lblLoai.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLoai.ForeColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.lblLoai.Location = new System.Drawing.Point(20, 16);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(488, 20);
            this.lblLoai.TabIndex = 0;
            this.lblLoai.Text = "LÀM VIỆC";
            // 
            // lblTieuDeCT
            // 
            this.lblTieuDeCT.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeCT.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTieuDeCT.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeCT.Location = new System.Drawing.Point(20, 36);
            this.lblTieuDeCT.Name = "lblTieuDeCT";
            this.lblTieuDeCT.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblTieuDeCT.Size = new System.Drawing.Size(488, 62);
            this.lblTieuDeCT.TabIndex = 1;
            this.lblTieuDeCT.Text = "—";
            // 
            // tlpThongTin
            // 
            this.tlpThongTin.AutoSize = true;
            this.tlpThongTin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpThongTin.ColumnCount = 2;
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThongTin.Controls.Add(this.lblNhanKhachHang, 0, 0);
            this.tlpThongTin.Controls.Add(this.lblKhachHang, 1, 0);
            this.tlpThongTin.Controls.Add(this.lblNhanThoiDiem, 0, 1);
            this.tlpThongTin.Controls.Add(this.lblThoiDiem, 1, 1);
            this.tlpThongTin.Controls.Add(this.lblNhanNguoiXuLy, 0, 2);
            this.tlpThongTin.Controls.Add(this.lblNguoiXuLy, 1, 2);
            this.tlpThongTin.Controls.Add(this.lblNhanTrangThai, 0, 3);
            this.tlpThongTin.Controls.Add(this.lblTrangThai, 1, 3);
            this.tlpThongTin.Controls.Add(this.lblNhanHinhThuc, 0, 4);
            this.tlpThongTin.Controls.Add(this.lblHinhThuc, 1, 4);
            this.tlpThongTin.Controls.Add(this.lblNhanThamDu, 0, 5);
            this.tlpThongTin.Controls.Add(this.lblThamDu, 1, 5);
            this.tlpThongTin.Controls.Add(this.lblNhanGiaTri, 0, 6);
            this.tlpThongTin.Controls.Add(this.lblGiaTri, 1, 6);
            this.tlpThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpThongTin.Location = new System.Drawing.Point(20, 98);
            this.tlpThongTin.Name = "tlpThongTin";
            this.tlpThongTin.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.tlpThongTin.RowCount = 7;
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpThongTin.Size = new System.Drawing.Size(488, 190);
            this.tlpThongTin.TabIndex = 2;
            // 
            // lblNhanKhachHang
            // 
            this.lblNhanKhachHang.AutoSize = true;
            this.lblNhanKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanKhachHang.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanKhachHang.Location = new System.Drawing.Point(0, 4);
            this.lblNhanKhachHang.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanKhachHang.Name = "lblNhanKhachHang";
            this.lblNhanKhachHang.Size = new System.Drawing.Size(71, 15);
            this.lblNhanKhachHang.TabIndex = 0;
            this.lblNhanKhachHang.Text = "Khách hàng";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKhachHang.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKhachHang.Location = new System.Drawing.Point(130, 4);
            this.lblKhachHang.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblKhachHang.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(15, 19);
            this.lblKhachHang.TabIndex = 1;
            this.lblKhachHang.Text = "—";
            // 
            // lblNhanThoiDiem
            // 
            this.lblNhanThoiDiem.AutoSize = true;
            this.lblNhanThoiDiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanThoiDiem.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanThoiDiem.Location = new System.Drawing.Point(0, 31);
            this.lblNhanThoiDiem.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanThoiDiem.Name = "lblNhanThoiDiem";
            this.lblNhanThoiDiem.Size = new System.Drawing.Size(60, 15);
            this.lblNhanThoiDiem.TabIndex = 2;
            this.lblNhanThoiDiem.Text = "Thời điểm";
            // 
            // lblThoiDiem
            // 
            this.lblThoiDiem.AutoSize = true;
            this.lblThoiDiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThoiDiem.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblThoiDiem.Location = new System.Drawing.Point(130, 31);
            this.lblThoiDiem.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblThoiDiem.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblThoiDiem.Name = "lblThoiDiem";
            this.lblThoiDiem.Size = new System.Drawing.Size(15, 19);
            this.lblThoiDiem.TabIndex = 3;
            this.lblThoiDiem.Text = "—";
            // 
            // lblNhanNguoiXuLy
            // 
            this.lblNhanNguoiXuLy.AutoSize = true;
            this.lblNhanNguoiXuLy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNguoiXuLy.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNguoiXuLy.Location = new System.Drawing.Point(0, 58);
            this.lblNhanNguoiXuLy.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanNguoiXuLy.Name = "lblNhanNguoiXuLy";
            this.lblNhanNguoiXuLy.Size = new System.Drawing.Size(70, 15);
            this.lblNhanNguoiXuLy.TabIndex = 4;
            this.lblNhanNguoiXuLy.Text = "Người xử lý";
            // 
            // lblNguoiXuLy
            // 
            this.lblNguoiXuLy.AutoSize = true;
            this.lblNguoiXuLy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNguoiXuLy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNguoiXuLy.Location = new System.Drawing.Point(130, 58);
            this.lblNguoiXuLy.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNguoiXuLy.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblNguoiXuLy.Name = "lblNguoiXuLy";
            this.lblNguoiXuLy.Size = new System.Drawing.Size(15, 19);
            this.lblNguoiXuLy.TabIndex = 5;
            this.lblNguoiXuLy.Text = "—";
            // 
            // lblNhanTrangThai
            // 
            this.lblNhanTrangThai.AutoSize = true;
            this.lblNhanTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanTrangThai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTrangThai.Location = new System.Drawing.Point(0, 85);
            this.lblNhanTrangThai.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanTrangThai.Name = "lblNhanTrangThai";
            this.lblNhanTrangThai.Size = new System.Drawing.Size(61, 15);
            this.lblNhanTrangThai.TabIndex = 6;
            this.lblNhanTrangThai.Text = "Trạng thái";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTrangThai.Location = new System.Drawing.Point(130, 85);
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblTrangThai.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(15, 19);
            this.lblTrangThai.TabIndex = 7;
            this.lblTrangThai.Text = "—";
            // 
            // lblNhanHinhThuc
            // 
            this.lblNhanHinhThuc.AutoSize = true;
            this.lblNhanHinhThuc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanHinhThuc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanHinhThuc.Location = new System.Drawing.Point(0, 112);
            this.lblNhanHinhThuc.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanHinhThuc.Name = "lblNhanHinhThuc";
            this.lblNhanHinhThuc.Size = new System.Drawing.Size(62, 15);
            this.lblNhanHinhThuc.TabIndex = 8;
            this.lblNhanHinhThuc.Text = "Hình thức";
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.AutoSize = true;
            this.lblHinhThuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHinhThuc.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHinhThuc.Location = new System.Drawing.Point(130, 112);
            this.lblHinhThuc.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblHinhThuc.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Size = new System.Drawing.Size(15, 19);
            this.lblHinhThuc.TabIndex = 9;
            this.lblHinhThuc.Text = "—";
            // 
            // lblNhanThamDu
            // 
            this.lblNhanThamDu.AutoSize = true;
            this.lblNhanThamDu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanThamDu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanThamDu.Location = new System.Drawing.Point(0, 139);
            this.lblNhanThamDu.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanThamDu.Name = "lblNhanThamDu";
            this.lblNhanThamDu.Size = new System.Drawing.Size(80, 15);
            this.lblNhanThamDu.TabIndex = 10;
            this.lblNhanThamDu.Text = "Người tham dự";
            // 
            // lblThamDu
            // 
            this.lblThamDu.AutoSize = true;
            this.lblThamDu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThamDu.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblThamDu.Location = new System.Drawing.Point(130, 139);
            this.lblThamDu.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblThamDu.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblThamDu.Name = "lblThamDu";
            this.lblThamDu.Size = new System.Drawing.Size(15, 19);
            this.lblThamDu.TabIndex = 11;
            this.lblThamDu.Text = "—";
            // 
            // lblNhanGiaTri
            // 
            this.lblNhanGiaTri.AutoSize = true;
            this.lblNhanGiaTri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanGiaTri.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanGiaTri.Location = new System.Drawing.Point(0, 166);
            this.lblNhanGiaTri.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNhanGiaTri.Name = "lblNhanGiaTri";
            this.lblNhanGiaTri.Size = new System.Drawing.Size(43, 15);
            this.lblNhanGiaTri.TabIndex = 12;
            this.lblNhanGiaTri.Text = "Giá trị";
            // 
            // lblGiaTri
            // 
            this.lblGiaTri.AutoSize = true;
            this.lblGiaTri.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblGiaTri.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblGiaTri.Location = new System.Drawing.Point(130, 166);
            this.lblGiaTri.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblGiaTri.MaximumSize = new System.Drawing.Size(350, 0);
            this.lblGiaTri.Name = "lblGiaTri";
            this.lblGiaTri.Size = new System.Drawing.Size(15, 19);
            this.lblGiaTri.TabIndex = 13;
            this.lblGiaTri.Text = "—";
            // 
            // lblNhanNoiDung
            // 
            this.lblNhanNoiDung.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNhanNoiDung.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanNoiDung.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanNoiDung.Location = new System.Drawing.Point(20, 288);
            this.lblNhanNoiDung.Name = "lblNhanNoiDung";
            this.lblNhanNoiDung.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblNhanNoiDung.Size = new System.Drawing.Size(488, 26);
            this.lblNhanNoiDung.TabIndex = 3;
            this.lblNhanNoiDung.Text = "Nội dung";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtNoiDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoiDung.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNoiDung.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtNoiDung.Location = new System.Drawing.Point(20, 314);
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ReadOnly = true;
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(488, 84);
            this.txtNoiDung.TabIndex = 4;
            // 
            // lblNhanKetQua
            // 
            this.lblNhanKetQua.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNhanKetQua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanKetQua.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanKetQua.Location = new System.Drawing.Point(20, 398);
            this.lblNhanKetQua.Name = "lblNhanKetQua";
            this.lblNhanKetQua.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblNhanKetQua.Size = new System.Drawing.Size(488, 28);
            this.lblNhanKetQua.TabIndex = 5;
            this.lblNhanKetQua.Text = "Kết quả";
            // 
            // txtKetQua
            // 
            this.txtKetQua.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtKetQua.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKetQua.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtKetQua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKetQua.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtKetQua.Location = new System.Drawing.Point(20, 426);
            this.txtKetQua.Multiline = true;
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.ReadOnly = true;
            this.txtKetQua.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKetQua.Size = new System.Drawing.Size(488, 84);
            this.txtKetQua.TabIndex = 6;
            // 
            // lblNhanTongHop
            // 
            this.lblNhanTongHop.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNhanTongHop.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanTongHop.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNhanTongHop.Location = new System.Drawing.Point(20, 510);
            this.lblNhanTongHop.Name = "lblNhanTongHop";
            this.lblNhanTongHop.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.lblNhanTongHop.Size = new System.Drawing.Size(488, 38);
            this.lblNhanTongHop.TabIndex = 7;
            this.lblNhanTongHop.Text = "Quá trình làm việc với khách hàng này";
            // 
            // lblTongHop
            // 
            this.lblTongHop.BackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.lblTongHop.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTongHop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTongHop.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTongHop.Location = new System.Drawing.Point(20, 548);
            this.lblTongHop.Name = "lblTongHop";
            this.lblTongHop.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblTongHop.Size = new System.Drawing.Size(488, 96);
            this.lblTongHop.TabIndex = 8;
            // 
            // lblChuaChon
            // 
            this.lblChuaChon.BackColor = System.Drawing.Color.White;
            this.lblChuaChon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChuaChon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChuaChon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblChuaChon.Location = new System.Drawing.Point(1, 1);
            this.lblChuaChon.Name = "lblChuaChon";
            this.lblChuaChon.Padding = new System.Windows.Forms.Padding(30);
            this.lblChuaChon.Size = new System.Drawing.Size(528, 484);
            this.lblChuaChon.TabIndex = 1;
            this.lblChuaChon.Text = "Chọn một sự kiện trong danh sách để xem chi tiết.";
            this.lblChuaChon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlThaoTac
            // 
            this.pnlThaoTac.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlThaoTac.Controls.Add(this.btnXemKhach);
            this.pnlThaoTac.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlThaoTac.Location = new System.Drawing.Point(1, 485);
            this.pnlThaoTac.Name = "pnlThaoTac";
            this.pnlThaoTac.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlThaoTac.Size = new System.Drawing.Size(528, 58);
            this.pnlThaoTac.TabIndex = 2;
            // 
            // btnXemKhach
            // 
            this.btnXemKhach.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnXemKhach.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemKhach.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnXemKhach.FlatAppearance.BorderSize = 0;
            this.btnXemKhach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnXemKhach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemKhach.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnXemKhach.ForeColor = System.Drawing.Color.White;
            this.btnXemKhach.Location = new System.Drawing.Point(16, 10);
            this.btnXemKhach.Name = "btnXemKhach";
            this.btnXemKhach.Size = new System.Drawing.Size(300, 38);
            this.btnXemKhach.TabIndex = 0;
            this.btnXemKhach.Text = "Xem toàn bộ lịch sử của khách hàng này";
            this.btnXemKhach.UseVisualStyleBackColor = false;
            this.btnXemKhach.Click += new System.EventHandler(this.btnXemKhach_Click);
            // 
            // FrmLichSuXuLy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.tlpNoiDung);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmLichSuXuLy";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.Text = "Lịch sử xử lý";
            this.Load += new System.EventHandler(this.FrmLichSuXuLy_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.tlpNoiDung.ResumeLayout(false);
            this.khungDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.khungChiTiet.ResumeLayout(false);
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            this.tlpThongTin.ResumeLayout(false);
            this.tlpThongTin.PerformLayout();
            this.pnlThaoTac.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Button btnLamMoi;
        private _02_VuNgocLinh.VnaiPanel pnlLoc;
        private System.Windows.Forms.Label lblSoKetQua;
        private System.Windows.Forms.ComboBox cboLoaiLoc;
        private System.Windows.Forms.Label lblNhanLoaiLoc;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblNhanKhachLoc;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblNhanTimKiem;
        private System.Windows.Forms.TableLayoutPanel tlpNoiDung;
        private _02_VuNgocLinh.VnaiPanel khungDanhSach;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiDiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNoiDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Label lblTieuDeDanhSach;
        private _02_VuNgocLinh.VnaiPanel khungChiTiet;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblTongHop;
        private System.Windows.Forms.Label lblNhanTongHop;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Label lblNhanKetQua;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label lblNhanNoiDung;
        private System.Windows.Forms.TableLayoutPanel tlpThongTin;
        private System.Windows.Forms.Label lblNhanKhachHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblNhanThoiDiem;
        private System.Windows.Forms.Label lblThoiDiem;
        private System.Windows.Forms.Label lblNhanNguoiXuLy;
        private System.Windows.Forms.Label lblNguoiXuLy;
        private System.Windows.Forms.Label lblNhanTrangThai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblNhanHinhThuc;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.Label lblNhanThamDu;
        private System.Windows.Forms.Label lblThamDu;
        private System.Windows.Forms.Label lblNhanGiaTri;
        private System.Windows.Forms.Label lblGiaTri;
        private System.Windows.Forms.Label lblTieuDeCT;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.Label lblChuaChon;
        private System.Windows.Forms.Panel pnlThaoTac;
        private System.Windows.Forms.Button btnXemKhach;
    }
}
