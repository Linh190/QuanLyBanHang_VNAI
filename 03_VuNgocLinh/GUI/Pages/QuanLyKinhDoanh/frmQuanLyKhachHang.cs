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
    /// 1.1.6 / 1.1.7 frmQuanLyKhachHang: quản lý hồ sơ khách hàng và người liên hệ.
    /// Dùng chung cho Quản lý kinh doanh (xem / sửa mọi khách hàng, ngừng giao dịch hoặc kích hoạt lại)
    /// và Nhân viên kinh doanh (chỉ khách hàng do mình phụ trách, không đổi trạng thái giao dịch).
    /// Phạm vi dữ liệu và quyền do QuanLyKhachHangBUS quyết định; form chỉ ẩn / hiện nút cho khớp.
    ///
    /// Giao diện nằm trong frmQuanLyKhachHang.Designer.cs (mở frmQuanLyKhachHang.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề, dòng cập nhật, nút Thêm khách hàng / Làm mới
    ///   pnlLoc     : ô tìm kiếm, lọc loại đơn vị / trạng thái / nhân viên phụ trách, số kết quả
    ///   khungDanhSach (dgvKhachHang) | khungChiTiet (thông tin chi tiết, thao tác, dgvLienHe)
    /// </summary>
    public partial class FrmQuanLyKhachHang : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);

        private const string TextChuaChon = "Chọn một khách hàng trong danh sách để xem chi tiết, người liên hệ và thao tác.";

        private readonly QuanLyKhachHangBUS bus = new QuanLyKhachHangBUS();

        private DataTable dsKhachHang;      // toàn bộ khách hàng trong phạm vi của người dùng
        private bool dangTai;               // đang tải danh sách
        private bool dangNap;               // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng
        private int phienLienHe;            // số thứ tự lần tải người liên hệ gần nhất (bỏ kết quả cũ về muộn)

        public FrmQuanLyKhachHang()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboLoaiLoc.SelectedIndex = 0;
            cboTrangThaiLoc.SelectedIndex = 0;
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
            if (dangNap || dsKhachHang == null) return;
            ApDungBoLoc(LayMaKhDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsKhachHang == null) return;
            ApDungBoLoc(LayMaKhDangChon());
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvLienHe_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNutLienHe();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaKhachHang f = new FrmThemSuaKhachHang(null))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để khách hàng vừa thêm chắc chắn hiện trong danh sách
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                cboLoaiLoc.SelectedIndex = 0;
                cboTrangThaiLoc.SelectedIndex = 0;
                cboNhanVienLoc.SelectedIndex = 0;
                dangNap = false;

                TaiDuLieu(f.MaKHMoi);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaKhachHang f = new FrmThemSuaKhachHang(r))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(f.MaKHMoi);
            }
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maKH = Convert.ToInt32(r["MAKH"]);
            string ten = Chuoi(r, "TENDONVI");
            bool dangHoatDong = Chuoi(r, "TRANGTHAI") == QuanLyKhachHangBUS.HoatDong;
            string moi = dangHoatDong ? QuanLyKhachHangBUS.NgungGiaoDich : QuanLyKhachHangBUS.HoatDong;

            string hoi = dangHoatDong
                ? "Ngừng giao dịch với khách hàng “" + ten + "”?\n\nBạn có thể kích hoạt lại bất cứ lúc nào."
                : "Kích hoạt lại giao dịch với khách hàng “" + ten + "”?";
            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi = bus.DoiTrangThai(maKH, moi);
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(maKH);
        }

        private void btnLichHen_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maKH = Convert.ToInt32(r["MAKH"]);
            int maNV = r["MANV"] == DBNull.Value ? 0 : Convert.ToInt32(r["MANV"]);
            using (FrmLichHenChamSoc f = new FrmLichHenChamSoc(maKH, Chuoi(r, "TENDONVI"), maNV))
            {
                f.ShowDialog(this);
            }
        }

        private void btnThemLienHe_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maKH = Convert.ToInt32(r["MAKH"]);
            using (FrmThemSuaNguoiLienHe f = new FrmThemSuaNguoiLienHe(maKH, Chuoi(r, "TENDONVI"), null))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiNguoiLienHe(maKH);
            }
        }

        private void btnSuaLienHe_Click(object sender, EventArgs e)
        {
            DataRow kh = LayDongDangChon();
            DataRow lh = LayDongLienHeDangChon();
            if (kh == null || lh == null) return;

            int maKH = Convert.ToInt32(kh["MAKH"]);
            using (FrmThemSuaNguoiLienHe f = new FrmThemSuaNguoiLienHe(maKH, Chuoi(kh, "TENDONVI"), lh))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiNguoiLienHe(maKH);
            }
        }

        private void btnXoaLienHe_Click(object sender, EventArgs e)
        {
            DataRow kh = LayDongDangChon();
            DataRow lh = LayDongLienHeDangChon();
            if (kh == null || lh == null) return;

            string hoTen = Chuoi(lh, "HOTEN");
            if (MessageBox.Show("Xóa người liên hệ “" + hoTen + "”?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int maKH = Convert.ToInt32(kh["MAKH"]);
            string loi = bus.XoaNguoiLienHe(maKH, Convert.ToInt32(lh["MANGUOILIENHE"]));
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiNguoiLienHe(maKH);
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Trang chỉ dành cho Quản lý kinh doanh và Nhân viên kinh doanh. Vai trò khác thì khóa toàn bộ trang
        /// (BUS coi mọi vai trò ngoài NVKD là xem được tất cả, nên phải chặn ở đây).
        /// Trả về false nếu không được phép.
        /// </summary>
        private bool CauHinhTheoVaiTro()
        {
            string ky = (Session.KyHieuVaiTro ?? string.Empty).Trim().ToUpperInvariant();
            if (ky != "QLKD" && ky != "NVKD")
            {
                tlpNoiDung.Enabled = false;
                pnlLoc.Enabled = false;
                btnThem.Enabled = false;
                btnLamMoi.Enabled = false;
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh và Nhân viên kinh doanh.";
                return false;
            }

            if (bus.LaNhanVienKinhDoanh)
            {
                // Nhân viên kinh doanh: chỉ thấy khách hàng của mình nên không cần lọc theo nhân viên,
                // và không được ngừng giao dịch / kích hoạt lại (nút ẩn, nút Sửa rộng ra cho cân đối)
                cboNhanVienLoc.Visible = false;
                btnTrangThai.Visible = false;
                btnSua.Width = btnTrangThai.Right - btnSua.Left;
                lblTieuDeDanhSach.Text = "Khách hàng do bạn phụ trách";
            }
            return true;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuMaKH)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaKH;
            if (!giu.HasValue) giu = LayMaKhDangChon();

            try
            {
                DataTable dt = await Task.Run(() => bus.LayDanhSach());
                if (IsDisposed) return;

                dsKhachHang = dt;
                NapBoLocNhanVien();
                ApDungBoLoc(giu);

                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = (bus.LaNhanVienKinhDoanh ? "Khách hàng do bạn phụ trách" : "Tất cả khách hàng")
                    + "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyKhachHang] " + ex);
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

        /// <summary>Danh sách lọc theo nhân viên lấy từ chính các khách hàng đang có (giữ lựa chọn cũ nếu còn).</summary>
        private void NapBoLocNhanVien()
        {
            MucChonKH dangChon = cboNhanVienLoc.SelectedItem as MucChonKH;
            int maDangChon = dangChon == null ? 0 : dangChon.Ma;

            System.Collections.Generic.SortedDictionary<string, int> ds =
                new System.Collections.Generic.SortedDictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            foreach (DataRow r in dsKhachHang.Rows)
            {
                string ten = Chuoi(r, "TEN_NV");
                if (ten.Length > 0 && !ds.ContainsKey(ten)) ds.Add(ten, Convert.ToInt32(r["MANV"]));
            }

            dangNap = true;
            try
            {
                cboNhanVienLoc.Items.Clear();
                cboNhanVienLoc.Items.Add("Tất cả nhân viên");
                int vt = 0;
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

        private void ApDungBoLoc(int? giuMaKH)
        {
            if (dsKhachHang == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            string loai = cboLoaiLoc.SelectedIndex == 1 ? "CONG_LAP" : (cboLoaiLoc.SelectedIndex == 2 ? "TU_THUC" : null);
            string tt = cboTrangThaiLoc.SelectedIndex == 1 ? QuanLyKhachHangBUS.HoatDong
                      : (cboTrangThaiLoc.SelectedIndex == 2 ? QuanLyKhachHangBUS.NgungGiaoDich : null);
            MucChonKH nv = cboNhanVienLoc.SelectedItem as MucChonKH;

            dangNap = true;
            dgvKhachHang.SuspendLayout();
            try
            {
                dgvKhachHang.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsKhachHang.Rows)
                {
                    if (loai != null && Chuoi(r, "LOAIDONVI") != loai) continue;
                    if (tt != null && Chuoi(r, "TRANGTHAI") != tt) continue;
                    if (nv != null && Convert.ToInt32(r["MANV"]) != nv.Ma) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    bool hoatDong = Chuoi(r, "TRANGTHAI") == QuanLyKhachHangBUS.HoatDong;
                    int i = dgvKhachHang.Rows.Add(
                        MaHienThi(r),
                        Chuoi(r, "TENDONVI"),
                        TenLoai(Chuoi(r, "LOAIDONVI")),
                        Chuoi(r, "TINHTHANH"),
                        Chuoi(r, "TEN_NV"),
                        Convert.ToInt32(r["SO_COHOI_MO"]).ToString(),
                        hoatDong ? "Hoạt động" : "Ngừng giao dịch");

                    DataGridViewRow hang = dgvKhachHang.Rows[i];
                    hang.Tag = r;
                    hang.Cells[6].Style.ForeColor = hoatDong ? EmeraldDam : RoseDam;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENDONVI");

                    if (giuMaKH.HasValue && Convert.ToInt32(r["MAKH"]) == giuMaKH.Value) hangGiu = i;
                    soHien++;
                }

                dgvKhachHang.ClearSelection();
                if (dgvKhachHang.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvKhachHang.Rows[idx].Selected = true;
                    dgvKhachHang.CurrentCell = dgvKhachHang.Rows[idx].Cells[1];
                    if (hangGiu >= 0)
                    {
                        try { dgvKhachHang.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsKhachHang.Rows.Count + " khách hàng";
            }
            finally
            {
                dgvKhachHang.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "MAKHNOIBO", "TENDONVI", "MASOTHUE", "TINHTHANH", "SDT", "EMAIL", "TEN_NV" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT KHÁCH HÀNG
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsKhachHang != null && dsKhachHang.Rows.Count == 0
                    ? "Chưa có khách hàng nào. Bấm “Thêm khách hàng” để tạo mới."
                    : TextChuaChon;
                phienLienHe++;
                dgvLienHe.Rows.Clear();
                return;
            }

            string ten = Chuoi(r, "TENDONVI");
            bool hoatDong = Chuoi(r, "TRANGTHAI") == QuanLyKhachHangBUS.HoatDong;
            decimal congNo = r["CONG_NO"] == DBNull.Value ? 0m : Convert.ToDecimal(r["CONG_NO"]);

            badgeAvatar.Text = VietTat(ten);
            lblTenDonVi.Text = ten;
            lblMaLoai.Text = Ghep("  ·  ", MaHienThi(r), TenLoai(Chuoi(r, "LOAIDONVI")), Chuoi(r, "CAPHOC"));

            lblMst.Text = HoacGach(Chuoi(r, "MASOTHUE"));
            lblDiaChi.Text = HoacGach(Ghep(", ", Chuoi(r, "DIACHI"), Chuoi(r, "TINHTHANH")));
            lblSdt.Text = HoacGach(Chuoi(r, "SDT"));
            lblEmail.Text = HoacGach(Chuoi(r, "EMAIL"));
            lblNguon.Text = HoacGach(Chuoi(r, "NGUONKHACHHANG"));
            lblPhuTrach.Text = HoacGach(Chuoi(r, "TEN_NV"));
            lblNgayTao.Text = r["NGAYTAO"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy");
            lblCoHoi.Text = Convert.ToInt32(r["SO_COHOI_MO"]).ToString("N0");

            lblCongNo.Text = congNo.ToString("N0") + " đ";
            lblCongNo.ForeColor = congNo > 0 ? RoseDam : Ink;

            lblTrangThai.Text = hoatDong ? "Hoạt động" : "Ngừng giao dịch";
            lblTrangThai.ForeColor = hoatDong ? EmeraldDam : RoseDam;

            // Nút đổi trạng thái: màu đỏ khi sắp ngừng, màu xanh khi kích hoạt lại
            if (hoatDong)
            {
                btnTrangThai.Text = "Ngừng giao dịch";
                btnTrangThai.ForeColor = RoseDam;
                btnTrangThai.FlatAppearance.BorderColor = Color.FromArgb(254, 205, 211);
                btnTrangThai.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 241, 242);
            }
            else
            {
                btnTrangThai.Text = "Kích hoạt lại";
                btnTrangThai.ForeColor = EmeraldDam;
                btnTrangThai.FlatAppearance.BorderColor = Color.FromArgb(167, 243, 208);
                btnTrangThai.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 253, 245);
            }

            TaiNguoiLienHe(Convert.ToInt32(r["MAKH"]));
        }

        private async void TaiNguoiLienHe(int maKH)
        {
            int phien = ++phienLienHe;
            dgvLienHe.Rows.Clear();
            lblNhanLienHe.Text = "Người liên hệ";
            CapNhatNutLienHe();

            DataTable dt;
            try
            {
                dt = await Task.Run(() => bus.LayNguoiLienHe(maKH));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyKhachHang] LayNguoiLienHe: " + ex);
                if (phien == phienLienHe && !IsDisposed) lblNhanLienHe.Text = "Người liên hệ (không tải được)";
                return;
            }

            // Người dùng đã chọn khách hàng khác trong lúc chờ: bỏ kết quả cũ
            if (phien != phienLienHe || IsDisposed) return;

            dgvLienHe.SuspendLayout();
            foreach (DataRow r in dt.Rows)
            {
                bool chinh = r["LALIENHECHINH"] != DBNull.Value && Convert.ToBoolean(r["LALIENHECHINH"]);
                int i = dgvLienHe.Rows.Add(Chuoi(r, "HOTEN"), Chuoi(r, "CHUCVU"), Chuoi(r, "SDT"), chinh ? "✓" : string.Empty);
                dgvLienHe.Rows[i].Tag = r;
                string email = Chuoi(r, "EMAIL");
                if (email.Length > 0) dgvLienHe.Rows[i].Cells[0].ToolTipText = email;
            }
            dgvLienHe.ClearSelection();
            dgvLienHe.ResumeLayout();

            lblNhanLienHe.Text = "Người liên hệ (" + dt.Rows.Count + ")";
            CapNhatNutLienHe();
        }

        private void CapNhatNutLienHe()
        {
            bool coChon = LayDongLienHeDangChon() != null;
            btnSuaLienHe.Enabled = coChon;
            btnXoaLienHe.Enabled = coChon;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvKhachHang.SelectedRows.Count == 0) return null;
            return dgvKhachHang.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaKhDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MAKH"]);
        }

        private DataRow LayDongLienHeDangChon()
        {
            if (dgvLienHe.SelectedRows.Count == 0) return null;
            return dgvLienHe.SelectedRows[0].Tag as DataRow;
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        /// <summary>Mã khách hàng nội bộ; chưa có thì dùng "#MAKH".</summary>
        private static string MaHienThi(DataRow r)
        {
            string ma = Chuoi(r, "MAKHNOIBO");
            return ma.Length > 0 ? ma : "#" + Convert.ToInt32(r["MAKH"]);
        }

        private static string TenLoai(string ma)
        {
            return ma == "TU_THUC" ? "Tư thục" : "Công lập";
        }

        private static string HoacGach(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
        }

        /// <summary>Nối các phần không rỗng bằng dấu phân cách.</summary>
        private static string Ghep(string phanCach, params string[] cacPhan)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string p in cacPhan)
            {
                if (string.IsNullOrWhiteSpace(p)) continue;
                if (sb.Length > 0) sb.Append(phanCach);
                sb.Append(p.Trim());
            }
            return sb.ToString();
        }

        /// <summary>Chữ viết tắt cho avatar: chữ cái đầu của hai từ cuối trong tên đơn vị.</summary>
        private static string VietTat(string ten)
        {
            string[] tu = (ten ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 0) return "KH";
            if (tu.Length == 1) return tu[0].Substring(0, 1).ToUpper();
            return (tu[tu.Length - 2].Substring(0, 1) + tu[tu.Length - 1].Substring(0, 1)).ToUpper();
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
