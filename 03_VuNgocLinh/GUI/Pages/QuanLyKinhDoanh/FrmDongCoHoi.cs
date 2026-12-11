using System;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại đóng một cơ hội đang mở (mở từ frmQuanLyCoHoi): chọn kết quả Thành công / Thất bại / Đóng.
    /// Thất bại bắt buộc có lý do; hai kết quả còn lại có thể ghi chú thêm.
    ///   new FrmDongCoHoi(maCH, tenCoHoi)
    ///
    /// Giao diện nằm trong FrmDongCoHoi.Designer.cs (mở FrmDongCoHoi.cs [Design] để kéo thả / chỉnh sửa).
    /// </summary>
    public partial class FrmDongCoHoi : Form
    {
        private readonly QuanLyCoHoiBUS bus = new QuanLyCoHoiBUS();
        private readonly int maCH;
        private readonly string tenCoHoi;

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmDongCoHoi() : this(0, string.Empty)
        {
        }

        public FrmDongCoHoi(int maCH, string tenCoHoi)
        {
            this.maCH = maCH;
            this.tenCoHoi = tenCoHoi;
            InitializeComponent();
            lblTenCoHoi.Text = "Cơ hội: " + tenCoHoi;
        }

        /// <summary>Đổi nhãn ô nhập theo kết quả: thất bại thì bắt buộc nhập lý do.</summary>
        private void rdoKetQua_CheckedChanged(object sender, EventArgs e)
        {
            lblLyDo.Text = rdoThatBai.Checked ? "Lý do thất bại *" : "Ghi chú (không bắt buộc)";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            string ketQua = null;
            if (rdoThanhCong.Checked) ketQua = QuanLyCoHoiBUS.ThanhCong;
            else if (rdoThatBai.Checked) ketQua = QuanLyCoHoiBUS.ThatBai;
            else if (rdoDaDong.Checked) ketQua = QuanLyCoHoiBUS.DaDong;

            if (ketQua == null)
            {
                lblLoi.Text = "Hãy chọn kết quả đóng cơ hội.";
                return;
            }

            btnXacNhan.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                loi = bus.DongCoHoi(maCH, ketQua, txtLyDo.Text);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnXacNhan.Enabled = true;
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
