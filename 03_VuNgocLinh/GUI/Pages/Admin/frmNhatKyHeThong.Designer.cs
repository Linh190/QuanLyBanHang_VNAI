namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    partial class FrmNhatKyHeThong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle stTieuDe = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stO = new System.Windows.Forms.DataGridViewCellStyle();
            this.tmrLoc = new System.Windows.Forms.Timer(this.components);
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.btnXuatCsv = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.khoangTren = new System.Windows.Forms.Panel();
            this.khungLoc = new _02_VuNgocLinh.VnaiPanel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboTaiKhoan = new System.Windows.Forms.ComboBox();
            this.cboHanhDong = new System.Windows.Forms.ComboBox();
            this.cboDoiTuong = new System.Windows.Forms.ComboBox();
            this.chkChiCanhBao = new System.Windows.Forms.CheckBox();
            this.btnHomNay = new System.Windows.Forms.Button();
            this.btn7Ngay = new System.Windows.Forms.Button();
            this.btn30Ngay = new System.Windows.Forms.Button();
            this.chkTuNgay = new System.Windows.Forms.CheckBox();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.chkDenNgay = new System.Windows.Forms.CheckBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXoaLoc = new System.Windows.Forms.Button();
            this.khoangGiua = new System.Windows.Forms.Panel();
            this.pnlPhanTrang = new System.Windows.Forms.Panel();
            this.lblTong = new System.Windows.Forms.Label();
            this.cboSoDong = new System.Windows.Forms.ComboBox();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnSau = new System.Windows.Forms.Button();
            this.lblTrang = new System.Windows.Forms.Label();
            this.btnTruoc = new System.Windows.Forms.Button();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.khungBang = new _02_VuNgocLinh.VnaiPanel();
            this.dgvNhatKy = new System.Windows.Forms.DataGridView();
            this.colThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaiKhoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanhDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaBanGhi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuLieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblKhongCo = new System.Windows.Forms.Label();
            this.khoangNgang = new System.Windows.Forms.Panel();
            this.khungChiTiet = new _02_VuNgocLinh.VnaiPanel();
            this.lblChuaChon = new System.Windows.Forms.Label();
            this.txtDuLieuMoi = new System.Windows.Forms.TextBox();
            this.lblNhanMoi = new System.Windows.Forms.Label();
            this.txtDuLieuCu = new System.Windows.Forms.TextBox();
            this.lblNhanCu = new System.Windows.Forms.Label();
            this.lblCTGhiChu = new System.Windows.Forms.Label();
            this.lblCTDoiTuong = new System.Windows.Forms.Label();
            this.lblCTTaiKhoan = new System.Windows.Forms.Label();
            this.lblCTThoiGian = new System.Windows.Forms.Label();
            this.lblCTHanhDong = new System.Windows.Forms.Label();
            this.lblTieuDeChiTiet = new System.Windows.Forms.Label();
            this.pnlTieuDe.SuspendLayout();
            this.khungLoc.SuspendLayout();
            this.pnlPhanTrang.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.khungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).BeginInit();
            this.khungChiTiet.SuspendLayout();
            this.SuspendLayout();
            //
            // tmrLoc  (chờ người dùng gõ xong rồi mới lọc)
            //
            this.tmrLoc.Interval = 400;
            this.tmrLoc.Tick += new System.EventHandler(this.tmrLoc_Tick);
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.pnlTieuDe.Controls.Add(this.btnXuatCsv);
            this.pnlTieuDe.Controls.Add(this.btnLamMoi);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1440, 72);
            this.pnlTieuDe.TabIndex = 0;
            //
            // btnXuatCsv
            //
            this.btnXuatCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatCsv.BackColor = System.Drawing.Color.White;
            this.btnXuatCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatCsv.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnXuatCsv.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnXuatCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatCsv.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnXuatCsv.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnXuatCsv.Location = new System.Drawing.Point(1118, 14);
            this.btnXuatCsv.Name = "btnXuatCsv";
            this.btnXuatCsv.Size = new System.Drawing.Size(160, 45);
            this.btnXuatCsv.TabIndex = 3;
            this.btnXuatCsv.Text = "⭳  Xuất CSV";
            this.btnXuatCsv.UseVisualStyleBackColor = false;
            this.btnXuatCsv.Click += new System.EventHandler(this.btnXuatCsv_Click);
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
            this.btnLamMoi.Location = new System.Drawing.Point(1292, 14);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(148, 45);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "⟳  Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // lblPhuDe
            //
            this.lblPhuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(2, 42);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1100, 24);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Nhật ký đăng nhập và các thao tác thêm / sửa / xóa / duyệt. Chỉ xem, không sửa hay xóa được.";
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 4);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(220, 38);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Nhật ký hệ thống";
            //
            // khoangTren
            //
            this.khoangTren.BackColor = System.Drawing.Color.Transparent;
            this.khoangTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.khoangTren.Name = "khoangTren";
            this.khoangTren.Size = new System.Drawing.Size(1440, 12);
            this.khoangTren.TabIndex = 1;
            //
            // khungLoc
            //
            this.khungLoc.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungLoc.Controls.Add(this.btnXoaLoc);
            this.khungLoc.Controls.Add(this.dtpDenNgay);
            this.khungLoc.Controls.Add(this.chkDenNgay);
            this.khungLoc.Controls.Add(this.dtpTuNgay);
            this.khungLoc.Controls.Add(this.chkTuNgay);
            this.khungLoc.Controls.Add(this.btn30Ngay);
            this.khungLoc.Controls.Add(this.btn7Ngay);
            this.khungLoc.Controls.Add(this.btnHomNay);
            this.khungLoc.Controls.Add(this.chkChiCanhBao);
            this.khungLoc.Controls.Add(this.cboDoiTuong);
            this.khungLoc.Controls.Add(this.cboHanhDong);
            this.khungLoc.Controls.Add(this.cboTaiKhoan);
            this.khungLoc.Controls.Add(this.txtTimKiem);
            this.khungLoc.CornerRadius = 12;
            this.khungLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.khungLoc.Name = "khungLoc";
            this.khungLoc.Padding = new System.Windows.Forms.Padding(1);
            this.khungLoc.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungLoc.RoundFillColor = System.Drawing.Color.White;
            this.khungLoc.Size = new System.Drawing.Size(1440, 108);
            this.khungLoc.TabIndex = 2;
            //
            // txtTimKiem
            //
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTimKiem.Location = new System.Drawing.Point(18, 15);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(330, 30);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            //
            // cboTaiKhoan
            //
            this.cboTaiKhoan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboTaiKhoan.Location = new System.Drawing.Point(360, 15);
            this.cboTaiKhoan.Name = "cboTaiKhoan";
            this.cboTaiKhoan.Size = new System.Drawing.Size(220, 31);
            this.cboTaiKhoan.TabIndex = 1;
            this.cboTaiKhoan.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // cboHanhDong
            //
            this.cboHanhDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHanhDong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboHanhDong.Location = new System.Drawing.Point(592, 15);
            this.cboHanhDong.Name = "cboHanhDong";
            this.cboHanhDong.Size = new System.Drawing.Size(220, 31);
            this.cboHanhDong.TabIndex = 2;
            this.cboHanhDong.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // cboDoiTuong
            //
            this.cboDoiTuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoiTuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboDoiTuong.Location = new System.Drawing.Point(824, 15);
            this.cboDoiTuong.Name = "cboDoiTuong";
            this.cboDoiTuong.Size = new System.Drawing.Size(220, 31);
            this.cboDoiTuong.TabIndex = 3;
            this.cboDoiTuong.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // chkChiCanhBao
            //
            this.chkChiCanhBao.AutoSize = true;
            this.chkChiCanhBao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkChiCanhBao.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkChiCanhBao.ForeColor = System.Drawing.Color.FromArgb(190, 18, 60);
            this.chkChiCanhBao.Location = new System.Drawing.Point(1060, 18);
            this.chkChiCanhBao.Name = "chkChiCanhBao";
            this.chkChiCanhBao.Size = new System.Drawing.Size(250, 27);
            this.chkChiCanhBao.TabIndex = 4;
            this.chkChiCanhBao.Text = "Chỉ thao tác cần chú ý";
            this.chkChiCanhBao.UseVisualStyleBackColor = true;
            this.chkChiCanhBao.CheckedChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // btnHomNay
            //
            this.btnHomNay.BackColor = System.Drawing.Color.White;
            this.btnHomNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHomNay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnHomNay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnHomNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHomNay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHomNay.Location = new System.Drawing.Point(18, 60);
            this.btnHomNay.Name = "btnHomNay";
            this.btnHomNay.Size = new System.Drawing.Size(90, 32);
            this.btnHomNay.TabIndex = 5;
            this.btnHomNay.Text = "Hôm nay";
            this.btnHomNay.UseVisualStyleBackColor = false;
            this.btnHomNay.Click += new System.EventHandler(this.btnNhanhNgay_Click);
            //
            // btn7Ngay
            //
            this.btn7Ngay.BackColor = System.Drawing.Color.White;
            this.btn7Ngay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7Ngay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btn7Ngay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btn7Ngay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7Ngay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn7Ngay.Location = new System.Drawing.Point(114, 60);
            this.btn7Ngay.Name = "btn7Ngay";
            this.btn7Ngay.Size = new System.Drawing.Size(90, 32);
            this.btn7Ngay.TabIndex = 6;
            this.btn7Ngay.Text = "7 ngày";
            this.btn7Ngay.UseVisualStyleBackColor = false;
            this.btn7Ngay.Click += new System.EventHandler(this.btnNhanhNgay_Click);
            //
            // btn30Ngay
            //
            this.btn30Ngay.BackColor = System.Drawing.Color.White;
            this.btn30Ngay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn30Ngay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btn30Ngay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btn30Ngay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn30Ngay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn30Ngay.Location = new System.Drawing.Point(210, 60);
            this.btn30Ngay.Name = "btn30Ngay";
            this.btn30Ngay.Size = new System.Drawing.Size(90, 32);
            this.btn30Ngay.TabIndex = 7;
            this.btn30Ngay.Text = "30 ngày";
            this.btn30Ngay.UseVisualStyleBackColor = false;
            this.btn30Ngay.Click += new System.EventHandler(this.btnNhanhNgay_Click);
            //
            // chkTuNgay
            //
            this.chkTuNgay.AutoSize = true;
            this.chkTuNgay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkTuNgay.Location = new System.Drawing.Point(330, 63);
            this.chkTuNgay.Name = "chkTuNgay";
            this.chkTuNgay.Size = new System.Drawing.Size(90, 27);
            this.chkTuNgay.TabIndex = 8;
            this.chkTuNgay.Text = "Từ ngày";
            this.chkTuNgay.UseVisualStyleBackColor = true;
            this.chkTuNgay.CheckedChanged += new System.EventHandler(this.chkNgay_CheckedChanged);
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.Enabled = false;
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(430, 60);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 30);
            this.dtpTuNgay.TabIndex = 9;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpNgay_ValueChanged);
            //
            // chkDenNgay
            //
            this.chkDenNgay.AutoSize = true;
            this.chkDenNgay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDenNgay.Location = new System.Drawing.Point(590, 63);
            this.chkDenNgay.Name = "chkDenNgay";
            this.chkDenNgay.Size = new System.Drawing.Size(100, 27);
            this.chkDenNgay.TabIndex = 10;
            this.chkDenNgay.Text = "Đến ngày";
            this.chkDenNgay.UseVisualStyleBackColor = true;
            this.chkDenNgay.CheckedChanged += new System.EventHandler(this.chkNgay_CheckedChanged);
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.Enabled = false;
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(700, 60);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 30);
            this.dtpDenNgay.TabIndex = 11;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpNgay_ValueChanged);
            //
            // btnXoaLoc
            //
            this.btnXoaLoc.BackColor = System.Drawing.Color.White;
            this.btnXoaLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaLoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnXoaLoc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.btnXoaLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnXoaLoc.Location = new System.Drawing.Point(860, 60);
            this.btnXoaLoc.Name = "btnXoaLoc";
            this.btnXoaLoc.Size = new System.Drawing.Size(120, 32);
            this.btnXoaLoc.TabIndex = 12;
            this.btnXoaLoc.Text = "Xóa bộ lọc";
            this.btnXoaLoc.UseVisualStyleBackColor = false;
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);
            //
            // khoangGiua
            //
            this.khoangGiua.BackColor = System.Drawing.Color.Transparent;
            this.khoangGiua.Dock = System.Windows.Forms.DockStyle.Top;
            this.khoangGiua.Name = "khoangGiua";
            this.khoangGiua.Size = new System.Drawing.Size(1440, 12);
            this.khoangGiua.TabIndex = 3;
            //
            // pnlPhanTrang
            //
            this.pnlPhanTrang.BackColor = System.Drawing.Color.Transparent;
            this.pnlPhanTrang.Controls.Add(this.lblTong);
            this.pnlPhanTrang.Controls.Add(this.cboSoDong);
            this.pnlPhanTrang.Controls.Add(this.lblSoDong);
            this.pnlPhanTrang.Controls.Add(this.btnSau);
            this.pnlPhanTrang.Controls.Add(this.lblTrang);
            this.pnlPhanTrang.Controls.Add(this.btnTruoc);
            this.pnlPhanTrang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPhanTrang.Name = "pnlPhanTrang";
            this.pnlPhanTrang.Size = new System.Drawing.Size(1440, 52);
            this.pnlPhanTrang.TabIndex = 4;
            //
            // lblTong
            //
            this.lblTong.AutoSize = true;
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTong.Location = new System.Drawing.Point(2, 18);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(100, 23);
            this.lblTong.TabIndex = 0;
            this.lblTong.Text = "0 bản ghi";
            //
            // btnTruoc
            //
            this.btnTruoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTruoc.BackColor = System.Drawing.Color.White;
            this.btnTruoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTruoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnTruoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnTruoc.Location = new System.Drawing.Point(1112, 10);
            this.btnTruoc.Name = "btnTruoc";
            this.btnTruoc.Size = new System.Drawing.Size(80, 34);
            this.btnTruoc.TabIndex = 1;
            this.btnTruoc.Text = "‹  Trước";
            this.btnTruoc.UseVisualStyleBackColor = false;
            this.btnTruoc.Click += new System.EventHandler(this.btnTruoc_Click);
            //
            // lblTrang
            //
            this.lblTrang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTrang.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTrang.Location = new System.Drawing.Point(1196, 16);
            this.lblTrang.Name = "lblTrang";
            this.lblTrang.Size = new System.Drawing.Size(110, 24);
            this.lblTrang.TabIndex = 2;
            this.lblTrang.Text = "Trang 1 / 1";
            this.lblTrang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSau
            //
            this.btnSau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSau.BackColor = System.Drawing.Color.White;
            this.btnSau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnSau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnSau.Location = new System.Drawing.Point(1310, 10);
            this.btnSau.Name = "btnSau";
            this.btnSau.Size = new System.Drawing.Size(80, 34);
            this.btnSau.TabIndex = 3;
            this.btnSau.Text = "Sau  ›";
            this.btnSau.UseVisualStyleBackColor = false;
            this.btnSau.Click += new System.EventHandler(this.btnSau_Click);
            //
            // lblSoDong
            //
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSoDong.Location = new System.Drawing.Point(906, 16);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(120, 24);
            this.lblSoDong.TabIndex = 4;
            this.lblSoDong.Text = "Số dòng / trang";
            this.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboSoDong
            //
            this.cboSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSoDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboSoDong.Items.AddRange(new object[] { "25", "50", "100", "200" });
            this.cboSoDong.Location = new System.Drawing.Point(1034, 12);
            this.cboSoDong.Name = "cboSoDong";
            this.cboSoDong.Size = new System.Drawing.Size(66, 31);
            this.cboSoDong.TabIndex = 5;
            this.cboSoDong.SelectedIndexChanged += new System.EventHandler(this.cboSoDong_SelectedIndexChanged);
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.BackColor = System.Drawing.Color.Transparent;
            this.pnlNoiDung.Controls.Add(this.khungBang);
            this.pnlNoiDung.Controls.Add(this.khoangNgang);
            this.pnlNoiDung.Controls.Add(this.khungChiTiet);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(1440, 500);
            this.pnlNoiDung.TabIndex = 5;
            //
            // khungBang
            //
            this.khungBang.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungBang.Controls.Add(this.lblKhongCo);
            this.khungBang.Controls.Add(this.dgvNhatKy);
            this.khungBang.CornerRadius = 12;
            this.khungBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khungBang.Name = "khungBang";
            this.khungBang.Padding = new System.Windows.Forms.Padding(1);
            this.khungBang.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungBang.RoundFillColor = System.Drawing.Color.White;
            this.khungBang.Size = new System.Drawing.Size(1000, 500);
            this.khungBang.TabIndex = 0;
            //
            // dgvNhatKy
            //
            this.dgvNhatKy.AllowUserToAddRows = false;
            this.dgvNhatKy.AllowUserToDeleteRows = false;
            this.dgvNhatKy.AllowUserToResizeColumns = false;
            this.dgvNhatKy.AllowUserToResizeRows = false;
            this.dgvNhatKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhatKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhatKy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNhatKy.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvNhatKy.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            stTieuDe.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            stTieuDe.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            stTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            stTieuDe.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            stTieuDe.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            stTieuDe.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            stTieuDe.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.dgvNhatKy.ColumnHeadersDefaultCellStyle = stTieuDe;
            this.dgvNhatKy.ColumnHeadersHeight = 36;
            this.dgvNhatKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNhatKy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colThoiGian, this.colTaiKhoan, this.colHanhDong, this.colDoiTuong,
            this.colMaBanGhi, this.colGhiChu, this.colDuLieu});
            stO.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            stO.BackColor = System.Drawing.Color.White;
            stO.Font = new System.Drawing.Font("Segoe UI", 10F);
            stO.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            stO.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            stO.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            stO.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvNhatKy.DefaultCellStyle = stO;
            this.dgvNhatKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhatKy.EnableHeadersVisualStyles = false;
            this.dgvNhatKy.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvNhatKy.MultiSelect = false;
            this.dgvNhatKy.Name = "dgvNhatKy";
            this.dgvNhatKy.ReadOnly = true;
            this.dgvNhatKy.RowHeadersVisible = false;
            this.dgvNhatKy.RowTemplate.Height = 36;
            this.dgvNhatKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhatKy.Size = new System.Drawing.Size(998, 498);
            this.dgvNhatKy.TabIndex = 0;
            this.dgvNhatKy.SelectionChanged += new System.EventHandler(this.dgvNhatKy_SelectionChanged);
            //
            // cột
            //
            this.colThoiGian.FillWeight = 17F;
            this.colThoiGian.HeaderText = "Thời gian";
            this.colThoiGian.Name = "colThoiGian";
            this.colThoiGian.ReadOnly = true;
            this.colTaiKhoan.FillWeight = 13F;
            this.colTaiKhoan.HeaderText = "Tài khoản";
            this.colTaiKhoan.Name = "colTaiKhoan";
            this.colTaiKhoan.ReadOnly = true;
            this.colHanhDong.FillWeight = 17F;
            this.colHanhDong.HeaderText = "Hành động";
            this.colHanhDong.Name = "colHanhDong";
            this.colHanhDong.ReadOnly = true;
            this.colDoiTuong.FillWeight = 17F;
            this.colDoiTuong.HeaderText = "Đối tượng";
            this.colDoiTuong.Name = "colDoiTuong";
            this.colDoiTuong.ReadOnly = true;
            this.colMaBanGhi.FillWeight = 8F;
            this.colMaBanGhi.HeaderText = "Mã";
            this.colMaBanGhi.Name = "colMaBanGhi";
            this.colMaBanGhi.ReadOnly = true;
            this.colGhiChu.FillWeight = 36F;
            this.colGhiChu.HeaderText = "Ghi chú";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.ReadOnly = true;
            this.colDuLieu.FillWeight = 8F;
            this.colDuLieu.HeaderText = "Dữ liệu";
            this.colDuLieu.Name = "colDuLieu";
            this.colDuLieu.ReadOnly = true;
            //
            // lblKhongCo
            //
            this.lblKhongCo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhongCo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblKhongCo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKhongCo.Name = "lblKhongCo";
            this.lblKhongCo.Size = new System.Drawing.Size(998, 498);
            this.lblKhongCo.TabIndex = 1;
            this.lblKhongCo.Text = "Không có bản ghi nhật ký nào khớp bộ lọc.";
            this.lblKhongCo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblKhongCo.Visible = false;
            //
            // khoangNgang
            //
            this.khoangNgang.BackColor = System.Drawing.Color.Transparent;
            this.khoangNgang.Dock = System.Windows.Forms.DockStyle.Right;
            this.khoangNgang.Name = "khoangNgang";
            this.khoangNgang.Size = new System.Drawing.Size(15, 500);
            this.khoangNgang.TabIndex = 1;
            //
            // khungChiTiet
            //
            this.khungChiTiet.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungChiTiet.Controls.Add(this.lblChuaChon);
            this.khungChiTiet.Controls.Add(this.txtDuLieuMoi);
            this.khungChiTiet.Controls.Add(this.lblNhanMoi);
            this.khungChiTiet.Controls.Add(this.txtDuLieuCu);
            this.khungChiTiet.Controls.Add(this.lblNhanCu);
            this.khungChiTiet.Controls.Add(this.lblCTGhiChu);
            this.khungChiTiet.Controls.Add(this.lblCTDoiTuong);
            this.khungChiTiet.Controls.Add(this.lblCTTaiKhoan);
            this.khungChiTiet.Controls.Add(this.lblCTThoiGian);
            this.khungChiTiet.Controls.Add(this.lblCTHanhDong);
            this.khungChiTiet.Controls.Add(this.lblTieuDeChiTiet);
            this.khungChiTiet.CornerRadius = 12;
            this.khungChiTiet.Dock = System.Windows.Forms.DockStyle.Right;
            this.khungChiTiet.Name = "khungChiTiet";
            this.khungChiTiet.Padding = new System.Windows.Forms.Padding(1);
            this.khungChiTiet.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungChiTiet.RoundFillColor = System.Drawing.Color.White;
            this.khungChiTiet.Size = new System.Drawing.Size(425, 500);
            this.khungChiTiet.TabIndex = 2;
            //
            // lblTieuDeChiTiet
            //
            this.lblTieuDeChiTiet.AutoSize = true;
            this.lblTieuDeChiTiet.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTieuDeChiTiet.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeChiTiet.Location = new System.Drawing.Point(18, 14);
            this.lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            this.lblTieuDeChiTiet.Size = new System.Drawing.Size(150, 26);
            this.lblTieuDeChiTiet.TabIndex = 0;
            this.lblTieuDeChiTiet.Text = "Chi tiết bản ghi";
            //
            // lblCTHanhDong
            //
            this.lblCTHanhDong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCTHanhDong.AutoEllipsis = true;
            this.lblCTHanhDong.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblCTHanhDong.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCTHanhDong.Location = new System.Drawing.Point(18, 52);
            this.lblCTHanhDong.Name = "lblCTHanhDong";
            this.lblCTHanhDong.Size = new System.Drawing.Size(390, 30);
            this.lblCTHanhDong.TabIndex = 1;
            //
            // lblCTThoiGian
            //
            this.lblCTThoiGian.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCTThoiGian.AutoEllipsis = true;
            this.lblCTThoiGian.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCTThoiGian.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCTThoiGian.Location = new System.Drawing.Point(18, 86);
            this.lblCTThoiGian.Name = "lblCTThoiGian";
            this.lblCTThoiGian.Size = new System.Drawing.Size(390, 24);
            this.lblCTThoiGian.TabIndex = 2;
            //
            // lblCTTaiKhoan
            //
            this.lblCTTaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCTTaiKhoan.AutoEllipsis = true;
            this.lblCTTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCTTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCTTaiKhoan.Location = new System.Drawing.Point(18, 112);
            this.lblCTTaiKhoan.Name = "lblCTTaiKhoan";
            this.lblCTTaiKhoan.Size = new System.Drawing.Size(390, 24);
            this.lblCTTaiKhoan.TabIndex = 3;
            //
            // lblCTDoiTuong
            //
            this.lblCTDoiTuong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCTDoiTuong.AutoEllipsis = true;
            this.lblCTDoiTuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCTDoiTuong.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCTDoiTuong.Location = new System.Drawing.Point(18, 138);
            this.lblCTDoiTuong.Name = "lblCTDoiTuong";
            this.lblCTDoiTuong.Size = new System.Drawing.Size(390, 24);
            this.lblCTDoiTuong.TabIndex = 4;
            //
            // lblCTGhiChu
            //
            this.lblCTGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCTGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCTGhiChu.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCTGhiChu.Location = new System.Drawing.Point(18, 168);
            this.lblCTGhiChu.Name = "lblCTGhiChu";
            this.lblCTGhiChu.Size = new System.Drawing.Size(390, 60);
            this.lblCTGhiChu.TabIndex = 5;
            //
            // lblNhanCu
            //
            this.lblNhanCu.AutoSize = true;
            this.lblNhanCu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanCu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanCu.Location = new System.Drawing.Point(18, 236);
            this.lblNhanCu.Name = "lblNhanCu";
            this.lblNhanCu.Size = new System.Drawing.Size(90, 21);
            this.lblNhanCu.TabIndex = 6;
            this.lblNhanCu.Text = "Dữ liệu cũ";
            //
            // txtDuLieuCu
            //
            this.txtDuLieuCu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDuLieuCu.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtDuLieuCu.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtDuLieuCu.Location = new System.Drawing.Point(18, 260);
            this.txtDuLieuCu.Multiline = true;
            this.txtDuLieuCu.Name = "txtDuLieuCu";
            this.txtDuLieuCu.ReadOnly = true;
            this.txtDuLieuCu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDuLieuCu.Size = new System.Drawing.Size(390, 100);
            this.txtDuLieuCu.TabIndex = 7;
            //
            // lblNhanMoi
            //
            this.lblNhanMoi.AutoSize = true;
            this.lblNhanMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanMoi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanMoi.Location = new System.Drawing.Point(18, 368);
            this.lblNhanMoi.Name = "lblNhanMoi";
            this.lblNhanMoi.Size = new System.Drawing.Size(98, 21);
            this.lblNhanMoi.TabIndex = 8;
            this.lblNhanMoi.Text = "Dữ liệu mới";
            //
            // txtDuLieuMoi
            //
            this.txtDuLieuMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDuLieuMoi.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtDuLieuMoi.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtDuLieuMoi.Location = new System.Drawing.Point(18, 392);
            this.txtDuLieuMoi.Multiline = true;
            this.txtDuLieuMoi.Name = "txtDuLieuMoi";
            this.txtDuLieuMoi.ReadOnly = true;
            this.txtDuLieuMoi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDuLieuMoi.Size = new System.Drawing.Size(390, 92);
            this.txtDuLieuMoi.TabIndex = 9;
            //
            // lblChuaChon
            //
            this.lblChuaChon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChuaChon.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblChuaChon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblChuaChon.Name = "lblChuaChon";
            this.lblChuaChon.Size = new System.Drawing.Size(423, 498);
            this.lblChuaChon.TabIndex = 10;
            this.lblChuaChon.Text = "Chọn một dòng ở bảng bên trái\r\nđể xem chi tiết và dữ liệu cũ / mới.";
            this.lblChuaChon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FrmNhatKyHeThong
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.ClientSize = new System.Drawing.Size(1500, 800);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlPhanTrang);
            this.Controls.Add(this.khoangGiua);
            this.Controls.Add(this.khungLoc);
            this.Controls.Add(this.khoangTren);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmNhatKyHeThong";
            this.Padding = new System.Windows.Forms.Padding(30, 25, 30, 20);
            this.Text = "Nhật ký hệ thống";
            this.Load += new System.EventHandler(this.FrmNhatKyHeThong_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.khungLoc.ResumeLayout(false);
            this.khungLoc.PerformLayout();
            this.pnlPhanTrang.ResumeLayout(false);
            this.pnlPhanTrang.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.khungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).EndInit();
            this.khungChiTiet.ResumeLayout(false);
            this.khungChiTiet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer tmrLoc;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Button btnXuatCsv;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel khoangTren;
        private _02_VuNgocLinh.VnaiPanel khungLoc;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboTaiKhoan;
        private System.Windows.Forms.ComboBox cboHanhDong;
        private System.Windows.Forms.ComboBox cboDoiTuong;
        private System.Windows.Forms.CheckBox chkChiCanhBao;
        private System.Windows.Forms.Button btnHomNay;
        private System.Windows.Forms.Button btn7Ngay;
        private System.Windows.Forms.Button btn30Ngay;
        private System.Windows.Forms.CheckBox chkTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.CheckBox chkDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXoaLoc;
        private System.Windows.Forms.Panel khoangGiua;
        private System.Windows.Forms.Panel pnlPhanTrang;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.ComboBox cboSoDong;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnSau;
        private System.Windows.Forms.Label lblTrang;
        private System.Windows.Forms.Button btnTruoc;
        private System.Windows.Forms.Panel pnlNoiDung;
        private _02_VuNgocLinh.VnaiPanel khungBang;
        private System.Windows.Forms.DataGridView dgvNhatKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaiKhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanhDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaBanGhi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuLieu;
        private System.Windows.Forms.Label lblKhongCo;
        private System.Windows.Forms.Panel khoangNgang;
        private _02_VuNgocLinh.VnaiPanel khungChiTiet;
        private System.Windows.Forms.Label lblChuaChon;
        private System.Windows.Forms.TextBox txtDuLieuMoi;
        private System.Windows.Forms.Label lblNhanMoi;
        private System.Windows.Forms.TextBox txtDuLieuCu;
        private System.Windows.Forms.Label lblNhanCu;
        private System.Windows.Forms.Label lblCTGhiChu;
        private System.Windows.Forms.Label lblCTDoiTuong;
        private System.Windows.Forms.Label lblCTTaiKhoan;
        private System.Windows.Forms.Label lblCTThoiGian;
        private System.Windows.Forms.Label lblCTHanhDong;
        private System.Windows.Forms.Label lblTieuDeChiTiet;
    }
}
