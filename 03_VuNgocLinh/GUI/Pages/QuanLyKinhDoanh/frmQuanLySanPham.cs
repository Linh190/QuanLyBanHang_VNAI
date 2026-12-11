using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// frmQuanLySanPham (UC28 thêm, UC29 sửa, UC31 xem, UC32 tìm sản phẩm): Quản lý kinh doanh xem, tìm kiếm, lọc,
    /// thêm, sửa, ngừng bán (hoặc bán lại) và xóa sản phẩm.
    ///   Sản phẩm đang bán phải thuộc nhóm giải pháp đang kinh doanh; bán lại sản phẩm cần nhóm đang kinh doanh.
    ///   Chỉ xóa được sản phẩm chưa có gói giá, cơ hội, báo giá hay đơn hàng; sản phẩm đã phát sinh giao dịch chuyển sang ngừng bán.
    ///   Đổi đơn giá mặc định chỉ áp dụng cho báo giá lập sau.
    /// Chỉ vai trò Quản lý kinh doanh dùng được trang này. Quy tắc nghiệp vụ do SanPhamBUS / SanPhamDAL quyết định.
    ///
    /// Giao diện nằm trong frmQuanLySanPham.Designer.cs (mở frmQuanLySanPham.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Thêm sản phẩm / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc nhóm / loại / trạng thái, số kết quả
    ///   dgvSanPham | pnlChiTiet (thông tin chi tiết, nút Sửa / Ngừng bán (Bán lại) / Xóa)
    /// Thêm / sửa sản phẩm: FrmThemSuaSanPham.
    /// </summary>
    public partial class FrmQuanLySanPham : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);
        private static readonly CultureInfo ViVn = new CultureInfo("vi-VN");

        /// <summary>Thứ tự khớp với các mục của cboLoaiLoc (mục 0 = tất cả loại).</summary>
        private static readonly string[] MaLoai = { SanPhamBUS.LoaiGiaiPhap, SanPhamBUS.LoaiCreditAi, SanPhamBUS.LoaiDichVu };

        private const string TextChuaChon = "Chọn một sản phẩm trong danh sách để xem chi tiết và thao tác.";
        private const string TatCaNhom = "Tất cả nhóm giải pháp";

        private readonly SanPhamBUS bus = new SanPhamBUS();

        private DataTable dsSanPham;    // toàn bộ sản phẩm
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Mục của ô lọc nhóm: mã nhóm (0 = tất cả) + chữ hiển thị.</summary>
        private sealed class MucNhom
        {
            public readonly int Ma;
            private readonly string ten;

            public MucNhom(int ma, string ten)
            {
                Ma = ma;
                this.ten = ten;
            }

            public override string ToString()
            {
                return ten;
            }
        }

        public FrmQuanLySanPham()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLySanPham_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboNhomLoc.Items.Clear();
            cboNhomLoc.Items.Add(new MucNhom(0, TatCaNhom));
            cboNhomLoc.SelectedIndex = 0;
            cboLoaiLoc.SelectedIndex = 0;
            cboTrangThaiLoc.SelectedIndex = 0;
            dangNap = false;

            if (!CauHinhTheoVaiTro()) return;

            HienThiChiTiet();
            TaiDuLieu(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu(null);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || dsSanPham == null) return;
            ApDungBoLoc(LayMaSpDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsSanPham == null) return;
            ApDungBoLoc(LayMaSpDangChon());
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (btnSua.Enabled) btnSua_Click(sender, EventArgs.Empty);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaSanPham f = new FrmThemSuaSanPham(null))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để sản phẩm vừa thêm chắc chắn hiện trong danh sách
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                if (cboNhomLoc.Items.Count > 0) cboNhomLoc.SelectedIndex = 0;
                cboLoaiLoc.SelectedIndex = 0;
                cboTrangThaiLoc.SelectedIndex = 0;
                dangNap = false;

                TaiDuLieu(f.MaSpMoi);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaSanPham f = new FrmThemSuaSanPham(r))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                TaiDuLieu(f.MaSpMoi);
            }
        }

        private void btnNgung_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            bool dangBan = Chuoi(r, "TRANGTHAI") == SanPhamBUS.DangBan;
            int maSp = Convert.ToInt32(r["MASP"]);
            string ten = Chuoi(r, "TENSP");

            string hoi;
            if (dangBan)
            {
                hoi = "Ngừng bán sản phẩm “" + ten + "”?\n\nSản phẩm sẽ không còn dùng để lập báo giá mới. "
                      + "Báo giá và đơn hàng đã lập vẫn giữ nguyên.";
            }
            else
            {
                hoi = "Bán lại sản phẩm “" + ten + "”?\n\nSản phẩm sẽ xuất hiện lại khi nhân viên kinh doanh lập báo giá.";
            }
            if (MessageBox.Show(hoi, dangBan ? "Xác nhận ngừng bán" : "Xác nhận bán lại",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ThucHien(() => bus.DoiTrangThai(maSp, dangBan), maSp);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maSp = Convert.ToInt32(r["MASP"]);
            string hoi = "Xóa sản phẩm “" + Chuoi(r, "TENSP") + "”?\n\nThao tác này không thể hoàn tác.";
            if (MessageBox.Show(hoi, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
                return;

            ThucHien(() => bus.XoaSanPham(maSp), null);
        }

        /// <summary>Chạy một thao tác của BUS (trả về chuỗi lỗi hoặc null); thành công thì tải lại danh sách và giữ chọn sản phẩm giuMa.</summary>
        private void ThucHien(Func<string> thaoTac, int? giuMa)
        {
            SetBan(true);
            string loi;
            try
            {
                loi = thaoTac();
            }
            finally
            {
                SetBan(false);
            }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(giuMa);
        }

        private void SetBan(bool ban)
        {
            Cursor = ban ? Cursors.WaitCursor : Cursors.Default;
            btnSua.Enabled = !ban && btnSua.Enabled;
            btnNgung.Enabled = !ban && btnNgung.Enabled;
            btnXoa.Enabled = !ban && btnXoa.Enabled;
            if (!ban) CapNhatNut();
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Quản lý kinh doanh. Vai trò khác thì khóa toàn bộ trang; trả về false nếu không được phép.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaQuanLyKinhDoanh) return true;

            pnlNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            btnThem.Enabled = false;
            btnLamMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuMaSp)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaSp;
            if (!giu.HasValue) giu = LayMaSpDangChon();

            try
            {
                DataTable dtSp = null;
                DataTable dtNhom = null;
                await Task.Run(() =>
                {
                    dtSp = bus.LayDanhSach();
                    dtNhom = bus.LayNhom();
                });
                if (IsDisposed) return;

                NapNhomLoc(dtNhom);
                dsSanPham = dtSp;
                ApDungBoLoc(giu);

                int soDangBan = 0;
                foreach (DataRow r in dsSanPham.Rows)
                {
                    if (Chuoi(r, "TRANGTHAI") == SanPhamBUS.DangBan) soDangBan++;
                }
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = dsSanPham.Rows.Count + " sản phẩm (" + soDangBan + " đang bán)  ·  cập nhật lúc "
                                + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLySanPham] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được dữ liệu: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed) btnLamMoi.Enabled = true;
            }
        }

        /// <summary>Nạp lại ô lọc nhóm (giữ nhóm đang lọc nếu còn tồn tại).</summary>
        private void NapNhomLoc(DataTable dtNhom)
        {
            MucNhom dangLoc = cboNhomLoc.SelectedItem as MucNhom;
            int maGiu = dangLoc == null ? 0 : dangLoc.Ma;

            dangNap = true;
            try
            {
                cboNhomLoc.Items.Clear();
                cboNhomLoc.Items.Add(new MucNhom(0, TatCaNhom));
                int vt = 0;

                if (dtNhom != null)
                {
                    foreach (DataRow r in dtNhom.Rows)
                    {
                        int ma = Convert.ToInt32(r["MANHOM"]);
                        bool ngung = Chuoi(r, "TRANGTHAI") == NhomGiaiPhapBUS.Ngung;
                        string chu = Chuoi(r, "TENGIAIPHAP") + (ngung ? " (ngừng)" : string.Empty);
                        int i = cboNhomLoc.Items.Add(new MucNhom(ma, chu));
                        if (ma == maGiu) vt = i;
                    }
                }
                cboNhomLoc.SelectedIndex = vt;
            }
            finally
            {
                dangNap = false;
            }
        }

        private void ApDungBoLoc(int? giuMaSp)
        {
            if (dsSanPham == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());

            MucNhom nhomLoc = cboNhomLoc.SelectedItem as MucNhom;
            int maNhomLoc = nhomLoc == null ? 0 : nhomLoc.Ma;                   // 0 = tất cả

            int iLoai = cboLoaiLoc.SelectedIndex;                               // 0 hoặc -1 = tất cả
            string loaiLoc = iLoai >= 1 && iLoai <= MaLoai.Length ? MaLoai[iLoai - 1] : null;

            int iTt = cboTrangThaiLoc.SelectedIndex;                            // 0 hoặc -1 = tất cả, 1 = đang bán, 2 = ngừng bán
            string ttLoc = iTt == 1 ? SanPhamBUS.DangBan : (iTt == 2 ? SanPhamBUS.NgungBan : null);

            dangNap = true;
            dgvSanPham.SuspendLayout();
            try
            {
                dgvSanPham.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsSanPham.Rows)
                {
                    if (maNhomLoc != 0 && So(r, "MANHOM") != maNhomLoc) continue;
                    if (loaiLoc != null && Chuoi(r, "LOAISP") != loaiLoc) continue;
                    if (ttLoc != null && Chuoi(r, "TRANGTHAI") != ttLoc) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    bool ngung = Chuoi(r, "TRANGTHAI") == SanPhamBUS.NgungBan;
                    int i = dgvSanPham.Rows.Add(
                        Chuoi(r, "MASPNOIBO"),
                        Chuoi(r, "TENSP"),
                        Chuoi(r, "TEN_NHOM"),
                        SanPhamBUS.TenLoai(Chuoi(r, "LOAISP")),
                        DinhDangTien(Dec(r, "DONGIAMACDINH")),
                        ngung ? "Ngừng bán" : "Đang bán");

                    DataGridViewRow hang = dgvSanPham.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENSP");
                    hang.Cells[2].ToolTipText = Chuoi(r, "TEN_NHOM");
                    hang.Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[5].Style.ForeColor = ngung ? Slate : EmeraldDam;
                    if (ngung) hang.Cells[1].Style.ForeColor = Slate;

                    if (giuMaSp.HasValue && Convert.ToInt32(r["MASP"]) == giuMaSp.Value) hangGiu = i;
                    soHien++;
                }

                dgvSanPham.ClearSelection();
                if (dgvSanPham.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvSanPham.Rows[idx].Selected = true;
                    dgvSanPham.CurrentCell = dgvSanPham.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvSanPham.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsSanPham.Rows.Count + " sản phẩm";
            }
            finally
            {
                dgvSanPham.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "MASPNOIBO", "TENSP", "TEN_NHOM", "MA_NHOM", "DONVITINH", "MOTA" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT SẢN PHẨM
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsSanPham != null && dsSanPham.Rows.Count == 0
                    ? "Chưa có sản phẩm nào. Bấm “Thêm sản phẩm” để tạo sản phẩm đầu tiên."
                    : TextChuaChon;
                return;
            }

            bool ngung = Chuoi(r, "TRANGTHAI") == SanPhamBUS.NgungBan;
            int soGoi = So(r, "SO_GOI");
            int soBaoGia = So(r, "SO_BAOGIA");
            int soDongDh = So(r, "SO_DONG_DH");
            int soCoHoi = So(r, "SO_COHOI");

            lblTenSp.Text = Chuoi(r, "TENSP");
            lblTrangThai.Text = ngung ? "Ngừng bán" : "Đang bán";
            lblTrangThai.ForeColor = ngung ? Slate : EmeraldDam;

            lblMa.Text = Chuoi(r, "MASPNOIBO");
            lblNhom.Text = Chuoi(r, "TEN_NHOM") + (Chuoi(r, "TT_NHOM") == NhomGiaiPhapBUS.Ngung ? " (ngừng kinh doanh)" : string.Empty);
            lblLoai.Text = SanPhamBUS.TenLoai(Chuoi(r, "LOAISP"));
            lblDonVi.Text = Chuoi(r, "DONVITINH").Length == 0 ? "—" : Chuoi(r, "DONVITINH");
            lblDonGia.Text = DinhDangTien(Dec(r, "DONGIAMACDINH")) + " đ";
            lblThue.Text = Dec(r, "THUESUAT").ToString("0.##", ViVn) + "%";
            lblGoiGia.Text = soGoi == 0 ? "Chưa có gói giá" : soGoi + " gói giá";
            lblBaoGia.Text = MoTaGiaoDich(soCoHoi, soBaoGia, soDongDh);
            lblNgayTao.Text = r["NGAYTAO"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy");
            txtMoTa.Text = Chuoi(r, "MOTA");

            bool nhomNgung = Chuoi(r, "TT_NHOM") == NhomGiaiPhapBUS.Ngung;
            if (ngung && nhomNgung)
                lblLuuY.Text = "Nhóm giải pháp đã ngừng kinh doanh nên chưa bán lại được. Hãy kinh doanh lại nhóm hoặc sửa sản phẩm sang nhóm khác.";
            else if (CoTheXoa(r))
                lblLuuY.Text = "Sản phẩm chưa có gói giá, cơ hội, báo giá hay đơn hàng nào nên có thể xóa.";
            else
                lblLuuY.Text = "Sản phẩm đã phát sinh gói giá hoặc giao dịch nên không xóa được. Khi không còn bán, hãy chuyển sang ngừng bán.";

            btnNgung.Text = ngung ? "Bán lại" : "Ngừng bán";
            btnNgung.ForeColor = ngung ? EmeraldDam : Amber;

            CapNhatNut();
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            btnSua.Enabled = co;
            btnXoa.Enabled = co && CoTheXoa(r);

            // Bán lại cần nhóm đang kinh doanh; ngừng bán thì luôn được
            bool ngung = co && Chuoi(r, "TRANGTHAI") == SanPhamBUS.NgungBan;
            bool nhomNgung = co && Chuoi(r, "TT_NHOM") == NhomGiaiPhapBUS.Ngung;
            btnNgung.Enabled = co && !(ngung && nhomNgung);
        }

        private static bool CoTheXoa(DataRow r)
        {
            return So(r, "SO_GOI") + So(r, "SO_BAOGIA") + So(r, "SO_DONG_DH") + So(r, "SO_COHOI") == 0;
        }

        private static string MoTaGiaoDich(int soCoHoi, int soBaoGia, int soDongDh)
        {
            if (soCoHoi + soBaoGia + soDongDh == 0) return "Chưa có giao dịch nào";

            StringBuilder sb = new StringBuilder();
            if (soCoHoi > 0) sb.Append(soCoHoi).Append(" cơ hội");
            if (soBaoGia > 0)
            {
                if (sb.Length > 0) sb.Append(" · ");
                sb.Append(soBaoGia).Append(" báo giá");
            }
            if (soDongDh > 0)
            {
                if (sb.Length > 0) sb.Append(" · ");
                sb.Append(soDongDh).Append(" dòng đơn hàng");
            }
            return sb.ToString();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvSanPham.SelectedRows.Count == 0) return null;
            return dgvSanPham.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaSpDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MASP"]);
        }

        private static string DinhDangTien(decimal v)
        {
            return v.ToString("N0", ViVn);
        }

        /// <summary>Giá trị số nguyên của một cột; 0 nếu NULL hoặc cột không có.</summary>
        private static int So(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return 0;
            object v = r[cot];
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        /// <summary>Giá trị số thập phân của một cột; 0 nếu NULL hoặc cột không có.</summary>
        private static decimal Dec(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return 0m;
            object v = r[cot];
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        /// <summary>Bỏ dấu tiếng Việt + chữ thường, để tìm kiếm không phân biệt dấu.</summary>
        private static string Bo(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string d = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().ToLowerInvariant().Replace('đ', 'd');
        }

        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
