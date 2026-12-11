using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// 1.1.5 frmAdminTongQuan: Tổng quan quản trị viên hệ thống (trang nhúng trong pnlWorkspace của FrmMain).
    ///
    /// Giao diện nằm trong FrmAdminTongQuan.Designer.cs (mở FrmAdminTongQuan.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   tlpThe     : 6 thẻ chỉ số (theTong, theHoatDong, theKhoa, theNgung, theNhanVien, theSai24h)
    ///   tlpNoiDung : khungVaiTro (biểu đồ chartVaiTro), khungKhoa (dgvKhoa), khungNhatKy (dgvNhatKy)
    ///
    /// Đây là trang con: thanh bên (sidebar), menu và thanh tiêu đề chung của ứng dụng nằm ở FrmMain
    /// (mở FrmMain.cs [Design]); FrmMain nhúng form này vào vùng nội dung pnlWorkspace.
    ///
    /// Dữ liệu tải ở luồng nền (không treo giao diện khi CSDL chậm) và tự làm mới mỗi 60 giây (tmrLamMoi).
    /// </summary>
    public partial class FrmAdminTongQuan : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);

        private const int SoDongNhatKy = 20;

        private readonly AdminTongQuanBUS bus = new AdminTongQuanBUS();
        private bool dangTai;

        public FrmAdminTongQuan()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmAdminTongQuan_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            TaiDuLieu();
            tmrLamMoi.Start();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void tmrLamMoi_Tick(object sender, EventArgs e)
        {
            if (Visible) TaiDuLieu();
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu()
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                AdminTongQuanDTO dto = await Task.Run(() => bus.LayDuLieu(SoDongNhatKy));
                if (IsDisposed) return;

                HienThi(dto);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  tự làm mới mỗi 60 giây";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmAdminTongQuan] " + ex);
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

        private void HienThi(AdminTongQuanDTO d)
        {
            lblTong.Text = d.TongTaiKhoan.ToString("N0");
            lblHoatDong.Text = d.TaiKhoanHoatDong.ToString("N0");
            lblKhoa.Text = d.TaiKhoanBiKhoa.ToString("N0");
            lblNgung.Text = d.TaiKhoanNgung.ToString("N0");
            lblNhanVien.Text = d.NhanVienDangLam.ToString("N0");
            lblSai24h.Text = d.DangNhapSai24h.ToString("N0");

            // Có tài khoản bị khóa / đăng nhập sai: tô đỏ để quản trị viên chú ý
            lblKhoa.ForeColor = d.TaiKhoanBiKhoa > 0 ? RoseDam : Ink;
            lblSai24h.ForeColor = d.DangNhapSai24h > 0 ? RoseDam : Ink;

            HienThiVaiTro(d.TheoVaiTro);
            HienThiTaiKhoanBiKhoa(d.BiKhoa);
            HienThiNhatKy(d.NhatKyGanDay);
        }

        private void HienThiVaiTro(DataTable dt)
        {
            List<VnaiBarItem> ds = new List<VnaiBarItem>();
            foreach (DataRow r in dt.Rows)
            {
                int soKhoa = r["SO_KHOA"] == DBNull.Value ? 0 : Convert.ToInt32(r["SO_KHOA"]);
                ds.Add(new VnaiBarItem(
                    Convert.ToString(r["TENVAITRO"]),
                    Convert.ToInt32(r["SO_TK"]),
                    soKhoa > 0 ? soKhoa + " khóa" : null));
            }
            BieuDoNgang.Nap(chartVaiTro, ds);
        }

        private void HienThiTaiKhoanBiKhoa(DataTable dt)
        {
            dgvKhoa.SuspendLayout();
            dgvKhoa.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string cuoi = r["LANDANGNHAPCUOI"] == DBNull.Value
                    ? "Chưa từng đăng nhập"
                    : Convert.ToDateTime(r["LANDANGNHAPCUOI"]).ToString("dd/MM/yyyy HH:mm");

                int i = dgvKhoa.Rows.Add(
                    Convert.ToString(r["TENDANGNHAP"]),
                    Convert.ToString(r["TENVAITRO"]),
                    Convert.ToString(r["SOLANSAILIENTIEP"]),
                    cuoi);

                // Chủ tài khoản (họ tên nhân viên / tên đơn vị) hiện khi rê chuột vào tên đăng nhập
                string chu = r["CHU_TK"] == DBNull.Value ? string.Empty : Convert.ToString(r["CHU_TK"]);
                if (chu.Length > 0) dgvKhoa.Rows[i].Cells[0].ToolTipText = chu;
            }

            dgvKhoa.ClearSelection();
            dgvKhoa.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvKhoa.Visible = coDong;
            lblKhongKhoa.Visible = !coDong;
            lblTieuDeKhoa.Text = "Tài khoản bị khóa" + (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
        }

        private void HienThiNhatKy(DataTable dt)
        {
            dgvNhatKy.SuspendLayout();
            dgvNhatKy.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string ma = Convert.ToString(r["HANHDONG"]);
                string taiKhoan = r["TENDANGNHAP"] == DBNull.Value ? "(không xác định)" : Convert.ToString(r["TENDANGNHAP"]);
                string doiTuong = r["DOITUONGTACDONG"] == DBNull.Value ? string.Empty : Convert.ToString(r["DOITUONGTACDONG"]);
                string ghiChu = r["GHICHU"] == DBNull.Value ? string.Empty : Convert.ToString(r["GHICHU"]);

                int i = dgvNhatKy.Rows.Add(
                    Convert.ToDateTime(r["THOIGIAN"]).ToString("dd/MM/yyyy HH:mm:ss"),
                    taiKhoan,
                    TenHanhDong(ma),
                    doiTuong,
                    ghiChu);

                dgvNhatKy.Rows[i].Cells[2].Style.ForeColor = MauHanhDong(ma);
                if (ghiChu.Length > 0) dgvNhatKy.Rows[i].Cells[4].ToolTipText = ghiChu;
            }

            dgvNhatKy.ClearSelection();
            dgvNhatKy.ResumeLayout();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string TenHanhDong(string ma)
        {
            switch (ma)
            {
                case "DANG_NHAP": return "Đăng nhập";
                case "DANG_XUAT": return "Đăng xuất";
                case "DANG_NHAP_THAT_BAI": return "Đăng nhập thất bại";
                case "KHOA_TAI_KHOAN": return "Khóa tài khoản";
                case "NANG_CAP_MAT_KHAU": return "Nâng cấp mật khẩu";
                case "THEM": return "Thêm";
                case "SUA": return "Sửa";
                case "XOA": return "Xóa";
                case "DUYET": return "Duyệt";
                case "TU_CHOI": return "Từ chối";
                default: return ma;
            }
        }

        private static Color MauHanhDong(string ma)
        {
            switch (ma)
            {
                case "DANG_NHAP_THAT_BAI":
                case "KHOA_TAI_KHOAN":
                case "XOA":
                case "TU_CHOI":
                    return RoseDam;
                case "DANG_NHAP":
                case "DUYET":
                    return EmeraldDam;
                default:
                    return Color.FromArgb(30, 41, 59);
            }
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
