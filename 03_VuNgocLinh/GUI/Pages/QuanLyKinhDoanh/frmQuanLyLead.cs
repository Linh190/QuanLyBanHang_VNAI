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
    /// frmQuanLyLead: tiếp nhận, cập nhật, tìm / lọc lead và chuyển lead thành khách hàng.
    /// Dùng chung cho Quản lý kinh doanh (mọi lead, chọn người phụ trách) và Nhân viên kinh doanh (chỉ lead do mình phụ trách).
    /// Phạm vi dữ liệu và quyền do QuanLyLeadBUS quyết định; form chỉ ẩn / hiện nút cho khớp.
    ///
    /// Giao diện nằm trong frmQuanLyLead.Designer.cs (mở frmQuanLyLead.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Thêm lead / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc trạng thái / loại đơn vị / nhân viên phụ trách, số kết quả
    ///   dgvLead | pnlChiTiet (thông tin chi tiết, nút Sửa lead, nút Chuyển thành khách hàng)
    /// Thêm / sửa lead: FrmThemSuaLead. Chuyển đổi: FrmThemSuaKhachHang ở chế độ chuyển từ lead.
    /// </summary>
    public partial class FrmQuanLyLead : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Sky = Color.FromArgb(2, 132, 199);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);

        private const string TextChuaChon = "Chọn một lead trong danh sách để xem chi tiết và thao tác.";

        private readonly QuanLyLeadBUS bus = new QuanLyLeadBUS();

        private DataTable dsLead;       // toàn bộ lead trong phạm vi của người dùng
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        public FrmQuanLyLead()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyLead_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
            cboLoaiLoc.SelectedIndex = 0;
            cboNhanVienLoc.SelectedIndex = 0;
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
            if (dangNap || dsLead == null) return;
            ApDungBoLoc(LayMaLeadDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsLead == null) return;
            ApDungBoLoc(LayMaLeadDangChon());
        }

        private void dgvLead_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvLead_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (btnSua.Enabled) btnSua_Click(sender, EventArgs.Empty);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaLead f = new FrmThemSuaLead(null))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để lead vừa thêm chắc chắn hiện trong danh sách
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                cboTrangThaiLoc.SelectedIndex = 0;
                cboLoaiLoc.SelectedIndex = 0;
                cboNhanVienLoc.SelectedIndex = 0;
                dangNap = false;

                TaiDuLieu(f.MaLeadMoi);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaLead f = new FrmThemSuaLead(r))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(f.MaLeadMoi);
            }
        }

        private void btnChuyenDoi_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string tt = Chuoi(r, "TRANGTHAI");
            if (tt == QuanLyLeadBUS.DaChuyenDoi || tt == QuanLyLeadBUS.KhongPhuHop) return;

            int maLead = Convert.ToInt32(r["MALEAD"]);
            using (FrmThemSuaKhachHang f = new FrmThemSuaKhachHang(r, true))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
            }

            TaiDuLieu(maLead);
            MessageBox.Show(
                "Đã chuyển lead thành khách hàng.\n\nBạn có thể xem và chăm sóc khách hàng này ở trang Quản lý khách hàng.",
                "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Trang chỉ dành cho Quản lý kinh doanh và Nhân viên kinh doanh. Vai trò khác thì khóa toàn bộ trang.
        /// Trả về false nếu không được phép.
        /// </summary>
        private bool CauHinhTheoVaiTro()
        {
            string ky = (Session.KyHieuVaiTro ?? string.Empty).Trim().ToUpperInvariant();
            if (ky != "QLKD" && ky != "NVKD")
            {
                pnlNoiDung.Enabled = false;
                pnlLoc.Enabled = false;
                btnThem.Enabled = false;
                btnLamMoi.Enabled = false;
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh và Nhân viên kinh doanh.";
                return false;
            }

            if (bus.LaNhanVienKinhDoanh)
            {
                // Nhân viên kinh doanh chỉ thấy lead của mình nên không cần lọc theo nhân viên
                cboNhanVienLoc.Visible = false;
                lblTieuDeDanhSach.Text = "Lead do bạn phụ trách";
            }
            return true;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuMaLead)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaLead;
            if (!giu.HasValue) giu = LayMaLeadDangChon();

            try
            {
                DataTable dt = await Task.Run(() => bus.LayDanhSach());
                if (IsDisposed) return;

                dsLead = dt;
                NapBoLocNhanVien();
                ApDungBoLoc(giu);

                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = (bus.LaNhanVienKinhDoanh ? "Lead do bạn phụ trách" : "Tất cả lead")
                    + "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyLead] " + ex);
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

        /// <summary>Danh sách lọc theo nhân viên lấy từ chính các lead đang có (giữ lựa chọn cũ nếu còn).</summary>
        private void NapBoLocNhanVien()
        {
            MucChonKH dangChon = cboNhanVienLoc.SelectedItem as MucChonKH;
            int maDangChon = dangChon == null ? -1 : dangChon.Ma;

            System.Collections.Generic.SortedDictionary<string, int> ds =
                new System.Collections.Generic.SortedDictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            bool coChuaPhanCong = false;
            foreach (DataRow r in dsLead.Rows)
            {
                if (r["MANV"] == DBNull.Value) { coChuaPhanCong = true; continue; }
                string ten = Chuoi(r, "TEN_NV");
                if (ten.Length > 0 && !ds.ContainsKey(ten)) ds.Add(ten, Convert.ToInt32(r["MANV"]));
            }

            dangNap = true;
            try
            {
                cboNhanVienLoc.Items.Clear();
                cboNhanVienLoc.Items.Add("Tất cả nhân viên");
                int vt = 0;
                if (coChuaPhanCong)
                {
                    int i0 = cboNhanVienLoc.Items.Add(new MucChonKH(0, "(Chưa phân công)"));
                    if (maDangChon == 0) vt = i0;
                }
                foreach (System.Collections.Generic.KeyValuePair<string, int> kv in ds)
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

        private static readonly string[] MaTrangThaiLoc =
        {
            null, QuanLyLeadBUS.MoiTiepNhan, QuanLyLeadBUS.DangTuVan, QuanLyLeadBUS.TiemNang,
            QuanLyLeadBUS.KhongPhuHop, QuanLyLeadBUS.DaChuyenDoi
        };

        private void ApDungBoLoc(int? giuMaLead)
        {
            if (dsLead == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            string tt = cboTrangThaiLoc.SelectedIndex > 0 && cboTrangThaiLoc.SelectedIndex < MaTrangThaiLoc.Length
                ? MaTrangThaiLoc[cboTrangThaiLoc.SelectedIndex] : null;
            string loai = cboLoaiLoc.SelectedIndex == 1 ? "CONG_LAP" : (cboLoaiLoc.SelectedIndex == 2 ? "TU_THUC" : null);
            MucChonKH nv = cboNhanVienLoc.SelectedItem as MucChonKH;

            dangNap = true;
            dgvLead.SuspendLayout();
            try
            {
                dgvLead.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsLead.Rows)
                {
                    if (tt != null && Chuoi(r, "TRANGTHAI") != tt) continue;
                    if (loai != null && Chuoi(r, "LOAIDONVI") != loai) continue;
                    if (nv != null)
                    {
                        int maNv = r["MANV"] == DBNull.Value ? 0 : Convert.ToInt32(r["MANV"]);
                        if (maNv != nv.Ma) continue;
                    }
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    string trangThai = Chuoi(r, "TRANGTHAI");
                    int i = dgvLead.Rows.Add(
                        Chuoi(r, "TENDONVI"),
                        LeadTen.LoaiDonVi(Chuoi(r, "LOAIDONVI")),
                        Chuoi(r, "HOTENNGUOILIENHE"),
                        Chuoi(r, "NGUONLEAD"),
                        Chuoi(r, "TEN_NV").Length > 0 ? Chuoi(r, "TEN_NV") : "(Chưa phân công)",
                        LeadTen.TrangThai(trangThai),
                        r["NGAYTAO"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy"));

                    DataGridViewRow hang = dgvLead.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENDONVI");
                    hang.Cells[5].Style.ForeColor = MauTrangThai(trangThai);
                    if (r["MANV"] == DBNull.Value) hang.Cells[4].Style.ForeColor = Slate;

                    if (giuMaLead.HasValue && Convert.ToInt32(r["MALEAD"]) == giuMaLead.Value) hangGiu = i;
                    soHien++;
                }

                dgvLead.ClearSelection();
                if (dgvLead.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvLead.Rows[idx].Selected = true;
                    dgvLead.CurrentCell = dgvLead.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvLead.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsLead.Rows.Count + " lead";
            }
            finally
            {
                dgvLead.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "TENDONVI", "HOTENNGUOILIENHE", "SDT", "EMAIL", "NGUONLEAD", "TEN_NV", "MAKHNOIBO" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT LEAD
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsLead != null && dsLead.Rows.Count == 0
                    ? "Chưa có lead nào. Bấm “Thêm lead” để tạo mới."
                    : TextChuaChon;
                return;
            }

            string tt = Chuoi(r, "TRANGTHAI");
            lblTenDonVi.Text = Chuoi(r, "TENDONVI");
            lblTrangThai.Text = LeadTen.TrangThai(tt);
            lblTrangThai.ForeColor = MauTrangThai(tt);

            lblLoai.Text = LeadTen.LoaiDonVi(Chuoi(r, "LOAIDONVI"));
            lblNguoiLienHe.Text = HoacGach(Chuoi(r, "HOTENNGUOILIENHE"));
            lblSdt.Text = HoacGach(Chuoi(r, "SDT"));
            lblEmail.Text = HoacGach(Chuoi(r, "EMAIL"));
            lblNguon.Text = HoacGach(Chuoi(r, "NGUONLEAD"));
            lblPhuTrach.Text = Chuoi(r, "TEN_NV").Length > 0 ? Chuoi(r, "TEN_NV") : "(Chưa phân công)";
            lblNgayTao.Text = r["NGAYTAO"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy");
            lblHoatDong.Text = r["SO_HOATDONG"] == DBNull.Value ? "0" : Convert.ToInt32(r["SO_HOATDONG"]).ToString("N0");

            bool daChuyen = tt == QuanLyLeadBUS.DaChuyenDoi;
            if (daChuyen && r["MAKH"] != DBNull.Value)
            {
                string ma = Chuoi(r, "MAKHNOIBO");
                lblKhachHang.Text = (ma.Length > 0 ? ma : "#" + Convert.ToInt32(r["MAKH"])) + " – " + Chuoi(r, "TEN_KH");
            }
            else
            {
                lblKhachHang.Text = "—";
            }

            txtGhiChuChiTiet.Text = Chuoi(r, "GHICHU");

            // Lead đã chuyển đổi bị khóa; lead không phù hợp phải đổi trạng thái (nút Sửa) trước khi chuyển đổi
            btnSua.Enabled = !daChuyen;
            btnChuyenDoi.Enabled = !daChuyen && tt != QuanLyLeadBUS.KhongPhuHop;
            btnChuyenDoi.Text = daChuyen ? "Đã chuyển thành khách hàng" : "Chuyển thành khách hàng";
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvLead.SelectedRows.Count == 0) return null;
            return dgvLead.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaLeadDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MALEAD"]);
        }

        private static Color MauTrangThai(string tt)
        {
            switch (tt)
            {
                case QuanLyLeadBUS.MoiTiepNhan: return Sky;
                case QuanLyLeadBUS.DangTuVan: return Indigo;
                case QuanLyLeadBUS.TiemNang: return Amber;
                case QuanLyLeadBUS.DaChuyenDoi: return EmeraldDam;
                default: return Slate;      // Không phù hợp
            }
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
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
