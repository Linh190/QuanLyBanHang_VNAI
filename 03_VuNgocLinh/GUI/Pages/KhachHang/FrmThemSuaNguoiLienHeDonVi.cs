using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa người liên hệ của frmThongTinDonViGiaoDuc (UC98 / FR57).
    ///   Thêm mới : new FrmThemSuaNguoiLienHeDonVi(tenDonVi, null)
    ///   Sửa      : new FrmThemSuaNguoiLienHeDonVi(tenDonVi, dong)  (dong = DataRow trong ThongTinDonViGiaoDucDTO.NguoiLienHe)
    ///
    /// Khác FrmThemSuaNguoiLienHe của Quản lý kinh doanh: form này không nhận mã khách hàng.
    /// ThongTinDonViGiaoDucBUS tự gán mã đơn vị từ tài khoản đăng nhập nên khách hàng không thể ghi sang đơn vị khác.
    ///
    /// Giao diện nằm trong FrmThemSuaNguoiLienHeDonVi.Designer.cs (mở FrmThemSuaNguoiLienHeDonVi.cs [Design] để kéo thả / chỉnh sửa).
    /// Lưu thành công thì DialogResult = OK.
    /// </summary>
    public partial class FrmThemSuaNguoiLienHeDonVi : Form
    {
        private readonly ThongTinDonViGiaoDucBUS bus = new ThongTinDonViGiaoDucBUS();
        private readonly string tenDonVi;
        private readonly DataRow dongSua;      // null = thêm mới

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaNguoiLienHeDonVi() : this(string.Empty, null)
        {
        }

        public FrmThemSuaNguoiLienHeDonVi(string tenDonVi, DataRow dongSua)
        {
            this.tenDonVi = tenDonVi ?? string.Empty;
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaNguoiLienHeDonVi_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            lblPhuDe.Text = "Đơn vị: " + tenDonVi;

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

            // MaKH để mặc định: BUS gán từ tài khoản đăng nhập
            NguoiLienHeInput lh = new NguoiLienHeInput
            {
                MaNguoiLienHe = dongSua == null ? 0 : Convert.ToInt32(dongSua["MANGUOILIENHE"]),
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
