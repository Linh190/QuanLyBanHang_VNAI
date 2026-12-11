using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa người liên hệ của một khách hàng (frmQuanLyKhachHang).
    ///   Thêm mới : new FrmThemSuaNguoiLienHe(maKH, tenDonVi, null)
    ///   Sửa      : new FrmThemSuaNguoiLienHe(maKH, tenDonVi, dong)  (dong = DataRow từ QuanLyKhachHangBUS.LayNguoiLienHe)
    /// Giao diện nằm trong FrmThemSuaNguoiLienHe.Designer.cs. Lưu thành công thì DialogResult = OK.
    /// </summary>
    public partial class FrmThemSuaNguoiLienHe : Form
    {
        private readonly QuanLyKhachHangBUS bus = new QuanLyKhachHangBUS();
        private readonly int maKH;
        private readonly string tenDonVi;
        private readonly DataRow dongSua;      // null = thêm mới

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaNguoiLienHe() : this(0, string.Empty, null)
        {
        }

        public FrmThemSuaNguoiLienHe(int maKH, string tenDonVi, DataRow dongSua)
        {
            this.maKH = maKH;
            this.tenDonVi = tenDonVi ?? string.Empty;
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaNguoiLienHe_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            lblPhuDe.Text = "Khách hàng: " + tenDonVi;

            if (dongSua == null)
            {
                txtHoTen.Focus();
                return;
            }

            Text = "Sửa người liên hệ";
            lblTieuDe.Text = "Sửa người liên hệ";
            txtHoTen.Text = Chuoi("HOTEN");
            txtChucVu.Text = Chuoi("CHUCVU");
            txtSdt.Text = Chuoi("SDT");
            txtEmail.Text = Chuoi("EMAIL");
            txtGhiChu.Text = Chuoi("GHICHU");
            chkLienHeChinh.Checked = dongSua["LALIENHECHINH"] != DBNull.Value && Convert.ToBoolean(dongSua["LALIENHECHINH"]);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            NguoiLienHeInput lh = new NguoiLienHeInput
            {
                MaNguoiLienHe = dongSua == null ? 0 : Convert.ToInt32(dongSua["MANGUOILIENHE"]),
                MaKH = maKH,
                HoTen = txtHoTen.Text,
                ChucVu = txtChucVu.Text,
                Sdt = txtSdt.Text,
                Email = txtEmail.Text,
                GhiChu = txtGhiChu.Text,
                LaLienHeChinh = chkLienHeChinh.Checked
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                loi = bus.LuuNguoiLienHe(lh);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLuu.Enabled = true;
            }

            if (loi != null)
            {
                lblLoi.Text = loi;
                return;
            }
            DialogResult = DialogResult.OK;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private string Chuoi(string cot)
        {
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
        }
    }
}
