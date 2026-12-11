using System;
using System.Globalization;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// Hộp thoại Gửi phản hồi báo giá của frmBaoGiaKhachHang (UC99 / FR58).
    ///   Mở : new FrmPhanHoiBaoGiaKhachHang(baoGia)  (baoGia là báo giá đang chờ phản hồi, ChoPhepPhanHoi = true)
    ///
    /// Ba lựa chọn: chấp nhận, đề nghị điều chỉnh, từ chối. Đề nghị điều chỉnh và từ chối bắt buộc có nội dung.
    /// Phản hồi là kênh hỗ trợ: không đổi trạng thái báo giá, nhân viên phụ trách sẽ xác nhận lại với nhà trường.
    /// Mỗi báo giá chỉ gửi một phản hồi nên hộp thoại luôn hỏi xác nhận trước khi gửi.
    /// Mã đơn vị do BaoGiaKhachHangBUS lấy từ tài khoản đăng nhập, hộp thoại chỉ truyền mã báo giá.
    ///
    /// Giao diện nằm trong FrmPhanHoiBaoGiaKhachHang.Designer.cs (mở FrmPhanHoiBaoGiaKhachHang.cs [Design] để chỉnh sửa).
    /// Gửi thành công thì DialogResult = OK.
    /// </summary>
    public partial class FrmPhanHoiBaoGiaKhachHang : Form
    {
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private readonly BaoGiaKhachHangBUS bus = new BaoGiaKhachHangBUS();
        private readonly BaoGiaKhachHangDTO baoGia;

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmPhanHoiBaoGiaKhachHang() : this(null)
        {
        }

        public FrmPhanHoiBaoGiaKhachHang(BaoGiaKhachHangDTO baoGia)
        {
            this.baoGia = baoGia;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmPhanHoiBaoGiaKhachHang_Load(object sender, EventArgs e)
        {
            if (DesignMode || baoGia == null) return;

            lblPhuDe.Text = "Báo giá " + baoGia.SoBG + "  ·  " + baoGia.TongThanhToan.ToString("N0", ViVN) + " đ" +
                            "  ·  Hiệu lực đến " + baoGia.NgayHetHan.ToString("dd/MM/yyyy");
            CapNhatNhanNoiDung();
        }

        private void rdoLoai_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatNhanNoiDung();
            lblLoi.Text = string.Empty;
            if (((RadioButton)sender).Checked) txtNoiDung.Focus();
        }

        private void btnGui_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
            if (baoGia == null) return;

            string loai = LoaiDangChon();
            if (loai == null)
            {
                lblLoi.Text = "Hãy chọn một phản hồi: chấp nhận, đề nghị điều chỉnh hoặc từ chối.";
                return;
            }

            string noiDung = (txtNoiDung.Text ?? string.Empty).Trim();
            if (loai != BaoGiaKhachHangBUS.PhanHoiChapNhan && noiDung.Length == 0)
            {
                lblLoi.Text = loai == BaoGiaKhachHangBUS.PhanHoiTuChoi
                    ? "Hãy nhập lý do từ chối để nhân viên phụ trách nắm được."
                    : "Hãy nhập nội dung cần điều chỉnh (sản phẩm, số lượng, giá, điều kiện...).";
                txtNoiDung.Focus();
                return;
            }

            DialogResult xacNhan = MessageBox.Show(this,
                "Gửi phản hồi \"" + BaoGiaKhachHangBUS.TenPhanHoi(loai) + "\" cho báo giá " + baoGia.SoBG + "?\n\n" +
                "Mỗi báo giá chỉ gửi được một phản hồi. Nếu cần thay đổi sau đó, bạn cần liên hệ trực tiếp nhân viên phụ trách.",
                "Xác nhận gửi phản hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (xacNhan != DialogResult.Yes) return;

            PhanHoiBaoGiaInput p = new PhanHoiBaoGiaInput
            {
                MaBG = baoGia.MaBG,
                Loai = loai,
                NoiDung = noiDung
            };

            btnGui.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                loi = bus.GuiPhanHoi(p);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnGui.Enabled = true;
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
        /// <summary>Loại phản hồi đang chọn; null nếu chưa chọn.</summary>
        private string LoaiDangChon()
        {
            if (rdoChapNhan.Checked) return BaoGiaKhachHangBUS.PhanHoiChapNhan;
            if (rdoDieuChinh.Checked) return BaoGiaKhachHangBUS.PhanHoiDieuChinh;
            if (rdoTuChoi.Checked) return BaoGiaKhachHangBUS.PhanHoiTuChoi;
            return null;
        }

        /// <summary>Nhãn của ô nội dung đổi theo lựa chọn: chấp nhận không bắt buộc, hai loại còn lại bắt buộc.</summary>
        private void CapNhatNhanNoiDung()
        {
            if (rdoTuChoi.Checked) lblNoiDung.Text = "Lý do từ chối (bắt buộc)";
            else if (rdoDieuChinh.Checked) lblNoiDung.Text = "Nội dung cần điều chỉnh (bắt buộc)";
            else if (rdoChapNhan.Checked) lblNoiDung.Text = "Ghi chú thêm (không bắt buộc)";
            else lblNoiDung.Text = "Nội dung phản hồi";
        }
    }
}
