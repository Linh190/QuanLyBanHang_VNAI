using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// Hộp thoại ghi nhận một lần bàn giao / nghiệm thu cho đơn hàng (UC80), mở từ frmQuanLyNghiemThu.
    /// Chọn đơn hàng (đang triển khai, hợp đồng có hiệu lực, chưa nghiệm thu đạt), ngày bàn giao,
    /// kết quả, nội dung và tệp biên bản đã ký. Việc kiểm tra dữ liệu và lưu tệp do QuanLyNghiemThuBUS đảm nhiệm.
    ///   Kết quả Đạt: nhập ngày nghiệm thu, đơn hàng chuyển sang Hoàn thành.
    ///   Kết quả Chưa chấp nhận: nhập lý do, đơn hàng giữ trạng thái Đang triển khai.
    /// Giao diện nằm trong FrmGhiNhanNghiemThu.Designer.cs.
    /// </summary>
    public partial class FrmGhiNhanNghiemThu : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private readonly QuanLyNghiemThuBUS bus = new QuanLyNghiemThuBUS();
        private readonly int maDHChon;

        private bool dangNap;          // đang đổ dữ liệu vào control: bỏ qua sự kiện thay đổi
        private bool noiDungDaSua;     // người dùng đã tự sửa ô nội dung: không ghi đè bằng gợi ý nữa
        private bool daCoDonHang;      // có ít nhất một đơn hàng để ghi nhận

        /// <summary>MANT của biên bản vừa lưu (0 nếu chưa lưu); frmQuanLyNghiemThu dùng để chọn lại dòng.</summary>
        public int MaNTDaLuu { get; private set; }

        /// <summary>Một mục trong danh sách chọn đơn hàng.</summary>
        private sealed class MucDonHang
        {
            public int MaDH;
            public string SoDH;
            public string Chu;
            public DataRow Dong;
            public override string ToString() { return Chu; }
        }

        /// <param name="maDHChon">Đơn hàng được chọn sẵn khi mở hộp thoại; 0 = không chọn sẵn.</param>
        public FrmGhiNhanNghiemThu(int maDHChon)
        {
            this.maDHChon = maDHChon;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmGhiNhanNghiemThu_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            dtpNgayBanGiao.MaxDate = DateTime.Today;
            dtpNgayNghiemThu.MaxDate = DateTime.Today;
            dtpNgayBanGiao.Value = DateTime.Today;
            dtpNgayNghiemThu.Value = DateTime.Today;
            dangNap = false;

            if (!bus.LaNhanVienKinhDoanh)
            {
                KhoaForm("Trang này chỉ dành cho Nhân viên kinh doanh.");
                return;
            }

            try
            {
                NapDonHang();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmGhiNhanNghiemThu] " + ex);
                KhoaForm("Không tải được danh sách đơn hàng: " + Ngan(ex));
                return;
            }

            if (!daCoDonHang)
            {
                KhoaForm("Hiện không có đơn hàng nào cần ghi nhận nghiệm thu. Đơn hàng phải đang triển khai, thuộc hợp đồng đã ký và chưa nghiệm thu đạt.");
                return;
            }

            CapNhatTheoKetQua();
        }

        private void cboDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;
            HienThiDonHang();
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;

            // Ngày nghiệm thu không được trước ngày bàn giao.
            if (sender == dtpNgayBanGiao && dtpNgayNghiemThu.Value.Date < dtpNgayBanGiao.Value.Date)
            {
                dangNap = true;
                dtpNgayNghiemThu.Value = dtpNgayBanGiao.Value.Date;
                dangNap = false;
            }
        }

        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            noiDungDaSua = true;
            lblLoi.Text = string.Empty;
        }

        private void rdoKetQua_CheckedChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;
            CapNhatTheoKetQua();
        }

        private void btnChonTep_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Chọn biên bản nghiệm thu đã ký";
                dlg.Filter = "Biên bản (PDF, PNG, JPG)|*.pdf;*.png;*.jpg;*.jpeg|Tất cả tệp|*.*";
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string loi = QuanLyNghiemThuBUS.KiemTraTep(dlg.FileName);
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
            MucDonHang don = cboDonHang.SelectedItem as MucDonHang;
            if (don == null)
            {
                HienLoi("Hãy chọn đơn hàng cần ghi nhận nghiệm thu.");
                return;
            }

            string ketQua = null;
            if (rdoDat.Checked) ketQua = QuanLyNghiemThuBUS.Dat;
            else if (rdoChuaChapNhan.Checked) ketQua = QuanLyNghiemThuBUS.ChuaChapNhan;

            DateTime? ngayNghiemThu = ketQua == QuanLyNghiemThuBUS.Dat ? (DateTime?)dtpNgayNghiemThu.Value.Date : null;

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            int maNT;
            try
            {
                loi = bus.GhiNhan(don.MaDH, dtpNgayBanGiao.Value.Date, ketQua, ngayNghiemThu,
                                  txtNoiDung.Text, txtLyDo.Text, txtTep.Text, out maNT);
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

            MaNTDaLuu = maNT;
            DialogResult = DialogResult.OK;
            Close();
        }

        // ════════════════════════════════════════════════════════════
        //  HIỂN THỊ
        // ════════════════════════════════════════════════════════════

        /// <summary>Đổ danh sách đơn hàng cần nghiệm thu vào ô chọn; chọn sẵn đơn hàng maDHChon nếu có.</summary>
        private void NapDonHang()
        {
            DataTable can = bus.LayDonHangCanNghiemThu();

            dangNap = true;
            try
            {
                cboDonHang.Items.Clear();
                int chon = 0;
                foreach (DataRow r in can.Rows)
                {
                    MucDonHang m = new MucDonHang();
                    m.MaDH = Convert.ToInt32(r["MADH"]);
                    m.SoDH = Convert.ToString(r["SODH"]).Trim();
                    m.Dong = r;
                    m.Chu = m.SoDH + "  ·  " + Chuoi(r, "TENDONVI");
                    int i = cboDonHang.Items.Add(m);
                    if (m.MaDH == maDHChon) chon = i;
                }

                daCoDonHang = cboDonHang.Items.Count > 0;
                if (daCoDonHang) cboDonHang.SelectedIndex = chon;
            }
            finally
            {
                dangNap = false;
            }

            if (daCoDonHang) HienThiDonHang();
        }

        /// <summary>Thông tin đơn hàng đang chọn, ngày bàn giao tối thiểu và gợi ý nội dung.</summary>
        private void HienThiDonHang()
        {
            MucDonHang don = cboDonHang.SelectedItem as MucDonHang;
            if (don == null)
            {
                lblThongTin.Text = string.Empty;
                return;
            }

            DataRow r = don.Dong;
            string maKh = Chuoi(r, "MAKHNOIBO");
            int soLan = r["SO_LAN"] == DBNull.Value ? 0 : Convert.ToInt32(r["SO_LAN"]);

            lblThongTin.Text =
                "Khách hàng: " + Chuoi(r, "TENDONVI") + (maKh.Length > 0 ? " (" + maKh + ")" : string.Empty) + "\n" +
                "Hợp đồng: " + Chuoi(r, "SOHOPDONG") + "  ·  Giá trị đơn hàng: " + Dec(r, "TONGTIEN").ToString("N0", ViVN) + " đ" +
                "  ·  " + (soLan == 0 ? "Chưa ghi nhận lần nào" : "Đã ghi nhận " + soLan + " lần");

            // Ngày bàn giao không được trước ngày bàn giao của lần ghi nhận trước.
            dangNap = true;
            try
            {
                dtpNgayBanGiao.MinDate = DateTimePicker.MinimumDateTime;
                if (r["NGAYBANGIAO_CUOI"] != DBNull.Value)
                {
                    DateTime cuoi = Convert.ToDateTime(r["NGAYBANGIAO_CUOI"]).Date;
                    if (cuoi <= DateTime.Today) dtpNgayBanGiao.MinDate = cuoi;
                }
                if (dtpNgayBanGiao.Value.Date < dtpNgayBanGiao.MinDate) dtpNgayBanGiao.Value = dtpNgayBanGiao.MinDate;
                if (dtpNgayNghiemThu.Value.Date < dtpNgayBanGiao.Value.Date) dtpNgayNghiemThu.Value = dtpNgayBanGiao.Value.Date;
            }
            finally
            {
                dangNap = false;
            }

            // Gợi ý nội dung khi người dùng chưa tự nhập.
            if (!noiDungDaSua || txtNoiDung.Text.Trim().Length == 0)
            {
                string goiY = string.Empty;
                try { goiY = bus.GoiYNoiDung(don.SoDH, don.MaDH); }
                catch (Exception ex) { Debug.WriteLine("[FrmGhiNhanNghiemThu] Gợi ý nội dung: " + ex.Message); }

                dangNap = true;
                txtNoiDung.Text = goiY;
                dangNap = false;
                noiDungDaSua = false;
            }
        }

        /// <summary>Bật ngày nghiệm thu khi kết quả là Đạt, bật ô lý do khi kết quả là Chưa chấp nhận.</summary>
        private void CapNhatTheoKetQua()
        {
            bool dat = rdoDat.Checked;
            bool chua = rdoChuaChapNhan.Checked;

            dtpNgayNghiemThu.Enabled = dat;
            lblNhanNghiemThu.ForeColor = dat ? Color.FromArgb(15, 23, 42) : Slate;

            txtLyDo.Enabled = chua;
            lblNhanLyDo.ForeColor = chua ? Color.FromArgb(15, 23, 42) : Slate;
            if (!chua) txtLyDo.Clear();
        }

        /// <summary>Không có gì để ghi nhận hoặc không đủ quyền: khóa các ô nhập và báo lý do.</summary>
        private void KhoaForm(string thongBao)
        {
            cboDonHang.Enabled = false;
            dtpNgayBanGiao.Enabled = false;
            dtpNgayNghiemThu.Enabled = false;
            rdoDat.Enabled = false;
            rdoChuaChapNhan.Enabled = false;
            txtNoiDung.Enabled = false;
            txtLyDo.Enabled = false;
            btnChonTep.Enabled = false;
            btnLuu.Enabled = false;
            HienLoi(thongBao);
        }

        private void HienLoi(string s)
        {
            lblLoi.ForeColor = RoseDam;
            lblLoi.Text = s;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static decimal Dec(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return 0m;
            return Convert.ToDecimal(r[cot]);
        }

        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
