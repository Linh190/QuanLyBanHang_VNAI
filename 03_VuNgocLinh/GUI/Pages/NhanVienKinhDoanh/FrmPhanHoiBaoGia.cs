using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// Hộp thoại ghi nhận phản hồi chính thức của nhà trường cho báo giá đã gửi (DA_GUI), thực hiện qua BaoGiaBUS.GhiPhanHoi:
    ///   chấp nhận        : báo giá chuyển CHAP_NHAN (chỉ khi nhà trường đã tập huấn, trải nghiệm và thống nhất giao dịch);
    ///   từ chối          : báo giá chuyển TU_CHOI;
    ///   đề nghị điều chỉnh: báo giá giữ nguyên DA_GUI, nhân viên lập báo giá mới trên cùng cơ hội.
    /// Phản hồi chính thức thường đến qua email, điện thoại hoặc công văn; phản hồi khách gửi trên hệ thống (nếu có) chỉ để tham khảo.
    /// Giao diện nằm trong FrmPhanHoiBaoGia.Designer.cs. Lưu xong đóng với DialogResult.OK.
    /// </summary>
    public partial class FrmPhanHoiBaoGia : Form
    {
        private readonly BaoGiaBUS bus = new BaoGiaBUS();
        private readonly DataRow baoGia;

        public FrmPhanHoiBaoGia() : this(null)
        {
        }

        /// <summary>bg: dòng báo giá của danh sách frmQuanLyBaoGia (cần các cột MABG, SOBG, TENDONVI, PHANHOIKHACHHANG).</summary>
        public FrmPhanHoiBaoGia(DataRow bg)
        {
            InitializeComponent();
            baoGia = bg;
        }

        private void FrmPhanHoiBaoGia_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (baoGia == null)
            {
                lblLoi.Text = "Không có báo giá để ghi nhận phản hồi.";
                btnLuu.Enabled = false;
                return;
            }

            lblBaoGia.Text = Chuoi("SOBG") + "  ·  " + Chuoi("TENDONVI");

            string thamKhao = Chuoi("PHANHOIKHACHHANG");
            if (thamKhao.Length > 0)
            {
                lblNhanThamKhao.Visible = true;
                txtThamKhao.Visible = true;
                txtThamKhao.Text = thamKhao;
            }
        }

        private void rdoKetQua_CheckedChanged(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
            chkTraiNghiem.Visible = rdoChapNhan.Checked;

            if (rdoChapNhan.Checked)
                lblGoiY.Text = "Chấp nhận: báo giá chuyển sang \"Khách chấp nhận\" và làm căn cứ tạo đơn hàng.";
            else if (rdoTuChoi.Checked)
                lblGoiY.Text = "Từ chối: báo giá chuyển sang \"Từ chối\" và không dùng được nữa.";
            else if (rdoDieuChinh.Checked)
                lblGoiY.Text = "Đề nghị điều chỉnh: báo giá giữ nguyên trạng thái \"Đã gửi\". Hãy lập báo giá mới trên cùng cơ hội theo đề nghị của nhà trường.";
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
            if (baoGia == null) return;

            string loai = null;
            if (rdoChapNhan.Checked) loai = BaoGiaBUS.PhanHoiChapNhan;
            else if (rdoDieuChinh.Checked) loai = BaoGiaBUS.PhanHoiDieuChinh;
            else if (rdoTuChoi.Checked) loai = BaoGiaBUS.PhanHoiTuChoi;

            if (loai == null)
            {
                lblLoi.Text = "Hãy chọn kết quả phản hồi của nhà trường.";
                return;
            }

            if (loai == BaoGiaBUS.PhanHoiChapNhan && !chkTraiNghiem.Checked)
            {
                lblLoi.Text = "Chỉ ghi nhận chấp nhận khi nhà trường đã tập huấn, trải nghiệm AISAVA và thống nhất giao dịch.";
                return;
            }

            if (loai != BaoGiaBUS.PhanHoiDieuChinh)
            {
                string hanh = loai == BaoGiaBUS.PhanHoiChapNhan ? "chấp nhận" : "từ chối";
                DialogResult hoi = MessageBox.Show(this,
                    "Ghi nhận nhà trường " + hanh + " báo giá " + Chuoi("SOBG") + "?\nKết quả này không đổi lại được.",
                    "Ghi nhận phản hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (hoi != DialogResult.Yes) return;
            }

            string loi;
            Cursor = Cursors.WaitCursor;
            try
            {
                loi = bus.GhiPhanHoi(Convert.ToInt32(baoGia["MABG"]), loai, txtNoiDung.Text);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (loi != null)
            {
                lblLoi.Text = loi;
                return;
            }

            DialogResult = DialogResult.OK;
        }

        private string Chuoi(string cot)
        {
            if (baoGia == null || !baoGia.Table.Columns.Contains(cot)) return string.Empty;
            object v = baoGia[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }
    }
}
