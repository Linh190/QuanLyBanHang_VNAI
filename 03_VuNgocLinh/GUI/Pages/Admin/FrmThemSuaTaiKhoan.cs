using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// Hộp thoại của frmQuanLyTaiKhoan, có hai chế độ:
    ///   Tạo : chọn loại chủ (nhân viên / khách hàng chưa có tài khoản), vai trò, tên đăng nhập, email, mật khẩu ban đầu.
    ///   Sửa : chỉ đổi email của một tài khoản có sẵn (tên đăng nhập chỉ đọc).
    /// Giao diện nằm trong FrmThemSuaTaiKhoan.Designer.cs. Nghiệp vụ ở QuanLyTaiKhoanBUS (trả về chuỗi lỗi, null = thành công).
    /// </summary>
    public partial class FrmThemSuaTaiKhoan : Form
    {
        private readonly QuanLyTaiKhoanBUS bus = new QuanLyTaiKhoanBUS();

        private bool cheDoSua;
        private int maTkSua;
        private DataTable dsVaiTro;
        private bool dangNap;               // đang nạp dữ liệu vào combobox: bỏ qua sự kiện thay đổi
        private bool dangGoiY;              // đang tự điền tên đăng nhập
        private bool tenDangNhapTuDong;     // tên đăng nhập đang là gợi ý (người dùng chưa tự sửa)

        /// <summary>Tên đăng nhập vừa tạo (chế độ Tạo) — dùng để chọn lại dòng đó trong danh sách.</summary>
        public string TenDangNhapMoi { get; private set; }

        /// <summary>Mục trong ComboBox (chủ tài khoản hoặc vai trò).</summary>
        private sealed class MucChon
        {
            public readonly int Ma;
            public readonly string Ten;
            public readonly string Email;
            public MucChon(int ma, string ten, string email) { Ma = ma; Ten = ten; Email = email ?? string.Empty; }
            public override string ToString() { return Ten; }
        }

        /// <summary>Chế độ tạo tài khoản mới.</summary>
        public FrmThemSuaTaiKhoan()
        {
            InitializeComponent();
        }

        /// <summary>Chế độ sửa email của tài khoản matk.</summary>
        public FrmThemSuaTaiKhoan(int matk, string tenDangNhap, string email) : this()
        {
            cheDoSua = true;
            maTkSua = matk;
            txtTenDangNhap.Text = tenDangNhap ?? string.Empty;
            txtEmail.Text = email ?? string.Empty;
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaTaiKhoan_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (cheDoSua) ApDungCheDoSua();
            else ApDungCheDoTao();

            ChinhChieuCao();
        }

        private void rbLoaiChu_CheckedChanged(object sender, EventArgs e)
        {
            // Mỗi lần đổi nhóm có hai sự kiện (nút bỏ chọn + nút được chọn): chỉ xử lý nút được chọn
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked || cheDoSua || dangNap) return;

            AnLoi();
            NapChu();
        }

        private void cboChu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;

            MucChon m = cboChu.SelectedItem as MucChon;
            if (m == null) return;

            // Gợi ý email của chủ tài khoản; quản trị viên có thể sửa lại
            txtEmail.Text = m.Email;

            if (txtTenDangNhap.Text.Length == 0 || tenDangNhapTuDong)
            {
                dangGoiY = true;
                txtTenDangNhap.Text = GoiYTenDangNhap(m.Email);
                dangGoiY = false;
                tenDangNhapTuDong = txtTenDangNhap.Text.Length > 0;
            }
        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {
            // Người dùng tự gõ: không ghi đè bằng gợi ý nữa
            if (!dangGoiY) tenDangNhapTuDong = false;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            bool hien = chkHienMatKhau.Checked;
            txtMatKhau.UseSystemPasswordChar = !hien;
            txtNhapLai.UseSystemPasswordChar = !hien;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            AnLoi();

            string loi;
            btnLuu.Enabled = false;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                if (cheDoSua)
                {
                    loi = bus.DoiEmail(maTkSua, txtEmail.Text);
                }
                else
                {
                    MucChon chu = cboChu.SelectedItem as MucChon;
                    MucChon vaiTro = cboVaiTro.SelectedItem as MucChon;
                    if (chu == null) loi = "Hãy chọn chủ tài khoản.";
                    else if (vaiTro == null) loi = "Hãy chọn vai trò.";
                    else
                        loi = bus.TaoTaiKhoan(rbNhanVien.Checked, chu.Ma, vaiTro.Ma,
                            txtTenDangNhap.Text, txtEmail.Text, txtMatKhau.Text, txtNhapLai.Text);
                }
            }
            finally
            {
                Cursor.Current = cu;
                btnLuu.Enabled = true;
            }

            if (loi != null)
            {
                HienLoi(loi);
                return;
            }

            TenDangNhapMoi = txtTenDangNhap.Text.Trim();
            DialogResult = DialogResult.OK;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        // ════════════════════════════════════════════════════════════
        //  CHẾ ĐỘ HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        private void ApDungCheDoTao()
        {
            Text = "Tạo tài khoản";
            lblTieuDe.Text = "Tạo tài khoản mới";
            lblPhuDe.Text = "Chọn chủ tài khoản (chưa có tài khoản), vai trò và mật khẩu ban đầu.";
            btnLuu.Text = "Tạo tài khoản";

            try
            {
                dsVaiTro = bus.LayVaiTro();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmThemSuaTaiKhoan] " + ex);
                HienLoi("Không tải được danh sách vai trò: " + Ngan(ex));
                btnLuu.Enabled = false;
                return;
            }

            NapChu();
        }

        private void ApDungCheDoSua()
        {
            Text = "Sửa email tài khoản";
            lblTieuDe.Text = "Cập nhật email";
            lblPhuDe.Text = "Tài khoản: " + txtTenDangNhap.Text;
            btnLuu.Text = "Lưu";

            hangLoai.Visible = false;
            hangChu.Visible = false;
            hangVaiTro.Visible = false;
            hangMatKhau.Visible = false;
            hangNhapLai.Visible = false;
            hangHien.Visible = false;

            lblNhanTenDN.Text = "Tên đăng nhập (không đổi được)";
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.BackColor = Color.FromArgb(241, 245, 249);
            lblNhanEmail.Text = "Email";
            txtEmail.Focus();
        }

        // ════════════════════════════════════════════════════════════
        //  NẠP DỮ LIỆU (CHẾ ĐỘ TẠO)
        // ════════════════════════════════════════════════════════════
        /// <summary>Nạp danh sách chủ tài khoản theo loại đang chọn, rồi nạp vai trò tương ứng.</summary>
        private void NapChu()
        {
            bool laNhanVien = rbNhanVien.Checked;
            lblNhanChu.Text = laNhanVien ? "Nhân viên" : "Khách hàng (đơn vị giáo dục)";

            dangNap = true;
            cboChu.Items.Clear();
            try
            {
                DataTable dt = laNhanVien ? bus.LayNhanVienChuaCoTaiKhoan() : bus.LayKhachHangChuaCoTaiKhoan();
                foreach (DataRow r in dt.Rows)
                {
                    if (laNhanVien)
                    {
                        cboChu.Items.Add(new MucChon(
                            Convert.ToInt32(r["MANV"]),
                            Convert.ToString(r["HOTEN"]) + "  (" + Convert.ToString(r["MANVNOIBO"]) + ")",
                            r["EMAILCONGVIEC"] == DBNull.Value ? null : Convert.ToString(r["EMAILCONGVIEC"])));
                    }
                    else
                    {
                        cboChu.Items.Add(new MucChon(
                            Convert.ToInt32(r["MAKH"]),
                            Convert.ToString(r["TENDONVI"]),
                            r["EMAIL"] == DBNull.Value ? null : Convert.ToString(r["EMAIL"])));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmThemSuaTaiKhoan] " + ex);
                HienLoi("Không tải được danh sách chủ tài khoản: " + Ngan(ex));
            }

            NapVaiTro(laNhanVien);
            dangNap = false;

            // Xóa dữ liệu của lần chọn trước
            tenDangNhapTuDong = false;
            dangGoiY = true;
            txtTenDangNhap.Text = string.Empty;
            dangGoiY = false;
            txtEmail.Text = string.Empty;

            bool coChu = cboChu.Items.Count > 0;
            btnLuu.Enabled = coChu;
            if (coChu)
            {
                cboChu.SelectedIndex = 0;   // kích hoạt cboChu_SelectedIndexChanged: gợi ý email, tên đăng nhập
            }
            else
            {
                HienLoi(laNhanVien
                    ? "Tất cả nhân viên đang làm việc đều đã có tài khoản."
                    : "Tất cả khách hàng đang hoạt động đều đã có tài khoản.");
            }
        }

        /// <summary>Nhân viên: mọi vai trò trừ Khách hàng. Khách hàng: chỉ vai trò Khách hàng.</summary>
        private void NapVaiTro(bool laNhanVien)
        {
            cboVaiTro.Items.Clear();
            if (dsVaiTro == null) return;

            MucChon macDinh = null;
            foreach (DataRow v in dsVaiTro.Rows)
            {
                string ky = _02_VuNgocLinh.DAL.TaiKhoanDAL.ChuanHoaKyHieuVaiTro(
                    Convert.ToString(v["KYHIEUVAITRO"]), Convert.ToString(v["TENVAITRO"]));
                if (laNhanVien == (ky == "KHACHHANG")) continue;

                MucChon m = new MucChon(Convert.ToInt32(v["MAVAITRO"]), Convert.ToString(v["TENVAITRO"]), null);
                cboVaiTro.Items.Add(m);
                if (macDinh == null || ky == "NVKD") macDinh = m;   // mặc định: nhân viên kinh doanh
            }

            if (macDinh != null) cboVaiTro.SelectedItem = macDinh;
            cboVaiTro.Enabled = laNhanVien;   // khách hàng chỉ có một vai trò
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private void HienLoi(string noiDung)
        {
            lblLoi.Text = noiDung;
            lblLoi.Visible = true;
            ChinhChieuCao();
        }

        private void AnLoi()
        {
            if (!lblLoi.Visible) return;
            lblLoi.Visible = false;
            ChinhChieuCao();
        }

        /// <summary>Chiều cao hộp thoại = tiêu đề + các dòng đang hiện + chân nút (dòng ẩn không chiếm chỗ).</summary>
        private void ChinhChieuCao()
        {
            int h = flpNoiDung.Padding.Vertical;
            foreach (Control c in flpNoiDung.Controls)
            {
                if (c.Visible) h += c.Height + c.Margin.Vertical;
            }
            h += 12;
            ClientSize = new Size(ClientSize.Width, pnlTieuDe.Height + h + pnlChan.Height);
        }

        /// <summary>Gợi ý tên đăng nhập từ phần trước @ của email (chữ thường, chỉ a-z 0-9 _ .). Rỗng nếu ngắn hơn 4 ký tự.</summary>
        private static string GoiYTenDangNhap(string email)
        {
            if (string.IsNullOrEmpty(email)) return string.Empty;
            int at = email.IndexOf('@');
            string goc = (at > 0 ? email.Substring(0, at) : email).ToLowerInvariant();

            StringBuilder sb = new StringBuilder();
            foreach (char c in goc)
            {
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_' || c == '.')
                    sb.Append(c);
            }

            string kq = sb.ToString();
            if (kq.Length > 50) kq = kq.Substring(0, 50);
            return kq.Length >= 4 ? kq : string.Empty;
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
