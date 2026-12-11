using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Popups
{
    /// <summary>
    /// 1.1.4 FrmThaydoithongtin: nhân sự công ty (ADMIN, QLKD, NVKD, KETOAN) tự cập nhật thông tin cá nhân.
    /// Khách hàng dùng FrmThaydoithongtinKH, không dùng form này.
    ///
    /// Tự sửa được : giới tính, ngày sinh, số điện thoại, email công việc, địa chỉ.
    /// Chỉ xem     : mã nhân viên, họ tên, vai trò, chức vụ, phòng ban, ngày vào làm, tên đăng nhập
    ///               (do Admin quản lý ở frmQuanLyHoSoNhanVien / frmQuanLyTaiKhoan).
    /// Chỉ sửa được hồ sơ của chính mình; mọi thay đổi được ghi vào NHATKY (xem QuanLyHoSoNhanVienBUS).
    /// </summary>
    public partial class FrmThaydoithongtin : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        private readonly QuanLyHoSoNhanVienBUS bus = new QuanLyHoSoNhanVienBUS();
        private readonly string maNvYeuCau;
        private int maNv;

        public FrmThaydoithongtin()
        {
            InitializeComponent();
        }

        /// <param name="maNhanVien">NHANVIEN.MANV (dạng chuỗi); bỏ trống thì lấy từ phiên đăng nhập.</param>
        /// <param name="tenDangNhap">Không còn dùng (tên đăng nhập chỉ xem); giữ để không đổi chỗ gọi.</param>
        public FrmThaydoithongtin(string maNhanVien, string tenDangNhap = null) : this()
        {
            maNvYeuCau = maNhanVien;
        }

        private void FrmThaydoithongtin_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            string ma = string.IsNullOrWhiteSpace(maNvYeuCau) ? Session.MaNhanVien : maNvYeuCau;
            if (!int.TryParse(ma, out maNv))
            {
                TuChoi("Không xác định được hồ sơ nhân viên của tài khoản này.");
                return;
            }

            string loiQuyen = bus.KiemTraQuyenTuSua(maNv);
            if (loiQuyen != null)
            {
                TuChoi(loiQuyen);
                return;
            }

            dtpNgaySinh.MinDate = new DateTime(1900, 1, 1);
            dtpNgaySinh.MaxDate = DateTime.Today;
            TaiDuLieu();
        }

        private void TuChoi(string lyDo)
        {
            MessageBox.Show(lyDo, "Không thể mở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TaiDuLieu()
        {
            try
            {
                DataRow r = bus.LayHoSoCaNhan(maNv);
                if (r == null)
                {
                    TuChoi("Không tìm thấy hồ sơ nhân viên.");
                    return;
                }

                string hoTen = Convert.ToString(r["HOTEN"]);
                string maNoiBo = Convert.ToString(r["MANVNOIBO"]);
                string vaiTro = r["TENVAITRO"] == DBNull.Value ? null : Convert.ToString(r["TENVAITRO"]);

                // Phần đầu
                badgeAvatar.Text = VietTat(hoTen);
                lblHoTenDau.Text = hoTen;
                lblVaiTroDau.Text = maNoiBo + (vaiTro == null ? string.Empty : "  ·  " + vaiTro);

                // Phần chỉ xem
                lblMaNv.Text = maNoiBo;
                lblHoTen.Text = hoTen;
                lblVaiTro.Text = HoacGach(vaiTro);
                lblChucVu.Text = HoacGach(r["CHUCVU"]);
                lblPhongBan.Text = HoacGach(r["PHONGBAN"]);
                lblNgayVaoLam.Text = r["NGAYVAOLAM"] == DBNull.Value
                    ? "—" : Convert.ToDateTime(r["NGAYVAOLAM"]).ToString("dd/MM/yyyy");
                lblTenDangNhap.Text = HoacGach(r["TENDANGNHAP"]);

                // Phần được sửa
                int viTri = cboGioiTinh.Items.IndexOf(r["GIOITINH"] == DBNull.Value ? string.Empty : Convert.ToString(r["GIOITINH"]));
                cboGioiTinh.SelectedIndex = viTri;

                if (r["NGAYSINH"] == DBNull.Value)
                {
                    dtpNgaySinh.Checked = false;
                }
                else
                {
                    DateTime ns = Convert.ToDateTime(r["NGAYSINH"]).Date;
                    if (ns > dtpNgaySinh.MaxDate) ns = dtpNgaySinh.MaxDate;
                    if (ns < dtpNgaySinh.MinDate) ns = dtpNgaySinh.MinDate;
                    dtpNgaySinh.Value = ns;
                    dtpNgaySinh.Checked = true;
                }

                txtSdt.Text = r["SDT"] == DBNull.Value ? string.Empty : Convert.ToString(r["SDT"]);
                txtEmail.Text = r["EMAILCONGVIEC"] == DBNull.Value ? string.Empty : Convert.ToString(r["EMAILCONGVIEC"]);
                txtDiaChi.Text = r["DIACHI"] == DBNull.Value ? string.Empty : Convert.ToString(r["DIACHI"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được hồ sơ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            HienThongBao(null, true);

            DateTime? ngaySinh = dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value.Date : null;
            string gioiTinh = cboGioiTinh.SelectedIndex >= 0 ? Convert.ToString(cboGioiTinh.SelectedItem) : null;

            string loi;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                loi = bus.TuCapNhatThongTin(maNv, ngaySinh, gioiTinh, txtDiaChi.Text, txtSdt.Text, txtEmail.Text);
            }
            finally
            {
                Cursor.Current = cu;
            }

            if (loi == null)
            {
                MessageBox.Show("Đã cập nhật thông tin cá nhân.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            // "Không thay đổi" không phải lỗi nên không tô đỏ
            HienThongBao(loi, loi != QuanLyHoSoNhanVienBUS.KhongThayDoi);
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private void HienThongBao(string noiDung, bool laLoi)
        {
            lblLoi.ForeColor = laLoi ? RoseDam : Slate;
            lblLoi.Text = noiDung ?? string.Empty;
        }

        private static string HoacGach(object v)
        {
            string s = v == null || v == DBNull.Value ? null : Convert.ToString(v);
            return string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();
        }

        /// <summary>Chữ viết tắt cho ảnh đại diện: chữ cái đầu của hai từ cuối trong họ tên.</summary>
        private static string VietTat(string hoTen)
        {
            string[] tu = (hoTen ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 0) return "?";
            if (tu.Length == 1) return tu[0].Substring(0, 1).ToUpper();
            return (tu[tu.Length - 2].Substring(0, 1) + tu[tu.Length - 1].Substring(0, 1)).ToUpper();
        }
    }
}
