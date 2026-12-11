using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// 1.1.5 frmQuanLyTaiKhoan: Quản lý tài khoản (trang nhúng trong pnlWorkspace của FrmMain, vai trò ADMIN).
    ///
    /// Chức năng:
    ///   Xem        : danh sách (dgvTaiKhoan) + chi tiết tài khoản đang chọn (pnlChiTiet)
    ///   Tìm / lọc  : txtTimKiem (tên đăng nhập, chủ tài khoản, email, vai trò), cboVaiTroLoc, cboTrangThaiLoc
    ///   Thêm       : btnTaoMoi  -> FrmThemSuaTaiKhoan (chế độ tạo)
    ///   Cập nhật   : btnSuaEmail -> FrmThemSuaTaiKhoan (chế độ sửa email); cboVaiTroMoi + btnLuuVaiTro (đổi vai trò)
    ///   Khóa / mở  : btnKhoa (HOAT_DONG &lt;-&gt; KHOA); btnNgung (HOAT_DONG &lt;-&gt; NGUNG)
    ///   Mật khẩu   : btnDatLaiMatKhau (mật khẩu tạm ngẫu nhiên)
    ///   Xóa        : btnXoa (chỉ khi tài khoản chưa có bản ghi nhật ký; ngược lại dùng "Ngừng sử dụng")
    ///
    /// Giao diện nằm trong frmQuanLyTaiKhoan.Designer.cs (mở [Design] để kéo thả / chỉnh sửa).
    /// Nghiệp vụ ở QuanLyTaiKhoanBUS, truy vấn ở QuanLyTaiKhoanDAL; mọi thao tác ghi đều ghi NHATKY.
    /// </summary>
    public partial class FrmQuanLyTaiKhoan : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        private readonly QuanLyTaiKhoanBUS bus = new QuanLyTaiKhoanBUS();

        private DataTable dsTaiKhoan;       // toàn bộ tài khoản (chưa lọc)
        private DataTable dsVaiTro;
        private int maTkChon;               // MATK đang chọn (0 = chưa chọn), giữ lại sau khi tải lại
        private string chonTenDangNhap;     // sau khi tạo mới: chọn tài khoản có tên này
        private string thongBaoSauTai;      // thông báo thành công hiển thị ở lblPhuDe sau khi tải lại
        private bool dangTai;
        private bool canTaiLai;
        private bool dangNap;               // true: đang nạp lưới / bộ lọc, bỏ qua sự kiện thay đổi

        /// <summary>Mục trong ComboBox vai trò.</summary>
        private sealed class MucVaiTro
        {
            public readonly int Ma;
            public readonly string Ten;
            public MucVaiTro(int ma, string ten) { Ma = ma; Ten = ten; }
            public override string ToString() { return Ten; }
        }

        public FrmQuanLyTaiKhoan()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
            cboVaiTroLoc.SelectedIndex = 0;
            dangNap = false;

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

        private void cboVaiTroLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocLai();
        }

        private void cboTrangThaiLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocLai();
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet();
        }

        // ── Thêm ─────────────────────────────────────────────────────
        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaTaiKhoan f = new FrmThemSuaTaiKhoan())
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để chắc chắn thấy tài khoản vừa tạo
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                cboVaiTroLoc.SelectedIndex = 0;
                cboTrangThaiLoc.SelectedIndex = 0;
                dangNap = false;

                chonTenDangNhap = f.TenDangNhapMoi;
                thongBaoSauTai = "Đã tạo tài khoản " + f.TenDangNhapMoi + ".";
                TaiDuLieu();
            }
        }

        // ── Cập nhật ─────────────────────────────────────────────────
        private void btnSuaEmail_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            string ten = Convert.ToString(r["TENDANGNHAP"]);
            using (FrmThemSuaTaiKhoan f = new FrmThemSuaTaiKhoan(Convert.ToInt32(r["MATK"]), ten, Convert.ToString(r["EMAIL"])))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                thongBaoSauTai = "Đã cập nhật email của " + ten + ".";
                TaiDuLieu();
            }
        }

        private void btnLuuVaiTro_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            MucVaiTro moi = cboVaiTroMoi.SelectedItem as MucVaiTro;
            if (r == null || moi == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            if (moi.Ma == Convert.ToInt32(r["MAVAITRO"]))
            {
                MessageBox.Show("Vai trò được chọn trùng với vai trò hiện tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!XacNhan("Đổi vai trò của \"" + ten + "\" thành \"" + moi.Ten + "\"?\n" +
                         "Quyền truy cập của tài khoản sẽ thay đổi ngay ở lần đăng nhập sau.", "Đổi vai trò"))
                return;

            int maVaiTro = moi.Ma;
            ThucHien(() => bus.DoiVaiTro(matk, maVaiTro), "Đã đổi vai trò của " + ten + " thành " + moi.Ten + ".");
        }

        // ── Khóa / mở khóa / ngừng sử dụng ───────────────────────────
        private void btnKhoa_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            if (Convert.ToString(r["TRANGTHAI"]) == QuanLyTaiKhoanBUS.Khoa)
            {
                if (!XacNhan("Mở khóa tài khoản \"" + ten + "\"?\nBộ đếm đăng nhập sai sẽ được đặt lại.", "Mở khóa tài khoản"))
                    return;
                ThucHien(() => bus.DoiTrangThai(matk, QuanLyTaiKhoanBUS.HoatDong), "Đã mở khóa tài khoản " + ten + ".");
            }
            else
            {
                if (!XacNhan("Khóa tài khoản \"" + ten + "\"?\nNgười dùng sẽ không đăng nhập được cho đến khi được mở khóa.", "Khóa tài khoản"))
                    return;
                ThucHien(() => bus.DoiTrangThai(matk, QuanLyTaiKhoanBUS.Khoa), "Đã khóa tài khoản " + ten + ".");
            }
        }

        private void btnNgung_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            if (Convert.ToString(r["TRANGTHAI"]) == QuanLyTaiKhoanBUS.Ngung)
            {
                if (!XacNhan("Kích hoạt lại tài khoản \"" + ten + "\"?", "Kích hoạt lại"))
                    return;
                ThucHien(() => bus.DoiTrangThai(matk, QuanLyTaiKhoanBUS.HoatDong), "Đã kích hoạt lại tài khoản " + ten + ".");
            }
            else
            {
                if (!XacNhan("Ngừng sử dụng tài khoản \"" + ten + "\"?\nTài khoản không đăng nhập được nhưng lịch sử vẫn được giữ lại; có thể kích hoạt lại sau.",
                             "Ngừng sử dụng"))
                    return;
                ThucHien(() => bus.DoiTrangThai(matk, QuanLyTaiKhoanBUS.Ngung), "Đã ngừng sử dụng tài khoản " + ten + ".");
            }
        }

        // ── Đặt lại mật khẩu ─────────────────────────────────────────
        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            if (!XacNhan("Đặt lại mật khẩu của \"" + ten + "\"?\nHệ thống tạo mật khẩu tạm thời mới; mật khẩu cũ không còn dùng được.",
                         "Đặt lại mật khẩu"))
                return;

            string matKhauTam;
            string loi;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try { loi = bus.DatLaiMatKhau(matk, out matKhauTam); }
            finally { Cursor.Current = cu; }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool daSaoChep = false;
            try { Clipboard.SetText(matKhauTam); daSaoChep = true; }
            catch (Exception ex) { Debug.WriteLine("[frmQuanLyTaiKhoan] Clipboard: " + ex.Message); }

            MessageBox.Show(
                "Mật khẩu tạm của \"" + ten + "\":\n\n    " + matKhauTam + "\n\n" +
                (daSaoChep ? "Đã sao chép vào bộ nhớ tạm. " : string.Empty) +
                "Hãy chuyển cho người dùng và nhắc họ đổi mật khẩu sau khi đăng nhập.\n" +
                "Mật khẩu này chỉ hiển thị một lần.",
                "Đặt lại mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);

            thongBaoSauTai = "Đã đặt lại mật khẩu của " + ten + ".";
            TaiDuLieu();
        }

        // ── Xóa ──────────────────────────────────────────────────────
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            DialogResult kq = MessageBox.Show(
                "Xóa vĩnh viễn tài khoản \"" + ten + "\"?\n\nThao tác này không thể hoàn tác.\n" +
                "Nếu chỉ muốn chặn đăng nhập, hãy dùng \"Khóa\" hoặc \"Ngừng sử dụng\".",
                "Xóa tài khoản", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (kq != DialogResult.Yes) return;

            ThucHien(() => bus.XoaTaiKhoan(matk), "Đã xóa tài khoản " + ten + ".", false);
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
                DataTable vt = null;
                await Task.Run(() =>
                {
                    ds = bus.LayDanhSach();
                    vt = bus.LayVaiTro();
                });
                if (IsDisposed) return;

                dsTaiKhoan = ds;
                dsVaiTro = vt;
                NapLocVaiTro();
                HienThiDanhSach();

                bool coThongBao = thongBaoSauTai != null;
                lblPhuDe.ForeColor = coThongBao ? EmeraldDam : Slate;
                lblPhuDe.Text = coThongBao
                    ? thongBaoSauTai
                    : "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  " + ds.Rows.Count + " tài khoản";
                thongBaoSauTai = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyTaiKhoan] " + ex);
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
            if (dangNap || dsTaiKhoan == null) return;
            HienThiDanhSach();
        }

        /// <summary>Nạp danh sách vai trò vào bộ lọc, giữ lựa chọn hiện tại nếu còn.</summary>
        private void NapLocVaiTro()
        {
            string dangChon = cboVaiTroLoc.SelectedIndex > 0 ? cboVaiTroLoc.SelectedItem as string : null;

            dangNap = true;
            cboVaiTroLoc.Items.Clear();
            cboVaiTroLoc.Items.Add("Tất cả vai trò");
            foreach (DataRow v in dsVaiTro.Rows)
                cboVaiTroLoc.Items.Add(Convert.ToString(v["TENVAITRO"]));

            int i = dangChon == null ? 0 : cboVaiTroLoc.Items.IndexOf(dangChon);
            cboVaiTroLoc.SelectedIndex = i < 0 ? 0 : i;
            dangNap = false;
        }

        private string TrangThaiLoc()
        {
            switch (cboTrangThaiLoc.SelectedIndex)
            {
                case 1: return QuanLyTaiKhoanBUS.HoatDong;
                case 2: return QuanLyTaiKhoanBUS.Khoa;
                case 3: return QuanLyTaiKhoanBUS.Ngung;
                default: return null;
            }
        }

        /// <summary>Lọc (client) theo từ khóa, vai trò, trạng thái rồi đổ vào lưới; chọn lại dòng đang chọn.</summary>
        private void HienThiDanhSach()
        {
            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            string vaiTro = cboVaiTroLoc.SelectedIndex > 0 ? cboVaiTroLoc.SelectedItem as string : null;
            string trangThai = TrangThaiLoc();

            // Vừa tạo tài khoản mới: chọn nó
            if (chonTenDangNhap != null)
            {
                foreach (DataRow r in dsTaiKhoan.Rows)
                {
                    if (string.Equals(Convert.ToString(r["TENDANGNHAP"]), chonTenDangNhap, StringComparison.OrdinalIgnoreCase))
                    {
                        maTkChon = Convert.ToInt32(r["MATK"]);
                        break;
                    }
                }
                chonTenDangNhap = null;
            }

            dangNap = true;
            dgvTaiKhoan.SuspendLayout();
            dgvTaiKhoan.Rows.Clear();

            int hien = 0;
            int chonIndex = -1;
            foreach (DataRow r in dsTaiKhoan.Rows)
            {
                string ten = Convert.ToString(r["TENDANGNHAP"]);
                string chu = r["CHU_TK"] == DBNull.Value ? string.Empty : Convert.ToString(r["CHU_TK"]);
                string email = Convert.ToString(r["EMAIL"]);
                string tenVaiTro = Convert.ToString(r["TENVAITRO"]);
                string tt = Convert.ToString(r["TRANGTHAI"]);

                if (vaiTro != null && tenVaiTro != vaiTro) continue;
                if (trangThai != null && tt != trangThai) continue;
                if (tuKhoa.Length > 0 && !Bo(ten + " " + chu + " " + email + " " + tenVaiTro).Contains(tuKhoa)) continue;

                string cuoi = r["LANDANGNHAPCUOI"] == DBNull.Value
                    ? "Chưa đăng nhập"
                    : Convert.ToDateTime(r["LANDANGNHAPCUOI"]).ToString("dd/MM/yyyy HH:mm");

                int i = dgvTaiKhoan.Rows.Add(ten, chu, tenVaiTro, TenTrangThai(tt), cuoi);
                dgvTaiKhoan.Rows[i].Tag = r;
                dgvTaiKhoan.Rows[i].Cells[3].Style.ForeColor = MauTrangThai(tt);
                if (email.Length > 0) dgvTaiKhoan.Rows[i].Cells[0].ToolTipText = email;

                if (Convert.ToInt32(r["MATK"]) == maTkChon) chonIndex = i;
                hien++;
            }

            dgvTaiKhoan.ClearSelection();
            if (chonIndex >= 0)
            {
                dgvTaiKhoan.Rows[chonIndex].Selected = true;
                dgvTaiKhoan.CurrentCell = dgvTaiKhoan.Rows[chonIndex].Cells[0];
            }
            dgvTaiKhoan.ResumeLayout();
            dangNap = false;

            lblSoKetQua.Text = hien + " / " + dsTaiKhoan.Rows.Count + " tài khoản";
            HienChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT TÀI KHOẢN ĐANG CHỌN
        // ════════════════════════════════════════════════════════════
        private DataRow DongDangChon()
        {
            if (dgvTaiKhoan.SelectedRows.Count == 0) return null;
            return dgvTaiKhoan.SelectedRows[0].Tag as DataRow;
        }

        private static bool LaChinhMinh(DataRow r)
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id))
                return id == Convert.ToInt32(r["MATK"]);
            return string.Equals(Session.UserName, Convert.ToString(r["TENDANGNHAP"]), StringComparison.OrdinalIgnoreCase);
        }

        private void HienChiTiet()
        {
            DataRow r = DongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;
            if (!co)
            {
                maTkChon = 0;
                return;
            }

            maTkChon = Convert.ToInt32(r["MATK"]);

            string ten = Convert.ToString(r["TENDANGNHAP"]);
            string chu = r["CHU_TK"] == DBNull.Value ? string.Empty : Convert.ToString(r["CHU_TK"]);
            string ky = _02_VuNgocLinh.DAL.TaiKhoanDAL.ChuanHoaKyHieuVaiTro(
                Convert.ToString(r["KYHIEUVAITRO"]), Convert.ToString(r["TENVAITRO"]));
            string tt = Convert.ToString(r["TRANGTHAI"]);
            bool laNhanVien = Convert.ToString(r["LOAI_CHU"]) == "NHAN_VIEN";
            bool laChinhMinh = LaChinhMinh(r);

            badgeAvatar.Text = VietTat(chu.Length > 0 ? chu : ten);
            badgeAvatar.Fill = MauVaiTro(ky);
            lblTenDangNhap.Text = ten + (laChinhMinh ? "  (bạn)" : string.Empty);
            lblChuTaiKhoan.Text = (chu.Length > 0 ? chu : "—") + "  ·  " + (laNhanVien ? "Nhân viên" : "Khách hàng");
            lblEmail.Text = Convert.ToString(r["EMAIL"]);

            lblTrangThai.Text = TenTrangThai(tt);
            lblTrangThai.ForeColor = MauTrangThai(tt);

            int soSai = Convert.ToInt32(r["SOLANSAILIENTIEP"]);
            lblSoLanSai.Text = soSai.ToString(CultureInfo.InvariantCulture);
            lblSoLanSai.ForeColor = soSai > 0 ? RoseDam : Ink;

            lblDangNhapCuoi.Text = r["LANDANGNHAPCUOI"] == DBNull.Value
                ? "Chưa từng đăng nhập"
                : Convert.ToDateTime(r["LANDANGNHAPCUOI"]).ToString("dd/MM/yyyy HH:mm");
            lblNgayTao.Text = Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy HH:mm");

            NapVaiTroMoi(r, laChinhMinh);

            // Nút thao tác: tài khoản của chính mình không được khóa / ngừng / xóa / đổi vai trò
            btnKhoa.Text = tt == QuanLyTaiKhoanBUS.Khoa ? "Mở khóa" : "Khóa tài khoản";
            btnKhoa.Enabled = !laChinhMinh && tt != QuanLyTaiKhoanBUS.Ngung;
            btnNgung.Text = tt == QuanLyTaiKhoanBUS.Ngung ? "Kích hoạt lại" : "Ngừng sử dụng";
            btnNgung.Enabled = !laChinhMinh;
            btnDatLaiMatKhau.Enabled = !laChinhMinh;   // đổi mật khẩu của chính mình: dùng "Đổi mật khẩu" ở menu
            btnXoa.Enabled = !laChinhMinh;
        }

        /// <summary>Vai trò chọn được: nhân viên chỉ chọn vai trò nhân viên; khách hàng chỉ có vai trò Khách hàng.</summary>
        private void NapVaiTroMoi(DataRow r, bool laChinhMinh)
        {
            bool laKhach = r["MAKH"] != DBNull.Value;
            int maHienTai = Convert.ToInt32(r["MAVAITRO"]);

            cboVaiTroMoi.Items.Clear();
            MucVaiTro chon = null;
            foreach (DataRow v in dsVaiTro.Rows)
            {
                bool vaiTroKhach = _02_VuNgocLinh.DAL.TaiKhoanDAL.ChuanHoaKyHieuVaiTro(
                    Convert.ToString(v["KYHIEUVAITRO"]), Convert.ToString(v["TENVAITRO"])) == "KHACHHANG";
                if (laKhach != vaiTroKhach) continue;

                MucVaiTro m = new MucVaiTro(Convert.ToInt32(v["MAVAITRO"]), Convert.ToString(v["TENVAITRO"]));
                cboVaiTroMoi.Items.Add(m);
                if (m.Ma == maHienTai) chon = m;
            }

            if (chon != null) cboVaiTroMoi.SelectedItem = chon;
            else if (cboVaiTroMoi.Items.Count > 0) cboVaiTroMoi.SelectedIndex = 0;

            bool choSua = !laChinhMinh && !laKhach;
            cboVaiTroMoi.Enabled = choSua;
            btnLuuVaiTro.Enabled = choSua;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static bool XacNhan(string noiDung, string tieuDe)
        {
            return MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>
        /// Chạy một thao tác ghi của BUS (trả về chuỗi lỗi, null = thành công).
        /// Thành công: tải lại danh sách và hiện thông báo ở lblPhuDe.
        /// </summary>
        private void ThucHien(Func<string> hanhDong, string thongBao, bool giuChon = true)
        {
            string loi;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try { loi = hanhDong(); }
            finally { Cursor.Current = cu; }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!giuChon) maTkChon = 0;
            thongBaoSauTai = thongBao;
            TaiDuLieu();
        }

        private static string TenTrangThai(string ma)
        {
            switch (ma)
            {
                case QuanLyTaiKhoanBUS.HoatDong: return "Hoạt động";
                case QuanLyTaiKhoanBUS.Khoa: return "Bị khóa";
                case QuanLyTaiKhoanBUS.Ngung: return "Ngừng sử dụng";
                default: return ma;
            }
        }

        private static Color MauTrangThai(string ma)
        {
            switch (ma)
            {
                case QuanLyTaiKhoanBUS.HoatDong: return EmeraldDam;
                case QuanLyTaiKhoanBUS.Khoa: return RoseDam;
                default: return Slate;
            }
        }

        private static Color MauVaiTro(string ky)
        {
            switch (ky)
            {
                case "ADMIN": return Color.FromArgb(99, 102, 241);
                case "QLKD": return Color.FromArgb(139, 92, 246);
                case "NVKD": return Color.FromArgb(16, 185, 129);
                case "KETOAN": return Color.FromArgb(245, 158, 11);
                default: return Color.FromArgb(14, 165, 233);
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
