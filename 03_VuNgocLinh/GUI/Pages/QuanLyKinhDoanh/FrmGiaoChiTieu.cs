using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại giao / sửa chỉ tiêu doanh thu cho một nhân viên kinh doanh (mở từ frmQuanLyNhanVienKinhDoanh).
    ///   Giao mới : new FrmGiaoChiTieu(maNV, tenNV, null)
    ///   Sửa      : new FrmGiaoChiTieu(maNV, tenNV, dong) — dong là một dòng của QuanLyNhanVienKinhDoanhBUS.LayChiTieu
    ///
    /// Giao diện nằm trong FrmGiaoChiTieu.Designer.cs (mở FrmGiaoChiTieu.cs [Design] để kéo thả / chỉnh sửa).
    /// </summary>
    public partial class FrmGiaoChiTieu : Form
    {
        private readonly QuanLyNhanVienKinhDoanhBUS bus = new QuanLyNhanVienKinhDoanhBUS();
        private readonly int maNV;
        private readonly string tenNV;
        private readonly DataRow dongSua;      // null = giao mới

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmGiaoChiTieu() : this(0, string.Empty, null)
        {
        }

        public FrmGiaoChiTieu(int maNV, string tenNV, DataRow dongSua)
        {
            this.maNV = maNV;
            this.tenNV = tenNV;
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmGiaoChiTieu_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            lblNhanVien.Text = "Nhân viên: " + tenNV;

            if (dongSua == null)
            {
                btnThangNay_Click(null, EventArgs.Empty);   // mặc định: tháng này
                nudChiTieu.Focus();
                return;
            }

            Text = "Sửa chỉ tiêu";
            lblTieuDe.Text = "Sửa chỉ tiêu";
            dtpTuNgay.Value = Convert.ToDateTime(dongSua["TUNGAY"]).Date;
            dtpDenNgay.Value = Convert.ToDateTime(dongSua["DENNGAY"]).Date;

            decimal tien = Convert.ToDecimal(dongSua["CHI_TIEU"]);
            nudChiTieu.Value = Math.Min(Math.Max(tien, nudChiTieu.Minimum), nudChiTieu.Maximum);
            txtGhiChu.Text = dongSua["GHICHU"] == DBNull.Value ? string.Empty : Convert.ToString(dongSua["GHICHU"]);
            CapNhatHienThi();
        }

        private void btnThangNay_Click(object sender, EventArgs e)
        {
            DateTime dau = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DatKy(dau, dau.AddMonths(1).AddDays(-1));
        }

        private void btnQuyNay_Click(object sender, EventArgs e)
        {
            int quy = (DateTime.Today.Month - 1) / 3;
            DateTime dau = new DateTime(DateTime.Today.Year, quy * 3 + 1, 1);
            DatKy(dau, dau.AddMonths(3).AddDays(-1));
        }

        private void btnNamNay_Click(object sender, EventArgs e)
        {
            DatKy(new DateTime(DateTime.Today.Year, 1, 1), new DateTime(DateTime.Today.Year, 12, 31));
        }

        private void nudChiTieu_ValueChanged(object sender, EventArgs e)
        {
            CapNhatHienThi();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            ChiTieuInput ct = new ChiTieuInput
            {
                MaChiTieu = dongSua == null ? 0 : Convert.ToInt32(dongSua["MACHITIEU"]),
                MaNV = maNV,
                TuNgay = dtpTuNgay.Value.Date,
                DenNgay = dtpDenNgay.Value.Date,
                ChiTieuDoanhThu = nudChiTieu.Value,
                GhiChu = txtGhiChu.Text
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                loi = bus.LuuChiTieu(ct);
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
        private void DatKy(DateTime tu, DateTime den)
        {
            dtpTuNgay.Value = tu;
            dtpDenNgay.Value = den;
        }

        /// <summary>Số tiền dạng gọn dưới ô nhập, để khỏi đếm số 0: 1,25 tỷ · 50 tr.</summary>
        private void CapNhatHienThi()
        {
            decimal v = nudChiTieu.Value;
            string s;
            if (v >= 1000000000m) s = (v / 1000000000m).ToString("0.##") + " tỷ đồng";
            else if (v >= 1000000m) s = (v / 1000000m).ToString("0.#") + " triệu đồng";
            else s = v.ToString("N0") + " đồng";
            lblHienThi.Text = "≈ " + s;
        }
    }
}
