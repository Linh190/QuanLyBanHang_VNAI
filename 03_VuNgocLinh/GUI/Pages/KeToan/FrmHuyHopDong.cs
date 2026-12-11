using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// Hộp thoại hủy hợp đồng kèm lý do bắt buộc (Kế toán, UC82), mở từ frmQuanLyThanhLyHopDong.
    /// Quy tắc nghiệp vụ do QuanLyThanhLyHopDongBUS / DAL quyết định (không hủy khi đã có thanh toán chưa hủy,
    /// hóa đơn đang hiệu lực hoặc hợp đồng gia hạn / phụ lục chưa hủy); hộp thoại chỉ thu thập lý do và hiển thị lỗi.
    /// Hủy thành công: các đơn hàng gắn với hợp đồng được gỡ liên kết (SoDonDaGo) để có thể lập hợp đồng khác.
    /// Giao diện nằm trong FrmHuyHopDong.Designer.cs.
    /// </summary>
    public partial class FrmHuyHopDong : Form
    {
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        private readonly QuanLyThanhLyHopDongBUS bus = new QuanLyThanhLyHopDongBUS();
        private readonly DataRow hopDong;       // dòng hợp đồng (cột như QuanLyThanhLyHopDongDAL.LayDanhSach)
        private int maHD;
        private string soHopDong;

        /// <summary>Số đơn hàng đã được gỡ liên kết khỏi hợp đồng sau khi hủy thành công.</summary>
        public int SoDonDaGo { get; private set; }

        public FrmHuyHopDong(DataRow hopDong)
        {
            this.hopDong = hopDong;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmHuyHopDong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            txtLyDo.MaxLength = QuanLyThanhLyHopDongBUS.DoDaiLyDo;

            if (hopDong == null)
            {
                KhoaForm("Không xác định được hợp đồng cần hủy.");
                return;
            }
            if (!bus.LaKeToan)
            {
                KhoaForm("Trang này chỉ dành cho Kế toán.");
                return;
            }

            maHD = Convert.ToInt32(hopDong["MAHD"]);
            soHopDong = Chuoi("SOHOPDONG");
            string tt = Chuoi("TRANGTHAI");

            lblThongTin.Text = soHopDong + "  ·  " + Chuoi("TENHOPDONG") + "\n"
                               + Chuoi("TEN_KH") + "  ·  " + QuanLyThanhLyHopDongBUS.TenTrangThai(tt)
                               + "  ·  giá trị " + So("GIATRI").ToString("N0") + " đ";

            if (!QuanLyThanhLyHopDongBUS.CoTheHuy(tt))
            {
                string vi;
                if (tt == QuanLyThanhLyHopDongBUS.TtHetHan) vi = "Hợp đồng đã hết hạn nên không thể hủy; hãy thanh lý hợp đồng.";
                else if (tt == QuanLyThanhLyHopDongBUS.TtThanhLy) vi = "Hợp đồng đã thanh lý nên không thể hủy.";
                else if (tt == QuanLyThanhLyHopDongBUS.TtHuy) vi = "Hợp đồng đã bị hủy trước đó.";
                else vi = "Không hủy được hợp đồng ở trạng thái " + QuanLyThanhLyHopDongBUS.TenTrangThai(tt) + ".";
                KhoaForm(vi);
                return;
            }

            HienCanhBao();
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string lyDo = txtLyDo.Text.Trim();
            if (lyDo.Length == 0)
            {
                HienLoi("Hãy nhập lý do hủy hợp đồng.");
                txtLyDo.Focus();
                return;
            }

            string hoi = "Hủy hợp đồng " + soHopDong + "?\n\n"
                         + "Sau khi hủy, hợp đồng không thể khôi phục; các đơn hàng gắn với hợp đồng được gỡ liên kết "
                         + "và thao tác được ghi vào nhật ký hệ thống.";
            if (MessageBox.Show(hoi, "Xác nhận hủy hợp đồng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            int soDonGo;
            try
            {
                loi = bus.Huy(maHD, lyDo, out soDonGo);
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

            SoDonDaGo = soDonGo;
            DialogResult = DialogResult.OK;
            Close();
        }

        // ════════════════════════════════════════════════════════════
        //  CẢNH BÁO TRƯỚC KHI HỦY
        // ════════════════════════════════════════════════════════════
        private void HienCanhBao()
        {
            StringBuilder sb = new StringBuilder();
            int soDon = (int)So("SO_DON_HANG");
            int soHoaDon = (int)So("SO_HOA_DON_HIEU_LUC");
            int soCon = (int)So("SO_HD_CON");

            if (soDon > 0)
                sb.AppendLine(soDon + " đơn hàng gắn với hợp đồng sẽ được gỡ liên kết để lập hợp đồng khác.");
            if (soHoaDon > 0)
                sb.AppendLine("Còn " + soHoaDon + " hóa đơn đang hiệu lực: hủy hóa đơn trước khi hủy hợp đồng.");
            if (soCon > 0)
                sb.AppendLine("Đã có hợp đồng gia hạn / phụ lục chưa hủy: hủy hợp đồng đó trước.");
            if (So("DA_THU") != 0m || So("CHO_XAC_NHAN") > 0m)
                sb.AppendLine("Hợp đồng đã có thanh toán: hủy các khoản thanh toán trước khi hủy hợp đồng.");

            bool chan = soHoaDon > 0 || soCon > 0 || So("DA_THU") != 0m || So("CHO_XAC_NHAN") > 0m;
            if (sb.Length == 0) sb.AppendLine("Hợp đồng chưa phát sinh hóa đơn, thanh toán hay hợp đồng liên quan.");
            sb.Append("Hủy hợp đồng không thể hoàn tác.");

            lblCanhBao.ForeColor = chan ? Color.FromArgb(146, 64, 14) : Color.FromArgb(71, 85, 105);
            lblCanhBao.BackColor = chan ? Color.FromArgb(255, 251, 235) : Color.FromArgb(248, 250, 252);
            lblCanhBao.Text = sb.ToString();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private void KhoaForm(string thongBao)
        {
            txtLyDo.Enabled = false;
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
            if (hopDong == null || !hopDong.Table.Columns.Contains(cot)) return string.Empty;
            object v = hopDong[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private decimal So(string cot)
        {
            if (hopDong == null || !hopDong.Table.Columns.Contains(cot)) return 0m;
            object v = hopDong[cot];
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }
    }
}
