using System;
using System.Collections.Generic;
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
    /// frmQuanLyCoHoi (chỉ Quản lý kinh doanh): tạo, cập nhật, xem, đóng / mở lại, xóa, tìm kiếm và lọc cơ hội.
    /// Quyền và nghiệp vụ do QuanLyCoHoiBUS quyết định; form chỉ hiển thị và ẩn / hiện nút cho khớp.
    ///
    /// Giao diện nằm trong frmQuanLyCoHoi.Designer.cs (mở frmQuanLyCoHoi.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tổng hợp, nút Tạo cơ hội / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc trạng thái / giai đoạn / nhân viên phụ trách / hạn chốt, số kết quả
    ///   dgvCoHoi | khungChiTiet (chi tiết cơ hội, nút Sửa / Đóng (Mở lại) / Xóa)
    /// Tạo / sửa: FrmThemSuaCoHoi. Đóng cơ hội: FrmDongCoHoi. Nút "Đóng cơ hội" đổi thành "Mở lại cơ hội" khi cơ hội đã đóng.
    /// </summary>
    public partial class FrmQuanLyCoHoi : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Sky = Color.FromArgb(2, 132, 199);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string TextChuaChon = "Chọn một cơ hội trong danh sách để xem chi tiết và thao tác.";
        private const string ChuaCoGiaiDoan = "(Chưa có giai đoạn)";
        private const int LocTatCaTrangThai = 4;

        // Thứ tự khớp với cboTrangThaiLoc: Đang mở | Thành công | Thất bại | Đã đóng | Tất cả trạng thái
        private static readonly string[] MaTrangThaiLoc =
        {
            QuanLyCoHoiBUS.DangMo, QuanLyCoHoiBUS.ThanhCong, QuanLyCoHoiBUS.ThatBai, QuanLyCoHoiBUS.DaDong, null
        };

        private readonly QuanLyCoHoiBUS bus = new QuanLyCoHoiBUS();

        private DataTable dsCoHoi;      // toàn bộ cơ hội
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Các điều kiện lọc đang chọn trên thanh lọc.</summary>
        private sealed class BoLoc
        {
            public string TuKhoa;       // đã bỏ dấu, chữ thường
            public string TrangThai;    // null = tất cả
            public bool LocGiaiDoan;
            public string GiaiDoan;     // rỗng = chưa có giai đoạn
            public bool LocNhanVien;
            public int MaNV;
            public int Han;             // 0 tất cả | 1 quá hạn | 2 trong 7 ngày | 3 trong 30 ngày | 4 chưa đặt hạn
        }

        public FrmQuanLyCoHoi()
        {
            InitializeComponent();
            dgvCoHoi.CellDoubleClick += dgvCoHoi_CellDoubleClick;
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyCoHoi_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;      // mặc định: cơ hội đang mở
            cboGiaiDoanLoc.SelectedIndex = 0;
            cboNhanVienLoc.SelectedIndex = 0;
            cboHanLoc.SelectedIndex = 0;
            dangNap = false;

            if (!CauHinhTheoVaiTro()) return;

            HienThiChiTiet();
            TaiDuLieu(null, false);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu(null, false);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || dsCoHoi == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsCoHoi == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void dgvCoHoi_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvCoHoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (btnSua.Enabled) btnSua_Click(sender, EventArgs.Empty);
        }

        // ── Tạo cơ hội ──
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaCoHoi f = new FrmThemSuaCoHoi(null))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để cơ hội vừa tạo (đang mở) chắc chắn hiện trong danh sách
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                cboTrangThaiLoc.SelectedIndex = 0;
                cboGiaiDoanLoc.SelectedIndex = 0;
                cboNhanVienLoc.SelectedIndex = 0;
                cboHanLoc.SelectedIndex = 0;
                dangNap = false;

                TaiDuLieu(f.MaCoHoi, false);
            }
        }

        // ── Cập nhật cơ hội ──
        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            if (Chuoi(r, "TRANGTHAI") != QuanLyCoHoiBUS.DangMo)
            {
                MessageBox.Show("Cơ hội đã đóng nên không sửa được.\nHãy bấm “Mở lại cơ hội” trước khi chỉnh sửa.",
                    "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maCH = Convert.ToInt32(r["MACH"]);
            using (FrmThemSuaCoHoi f = new FrmThemSuaCoHoi(r))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(maCH, false);
            }
        }

        // ── Đóng cơ hội (đang mở) / Mở lại cơ hội (đã đóng) ──
        private void btnDong_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maCH = Convert.ToInt32(r["MACH"]);
            string ten = Chuoi(r, "TENCOHOI");

            if (Chuoi(r, "TRANGTHAI") == QuanLyCoHoiBUS.DangMo)
            {
                using (FrmDongCoHoi f = new FrmDongCoHoi(maCH, ten))
                {
                    if (f.ShowDialog(this) != DialogResult.OK) return;
                }
                TaiDuLieu(maCH, true);
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Mở lại cơ hội “" + ten + "”?\n\nCơ hội sẽ trở về trạng thái Đang mở và lý do thất bại (nếu có) sẽ bị xóa.",
                "Mở lại cơ hội", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            string loi = ChayVoiConTro(() => bus.MoLaiCoHoi(maCH));
            if (loi != null)
            {
                MessageBox.Show(loi, "Không mở lại được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(maCH, true);
        }

        // ── Xóa cơ hội ──
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maCH = Convert.ToInt32(r["MACH"]);
            string ten = Chuoi(r, "TENCOHOI");
            int soBaoGia = So(r, "SO_BAOGIA");
            int soHoatDong = So(r, "SO_HOATDONG");

            if (soBaoGia > 0 || soHoatDong > 0)
            {
                MessageBox.Show(
                    "Cơ hội này đã có " + soBaoGia + " báo giá và " + soHoatDong +
                    " hoạt động / lịch hẹn nên không xóa được.\n\nHãy dùng “Đóng cơ hội” để vẫn lưu lại lịch sử.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Xóa vĩnh viễn cơ hội “" + ten + "”?\n\nThao tác này không thể hoàn tác.",
                "Xóa cơ hội", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (hoi != DialogResult.Yes) return;

            string loi = ChayVoiConTro(() => bus.XoaCoHoi(maCH));
            if (loi != null)
            {
                MessageBox.Show(loi, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(null, false);
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Quản lý kinh doanh. Vai trò khác thì khóa toàn bộ trang; trả về false.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaQuanLyKinhDoanh) return true;

            tlpNoiDung.Enabled = false;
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

        /// <summary>
        /// Tải lại danh sách và chọn lại cơ hội giuMaCH (mặc định: cơ hội đang chọn).
        /// bamTheoCoHoi = true (sau khi đóng / mở lại): nếu cơ hội không còn khớp bộ lọc thì nới bộ lọc để vẫn thấy nó.
        /// </summary>
        private async void TaiDuLieu(int? giuMaCH, bool bamTheoCoHoi)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaCH.HasValue ? giuMaCH : LayMaDangChon();

            try
            {
                DataTable dt = await Task.Run(() => bus.LayDanhSach());
                if (IsDisposed) return;

                dsCoHoi = dt;
                NapBoLocGiaiDoan();
                NapBoLocNhanVien();
                if (bamTheoCoHoi && giu.HasValue) DamBaoHienThi(giu.Value);
                ApDungBoLoc(giu);

                CapNhatDongTongHop();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyCoHoi] " + ex);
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

        private void CapNhatDongTongHop()
        {
            int dangMo = 0, quaHan = 0;
            decimal tong = 0m;
            foreach (DataRow r in dsCoHoi.Rows)
            {
                if (Chuoi(r, "TRANGTHAI") != QuanLyCoHoiBUS.DangMo) continue;
                dangMo++;
                if (r["GIATRIDUKIEN"] != DBNull.Value) tong += Convert.ToDecimal(r["GIATRIDUKIEN"]);
                if (QuaHan(r)) quaHan++;
            }

            string s = dangMo + " cơ hội đang mở  ·  giá trị dự kiến " + Tien(tong);
            if (quaHan > 0) s += "  ·  " + quaHan + " quá hạn chốt";
            s += "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");

            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = s;
        }

        /// <summary>Danh sách giai đoạn lấy từ chính các cơ hội đang có (giữ lựa chọn cũ nếu còn).</summary>
        private void NapBoLocGiaiDoan()
        {
            string dangChon = cboGiaiDoanLoc.SelectedIndex > 0 ? cboGiaiDoanLoc.Text : null;

            SortedSet<string> ds = new SortedSet<string>(StringComparer.CurrentCultureIgnoreCase);
            bool coTrong = false;
            foreach (DataRow r in dsCoHoi.Rows)
            {
                string gd = Chuoi(r, "GIAIDOAN");
                if (gd.Length == 0) coTrong = true;
                else ds.Add(gd);
            }

            dangNap = true;
            try
            {
                string tatCa = Convert.ToString(cboGiaiDoanLoc.Items.Count > 0 ? cboGiaiDoanLoc.Items[0] : "Tất cả giai đoạn");
                cboGiaiDoanLoc.Items.Clear();
                cboGiaiDoanLoc.Items.Add(tatCa);
                int vt = 0;
                if (coTrong)
                {
                    int i0 = cboGiaiDoanLoc.Items.Add(ChuaCoGiaiDoan);
                    if (dangChon == ChuaCoGiaiDoan) vt = i0;
                }
                foreach (string gd in ds)
                {
                    int i = cboGiaiDoanLoc.Items.Add(gd);
                    if (dangChon != null && string.Equals(gd, dangChon, StringComparison.CurrentCultureIgnoreCase)) vt = i;
                }
                cboGiaiDoanLoc.SelectedIndex = vt;
            }
            finally
            {
                dangNap = false;
            }
        }

        /// <summary>Danh sách nhân viên phụ trách lấy từ chính các cơ hội đang có (giữ lựa chọn cũ nếu còn).</summary>
        private void NapBoLocNhanVien()
        {
            MucChonKH dangChon = cboNhanVienLoc.SelectedItem as MucChonKH;
            int maDangChon = dangChon == null ? -1 : dangChon.Ma;

            SortedDictionary<string, int> ds = new SortedDictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            foreach (DataRow r in dsCoHoi.Rows)
            {
                string ten = Chuoi(r, "TEN_NV");
                if (ten.Length > 0 && !ds.ContainsKey(ten)) ds.Add(ten, Convert.ToInt32(r["MANV"]));
            }

            dangNap = true;
            try
            {
                string tatCa = Convert.ToString(cboNhanVienLoc.Items.Count > 0 ? cboNhanVienLoc.Items[0] : "Tất cả nhân viên");
                cboNhanVienLoc.Items.Clear();
                cboNhanVienLoc.Items.Add(tatCa);
                int vt = 0;
                foreach (KeyValuePair<string, int> kv in ds)
                {
                    int i = cboNhanVienLoc.Items.Add(new MucChonKH(kv.Value, kv.Key));
                    if (kv.Value == maDangChon) vt = i;
                }
                cboNhanVienLoc.SelectedIndex = vt;
            }
            finally
            {
                dangNap = false;
            }
        }

        private BoLoc LayBoLoc()
        {
            BoLoc b = new BoLoc();
            b.TuKhoa = Bo(txtTimKiem.Text.Trim());

            int itt = cboTrangThaiLoc.SelectedIndex;
            b.TrangThai = itt >= 0 && itt < MaTrangThaiLoc.Length ? MaTrangThaiLoc[itt] : null;

            if (cboGiaiDoanLoc.SelectedIndex > 0)
            {
                b.LocGiaiDoan = true;
                b.GiaiDoan = cboGiaiDoanLoc.Text == ChuaCoGiaiDoan ? string.Empty : cboGiaiDoanLoc.Text;
            }

            MucChonKH nv = cboNhanVienLoc.SelectedItem as MucChonKH;
            if (nv != null)
            {
                b.LocNhanVien = true;
                b.MaNV = nv.Ma;
            }

            b.Han = Math.Max(0, cboHanLoc.SelectedIndex);
            return b;
        }

        private static bool Khop(DataRow r, BoLoc b)
        {
            if (b.TrangThai != null && Chuoi(r, "TRANGTHAI") != b.TrangThai) return false;
            if (b.LocGiaiDoan && !string.Equals(Chuoi(r, "GIAIDOAN"), b.GiaiDoan, StringComparison.CurrentCultureIgnoreCase)) return false;
            if (b.LocNhanVien && Convert.ToInt32(r["MANV"]) != b.MaNV) return false;
            if (!KhopHan(r, b.Han)) return false;
            if (b.TuKhoa.Length > 0 && !KhopTuKhoa(r, b.TuKhoa)) return false;
            return true;
        }

        /// <summary>Lọc theo hạn chốt: các mức quá hạn / sắp đến hạn chỉ tính cho cơ hội đang mở.</summary>
        private static bool KhopHan(DataRow r, int han)
        {
            if (han == 0) return true;

            bool coHan = r["NGAYDUKIENCHOT"] != DBNull.Value;
            if (han == 4) return !coHan;
            if (!coHan || Chuoi(r, "TRANGTHAI") != QuanLyCoHoiBUS.DangMo) return false;

            DateTime ngay = Convert.ToDateTime(r["NGAYDUKIENCHOT"]).Date;
            DateTime homNay = DateTime.Today;
            switch (han)
            {
                case 1: return ngay < homNay;
                case 2: return ngay >= homNay && ngay <= homNay.AddDays(7);
                case 3: return ngay >= homNay && ngay <= homNay.AddDays(30);
                default: return true;
            }
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "TENCOHOI", "TENDONVI", "TEN_NV", "SAN_PHAM", "NGUONCOHOI" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        /// <summary>Sau khi đóng / mở lại: nếu cơ hội maCH không còn khớp bộ lọc thì chuyển sang "Tất cả trạng thái" và bỏ lọc hạn chốt.</summary>
        private void DamBaoHienThi(int maCH)
        {
            DataRow dong = null;
            foreach (DataRow r in dsCoHoi.Rows)
            {
                if (Convert.ToInt32(r["MACH"]) == maCH) { dong = r; break; }
            }
            if (dong == null || Khop(dong, LayBoLoc())) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = LocTatCaTrangThai;
            cboHanLoc.SelectedIndex = 0;
            dangNap = false;
        }

        private void ApDungBoLoc(int? giuMaCH)
        {
            if (dsCoHoi == null) return;

            BoLoc b = LayBoLoc();

            dangNap = true;
            dgvCoHoi.SuspendLayout();
            try
            {
                dgvCoHoi.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsCoHoi.Rows)
                {
                    if (!Khop(r, b)) continue;

                    string tt = Chuoi(r, "TRANGTHAI");
                    bool dangMo = tt == QuanLyCoHoiBUS.DangMo;
                    bool quaHan = QuaHan(r);

                    // Cơ hội đã đóng hiển thị kết quả đóng thay cho giai đoạn cuối cùng
                    string giaiDoan = dangMo ? HoacGach(Chuoi(r, "GIAIDOAN")) : TenTrangThai(tt);

                    int i = dgvCoHoi.Rows.Add(
                        Chuoi(r, "TENCOHOI"),
                        Chuoi(r, "TENDONVI"),
                        giaiDoan,
                        Tien(r["GIATRIDUKIEN"] == DBNull.Value ? 0m : Convert.ToDecimal(r["GIATRIDUKIEN"])),
                        r["NGAYDUKIENCHOT"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYDUKIENCHOT"]).ToString("dd/MM/yyyy"),
                        Chuoi(r, "TEN_NV"));

                    DataGridViewRow hang = dgvCoHoi.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENCOHOI");
                    hang.Cells[2].Style.ForeColor = MauTrangThai(tt);
                    if (quaHan) hang.Cells[4].Style.ForeColor = RoseDam;
                    if (!dangMo) hang.Cells[0].Style.ForeColor = Slate;

                    if (giuMaCH.HasValue && Convert.ToInt32(r["MACH"]) == giuMaCH.Value) hangGiu = i;
                    soHien++;
                }

                dgvCoHoi.ClearSelection();
                if (dgvCoHoi.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvCoHoi.Rows[idx].Selected = true;
                    dgvCoHoi.CurrentCell = dgvCoHoi.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvCoHoi.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsCoHoi.Rows.Count + " cơ hội";
            }
            finally
            {
                dgvCoHoi.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT CƠ HỘI
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;
            btnSua.Enabled = false;
            btnDong.Enabled = false;
            btnXoa.Enabled = false;

            if (!co)
            {
                lblChuaChon.Text = dsCoHoi != null && dsCoHoi.Rows.Count == 0
                    ? "Chưa có cơ hội nào. Bấm “Tạo cơ hội” để thêm mới."
                    : TextChuaChon;
                return;
            }

            pnlChiTiet.AutoScrollPosition = Point.Empty;

            string tt = Chuoi(r, "TRANGTHAI");
            bool dangMo = tt == QuanLyCoHoiBUS.DangMo;

            lblTenCoHoi.Text = Chuoi(r, "TENCOHOI");
            lblTrangThai.Text = TenTrangThai(tt);
            lblTrangThai.ForeColor = MauTrangThai(tt);

            lblKhachHang.Text = HoacGach(Chuoi(r, "TENDONVI"));
            lblPhuTrach.Text = HoacGach(Chuoi(r, "TEN_NV"));
            lblGiaTri.Text = Tien(r["GIATRIDUKIEN"] == DBNull.Value ? 0m : Convert.ToDecimal(r["GIATRIDUKIEN"]));

            if (r["NGAYDUKIENCHOT"] == DBNull.Value)
            {
                lblHanChot.Text = "Chưa đặt hạn";
                lblHanChot.ForeColor = Slate;
            }
            else
            {
                DateTime han = Convert.ToDateTime(r["NGAYDUKIENCHOT"]).Date;
                string s = han.ToString("dd/MM/yyyy");
                bool quaHan = QuaHan(r);
                if (quaHan) s += "  (quá " + (DateTime.Today - han).Days + " ngày)";
                lblHanChot.Text = s;
                lblHanChot.ForeColor = quaHan ? RoseDam : Ink;
            }

            lblGiaiDoan.Text = HoacGach(Chuoi(r, "GIAIDOAN"));
            lblTyLe.Text = r["TYLETHANHCONG"] == DBNull.Value
                ? "—"
                : Convert.ToDecimal(r["TYLETHANHCONG"]).ToString("0.##", ViVN) + "%";
            lblNguon.Text = HoacGach(Chuoi(r, "NGUONCOHOI"));

            string nguoiTao = Chuoi(r, "TEN_NV_TAO");
            string ngayTao = r["NGAYTAO"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy");
            lblNgayTao.Text = nguoiTao.Length > 0 && ngayTao.Length > 0 ? nguoiTao + "  ·  " + ngayTao : HoacGach(nguoiTao + ngayTao);

            lblSanPham.Text = HoacGach(Chuoi(r, "SAN_PHAM"));
            txtNhuCau.Text = Chuoi(r, "NHUCAU");
            txtGhiChu.Text = Chuoi(r, "GHICHU");

            // Lý do thất bại chỉ hiện với cơ hội thất bại; mục "Báo giá / hoạt động" dịch lên lấp chỗ trống
            bool thatBai = tt == QuanLyCoHoiBUS.ThatBai;
            lblNhanLyDo.Visible = thatBai;
            lblLyDo.Visible = thatBai;
            lblLyDo.Text = HoacGach(Chuoi(r, "LYDOTHATBAI"));
            lblLienQuan.Top = thatBai ? lblLyDo.Bottom + 4 : lblNhanLyDo.Top;

            int soBaoGia = So(r, "SO_BAOGIA");
            int soHoatDong = So(r, "SO_HOATDONG");
            lblLienQuan.Text = "Báo giá: " + soBaoGia + "  ·  Hoạt động / lịch hẹn: " + soHoatDong;

            // Chỉ sửa được cơ hội đang mở; cơ hội đã đóng thì nút Đóng đổi thành Mở lại
            btnSua.Enabled = dangMo;
            btnDong.Enabled = true;
            btnDong.Text = dangMo ? "Đóng cơ hội" : "Mở lại cơ hội";
            btnXoa.Enabled = true;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvCoHoi.SelectedRows.Count == 0) return null;
            return dgvCoHoi.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MACH"]);
        }

        /// <summary>Chạy một thao tác ghi của BUS với con trỏ chờ; trả về chuỗi lỗi (null = thành công).</summary>
        private string ChayVoiConTro(Func<string> viec)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                return viec();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Cơ hội đang mở mà hạn chốt đã qua.</summary>
        private static bool QuaHan(DataRow r)
        {
            return Chuoi(r, "TRANGTHAI") == QuanLyCoHoiBUS.DangMo
                && r["NGAYDUKIENCHOT"] != DBNull.Value
                && Convert.ToDateTime(r["NGAYDUKIENCHOT"]).Date < DateTime.Today;
        }

        private static string TenTrangThai(string tt)
        {
            switch (tt)
            {
                case QuanLyCoHoiBUS.DangMo: return "Đang mở";
                case QuanLyCoHoiBUS.ThanhCong: return "Thành công";
                case QuanLyCoHoiBUS.ThatBai: return "Thất bại";
                case QuanLyCoHoiBUS.DaDong: return "Đã đóng";
                default: return tt;
            }
        }

        private static Color MauTrangThai(string tt)
        {
            switch (tt)
            {
                case QuanLyCoHoiBUS.DangMo: return Sky;
                case QuanLyCoHoiBUS.ThanhCong: return EmeraldDam;
                case QuanLyCoHoiBUS.ThatBai: return RoseDam;
                default: return Slate;      // Đã đóng
            }
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static int So(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return 0;
            return Convert.ToInt32(r[cot]);
        }

        private static string HoacGach(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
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
