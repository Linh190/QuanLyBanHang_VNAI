using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// 1.1.5 frmQuanLyHoSoNhanVien: Quản lý hồ sơ nhân viên (trang nhúng trong pnlWorkspace của FrmMain, vai trò ADMIN).
    ///
    /// Chức năng:
    ///   Xem        : danh sách (dgvNhanVien) + hồ sơ chi tiết nhân viên đang chọn (pnlChiTiet), kèm tài khoản liên kết
    ///   Tìm / lọc  : txtTimKiem (mã, họ tên, SĐT, email, chức vụ, phòng ban, tên đăng nhập),
    ///                cboPhongBanLoc, cboTrangThaiLoc (đang làm việc / ngừng hoạt động), cboTaiKhoanLoc (có / chưa có tài khoản)
    ///   Thêm       : btnThem -> FrmThemSuaHoSoNhanVien (chế độ thêm)
    ///   Sửa        : btnSua hoặc nhấp đúp một dòng -> FrmThemSuaHoSoNhanVien (chế độ sửa, kể cả trạng thái làm việc)
    ///
    /// Giao diện nằm trong frmQuanLyHoSoNhanVien.Designer.cs (mở [Design] để kéo thả / chỉnh sửa).
    /// Nghiệp vụ ở QuanLyHoSoNhanVienBUS, truy vấn ở QuanLyHoSoNhanVienDAL; mọi thao tác ghi đều ghi NHATKY.
    /// Không xóa hồ sơ: nhân viên nghỉ việc chuyển sang "Ngừng hoạt động" để giữ lịch sử.
    /// </summary>
    public partial class FrmQuanLyHoSoNhanVien : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(99, 102, 241);
        private static readonly Color Xam = Color.FromArgb(148, 163, 184);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        // ── P/Invoke: chữ gợi ý (placeholder) cho ô tìm kiếm ────────
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly QuanLyHoSoNhanVienBUS bus = new QuanLyHoSoNhanVienBUS();

        private DataTable dsNhanVien;       // toàn bộ nhân viên (chưa lọc)
        private int maNvChon;               // MANV đang chọn (0 = chưa chọn), giữ lại sau khi tải lại
        private string thongBaoSauTai;      // thông báo thành công hiển thị ở lblPhuDe sau khi tải lại
        private bool dangTai;
        private bool canTaiLai;
        private bool dangNap;               // true: đang nạp lưới / bộ lọc, bỏ qua sự kiện thay đổi

        public FrmQuanLyHoSoNhanVien()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyHoSoNhanVien_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboPhongBanLoc.SelectedIndex = 0;
            cboTrangThaiLoc.SelectedIndex = 0;
            cboTaiKhoanLoc.SelectedIndex = 0;
            dangNap = false;

            // Chữ gợi ý của ô tìm kiếm: Designer không đặt được nên gán bằng code
            SendMessage(txtTimKiem.Handle, EM_SETCUEBANNER, (IntPtr)1, "Tìm theo mã, tên, SĐT, email, chức vụ…");

            HienChiTiet();
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LocLai();
        }

        private void cboPhongBanLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocLai();
        }

        private void cboTrangThaiLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocLai();
        }

        private void cboTaiKhoanLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocLai();
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet();
        }

        private void dgvNhanVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnSua_Click(sender, EventArgs.Empty);
        }

        // ── Thêm ─────────────────────────────────────────────────────
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaHoSoNhanVien f = new FrmThemSuaHoSoNhanVien())
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để chắc chắn thấy nhân viên vừa thêm
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                cboPhongBanLoc.SelectedIndex = 0;
                cboTrangThaiLoc.SelectedIndex = 0;
                cboTaiKhoanLoc.SelectedIndex = 0;
                dangNap = false;

                maNvChon = f.MaNhanVien;
                thongBaoSauTai = "Đã thêm nhân viên " + f.MaNoiBo + ".";
                TaiDuLieu();
            }
        }

        // ── Sửa ──────────────────────────────────────────────────────
        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            // Đọc lại từ CSDL để sửa trên dữ liệu mới nhất (danh sách có thể đã cũ)
            DataRow moi;
            try
            {
                moi = bus.LayMot(Convert.ToInt32(r["MANV"]));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyHoSoNhanVien] " + ex);
                MessageBox.Show("Không tải được hồ sơ nhân viên: " + Ngan(ex), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (moi == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên (có thể đã bị thay đổi). Danh sách sẽ được làm mới.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDuLieu();
                return;
            }

            using (FrmThemSuaHoSoNhanVien f = new FrmThemSuaHoSoNhanVien(moi))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                maNvChon = f.MaNhanVien;
                thongBaoSauTai = "Đã cập nhật hồ sơ nhân viên " + f.MaNoiBo + ".";
                TaiDuLieu();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu()
        {
            if (dangTai) { canTaiLai = true; return; }
            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                DataTable ds = null;
                List<string> pb = null;
                await Task.Run(() =>
                {
                    ds = bus.LayDanhSach();
                    pb = bus.LayPhongBan();
                });
                if (IsDisposed) return;

                dsNhanVien = ds;
                NapLocPhongBan(pb);
                HienThiDanhSach();

                bool coThongBao = thongBaoSauTai != null;
                int dangLam = ds.Select("TRANGTHAILAMVIEC = '" + QuanLyHoSoNhanVienBUS.DangLam + "'").Length;
                lblPhuDe.ForeColor = coThongBao ? EmeraldDam : Slate;
                lblPhuDe.Text = coThongBao
                    ? thongBaoSauTai
                    : "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  " +
                      ds.Rows.Count + " nhân viên (" + dangLam + " đang làm việc)";
                thongBaoSauTai = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyHoSoNhanVien] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được dữ liệu: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed)
                {
                    btnLamMoi.Enabled = true;
                    if (canTaiLai)
                    {
                        canTaiLai = false;
                        TaiDuLieu();
                    }
                }
            }
        }

        private void LocLai()
        {
            if (dangNap || dsNhanVien == null) return;
            HienThiDanhSach();
        }

        /// <summary>Nạp danh sách phòng ban vào bộ lọc, giữ lựa chọn hiện tại nếu còn.</summary>
        private void NapLocPhongBan(List<string> phongBan)
        {
            string dangChon = cboPhongBanLoc.SelectedIndex > 0 ? cboPhongBanLoc.SelectedItem as string : null;

            dangNap = true;
            cboPhongBanLoc.Items.Clear();
            cboPhongBanLoc.Items.Add("Tất cả phòng ban");
            if (phongBan != null)
            {
                foreach (string p in phongBan)
                    cboPhongBanLoc.Items.Add(p);
            }

            int i = dangChon == null ? 0 : cboPhongBanLoc.Items.IndexOf(dangChon);
            cboPhongBanLoc.SelectedIndex = i < 0 ? 0 : i;
            dangNap = false;
        }

        private string TrangThaiLoc()
        {
            switch (cboTrangThaiLoc.SelectedIndex)
            {
                case 1: return QuanLyHoSoNhanVienBUS.DangLam;
                case 2: return QuanLyHoSoNhanVienBUS.Ngung;
                default: return null;
            }
        }

        /// <summary>Lọc (client) theo từ khóa, phòng ban, trạng thái, tài khoản rồi đổ vào lưới; chọn lại dòng đang chọn.</summary>
        private void HienThiDanhSach()
        {
            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            string phongBanLoc = cboPhongBanLoc.SelectedIndex > 0 ? cboPhongBanLoc.SelectedItem as string : null;
            string trangThaiLoc = TrangThaiLoc();
            int taiKhoanLoc = cboTaiKhoanLoc.SelectedIndex;   // 0: tất cả, 1: đã có, 2: chưa có

            dangNap = true;
            dgvNhanVien.SuspendLayout();
            dgvNhanVien.Rows.Clear();

            int hien = 0;
            int chonIndex = -1;
            foreach (DataRow r in dsNhanVien.Rows)
            {
                string ma = S(r["MANVNOIBO"]);
                string ten = S(r["HOTEN"]);
                string chucVu = S(r["CHUCVU"]);
                string phongBan = S(r["PHONGBAN"]);
                string tt = S(r["TRANGTHAILAMVIEC"]);
                bool coTaiKhoan = r["MATK"] != DBNull.Value;

                if (phongBanLoc != null && phongBan != phongBanLoc) continue;
                if (trangThaiLoc != null && tt != trangThaiLoc) continue;
                if (taiKhoanLoc == 1 && !coTaiKhoan) continue;
                if (taiKhoanLoc == 2 && coTaiKhoan) continue;
                if (tuKhoa.Length > 0)
                {
                    string kho = ma + " " + ten + " " + S(r["SDT"]) + " " + S(r["EMAILCONGVIEC"]) + " " +
                                 chucVu + " " + phongBan + " " + S(r["TENDANGNHAP"]);
                    if (!Bo(kho).Contains(tuKhoa)) continue;
                }

                int i = dgvNhanVien.Rows.Add(ma, ten, chucVu, phongBan, TenTrangThai(tt));
                dgvNhanVien.Rows[i].Tag = r;
                dgvNhanVien.Rows[i].Cells[4].Style.ForeColor = MauTrangThai(tt);
                string email = S(r["EMAILCONGVIEC"]);
                if (email.Length > 0) dgvNhanVien.Rows[i].Cells[1].ToolTipText = email;

                if (Convert.ToInt32(r["MANV"]) == maNvChon) chonIndex = i;
                hien++;
            }

            dgvNhanVien.ClearSelection();
            if (chonIndex >= 0)
            {
                dgvNhanVien.Rows[chonIndex].Selected = true;
                dgvNhanVien.CurrentCell = dgvNhanVien.Rows[chonIndex].Cells[0];
            }
            dgvNhanVien.ResumeLayout();
            dangNap = false;

            lblSoKetQua.Text = hien + " / " + dsNhanVien.Rows.Count + " nhân viên";
            HienChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  HỒ SƠ CHI TIẾT NHÂN VIÊN ĐANG CHỌN
        // ════════════════════════════════════════════════════════════
        private DataRow DongDangChon()
        {
            if (dgvNhanVien.SelectedRows.Count == 0) return null;
            return dgvNhanVien.SelectedRows[0].Tag as DataRow;
        }

        private void HienChiTiet()
        {
            DataRow r = DongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;
            if (!co)
            {
                maNvChon = 0;
                return;
            }

            maNvChon = Convert.ToInt32(r["MANV"]);

            string ten = S(r["HOTEN"]);
            string chucVu = S(r["CHUCVU"]);
            string phongBan = S(r["PHONGBAN"]);
            string tt = S(r["TRANGTHAILAMVIEC"]);

            badgeAvatar.Text = VietTat(ten);
            badgeAvatar.Fill = tt == QuanLyHoSoNhanVienBUS.Ngung ? Xam : Indigo;
            lblHoTen.Text = ten;

            string congViec = chucVu.Length > 0 && phongBan.Length > 0 ? chucVu + "  ·  " + phongBan
                            : chucVu.Length > 0 ? chucVu
                            : phongBan.Length > 0 ? phongBan
                            : "Chưa có chức vụ / phòng ban";
            lblChucVuPhong.Text = congViec;

            lblMa.Text = S(r["MANVNOIBO"]);
            lblTrangThai.Text = TenTrangThai(tt);
            lblTrangThai.ForeColor = MauTrangThai(tt);
            lblNgaySinh.Text = Ngay(r["NGAYSINH"]);
            lblGioiTinh.Text = Hoac(S(r["GIOITINH"]));
            lblSdt.Text = Hoac(S(r["SDT"]));
            lblEmail.Text = Hoac(S(r["EMAILCONGVIEC"]));
            lblDiaChi.Text = Hoac(S(r["DIACHI"]));
            lblNgayVaoLam.Text = Ngay(r["NGAYVAOLAM"]);

            if (r["MATK"] == DBNull.Value)
            {
                lblTaiKhoan.Text = "Chưa có tài khoản";
                lblTaiKhoan.ForeColor = Slate;
            }
            else
            {
                string ttTk = S(r["TRANGTHAI_TK"]);
                lblTaiKhoan.Text = S(r["TENDANGNHAP"]) + "\n" + S(r["TENVAITRO"]) + "  ·  " + TenTrangThaiTaiKhoan(ttTk);
                lblTaiKhoan.ForeColor = ttTk == "HOAT_DONG" ? Ink : RoseDam;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string S(object o)
        {
            return o == null || o == DBNull.Value ? string.Empty : Convert.ToString(o);
        }

        private static string Hoac(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
        }

        private static string Ngay(object o)
        {
            if (o == null || o == DBNull.Value) return "—";
            return Convert.ToDateTime(o).ToString("dd/MM/yyyy");
        }

        private static string TenTrangThai(string ma)
        {
            switch (ma)
            {
                case QuanLyHoSoNhanVienBUS.DangLam: return "Đang làm việc";
                case QuanLyHoSoNhanVienBUS.Ngung: return "Ngừng hoạt động";
                default: return ma;
            }
        }

        private static Color MauTrangThai(string ma)
        {
            return ma == QuanLyHoSoNhanVienBUS.DangLam ? EmeraldDam : Slate;
        }

        private static string TenTrangThaiTaiKhoan(string ma)
        {
            switch (ma)
            {
                case "HOAT_DONG": return "Hoạt động";
                case "KHOA": return "Bị khóa";
                case "NGUNG": return "Ngừng sử dụng";
                default: return ma;
            }
        }

        /// <summary>Chữ viết tắt cho avatar: chữ cái đầu của từ đầu và từ cuối.</summary>
        private static string VietTat(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "?";
            string[] p = ten.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string s = p.Length == 1
                ? (p[0].Length > 1 ? p[0].Substring(0, 2) : p[0])
                : p[0].Substring(0, 1) + p[p.Length - 1].Substring(0, 1);
            return s.ToUpperInvariant();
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
