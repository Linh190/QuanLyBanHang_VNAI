using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// Hộp thoại lập báo giá mới, sửa báo giá nháp hoặc lập báo giá mới từ một báo giá cũ (UC59, UC60).
    ///   FrmThemSuaBaoGia(null, false)  : lập mới.
    ///   FrmThemSuaBaoGia(dto, true)    : sửa báo giá nháp (cơ hội không đổi được).
    ///   FrmThemSuaBaoGia(dto, false)   : lập báo giá mới từ bản cũ (sao chép dòng sản phẩm, lấy lại đơn giá theo bảng giá hiện hành).
    /// Đơn giá lấy từ gói giá (hoặc giá mặc định của sản phẩm) và không sửa tay. Dòng không có gói giá không được giảm giá.
    /// Giảm giá vượt hạn mức gói giá vẫn lưu được, chỉ cảnh báo: Quản lý kinh doanh xem xét và ghi lý do khi duyệt.
    /// Hộp thoại tự lưu qua BaoGiaBUS; lưu xong đóng với DialogResult.OK và MaBGDaLuu là báo giá vừa lưu.
    /// Giao diện nằm trong FrmThemSuaBaoGia.Designer.cs.
    /// </summary>
    public partial class FrmThemSuaBaoGia : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string KhongDungGoi = "(Không dùng gói giá)";

        private sealed class MucChon
        {
            public int? Ma;
            public string Ten;
            public DataRow Hang;

            public override string ToString()
            {
                return Ten;
            }
        }

        private readonly BaoGiaBUS bus = new BaoGiaBUS();
        private readonly BaoGiaDTO goc;
        private readonly bool cheDoSua;
        private readonly List<ChiTietBaoGiaDTO> dong = new List<ChiTietBaoGiaDTO>();

        private DataTable dtSanPham;
        private DataTable dtGoiGia;
        private bool dangNap;
        private string ghiChuKhoiTao = string.Empty;

        // Giá trị của dòng đang nhập (lấy từ bảng giá, hoặc giữ nguyên của dòng cũ khi đưa lên sửa)
        private decimal donGiaHienTai;
        private decimal thueHienTai;
        private decimal? hanMucHienTai;
        private decimal? donGiaGiu;
        private decimal? thueGiu;
        private decimal? hanMucGiu;

        /// <summary>Mã báo giá vừa lưu (hợp lệ khi DialogResult = OK).</summary>
        public int MaBGDaLuu { get; private set; }

        public FrmThemSuaBaoGia() : this(null, false)
        {
        }

        public FrmThemSuaBaoGia(BaoGiaDTO goc, bool sua)
        {
            InitializeComponent();
            this.goc = goc;
            this.cheDoSua = sua && goc != null && goc.MaBG > 0;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaBaoGia_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (cheDoSua)
            {
                Text = "Sửa báo giá nháp";
                lblTieuDe.Text = "Sửa báo giá nháp " + goc.SoBG;
                lblPhuDe.Text = "Cơ hội của báo giá không đổi được; muốn đổi cơ hội hãy lập báo giá mới.";
            }
            else if (goc != null)
            {
                Text = "Lập báo giá mới từ bản cũ";
                lblTieuDe.Text = "Lập báo giá mới từ " + goc.SoBG;
                lblPhuDe.Text = "Các dòng sản phẩm được sao chép và lấy lại đơn giá theo bảng giá hiện hành. Báo giá cũ được giữ nguyên.";
            }
            else
            {
                Text = "Lập báo giá";
                lblTieuDe.Text = "Lập báo giá";
                lblPhuDe.Text = "Báo giá được lưu ở trạng thái nháp, gửi duyệt khi đã sẵn sàng.";
            }

            dangNap = true;
            try
            {
                DataTable dtCoHoi = bus.LayCoHoiDeLap(cheDoSua ? (int?)goc.MaCH : null);
                dtSanPham = bus.LaySanPham();
                dtGoiGia = bus.LayGoiGia();

                NapCoHoi(dtCoHoi);
                NapSanPham();
            }
            catch (Exception ex)
            {
                dangNap = false;
                lblLoi.Text = "Không tải được dữ liệu: " + Ngan(ex);
                KhoaNhap();
                return;
            }

            if (cheDoSua)
            {
                dtpNgayLap.Value = goc.NgayBaoGia;
                dtpHetHan.Value = goc.NgayHetHan;
            }
            else
            {
                dtpNgayLap.Value = DateTime.Today;
                dtpHetHan.Value = DateTime.Today.AddDays(BaoGiaBUS.HieuLucMacDinhNgay);
            }
            txtGhiChu.Text = goc != null ? (goc.GhiChu ?? string.Empty) : string.Empty;
            dangNap = false;

            NapDongTuBaoGiaGoc();
            ResetNhapDong();
            RefreshGrid();

            if (cboCoHoi.Items.Count == 0)
            {
                lblLoi.Text = "Bạn chưa có cơ hội đang mở nào để lập báo giá. Hãy liên hệ Quản lý kinh doanh để được phân công cơ hội.";
                KhoaNhap();
            }
        }

        private void NapCoHoi(DataTable dt)
        {
            cboCoHoi.Items.Clear();
            int chon = -1;
            foreach (DataRow r in dt.Rows)
            {
                MucChon m = new MucChon();
                m.Ma = Convert.ToInt32(r["MACH"]);
                m.Ten = Convert.ToString(r["TENDONVI"]) + "  —  " + Convert.ToString(r["TENCOHOI"]);
                int i = cboCoHoi.Items.Add(m);
                if (goc != null && m.Ma.Value == goc.MaCH) chon = i;
            }

            if (chon < 0 && goc == null && cboCoHoi.Items.Count == 1) chon = 0;
            cboCoHoi.SelectedIndex = chon;
            cboCoHoi.Enabled = !cheDoSua;

            if (goc != null && !cheDoSua && chon < 0 && cboCoHoi.Items.Count > 0)
                ghiChuKhoiTao = "Cơ hội của báo giá cũ không còn mở: hãy chọn cơ hội khác.";
        }

        private void NapSanPham()
        {
            cboSanPham.Items.Clear();
            foreach (DataRow r in dtSanPham.Rows)
            {
                MucChon m = new MucChon();
                m.Ma = Convert.ToInt32(r["MASP"]);
                m.Ten = Convert.ToString(r["TENSP"]);
                m.Hang = r;
                cboSanPham.Items.Add(m);
            }
            cboSanPham.SelectedIndex = -1;
        }

        /// <summary>Nạp các dòng sản phẩm từ báo giá gốc (sửa nháp: giữ nguyên; sao chép: lấy lại giá hiện hành).</summary>
        private void NapDongTuBaoGiaGoc()
        {
            if (goc == null) return;

            int boQua = 0;
            bool doiGia = false;
            foreach (ChiTietBaoGiaDTO d in goc.ChiTiet)
            {
                ChiTietBaoGiaDTO c = d.Sao();
                if (!cheDoSua)
                {
                    DataRow sp = TimSanPham(c.MaSP);
                    DataRow goi = c.MaGoiGia.HasValue ? TimGoi(c.MaGoiGia.Value) : null;
                    if (sp == null || (c.MaGoiGia.HasValue && goi == null))
                    {
                        boQua++;
                        continue;
                    }

                    decimal gia = goi != null ? Dec(goi, "DONGIA") : Dec(sp, "DONGIAMACDINH");
                    if (gia != c.DonGia) doiGia = true;
                    c.DonGia = gia;
                    c.ThueSuat = Dec(sp, "THUESUAT");
                    c.HanMucGiam = goi != null ? DecNull(goi, "HANMUCGIAMGIA") : null;
                }
                dong.Add(c);
            }

            if (!cheDoSua)
            {
                string s = ghiChuKhoiTao;
                if (boQua > 0)
                    s += (s.Length > 0 ? "  " : string.Empty) + "Đã bỏ " + boQua + " dòng vì sản phẩm hoặc gói giá đã ngừng.";
                if (doiGia)
                    s += (s.Length > 0 ? "  " : string.Empty) + "Đơn giá đã được cập nhật theo bảng giá hiện hành.";
                ghiChuKhoiTao = s;
            }
        }

        private void KhoaNhap()
        {
            btnLuuNhap.Enabled = false;
            btnLuuGuiDuyet.Enabled = false;
            btnThemDong.Enabled = false;
            btnXoaDong.Enabled = false;
            cboSanPham.Enabled = false;
            cboGoiGia.Enabled = false;
        }

        // ════════════════════════════════════════════════════════════
        //  NHẬP MỘT DÒNG SẢN PHẨM
        // ════════════════════════════════════════════════════════════
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;

            donGiaGiu = null;
            thueGiu = null;
            hanMucGiu = null;
            NapGoiGia(true);
            CapNhatDonGia();
        }

        private void cboGoiGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;

            donGiaGiu = null;
            thueGiu = null;
            hanMucGiu = null;
            CapNhatDonGia();
        }

        /// <summary>Nạp các gói giá đang áp dụng của sản phẩm đang chọn; chọnMacDinh = chọn gói rẻ nhất.</summary>
        private void NapGoiGia(bool chonMacDinh)
        {
            cboGoiGia.Items.Clear();

            MucChon sp = cboSanPham.SelectedItem as MucChon;
            if (sp == null) return;

            MucChon khong = new MucChon();
            khong.Ma = null;
            khong.Ten = KhongDungGoi;
            cboGoiGia.Items.Add(khong);

            foreach (DataRow r in dtGoiGia.Select("MASP = " + sp.Ma.Value, "DONGIA ASC, MAGOIGIA ASC"))
            {
                MucChon m = new MucChon();
                m.Ma = Convert.ToInt32(r["MAGOIGIA"]);
                m.Ten = Convert.ToString(r["TENGOI"]) + "  —  " + Dec(r, "DONGIA").ToString("N0", ViVN) + " đ";
                m.Hang = r;
                cboGoiGia.Items.Add(m);
            }

            cboGoiGia.SelectedIndex = chonMacDinh && cboGoiGia.Items.Count > 1 ? 1 : 0;
        }

        /// <summary>Tính lại đơn giá, thuế suất, hạn mức giảm của dòng đang nhập và bật / tắt ô giảm giá.</summary>
        private void CapNhatDonGia()
        {
            MucChon sp = cboSanPham.SelectedItem as MucChon;
            MucChon g = cboGoiGia.SelectedItem as MucChon;
            if (sp == null)
            {
                txtDonGia.Text = string.Empty;
                lblGoiYDong.Text = "—";
                nudGiam.Value = 0m;
                nudGiam.Enabled = false;
                return;
            }

            bool coGoi = g != null && g.Hang != null;
            if (donGiaGiu.HasValue)
            {
                donGiaHienTai = donGiaGiu.Value;
                thueHienTai = thueGiu.HasValue ? thueGiu.Value : Dec(sp.Hang, "THUESUAT");
                hanMucHienTai = hanMucGiu;
            }
            else if (coGoi)
            {
                donGiaHienTai = Dec(g.Hang, "DONGIA");
                thueHienTai = Dec(sp.Hang, "THUESUAT");
                hanMucHienTai = DecNull(g.Hang, "HANMUCGIAMGIA");
            }
            else
            {
                donGiaHienTai = Dec(sp.Hang, "DONGIAMACDINH");
                thueHienTai = Dec(sp.Hang, "THUESUAT");
                hanMucHienTai = null;
            }

            nudGiam.Enabled = coGoi;
            if (!coGoi) nudGiam.Value = 0m;

            txtDonGia.Text = donGiaHienTai.ToString("N0", ViVN) + " đ";

            string goiY = "Thuế " + thueHienTai.ToString("0.##", ViVN) + "%";
            if (!coGoi) goiY += "  ·  không gắn gói giá nên không giảm giá";
            else if (hanMucHienTai.HasValue) goiY += "  ·  hạn mức giảm " + hanMucHienTai.Value.ToString("0.##", ViVN) + "%";
            lblGoiYDong.Text = goiY;
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucChon sp = cboSanPham.SelectedItem as MucChon;
            if (sp == null)
            {
                lblLoi.Text = "Hãy chọn sản phẩm cần báo giá.";
                return;
            }

            MucChon g = cboGoiGia.SelectedItem as MucChon;
            bool coGoi = g != null && g.Hang != null;
            int? maGoi = coGoi ? g.Ma : null;

            foreach (ChiTietBaoGiaDTO d in dong)
            {
                if (d.MaSP == sp.Ma.Value && d.MaGoiGia == maGoi)
                {
                    lblLoi.Text = "Sản phẩm và gói giá này đã có trong báo giá. Hãy nhấp đúp dòng đó để sửa số lượng.";
                    return;
                }
            }

            string moTa = txtMoTa.Text.Trim();

            ChiTietBaoGiaDTO c = new ChiTietBaoGiaDTO();
            c.MaSP = sp.Ma.Value;
            c.MaGoiGia = maGoi;
            c.MoTa = moTa.Length == 0 ? null : moTa;
            c.SoLuong = nudSoLuong.Value;
            c.DonGia = donGiaHienTai;
            c.TyLeGiam = coGoi ? nudGiam.Value : 0m;
            c.ThueSuat = thueHienTai;
            c.TenSP = sp.Ten;
            c.TenGoi = coGoi ? Str(g.Hang, "TENGOI") : null;
            c.DonViTinh = Str(sp.Hang, "DONVITINH");
            c.HanMucGiam = hanMucHienTai;

            dong.Add(c);
            ResetNhapDong();
            RefreshGrid();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvDong.SelectedRows.Count == 0)
            {
                lblLoi.Text = "Hãy chọn dòng cần xóa trong danh sách.";
                return;
            }

            ChiTietBaoGiaDTO d = dgvDong.SelectedRows[0].Tag as ChiTietBaoGiaDTO;
            if (d == null) return;

            lblLoi.Text = string.Empty;
            dong.Remove(d);
            RefreshGrid();
        }

        /// <summary>Nhấp đúp một dòng: đưa lên khu vực nhập để sửa (dòng được gỡ khỏi danh sách cho đến khi thêm lại).</summary>
        private void dgvDong_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            ChiTietBaoGiaDTO d = dgvDong.Rows[e.RowIndex].Tag as ChiTietBaoGiaDTO;
            if (d == null) return;

            lblLoi.Text = string.Empty;

            int viTriSp = -1;
            for (int i = 0; i < cboSanPham.Items.Count; i++)
            {
                MucChon m = (MucChon)cboSanPham.Items[i];
                if (m.Ma == d.MaSP) { viTriSp = i; break; }
            }
            if (viTriSp < 0)
            {
                lblLoi.Text = "Sản phẩm của dòng này đã ngừng bán nên không sửa lại được. Hãy xóa dòng nếu không còn cần.";
                return;
            }
            if (d.MaGoiGia.HasValue && TimGoi(d.MaGoiGia.Value) == null)
            {
                lblLoi.Text = "Gói giá của dòng này đã ngừng áp dụng nên không sửa lại được. Hãy xóa dòng nếu không còn cần.";
                return;
            }

            dangNap = true;
            try
            {
                cboSanPham.SelectedIndex = viTriSp;
                NapGoiGia(false);

                int viTriGoi = 0;
                if (d.MaGoiGia.HasValue)
                {
                    for (int i = 0; i < cboGoiGia.Items.Count; i++)
                    {
                        MucChon m = (MucChon)cboGoiGia.Items[i];
                        if (m.Ma == d.MaGoiGia) { viTriGoi = i; break; }
                    }
                }
                cboGoiGia.SelectedIndex = viTriGoi;

                nudSoLuong.Value = Math.Min(nudSoLuong.Maximum, Math.Max(nudSoLuong.Minimum, d.SoLuong));
                nudGiam.Value = Math.Min(nudGiam.Maximum, Math.Max(nudGiam.Minimum, d.TyLeGiam));
                txtMoTa.Text = d.MoTa ?? string.Empty;

                donGiaGiu = d.DonGia;
                thueGiu = d.ThueSuat;
                hanMucGiu = d.HanMucGiam;
            }
            finally
            {
                dangNap = false;
            }

            dong.Remove(d);
            RefreshGrid();
            CapNhatDonGia();
        }

        private void ResetNhapDong()
        {
            dangNap = true;
            try
            {
                cboSanPham.SelectedIndex = -1;
                cboGoiGia.Items.Clear();
                nudSoLuong.Value = 1m;
                nudGiam.Value = 0m;
                txtMoTa.Text = string.Empty;
                donGiaGiu = null;
                thueGiu = null;
                hanMucGiu = null;
            }
            finally
            {
                dangNap = false;
            }
            CapNhatDonGia();
        }

        // ════════════════════════════════════════════════════════════
        //  DANH SÁCH DÒNG VÀ TỔNG TIỀN
        // ════════════════════════════════════════════════════════════
        private void RefreshGrid()
        {
            dgvDong.Rows.Clear();
            int soVuot = 0;

            foreach (ChiTietBaoGiaDTO d in dong)
            {
                string ten = d.TenSP + (string.IsNullOrEmpty(d.TenGoi) ? string.Empty : "  ·  " + d.TenGoi);
                int i = dgvDong.Rows.Add(
                    ten,
                    d.SoLuong.ToString("0.##", ViVN),
                    d.DonGia.ToString("N0", ViVN),
                    d.TyLeGiam > 0m ? d.TyLeGiam.ToString("0.##", ViVN) + "%" : "—",
                    d.ThueSuat.ToString("0.##", ViVN) + "%",
                    d.ThanhTien.ToString("N0", ViVN));

                DataGridViewRow hang = dgvDong.Rows[i];
                hang.Tag = d;
                hang.Cells[0].ToolTipText = string.IsNullOrEmpty(d.MoTa) ? ten : ten + "\n" + d.MoTa;
                if (d.VuotHanMuc)
                {
                    soVuot++;
                    hang.Cells[3].Style.ForeColor = RoseDam;
                    hang.Cells[3].ToolTipText = "Vượt hạn mức giảm của gói giá (" + d.HanMucGiam.Value.ToString("0.##", ViVN) + "%)";
                }
            }

            BaoGiaDTO tam = new BaoGiaDTO();
            tam.ChiTiet.AddRange(dong);
            lblTruocGiam.Text = Tien(tam.TongTienTruocGiam);
            lblTienGiam.Text = tam.TienGiam > 0m ? "- " + Tien(tam.TienGiam) : Tien(0m);
            lblTienThue.Text = Tien(tam.TienThue);
            lblTong.Text = Tien(tam.TongThanhToan);

            string canhBao = ghiChuKhoiTao;
            if (soVuot > 0)
            {
                canhBao += (canhBao.Length > 0 ? "  " : string.Empty) + soVuot +
                           " dòng giảm giá vượt hạn mức của gói giá: Quản lý sẽ xem xét và ghi lý do khi duyệt.";
            }
            lblCanhBao.Text = canhBao;
            lblCanhBao.ForeColor = soVuot > 0 ? RoseDam : AmberDam;
        }

        // ════════════════════════════════════════════════════════════
        //  LƯU
        // ════════════════════════════════════════════════════════════
        private void btnLuuNhap_Click(object sender, EventArgs e)
        {
            Luu(false);
        }

        private void btnLuuGuiDuyet_Click(object sender, EventArgs e)
        {
            Luu(true);
        }

        private void Luu(bool guiDuyet)
        {
            lblLoi.Text = string.Empty;

            MucChon ch = cboCoHoi.SelectedItem as MucChon;
            if (ch == null || !ch.Ma.HasValue)
            {
                lblLoi.Text = "Hãy chọn cơ hội kinh doanh của báo giá.";
                return;
            }

            // Đang nhập dở một dòng chưa thêm vào báo giá
            if (cboSanPham.SelectedIndex >= 0)
            {
                DialogResult hoi = MessageBox.Show(this,
                    "Dòng sản phẩm đang nhập chưa được thêm vào báo giá. Lưu báo giá mà không có dòng này?",
                    "Báo giá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (hoi != DialogResult.Yes) return;
            }

            string ghiChu = txtGhiChu.Text.Trim();

            BaoGiaDTO dto = new BaoGiaDTO();
            dto.MaBG = cheDoSua ? goc.MaBG : 0;
            dto.MaCH = ch.Ma.Value;
            dto.NgayBaoGia = dtpNgayLap.Value.Date;
            dto.NgayHetHan = dtpHetHan.Value.Date;
            dto.GhiChu = ghiChu.Length == 0 ? null : ghiChu;
            dto.ChiTiet.AddRange(dong);

            string loi;
            int maBG = 0;
            bool daLuu;

            Cursor = Cursors.WaitCursor;
            try
            {
                if (cheDoSua)
                {
                    loi = bus.Sua(dto, guiDuyet);
                    maBG = goc.MaBG;
                    daLuu = loi == null || loi.StartsWith("Đã lưu", StringComparison.Ordinal);
                }
                else
                {
                    loi = bus.Them(dto, guiDuyet, out maBG);
                    daLuu = maBG > 0;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (!daLuu)
            {
                lblLoi.Text = loi;
                return;
            }

            MaBGDaLuu = maBG;
            if (loi != null)
                MessageBox.Show(this, loi, "Báo giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            DialogResult = DialogResult.OK;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow TimSanPham(int maSP)
        {
            DataRow[] kq = dtSanPham.Select("MASP = " + maSP);
            return kq.Length > 0 ? kq[0] : null;
        }

        private DataRow TimGoi(int maGoi)
        {
            DataRow[] kq = dtGoiGia.Select("MAGOIGIA = " + maGoi);
            return kq.Length > 0 ? kq[0] : null;
        }

        private static decimal Dec(DataRow r, string cot)
        {
            return r[cot] == DBNull.Value ? 0m : Convert.ToDecimal(r[cot]);
        }

        private static decimal? DecNull(DataRow r, string cot)
        {
            return r[cot] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r[cot]);
        }

        private static string Str(DataRow r, string cot)
        {
            return r[cot] == DBNull.Value ? null : Convert.ToString(r[cot]);
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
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
