using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// 1.1.9 frmThongTinDonViGiaoDuc: Thông tin đơn vị giáo dục của Khách hàng (UC98 / FR57),
    /// trang nhúng trong pnlWorkspace của FrmMain.
    ///
    /// Giao diện nằm trong frmThongTinDonViGiaoDuc.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề trang, dòng cập nhật, nút Cập nhật thông tin và Làm mới
    ///   khungDonVi : thông tin đơn vị (lưới nhãn / giá trị trong tlpDonVi)
    ///   khungLienHe: danh sách người liên hệ (dgvLienHe) và nút Thêm / Sửa / Xóa
    ///
    /// Chỉ hiển thị và sửa dữ liệu của đơn vị gắn với tài khoản đang đăng nhập (TAIKHOAN.MAKH).
    /// Khách hàng tự sửa được: cấp học, mã số thuế, địa chỉ, tỉnh / thành phố, số điện thoại, email (FrmCapNhatThongTinDonVi)
    /// và người liên hệ (FrmThemSuaNguoiLienHeDonVi). Tên đơn vị, loại hình, mã khách hàng, trạng thái và nhân viên
    /// phụ trách do công ty quản lý nên chỉ xem. Dữ liệu tải ở luồng nền để không treo giao diện khi CSDL chậm.
    /// </summary>
    public partial class FrmThongTinDonViGiaoDuc : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private const string ChuaCo = "—";

        private readonly ThongTinDonViGiaoDucBUS bus = new ThongTinDonViGiaoDucBUS();
        private bool dangTai;
        private ThongTinDonViGiaoDucDTO duLieu;     // dữ liệu đang hiển thị; null nếu tài khoản chưa gắn đơn vị

        public FrmThongTinDonViGiaoDuc()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThongTinDonViGiaoDuc_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            CapNhatNut();
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (duLieu == null) return;
            using (FrmCapNhatThongTinDonVi f = new FrmCapNhatThongTinDonVi(duLieu))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu();
            }
        }

        private void btnThemLH_Click(object sender, EventArgs e)
        {
            if (duLieu == null) return;
            MoHopThoaiNguoiLienHe(null);
        }

        private void btnSuaLH_Click(object sender, EventArgs e)
        {
            DataRow dong = DongDangChon();
            if (dong != null) MoHopThoaiNguoiLienHe(dong);
        }

        private void dgvLienHe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || duLieu == null) return;
            DataRow dong = dgvLienHe.Rows[e.RowIndex].Tag as DataRow;
            if (dong != null) MoHopThoaiNguoiLienHe(dong);
        }

        private void dgvLienHe_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private async void btnXoaLH_Click(object sender, EventArgs e)
        {
            DataRow dong = DongDangChon();
            if (dong == null) return;

            string hoTen = Convert.ToString(dong["HOTEN"]);
            if (MessageBox.Show(this,
                    "Xóa người liên hệ \"" + hoTen + "\" khỏi đơn vị?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            int ma = Convert.ToInt32(dong["MANGUOILIENHE"]);
            btnXoaLH.Enabled = false;
            string loi;
            try
            {
                loi = await Task.Run(() => bus.XoaNguoiLienHe(ma));
            }
            finally
            {
                if (!IsDisposed) CapNhatNut();
            }
            if (IsDisposed) return;

            if (loi != null)
            {
                MessageBox.Show(this, loi, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu();
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu()
        {
            if (dangTai) return;

            dangTai = true;
            btnLamMoi.Enabled = false;
            CapNhatNut();

            try
            {
                ThongTinDonViGiaoDucDTO dto = await Task.Run(() =>
                {
                    int? maKh = bus.TimMaKhachHang();
                    return maKh.HasValue ? bus.LayDuLieu(maKh.Value) : null;
                });
                if (IsDisposed) return;

                duLieu = dto;
                if (dto == null)
                {
                    XoaHienThi();
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Tài khoản này chưa gắn với đơn vị khách hàng nào nên chưa có thông tin để hiển thị.";
                    return;
                }

                HienThi(dto);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Chỉ hiển thị dữ liệu của đơn vị bạn  ·  Cập nhật lúc " +
                                DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmThongTinDonViGiaoDuc] " + ex);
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
                    CapNhatNut();
                }
            }
        }

        private void HienThi(ThongTinDonViGiaoDucDTO d)
        {
            lblTen.Text = Hoac(d.TenDonVi);
            lblLoai.Text = d.LoaiDonVi == "CONG_LAP" ? "Công lập" : d.LoaiDonVi == "TU_THUC" ? "Tư thục" : ChuaCo;
            lblCapHoc.Text = Hoac(d.CapHoc);
            lblMst.Text = Hoac(d.MaSoThue);
            lblMa.Text = Hoac(d.MaKHNoiBo);
            lblSdt.Text = Hoac(d.Sdt);
            lblEmail.Text = Hoac(d.Email);
            lblDiaChi.Text = Hoac(d.DiaChi);
            lblTinh.Text = Hoac(d.TinhThanh);

            bool hoatDong = d.TrangThai == "HOAT_DONG";
            lblTrangThai.Text = hoatDong ? "Đang hoạt động" : d.TrangThai == "NGUNG_GIAO_DICH" ? "Ngừng giao dịch" : ChuaCo;
            lblTrangThai.ForeColor = hoatDong ? EmeraldDam : AmberDam;

            lblNv.Text = TomTatNhanVien(d);

            HienThiLienHe(d.NguoiLienHe);
        }

        private void XoaHienThi()
        {
            Label[] cacGiaTri = { lblTen, lblLoai, lblCapHoc, lblMst, lblMa, lblSdt, lblEmail, lblDiaChi, lblTinh, lblTrangThai, lblNv };
            foreach (Label l in cacGiaTri)
            {
                l.Text = ChuaCo;
                l.ForeColor = Ink;
            }
            HienThiLienHe(null);
        }

        private void HienThiLienHe(DataTable dt)
        {
            dgvLienHe.SuspendLayout();
            dgvLienHe.Rows.Clear();

            int so = dt == null ? 0 : dt.Rows.Count;
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    bool chinh = r["LALIENHECHINH"] != DBNull.Value && Convert.ToBoolean(r["LALIENHECHINH"]);
                    int i = dgvLienHe.Rows.Add(
                        Convert.ToString(r["HOTEN"]),
                        Chuoi(r, "CHUCVU"),
                        Chuoi(r, "SDT"),
                        Chuoi(r, "EMAIL"),
                        chinh ? "✓ Chính" : string.Empty,
                        Chuoi(r, "GHICHU"));
                    dgvLienHe.Rows[i].Tag = r;
                    dgvLienHe.Rows[i].Cells[4].Style.ForeColor = EmeraldDam;
                    dgvLienHe.Rows[i].Cells[5].ToolTipText = Chuoi(r, "GHICHU");
                }
            }

            dgvLienHe.ClearSelection();
            dgvLienHe.ResumeLayout();

            dgvLienHe.Visible = so > 0;
            lblKhongLienHe.Visible = so == 0;
            lblTieuDeLienHe.Text = "Người liên hệ" + (so > 0 ? "  (" + so + ")" : string.Empty);
            CapNhatNut();
        }

        // ════════════════════════════════════════════════════════════
        //  NGƯỜI LIÊN HỆ
        // ════════════════════════════════════════════════════════════
        private void MoHopThoaiNguoiLienHe(DataRow dongSua)
        {
            using (FrmThemSuaNguoiLienHeDonVi f = new FrmThemSuaNguoiLienHeDonVi(duLieu.TenDonVi, dongSua))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu();
            }
        }

        private DataRow DongDangChon()
        {
            if (dgvLienHe.SelectedRows.Count == 0) return null;
            return dgvLienHe.SelectedRows[0].Tag as DataRow;
        }

        /// <summary>Nút Cập nhật / Thêm cần có đơn vị; nút Sửa / Xóa cần thêm một người liên hệ đang chọn.</summary>
        private void CapNhatNut()
        {
            bool coDonVi = duLieu != null && !dangTai;
            bool coChon = coDonVi && dgvLienHe.SelectedRows.Count > 0;

            btnCapNhat.Enabled = coDonVi;
            btnThemLH.Enabled = coDonVi;
            btnSuaLH.Enabled = coChon;
            btnXoaLH.Enabled = coChon;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string TomTatNhanVien(ThongTinDonViGiaoDucDTO d)
        {
            if (string.IsNullOrWhiteSpace(d.TenNhanVienPhuTrach)) return ChuaCo;

            string s = d.TenNhanVienPhuTrach;
            if (!string.IsNullOrWhiteSpace(d.SdtNhanVienPhuTrach)) s += "  ·  " + d.SdtNhanVienPhuTrach;
            if (!string.IsNullOrWhiteSpace(d.EmailNhanVienPhuTrach)) s += "  ·  " + d.EmailNhanVienPhuTrach;
            return s;
        }

        private static string Hoac(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? ChuaCo : s;
        }

        private static string Chuoi(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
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
