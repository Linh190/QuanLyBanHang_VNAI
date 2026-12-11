namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    partial class FrmLichSuGiaoDich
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlThongKe = new System.Windows.Forms.TableLayoutPanel();
            this.theSoGiaoDich = new _02_VuNgocLinh.VnaiPanel();
            this.lblNhanSoGiaoDich = new System.Windows.Forms.Label();
            this.lblSoGiaoDich = new System.Windows.Forms.Label();
            this.theTongHoaDon = new _02_VuNgocLinh.VnaiPanel();
            this.lblNhanTongHoaDon = new System.Windows.Forms.Label();
            this.lblTongHoaDon = new System.Windows.Forms.Label();
            this.theDaThanhToan = new _02_VuNgocLinh.VnaiPanel();
            this.lblNhanDaThanhToan = new System.Windows.Forms.Label();
            this.lblDaThanhToan = new System.Windows.Forms.Label();
            this.theChoXacNhan = new _02_VuNgocLinh.VnaiPanel();
            this.lblNhanChoXacNhan = new System.Windows.Forms.Label();
            this.lblChoXacNhan = new System.Windows.Forms.Label();
            this.khungDanhSach = new _02_VuNgocLinh.VnaiPanel();
            this.dgvGiaoDich = new System.Windows.Forms.DataGridView();
            this.colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNoiDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHopDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblKhongGiaoDich = new System.Windows.Forms.Label();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblChiTiet = new System.Windows.Forms.Label();
            this.lblTieuDeChiTiet = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboThoiGian = new System.Windows.Forms.ComboBox();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.pnlDanhSachTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDeDanhSach = new System.Windows.Forms.Label();
            this.tip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlTieuDe.SuspendLayout();
            this.pnlThongKe.SuspendLayout();
            this.theSoGiaoDich.SuspendLayout();
            this.theTongHoaDon.SuspendLayout();
            this.theDaThanhToan.SuspendLayout();
            this.theChoXacNhan.SuspendLayout();
            this.khungDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlDanhSachTieuDe.SuspendLayout();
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
            this.lblTieuDe.Size = new System.Drawing.Size(168, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Lịch sử giao dịch";
            // 
            // lblPhuDe
            // 
            this.lblPhuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhuDe.Location = new System.Drawing.Point(0, 34);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1000, 20);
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
            this.btnLamMoi.Location = new System.Drawing.Point(1040, 11);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(112, 36);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // pnlThongKe
            // 
            this.pnlThongKe.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.pnlThongKe.ColumnCount = 4;
            this.pnlThongKe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlThongKe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlThongKe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlThongKe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlThongKe.Controls.Add(this.theSoGiaoDich, 0, 0);
            this.pnlThongKe.Controls.Add(this.theTongHoaDon, 1, 0);
            this.pnlThongKe.Controls.Add(this.theDaThanhToan, 2, 0);
            this.pnlThongKe.Controls.Add(this.theChoXacNhan, 3, 0);
            this.pnlThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThongKe.Location = new System.Drawing.Point(24, 78);
            this.pnlThongKe.Name = "pnlThongKe";
            this.pnlThongKe.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.pnlThongKe.RowCount = 1;
            this.pnlThongKe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlThongKe.Size = new System.Drawing.Size(1152, 100);
            this.pnlThongKe.TabIndex = 1;
            // 
            // theSoGiaoDich
            // 
            this.theSoGiaoDich.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.theSoGiaoDich.Controls.Add(this.lblSoGiaoDich);
            this.theSoGiaoDich.Controls.Add(this.lblNhanSoGiaoDich);
            this.theSoGiaoDich.CornerRadius = 12;
            this.theSoGiaoDich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theSoGiaoDich.Location = new System.Drawing.Point(0, 12);
            this.theSoGiaoDich.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.theSoGiaoDich.Name = "theSoGiaoDich";
            this.theSoGiaoDich.Padding = new System.Windows.Forms.Padding(1);
            this.theSoGiaoDich.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.theSoGiaoDich.RoundFillColor = System.Drawing.Color.White;
            this.theSoGiaoDich.Size = new System.Drawing.Size(276, 76);
            this.theSoGiaoDich.TabIndex = 0;
            // 
            // lblNhanSoGiaoDich
            // 
            this.lblNhanSoGiaoDich.BackColor = System.Drawing.Color.White;
            this.lblNhanSoGiaoDich.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanSoGiaoDich.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanSoGiaoDich.Location = new System.Drawing.Point(16, 12);
            this.lblNhanSoGiaoDich.Name = "lblNhanSoGiaoDich";
            this.lblNhanSoGiaoDich.Size = new System.Drawing.Size(244, 20);
            this.lblNhanSoGiaoDich.TabIndex = 0;
            this.lblNhanSoGiaoDich.Text = "Số giao dịch";
            this.lblNhanSoGiaoDich.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSoGiaoDich
            // 
            this.lblSoGiaoDich.AutoEllipsis = true;
            this.lblSoGiaoDich.BackColor = System.Drawing.Color.White;
            this.lblSoGiaoDich.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblSoGiaoDich.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSoGiaoDich.Location = new System.Drawing.Point(16, 34);
            this.lblSoGiaoDich.Name = "lblSoGiaoDich";
            this.lblSoGiaoDich.Size = new System.Drawing.Size(244, 30);
            this.lblSoGiaoDich.TabIndex = 1;
            this.lblSoGiaoDich.Text = "—";
            this.lblSoGiaoDich.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // theTongHoaDon
            // 
            this.theTongHoaDon.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.theTongHoaDon.Controls.Add(this.lblTongHoaDon);
            this.theTongHoaDon.Controls.Add(this.lblNhanTongHoaDon);
            this.theTongHoaDon.CornerRadius = 12;
            this.theTongHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theTongHoaDon.Location = new System.Drawing.Point(288, 12);
            this.theTongHoaDon.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.theTongHoaDon.Name = "theTongHoaDon";
            this.theTongHoaDon.Padding = new System.Windows.Forms.Padding(1);
            this.theTongHoaDon.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.theTongHoaDon.RoundFillColor = System.Drawing.Color.White;
            this.theTongHoaDon.Size = new System.Drawing.Size(276, 76);
            this.theTongHoaDon.TabIndex = 1;
            // 
            // lblNhanTongHoaDon
            // 
            this.lblNhanTongHoaDon.BackColor = System.Drawing.Color.White;
            this.lblNhanTongHoaDon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanTongHoaDon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanTongHoaDon.Location = new System.Drawing.Point(16, 12);
            this.lblNhanTongHoaDon.Name = "lblNhanTongHoaDon";
            this.lblNhanTongHoaDon.Size = new System.Drawing.Size(244, 20);
            this.lblNhanTongHoaDon.TabIndex = 0;
            this.lblNhanTongHoaDon.Text = "Tổng giá trị hóa đơn";
            this.lblNhanTongHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTongHoaDon
            // 
            this.lblTongHoaDon.AutoEllipsis = true;
            this.lblTongHoaDon.BackColor = System.Drawing.Color.White;
            this.lblTongHoaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTongHoaDon.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTongHoaDon.Location = new System.Drawing.Point(16, 34);
            this.lblTongHoaDon.Name = "lblTongHoaDon";
            this.lblTongHoaDon.Size = new System.Drawing.Size(244, 30);
            this.lblTongHoaDon.TabIndex = 1;
            this.lblTongHoaDon.Text = "—";
            this.lblTongHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // theDaThanhToan
            // 
            this.theDaThanhToan.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.theDaThanhToan.Controls.Add(this.lblDaThanhToan);
            this.theDaThanhToan.Controls.Add(this.lblNhanDaThanhToan);
            this.theDaThanhToan.CornerRadius = 12;
            this.theDaThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theDaThanhToan.Location = new System.Drawing.Point(576, 12);
            this.theDaThanhToan.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.theDaThanhToan.Name = "theDaThanhToan";
            this.theDaThanhToan.Padding = new System.Windows.Forms.Padding(1);
            this.theDaThanhToan.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.theDaThanhToan.RoundFillColor = System.Drawing.Color.White;
            this.theDaThanhToan.Size = new System.Drawing.Size(276, 76);
            this.theDaThanhToan.TabIndex = 2;
            // 
            // lblNhanDaThanhToan
            // 
            this.lblNhanDaThanhToan.BackColor = System.Drawing.Color.White;
            this.lblNhanDaThanhToan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanDaThanhToan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanDaThanhToan.Location = new System.Drawing.Point(16, 12);
            this.lblNhanDaThanhToan.Name = "lblNhanDaThanhToan";
            this.lblNhanDaThanhToan.Size = new System.Drawing.Size(244, 20);
            this.lblNhanDaThanhToan.TabIndex = 0;
            this.lblNhanDaThanhToan.Text = "Đã thanh toán (đã xác nhận)";
            this.lblNhanDaThanhToan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDaThanhToan
            // 
            this.lblDaThanhToan.AutoEllipsis = true;
            this.lblDaThanhToan.BackColor = System.Drawing.Color.White;
            this.lblDaThanhToan.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblDaThanhToan.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblDaThanhToan.Location = new System.Drawing.Point(16, 34);
            this.lblDaThanhToan.Name = "lblDaThanhToan";
            this.lblDaThanhToan.Size = new System.Drawing.Size(244, 30);
            this.lblDaThanhToan.TabIndex = 1;
            this.lblDaThanhToan.Text = "—";
            this.lblDaThanhToan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // theChoXacNhan
            // 
            this.theChoXacNhan.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.theChoXacNhan.Controls.Add(this.lblChoXacNhan);
            this.theChoXacNhan.Controls.Add(this.lblNhanChoXacNhan);
            this.theChoXacNhan.CornerRadius = 12;
            this.theChoXacNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theChoXacNhan.Location = new System.Drawing.Point(864, 12);
            this.theChoXacNhan.Margin = new System.Windows.Forms.Padding(0);
            this.theChoXacNhan.Name = "theChoXacNhan";
            this.theChoXacNhan.Padding = new System.Windows.Forms.Padding(1);
            this.theChoXacNhan.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.theChoXacNhan.RoundFillColor = System.Drawing.Color.White;
            this.theChoXacNhan.Size = new System.Drawing.Size(288, 76);
            this.theChoXacNhan.TabIndex = 3;
            // 
            // lblNhanChoXacNhan
            // 
            this.lblNhanChoXacNhan.BackColor = System.Drawing.Color.White;
            this.lblNhanChoXacNhan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNhanChoXacNhan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhanChoXacNhan.Location = new System.Drawing.Point(16, 12);
            this.lblNhanChoXacNhan.Name = "lblNhanChoXacNhan";
            this.lblNhanChoXacNhan.Size = new System.Drawing.Size(256, 20);
            this.lblNhanChoXacNhan.TabIndex = 0;
            this.lblNhanChoXacNhan.Text = "Chờ công ty xác nhận";
            this.lblNhanChoXacNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChoXacNhan
            // 
            this.lblChoXacNhan.AutoEllipsis = true;
            this.lblChoXacNhan.BackColor = System.Drawing.Color.White;
            this.lblChoXacNhan.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblChoXacNhan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblChoXacNhan.Location = new System.Drawing.Point(16, 34);
            this.lblChoXacNhan.Name = "lblChoXacNhan";
            this.lblChoXacNhan.Size = new System.Drawing.Size(256, 30);
            this.lblChoXacNhan.TabIndex = 1;
            this.lblChoXacNhan.Text = "—";
            this.lblChoXacNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // khungDanhSach
            // 
            this.khungDanhSach.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.khungDanhSach.Controls.Add(this.dgvGiaoDich);
            this.khungDanhSach.Controls.Add(this.lblKhongGiaoDich);
            this.khungDanhSach.Controls.Add(this.pnlChiTiet);
            this.khungDanhSach.Controls.Add(this.pnlLoc);
            this.khungDanhSach.Controls.Add(this.pnlDanhSachTieuDe);
            this.khungDanhSach.CornerRadius = 12;
            this.khungDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khungDanhSach.Location = new System.Drawing.Point(24, 178);
            this.khungDanhSach.Name = "khungDanhSach";
            this.khungDanhSach.Padding = new System.Windows.Forms.Padding(1);
            this.khungDanhSach.RoundBorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.khungDanhSach.RoundFillColor = System.Drawing.Color.White;
            this.khungDanhSach.Size = new System.Drawing.Size(1152, 522);
            this.khungDanhSach.TabIndex = 0;
            // 
            // dgvGiaoDich
            // 
            this.dgvGiaoDich.AllowUserToAddRows = false;
            this.dgvGiaoDich.AllowUserToDeleteRows = false;
            this.dgvGiaoDich.AllowUserToResizeColumns = false;
            this.dgvGiaoDich.AllowUserToResizeRows = false;
            this.dgvGiaoDich.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGiaoDich.BackgroundColor = System.Drawing.Color.White;
            this.dgvGiaoDich.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGiaoDich.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGiaoDich.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvGiaoDich.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvGiaoDich.ColumnHeadersHeight = 34;
            this.dgvGiaoDich.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGiaoDich.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNgay,
            this.colLoai,
            this.colNoiDung,
            this.colHopDong,
            this.colSoTien,
            this.colTinhTrang});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGiaoDich.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvGiaoDich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGiaoDich.EnableHeadersVisualStyles = false;
            this.dgvGiaoDich.GridColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvGiaoDich.Location = new System.Drawing.Point(1, 91);
            this.dgvGiaoDich.MultiSelect = false;
            this.dgvGiaoDich.Name = "dgvGiaoDich";
            this.dgvGiaoDich.ReadOnly = true;
            this.dgvGiaoDich.RowHeadersVisible = false;
            this.dgvGiaoDich.RowTemplate.Height = 34;
            this.dgvGiaoDich.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvGiaoDich.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGiaoDich.Size = new System.Drawing.Size(1150, 348);
            this.dgvGiaoDich.TabIndex = 4;
            this.dgvGiaoDich.SelectionChanged += new System.EventHandler(this.dgvGiaoDich_SelectionChanged);
            // 
            // colNgay
            // 
            this.colNgay.FillWeight = 11F;
            this.colNgay.HeaderText = "Ngày";
            this.colNgay.Name = "colNgay";
            this.colNgay.ReadOnly = true;
            // 
            // colLoai
            // 
            this.colLoai.FillWeight = 14F;
            this.colLoai.HeaderText = "Loại giao dịch";
            this.colLoai.Name = "colLoai";
            this.colLoai.ReadOnly = true;
            // 
            // colNoiDung
            // 
            this.colNoiDung.FillWeight = 35F;
            this.colNoiDung.HeaderText = "Nội dung";
            this.colNoiDung.Name = "colNoiDung";
            this.colNoiDung.ReadOnly = true;
            // 
            // colHopDong
            // 
            this.colHopDong.FillWeight = 16F;
            this.colHopDong.HeaderText = "Hợp đồng";
            this.colHopDong.Name = "colHopDong";
            this.colHopDong.ReadOnly = true;
            // 
            // colSoTien
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.colSoTien.DefaultCellStyle = dataGridViewCellStyle3;
            this.colSoTien.FillWeight = 13F;
            this.colSoTien.HeaderText = "Số tiền";
            this.colSoTien.Name = "colSoTien";
            this.colSoTien.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            this.colTinhTrang.FillWeight = 13F;
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;
            // 
            // lblKhongGiaoDich
            // 
            this.lblKhongGiaoDich.BackColor = System.Drawing.Color.White;
            this.lblKhongGiaoDich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhongGiaoDich.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKhongGiaoDich.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKhongGiaoDich.Location = new System.Drawing.Point(1, 91);
            this.lblKhongGiaoDich.Name = "lblKhongGiaoDich";
            this.lblKhongGiaoDich.Size = new System.Drawing.Size(1150, 348);
            this.lblKhongGiaoDich.TabIndex = 3;
            this.lblKhongGiaoDich.Text = "Đơn vị chưa có giao dịch nào được ghi nhận.";
            this.lblKhongGiaoDich.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblKhongGiaoDich.Visible = false;
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlChiTiet.Controls.Add(this.lblChiTiet);
            this.pnlChiTiet.Controls.Add(this.lblTieuDeChiTiet);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChiTiet.Location = new System.Drawing.Point(1, 439);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(1150, 82);
            this.pnlChiTiet.TabIndex = 2;
            // 
            // lblChiTiet
            // 
            this.lblChiTiet.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTiet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChiTiet.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblChiTiet.Location = new System.Drawing.Point(0, 26);
            this.lblChiTiet.Name = "lblChiTiet";
            this.lblChiTiet.Padding = new System.Windows.Forms.Padding(18, 0, 18, 6);
            this.lblChiTiet.Size = new System.Drawing.Size(1150, 56);
            this.lblChiTiet.TabIndex = 1;
            this.lblChiTiet.Text = "Chọn một giao dịch trong danh sách để xem chi tiết.";
            // 
            // lblTieuDeChiTiet
            // 
            this.lblTieuDeChiTiet.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTieuDeChiTiet.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeChiTiet.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTieuDeChiTiet.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeChiTiet.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            this.lblTieuDeChiTiet.Padding = new System.Windows.Forms.Padding(18, 6, 0, 0);
            this.lblTieuDeChiTiet.Size = new System.Drawing.Size(1150, 26);
            this.lblTieuDeChiTiet.TabIndex = 0;
            this.lblTieuDeChiTiet.Text = "Chi tiết giao dịch";
            this.lblTieuDeChiTiet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLoc
            // 
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.Controls.Add(this.txtTimKiem);
            this.pnlLoc.Controls.Add(this.cboThoiGian);
            this.pnlLoc.Controls.Add(this.cboLoai);
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(1, 47);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1150, 44);
            this.pnlLoc.TabIndex = 1;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(428, 7);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(704, 25);
            this.txtTimKiem.TabIndex = 2;
            this.tip.SetToolTip(this.txtTimKiem, "Tìm theo nội dung, số hợp đồng hoặc mã giao dịch");
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // cboThoiGian
            // 
            this.cboThoiGian.BackColor = System.Drawing.Color.White;
            this.cboThoiGian.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThoiGian.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboThoiGian.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboThoiGian.FormattingEnabled = true;
            this.cboThoiGian.Items.AddRange(new object[] {
            "Mọi thời gian",
            "30 ngày gần đây",
            "90 ngày gần đây",
            "Năm nay"});
            this.cboThoiGian.Location = new System.Drawing.Point(238, 7);
            this.cboThoiGian.Name = "cboThoiGian";
            this.cboThoiGian.Size = new System.Drawing.Size(180, 25);
            this.cboThoiGian.TabIndex = 1;
            this.tip.SetToolTip(this.cboThoiGian, "Lọc theo khoảng thời gian");
            this.cboThoiGian.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // cboLoai
            // 
            this.cboLoai.BackColor = System.Drawing.Color.White;
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLoai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Items.AddRange(new object[] {
            "Tất cả giao dịch",
            "Hóa đơn",
            "Thanh toán",
            "Điều chỉnh công nợ",
            "Thanh toán chờ xác nhận"});
            this.cboLoai.Location = new System.Drawing.Point(18, 7);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(210, 25);
            this.cboLoai.TabIndex = 0;
            this.tip.SetToolTip(this.cboLoai, "Lọc theo loại giao dịch");
            this.cboLoai.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // pnlDanhSachTieuDe
            // 
            this.pnlDanhSachTieuDe.BackColor = System.Drawing.Color.White;
            this.pnlDanhSachTieuDe.Controls.Add(this.lblTieuDeDanhSach);
            this.pnlDanhSachTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDanhSachTieuDe.Location = new System.Drawing.Point(1, 1);
            this.pnlDanhSachTieuDe.Name = "pnlDanhSachTieuDe";
            this.pnlDanhSachTieuDe.Size = new System.Drawing.Size(1150, 46);
            this.pnlDanhSachTieuDe.TabIndex = 0;
            // 
            // lblTieuDeDanhSach
            // 
            this.lblTieuDeDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDeDanhSach.AutoEllipsis = true;
            this.lblTieuDeDanhSach.BackColor = System.Drawing.Color.White;
            this.lblTieuDeDanhSach.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTieuDeDanhSach.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTieuDeDanhSach.Location = new System.Drawing.Point(18, 14);
            this.lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
            this.lblTieuDeDanhSach.Size = new System.Drawing.Size(1114, 22);
            this.lblTieuDeDanhSach.TabIndex = 0;
            this.lblTieuDeDanhSach.Text = "Giao dịch";
            // 
            // FrmLichSuGiaoDich
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.khungDanhSach);
            this.Controls.Add(this.pnlThongKe);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmLichSuGiaoDich";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.Text = "Lịch sử giao dịch";
            this.Load += new System.EventHandler(this.FrmLichSuGiaoDich_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlThongKe.ResumeLayout(false);
            this.theSoGiaoDich.ResumeLayout(false);
            this.theTongHoaDon.ResumeLayout(false);
            this.theDaThanhToan.ResumeLayout(false);
            this.theChoXacNhan.ResumeLayout(false);
            this.khungDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlDanhSachTieuDe.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.TableLayoutPanel pnlThongKe;
        private VnaiPanel theSoGiaoDich;
        private System.Windows.Forms.Label lblNhanSoGiaoDich;
        private System.Windows.Forms.Label lblSoGiaoDich;
        private VnaiPanel theTongHoaDon;
        private System.Windows.Forms.Label lblNhanTongHoaDon;
        private System.Windows.Forms.Label lblTongHoaDon;
        private VnaiPanel theDaThanhToan;
        private System.Windows.Forms.Label lblNhanDaThanhToan;
        private System.Windows.Forms.Label lblDaThanhToan;
        private VnaiPanel theChoXacNhan;
        private System.Windows.Forms.Label lblNhanChoXacNhan;
        private System.Windows.Forms.Label lblChoXacNhan;

        private VnaiPanel khungDanhSach;
        private System.Windows.Forms.Panel pnlDanhSachTieuDe;
        private System.Windows.Forms.Label lblTieuDeDanhSach;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.ComboBox cboThoiGian;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblKhongGiaoDich;
        private System.Windows.Forms.DataGridView dgvGiaoDich;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNoiDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHopDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;

        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblTieuDeChiTiet;
        private System.Windows.Forms.Label lblChiTiet;

        private System.Windows.Forms.ToolTip tip;
    }
}
