using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// Hộp thoại cập nhật thanh lý hợp đồng (Kế toán, UC81), mở từ frmQuanLyThanhLyHopDong.
    /// Biên bản thanh lý được lập và ký ngoài hệ thống; kế toán nhập ngày thanh lý và đính kèm tệp biên bản (PDF hoặc hình ảnh).
    /// Hợp đồng còn công nợ chưa xử lý thì hiện cảnh báo và chỉ thanh lý khi kế toán tích xác nhận.
    /// Giao diện nằm trong FrmThanhLyHopDong.Designer.cs.
    /// </summary>
    public partial class FrmThanhLyHopDong : Form
    {
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        private readonly QuanLyThanhLyHopDongBUS bus = new QuanLyThanhLyHopDongBUS();
        private readonly DataRow hopDong;       // dòng hợp đồng (cột như QuanLyThanhLyHopDongDAL.LayDanhSach)
        private int maHD;
        private string soHopDong;
        private bool conNo;                     // còn công nợ chưa xử lý: cần kế toán xác nhận

        public FrmThanhLyHopDong(DataRow hopDong)
        {
            this.hopDong = hopDong;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThanhLyHopDong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (hopDong == null)
            {
                KhoaForm("Không xác định được hợp đồng cần thanh lý.");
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
                               + "  ·  giá trị " + Tien("GIATRI") + " đ";

            if (!QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt))
            {
                KhoaForm("Chỉ thanh lý hợp đồng đang thực hiện hoặc đã hết hạn. Hợp đồng này đang ở trạng thái "
                         + QuanLyThanhLyHopDongBUS.TenTrangThai(tt) + ".");
                return;
            }

            // Ngày thanh lý: từ ngày ký đến hôm nay (đặt Value trước để không vượt MaxDate)
            dtpNgayThanhLy.Value = DateTime.Today;
            dtpNgayThanhLy.MaxDate = DateTime.Today;
            if (hopDong["NGAYKY"] != DBNull.Value)
            {
                DateTime ky = Convert.ToDateTime(hopDong["NGAYKY"]).Date;
                if (ky <= DateTime.Today) dtpNgayThanhLy.MinDate = ky;
            }
            dtpNgayThanhLy.Value = DateTime.Today;

            HienCanhBao();
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
        }

        private void btnChonTep_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Chọn tệp biên bản thanh lý";
                dlg.Filter = "Biên bản thanh lý (PDF, PNG, JPG)|*.pdf;*.png;*.jpg;*.jpeg|Tất cả tệp|*.*";
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string loi = QuanLyThanhLyHopDongBUS.KiemTraTep(dlg.FileName);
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
            bool chap = chkChapNhanConNo.Visible && chkChapNhanConNo.Checked;
            if (conNo && !chap)
            {
                HienLoi("Hợp đồng còn công nợ chưa xử lý. Hãy tích xác nhận thanh lý khi còn công nợ, hoặc xử lý công nợ trước.");
                chkChapNhanConNo.Focus();
                return;
            }

            string loiTep = QuanLyThanhLyHopDongBUS.KiemTraTep(txtTep.Text);
            if (loiTep != null)
            {
                HienLoi(loiTep);
                return;
            }

            string hoi = "Thanh lý hợp đồng " + soHopDong + " ngày " + dtpNgayThanhLy.Value.ToString("dd/MM/yyyy") + "?\n\n"
                         + "Sau khi thanh lý, hợp đồng chuyển sang trạng thái Đã thanh lý và không thể hủy.";
            if (MessageBox.Show(hoi, "Xác nhận thanh lý", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                loi = bus.ThanhLy(maHD, soHopDong, dtpNgayThanhLy.Value.Date, txtTep.Text, chap);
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

            DialogResult = DialogResult.OK;
            Close();
        }

        // ════════════════════════════════════════════════════════════
        //  CẢNH BÁO CÔNG NỢ
        // ════════════════════════════════════════════════════════════
        private void HienCanhBao()
        {
            decimal conPhaiThu = Dec("CON_PHAI_THU");
            decimal cho = Dec("CHO_XAC_NHAN");
            int soDon = Convert.ToInt32(hopDong["SO_DON_HANG"]);
            int soHoanThanh = Convert.ToInt32(hopDong["SO_DON_HOAN_THANH"]);

            conNo = conPhaiThu != 0m || cho > 0m;

            StringBuilder sb = new StringBuilder();
            if (conPhaiThu != 0m)
                sb.AppendLine("Còn công nợ chưa xử lý: " + conPhaiThu.ToString("N0") + " đ (giá trị − đã thu − điều chỉnh giảm).");
            if (cho > 0m)
                sb.AppendLine("Có " + cho.ToString("N0") + " đ thanh toán đang chờ xác nhận.");
            if (soDon > soHoanThanh)
                sb.AppendLine((soDon - soHoanThanh) + " / " + soDon + " đơn hàng chưa hoàn thành nghiệm thu.");

            if (sb.Length == 0)
            {
                lblCanhBao.ForeColor = Color.FromArgb(4, 120, 87);
                lblCanhBao.BackColor = Color.FromArgb(236, 253, 245);
                lblCanhBao.Text = "Hợp đồng đã thu đủ, không còn công nợ chưa xử lý.";
            }
            else
            {
                lblCanhBao.ForeColor = Color.FromArgb(146, 64, 14);
                lblCanhBao.BackColor = Color.FromArgb(255, 251, 235);
                lblCanhBao.Text = sb.ToString().TrimEnd();
            }

            chkChapNhanConNo.Visible = conNo;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private void KhoaForm(string thongBao)
        {
            dtpNgayThanhLy.Enabled = false;
            btnChonTep.Enabled = false;
            chkChapNhanConNo.Enabled = false;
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

        private decimal Dec(string cot)
        {
            object v = hopDong[cot];
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }

        private string Tien(string cot)
        {
            return Dec(cot).ToString("N0");
        }
    }
}
