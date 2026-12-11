using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// Hộp thoại ghi nhận ký kết hợp đồng bán (Kế toán), mở từ frmQuanLyHopDongBan.
    /// Hợp đồng đã được Quản lý kinh doanh duyệt, in và ký ngoài hệ thống; kế toán nhập ngày ký và đính kèm tệp hợp đồng đã ký.
    /// Hợp đồng chuyển sang Đã ký, hoặc Đang thực hiện nếu ngày hiệu lực đã đến.
    /// Ngày ký không ở tương lai và không trước ngày hợp đồng được duyệt. Việc kiểm tra và lưu tệp do HopDongBanBUS đảm nhiệm.
    /// Giao diện nằm trong FrmGhiNhanKyHopDong.Designer.cs.
    /// </summary>
    public partial class FrmGhiNhanKyHopDong : Form
    {
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        private readonly HopDongBanBUS bus = new HopDongBanBUS();
        private readonly DataRow hd;
        private bool dangNap;

        /// <summary>MAHD của hợp đồng vừa ghi nhận (0 nếu chưa lưu).</summary>
        public int MaHDDaLuu { get; private set; }

        /// <summary>Trạng thái mới của hợp đồng sau khi ghi nhận ký: DA_KY hoặc DANG_THUC_HIEN.</summary>
        public string TrangThaiMoi { get; private set; }

        /// <param name="hd">Dòng hợp đồng (cột như HopDongBanDAL.LayDanhSach) đang ở trạng thái Đã duyệt.</param>
        public FrmGhiNhanKyHopDong(DataRow hd)
        {
            this.hd = hd;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmGhiNhanKyHopDong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (!bus.LaKeToan)
            {
                KhoaForm("Trang này chỉ dành cho Kế toán.");
                return;
            }
            if (hd == null)
            {
                KhoaForm("Không xác định được hợp đồng cần ghi nhận ký kết.");
                return;
            }
            if (Chuoi("TRANGTHAI") != HopDongBanBUS.DaDuyet)
            {
                KhoaForm("Chỉ ghi nhận ký kết cho hợp đồng đã được duyệt. Hãy làm mới danh sách.");
                return;
            }

            dangNap = true;
            try
            {
                dtpNgayKy.MaxDate = DateTime.Today;
                if (hd["NGAYDUYET"] != DBNull.Value)
                {
                    DateTime duyet = Convert.ToDateTime(hd["NGAYDUYET"]).Date;
                    if (duyet <= DateTime.Today) dtpNgayKy.MinDate = duyet;
                }
                dtpNgayKy.Value = DateTime.Today;
            }
            finally
            {
                dangNap = false;
            }

            string maKh = Chuoi("MAKHNOIBO");
            string hieuLuc = Ngay("NGAYHIEULUC");
            string hetHan = hd["NGAYHETHAN"] == DBNull.Value ? "không thời hạn" : Ngay("NGAYHETHAN");
            string duyetLuc = hd["NGAYDUYET"] == DBNull.Value ? "—" : Convert.ToDateTime(hd["NGAYDUYET"]).ToString("dd/MM/yyyy");

            lblThongTin.Text =
                Chuoi("SOHOPDONG") + "  ·  " + Chuoi("TENHOPDONG") + "\n" +
                "Khách hàng: " + Chuoi("TEN_KH") + (maKh.Length > 0 ? " (" + maKh + ")" : string.Empty) + "\n" +
                "Giá trị: " + Convert.ToDecimal(hd["GIATRI"]).ToString("N0") + " đ  ·  Hiệu lực: " + hieuLuc + " → " + hetHan +
                "  ·  Duyệt ngày " + duyetLuc;

            lblTieuDe.Text = "Ghi nhận ký kết hợp đồng";
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;
        }

        private void btnChonTep_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Chọn tệp hợp đồng đã ký";
                dlg.Filter = "Hợp đồng (PDF, PNG, JPG)|*.pdf;*.png;*.jpg;*.jpeg|Tất cả tệp|*.*";
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string loi = HopDongBanBUS.KiemTraTep(dlg.FileName);
                if (loi != null)
                {
                    HienLoi(loi);
                    return;
                }

                txtTep.Text = dlg.FileName;
                lblLoi.Text = string.Empty;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTep.Text.Trim().Length == 0)
            {
                HienLoi("Hãy chọn tệp hợp đồng đã ký (PDF hoặc hình ảnh).");
                return;
            }

            string hoi = "Ghi nhận hợp đồng " + Chuoi("SOHOPDONG") + " đã ký ngày " + dtpNgayKy.Value.ToString("dd/MM/yyyy") + "?\n\n"
                         + "Sau khi ghi nhận không sửa được ngày ký và tệp hợp đồng trên trang này.";
            if (MessageBox.Show(hoi, "Xác nhận ghi nhận ký kết", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            string ttMoi;
            try
            {
                loi = bus.GhiNhanKy(Convert.ToInt32(hd["MAHD"]), Chuoi("SOHOPDONG"), dtpNgayKy.Value.Date, txtTep.Text, out ttMoi);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLuu.Enabled = true;
            }

            if (loi != null)
            {
                HienLoi(loi);
                return;
            }

            MaHDDaLuu = Convert.ToInt32(hd["MAHD"]);
            TrangThaiMoi = ttMoi;
            DialogResult = DialogResult.OK;
            Close();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private void KhoaForm(string thongBao)
        {
            dtpNgayKy.Enabled = false;
            btnChonTep.Enabled = false;
            btnLuu.Enabled = false;
            HienLoi(thongBao);
        }

        private void HienLoi(string s)
        {
            lblLoi.ForeColor = RoseDam;
            lblLoi.Text = s;
        }

        private string Chuoi(string cot)
        {
            if (hd == null || !hd.Table.Columns.Contains(cot)) return string.Empty;
            object v = hd[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private string Ngay(string cot)
        {
            if (hd == null || !hd.Table.Columns.Contains(cot) || hd[cot] == DBNull.Value) return "—";
            return Convert.ToDateTime(hd[cot]).ToString("dd/MM/yyyy");
        }
    }
}
