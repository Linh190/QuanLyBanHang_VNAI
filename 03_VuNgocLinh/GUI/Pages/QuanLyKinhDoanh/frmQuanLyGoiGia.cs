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
    /// frmQuanLyGoiGia (UC30 quản lý gói giá và hạn mức giảm giá): Quản lý kinh doanh xem, tìm kiếm, lọc,
    /// thêm, sửa, ngừng áp dụng (hoặc áp dụng lại) và xóa gói giá của sản phẩm.
    ///   Mỗi gói thuộc một sản phẩm; tiêu chí áp dụng gồm số học sinh, số giáo viên tối đa (phần mềm giải pháp),
    ///   thời hạn (tháng) và số Credit (gói Credit AI); để trống là không giới hạn.
    ///   Gói đang áp dụng phải thuộc sản phẩm đang bán; áp dụng lại gói cần sản phẩm đang bán.
    ///   Chỉ xóa được gói chưa có trong báo giá hay đơn hàng nào; gói đã dùng chuyển sang ngừng áp dụng.
    ///   Đổi đơn giá hoặc hạn mức giảm giá chỉ áp dụng cho báo giá lập sau.
    /// Chỉ vai trò Quản lý kinh doanh dùng được trang này. Quy tắc nghiệp vụ do GoiGiaBUS / GoiGiaDAL quyết định.
    ///
    /// Giao diện nằm trong frmQuanLyGoiGia.Designer.cs (mở frmQuanLyGoiGia.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Thêm gói giá / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc sản phẩm / loại / trạng thái, số kết quả
    ///   dgvGoiGia | pnlChiTiet (thông tin chi tiết, nút Sửa / Ngừng áp dụng (Áp dụng lại) / Xóa)
    /// Thêm / sửa gói giá: FrmThemSuaGoiGia.
    /// </summary>
    public partial class FrmQuanLyGoiGia : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);
        private static readonly CultureInfo ViVn = new CultureInfo("vi-VN");

        /// <summary>Thứ tự khớp với các mục của cboLoaiLoc (mục 0 = tất cả loại).</summary>
        private static readonly string[] MaLoai = { SanPhamBUS.LoaiGiaiPhap, SanPhamBUS.LoaiCreditAi, SanPhamBUS.LoaiDichVu };

        private const string TextChuaChon = "Chọn một gói giá trong danh sách để xem chi tiết và thao tác.";
        private const string TatCaSanPham = "Tất cả sản phẩm";

        private readonly GoiGiaBUS bus = new GoiGiaBUS();

        private DataTable dsGoi;        // toàn bộ gói giá
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Mục của ô lọc sản phẩm: mã sản phẩm (0 = tất cả) + chữ hiển thị.</summary>
        private sealed class MucSanPham
        {
            public readonly int Ma;
            private readonly string ten;

            public MucSanPham(int ma, string ten)
            {
                Ma = ma;
                this.ten = ten;
            }

            public override string ToString()
            {
                return ten;
            }
        }

        public FrmQuanLyGoiGia()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyGoiGia_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboSanPhamLoc.Items.Clear();
            cboSanPhamLoc.Items.Add(new MucSanPham(0, TatCaSanPham));
            cboSanPhamLoc.SelectedIndex = 0;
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
            if (dangNap || dsGoi == null) return;
            ApDungBoLoc(LayMaGoiDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsGoi == null) return;
            ApDungBoLoc(LayMaGoiDangChon());
        }

        private void dgvGoiGia_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvGoiGia_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (btnSua.Enabled) btnSua_Click(sender, EventArgs.Empty);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaGoiGia f = new FrmThemSuaGoiGia(null))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để gói vừa thêm chắc chắn hiện trong danh sách
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                if (cboSanPhamLoc.Items.Count > 0) cboSanPhamLoc.SelectedIndex = 0;
                cboLoaiLoc.SelectedIndex = 0;
                cboTrangThaiLoc.SelectedIndex = 0;
                dangNap = false;

                TaiDuLieu(f.MaGoiMoi);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaGoiGia f = new FrmThemSuaGoiGia(r))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                TaiDuLieu(f.MaGoiMoi);
            }
        }

        private void btnNgung_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            bool dangApDung = Chuoi(r, "TRANGTHAI") == GoiGiaBUS.ApDung;
            int maGoi = Convert.ToInt32(r["MAGOIGIA"]);
            string ten = Chuoi(r, "TENGOI");

            string hoi;
            if (dangApDung)
            {
                hoi = "Ngừng áp dụng gói giá “" + ten + "”?\n\nGói sẽ không còn dùng để lập báo giá mới. "
                      + "Báo giá và đơn hàng đã lập vẫn giữ nguyên.";
            }
            else
            {
                hoi = "Áp dụng lại gói giá “" + ten + "”?\n\nGói sẽ xuất hiện lại khi nhân viên kinh doanh lập báo giá.";
            }
            if (MessageBox.Show(hoi, dangApDung ? "Xác nhận ngừng áp dụng" : "Xác nhận áp dụng lại",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ThucHien(() => bus.DoiTrangThai(maGoi, dangApDung), maGoi);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maGoi = Convert.ToInt32(r["MAGOIGIA"]);
            string hoi = "Xóa gói giá “" + Chuoi(r, "TENGOI") + "”?\n\nThao tác này không thể hoàn tác.";
            if (MessageBox.Show(hoi, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
                return;

            ThucHien(() => bus.XoaGoiGia(maGoi), null);
        }

        /// <summary>Chạy một thao tác của BUS (trả về chuỗi lỗi hoặc null); thành công thì tải lại danh sách và giữ chọn gói giuMa.</summary>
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
        private async void TaiDuLieu(int? giuMaGoi)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaGoi;
            if (!giu.HasValue) giu = LayMaGoiDangChon();

            try
            {
                DataTable dtGoi = null;
                DataTable dtSp = null;
                await Task.Run(() =>
                {
                    dtGoi = bus.LayDanhSach();
                    dtSp = bus.LaySanPham();
                });
                if (IsDisposed) return;

                NapSanPhamLoc(dtSp);
                dsGoi = dtGoi;
                ApDungBoLoc(giu);

                int soApDung = 0;
                foreach (DataRow r in dsGoi.Rows)
                {
                    if (Chuoi(r, "TRANGTHAI") == GoiGiaBUS.ApDung) soApDung++;
                }
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = dsGoi.Rows.Count + " gói giá (" + soApDung + " đang áp dụng)  ·  cập nhật lúc "
                                + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyGoiGia] " + ex);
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

        /// <summary>Nạp lại ô lọc sản phẩm (giữ sản phẩm đang lọc nếu còn tồn tại).</summary>
        private void NapSanPhamLoc(DataTable dtSp)
        {
            MucSanPham dangLoc = cboSanPhamLoc.SelectedItem as MucSanPham;
            int maGiu = dangLoc == null ? 0 : dangLoc.Ma;

            dangNap = true;
            try
            {
                cboSanPhamLoc.Items.Clear();
                cboSanPhamLoc.Items.Add(new MucSanPham(0, TatCaSanPham));
                int vt = 0;

                if (dtSp != null)
                {
                    foreach (DataRow r in dtSp.Rows)
                    {
                        int ma = Convert.ToInt32(r["MASP"]);
                        bool ngung = Chuoi(r, "TRANGTHAI") != SanPhamBUS.DangBan;
                        string chu = Chuoi(r, "TENSP") + "  (" + Chuoi(r, "MASPNOIBO") + ")" + (ngung ? " (ngừng bán)" : string.Empty);
                        int i = cboSanPhamLoc.Items.Add(new MucSanPham(ma, chu));
                        if (ma == maGiu) vt = i;
                    }
                }
                cboSanPhamLoc.SelectedIndex = vt;
            }
            finally
            {
                dangNap = false;
            }
        }

        private void ApDungBoLoc(int? giuMaGoi)
        {
            if (dsGoi == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());

            MucSanPham spLoc = cboSanPhamLoc.SelectedItem as MucSanPham;
            int maSpLoc = spLoc == null ? 0 : spLoc.Ma;                         // 0 = tất cả

            int iLoai = cboLoaiLoc.SelectedIndex;                               // 0 hoặc -1 = tất cả
            string loaiLoc = iLoai >= 1 && iLoai <= MaLoai.Length ? MaLoai[iLoai - 1] : null;

            int iTt = cboTrangThaiLoc.SelectedIndex;                            // 0 hoặc -1 = tất cả, 1 = đang áp dụng, 2 = ngừng áp dụng
            string ttLoc = iTt == 1 ? GoiGiaBUS.ApDung : (iTt == 2 ? GoiGiaBUS.Ngung : null);

            dangNap = true;
            dgvGoiGia.SuspendLayout();
            try
            {
                dgvGoiGia.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsGoi.Rows)
                {
                    if (maSpLoc != 0 && So(r, "MASP") != maSpLoc) continue;
                    if (loaiLoc != null && Chuoi(r, "LOAISP") != loaiLoc) continue;
                    if (ttLoc != null && Chuoi(r, "TRANGTHAI") != ttLoc) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    bool ngung = Chuoi(r, "TRANGTHAI") == GoiGiaBUS.Ngung;
                    string tieuChi = MoTaTieuChi(r);
                    int i = dgvGoiGia.Rows.Add(
                        Chuoi(r, "TENSP"),
                        Chuoi(r, "TENGOI"),
                        tieuChi,
                        DinhDangTien(Dec(r, "DONGIA")),
                        DinhDangPhanTram(Dec(r, "HANMUCGIAMGIA")),
                        ngung ? "Ngừng áp dụng" : "Đang áp dụng");

                    DataGridViewRow hang = dgvGoiGia.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENSP") + " (" + Chuoi(r, "MASPNOIBO") + ")";
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENGOI");
                    hang.Cells[2].ToolTipText = tieuChi;
                    hang.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[5].Style.ForeColor = ngung ? Slate : EmeraldDam;
                    if (ngung) hang.Cells[1].Style.ForeColor = Slate;

                    if (giuMaGoi.HasValue && Convert.ToInt32(r["MAGOIGIA"]) == giuMaGoi.Value) hangGiu = i;
                    soHien++;
                }

                dgvGoiGia.ClearSelection();
                if (dgvGoiGia.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvGoiGia.Rows[idx].Selected = true;
                    dgvGoiGia.CurrentCell = dgvGoiGia.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvGoiGia.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsGoi.Rows.Count + " gói giá";
            }
            finally
            {
                dgvGoiGia.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "MASPNOIBO", "TENSP", "TENGOI", "TEN_NHOM" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT GÓI GIÁ
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsGoi != null && dsGoi.Rows.Count == 0
                    ? "Chưa có gói giá nào. Bấm “Thêm gói giá” để tạo gói giá đầu tiên."
                    : TextChuaChon;
                return;
            }

            bool ngung = Chuoi(r, "TRANGTHAI") == GoiGiaBUS.Ngung;
            bool spNgung = Chuoi(r, "TT_SP") != SanPhamBUS.DangBan;
            string loai = Chuoi(r, "LOAISP");
            int soBaoGia = So(r, "SO_BAOGIA");
            int soDongDh = So(r, "SO_DONG_DH");

            lblTenGoi.Text = Chuoi(r, "TENGOI");
            lblTrangThai.Text = ngung ? "Ngừng áp dụng" : "Đang áp dụng";
            lblTrangThai.ForeColor = ngung ? Slate : EmeraldDam;

            lblSanPham.Text = Chuoi(r, "TENSP") + " (" + Chuoi(r, "MASPNOIBO") + ")" + (spNgung ? " – ngừng bán" : string.Empty);
            lblNhom.Text = Chuoi(r, "TEN_NHOM");
            lblLoai.Text = SanPhamBUS.TenLoai(loai);
            lblHocSinh.Text = SoHoacKhac(r, "SOHOCSINHTOIDA", loai == SanPhamBUS.LoaiGiaiPhap ? "Không giới hạn" : "Không áp dụng");
            lblGiaoVien.Text = SoHoacKhac(r, "SOGIAOVIENTOIDA", loai == SanPhamBUS.LoaiGiaiPhap ? "Không giới hạn" : "Không áp dụng");
            lblThoiHan.Text = r["THOIHANTHANG"] == DBNull.Value ? "Không giới hạn" : So(r, "THOIHANTHANG").ToString("N0", ViVn) + " tháng";
            lblCredit.Text = SoHoacKhac(r, "SOCREDIT", "Không áp dụng");
            lblDonGia.Text = DinhDangTien(Dec(r, "DONGIA")) + " đ";
            lblHanMuc.Text = DinhDangPhanTram(Dec(r, "HANMUCGIAMGIA"));
            lblGiaoDich.Text = MoTaSuDung(soBaoGia, soDongDh);

            if (ngung && spNgung)
                lblLuuY.Text = "Sản phẩm của gói đã ngừng bán nên chưa áp dụng lại được. Hãy bán lại sản phẩm ở trang Sản phẩm.";
            else if (CoTheXoa(r))
                lblLuuY.Text = "Gói chưa có trong báo giá hay đơn hàng nào nên có thể xóa. Đổi đơn giá chỉ áp dụng cho báo giá lập sau.";
            else
                lblLuuY.Text = "Gói đã có trong báo giá hoặc đơn hàng nên không xóa được. Khi không còn dùng, hãy chuyển sang ngừng áp dụng.";

            btnNgung.Text = ngung ? "Áp dụng lại" : "Ngừng áp dụng";
            btnNgung.ForeColor = ngung ? EmeraldDam : Amber;

            CapNhatNut();
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            btnSua.Enabled = co;
            btnXoa.Enabled = co && CoTheXoa(r);

            // Áp dụng lại cần sản phẩm đang bán; ngừng áp dụng thì luôn được
            bool ngung = co && Chuoi(r, "TRANGTHAI") == GoiGiaBUS.Ngung;
            bool spNgung = co && Chuoi(r, "TT_SP") != SanPhamBUS.DangBan;
            btnNgung.Enabled = co && !(ngung && spNgung);
        }

        private static bool CoTheXoa(DataRow r)
        {
            return So(r, "SO_BAOGIA") + So(r, "SO_DONG_DH") == 0;
        }

        private static string MoTaSuDung(int soBaoGia, int soDongDh)
        {
            if (soBaoGia + soDongDh == 0) return "Chưa có báo giá hay đơn hàng nào";

            StringBuilder sb = new StringBuilder();
            if (soBaoGia > 0) sb.Append(soBaoGia).Append(" báo giá");
            if (soDongDh > 0)
            {
                if (sb.Length > 0) sb.Append(" · ");
                sb.Append(soDongDh).Append(" dòng đơn hàng");
            }
            return sb.ToString();
        }

        /// <summary>Tiêu chí áp dụng gọn cho lưới: học sinh, giáo viên, Credit, thời hạn (để trống = không giới hạn).</summary>
        private static string MoTaTieuChi(DataRow r)
        {
            StringBuilder sb = new StringBuilder();
            if (r["SOHOCSINHTOIDA"] != DBNull.Value) Them(sb, "≤ " + So(r, "SOHOCSINHTOIDA").ToString("N0", ViVn) + " học sinh");
            if (r["SOGIAOVIENTOIDA"] != DBNull.Value) Them(sb, "≤ " + So(r, "SOGIAOVIENTOIDA").ToString("N0", ViVn) + " giáo viên");
            if (r["SOCREDIT"] != DBNull.Value) Them(sb, So(r, "SOCREDIT").ToString("N0", ViVn) + " Credit");
            if (r["THOIHANTHANG"] != DBNull.Value) Them(sb, So(r, "THOIHANTHANG").ToString("N0", ViVn) + " tháng");
            return sb.Length == 0 ? "Không giới hạn" : sb.ToString();
        }

        private static void Them(StringBuilder sb, string phan)
        {
            if (sb.Length > 0) sb.Append(" · ");
            sb.Append(phan);
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvGoiGia.SelectedRows.Count == 0) return null;
            return dgvGoiGia.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaGoiDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MAGOIGIA"]);
        }

        private static string DinhDangTien(decimal v)
        {
            return v.ToString("N0", ViVn);
        }

        private static string DinhDangPhanTram(decimal v)
        {
            return v.ToString("0.##", ViVn) + "%";
        }

        /// <summary>Số nguyên của cột dạng chữ có định dạng nghìn; nếu NULL thì trả về chữ thay thế.</summary>
        private static string SoHoacKhac(DataRow r, string cot, string khiTrong)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return khiTrong;
            return So(r, cot).ToString("N0", ViVn);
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
