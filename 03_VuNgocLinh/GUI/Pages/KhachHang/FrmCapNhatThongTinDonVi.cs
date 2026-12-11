using System;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// Hộp thoại Cập nhật thông tin đơn vị của frmThongTinDonViGiaoDuc (UC98 / FR57).
    ///   new FrmCapNhatThongTinDonVi(duLieu)  (duLieu = ThongTinDonViGiaoDucDTO đang hiển thị)
    ///
    /// Khách hàng chỉ sửa được: cấp học, mã số thuế, địa chỉ, tỉnh / thành phố, số điện thoại, email.
    /// Tên đơn vị, loại đơn vị, mã khách hàng, trạng thái và nhân viên phụ trách do công ty quản lý nên không có ở đây.
    /// Mã đơn vị khách hàng không truyền từ form: ThongTinDonViGiaoDucBUS tự lấy từ tài khoản đăng nhập.
    ///
    /// Giao diện nằm trong FrmCapNhatThongTinDonVi.Designer.cs (mở FrmCapNhatThongTinDonVi.cs [Design] để kéo thả / chỉnh sửa).
    /// Lưu thành công thì DialogResult = OK.
    /// </summary>
    public partial class FrmCapNhatThongTinDonVi : Form
    {
        private readonly ThongTinDonViGiaoDucBUS bus = new ThongTinDonViGiaoDucBUS();
        private readonly ThongTinDonViGiaoDucDTO duLieu;

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmCapNhatThongTinDonVi() : this(null)
        {
        }

        public FrmCapNhatThongTinDonVi(ThongTinDonViGiaoDucDTO duLieu)
        {
            this.duLieu = duLieu;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmCapNhatThongTinDonVi_Load(object sender, EventArgs e)
        {
            if (DesignMode || duLieu == null) return;

            lblPhuDe.Text = "Đơn vị: " + duLieu.TenDonVi;
            cboCapHoc.Text = duLieu.CapHoc;
            txtMaSoThue.Text = duLieu.MaSoThue;
            txtDiaChi.Text = duLieu.DiaChi;
            txtTinhThanh.Text = duLieu.TinhThanh;
            txtSdt.Text = duLieu.Sdt;
            txtEmail.Text = duLieu.Email;
            txtDiaChi.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            CapNhatDonViInput d = new CapNhatDonViInput
            {
                CapHoc = cboCapHoc.Text,
                MaSoThue = txtMaSoThue.Text,
                DiaChi = txtDiaChi.Text,
                TinhThanh = txtTinhThanh.Text,
                Sdt = txtSdt.Text,
                Email = txtEmail.Text
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                loi = bus.CapNhatDonVi(d);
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
    }
}
