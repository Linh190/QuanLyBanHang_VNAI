using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// Hộp thoại tạo đơn hàng từ báo giá khách đã chấp nhận (UC68), thực hiện qua QuanLyDonHangBUS.TaoDon:
    ///   chọn báo giá (chỉ báo giá do mình lập, khách đã chấp nhận, chưa có đơn hàng),
    ///   xem trước các dòng sản phẩm sẽ chuyển vào đơn hàng, nhập ngày đặt hàng và ghi chú.
    /// Mỗi báo giá chỉ tạo được một đơn hàng; đơn hàng mới có trạng thái "Mới".
    /// Giao diện nằm trong FrmTaoDonHang.Designer.cs. Lưu xong đóng với DialogResult.OK và MaDHDaLuu là MADH vừa tạo.
    /// </summary>
    public partial class FrmTaoDonHang : Form
    {
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private readonly QuanLyDonHangBUS bus = new QuanLyDonHangBUS();
        private bool dangNap;

        /// <summary>Mã đơn hàng vừa tạo (0 nếu chưa tạo).</summary>
        public int MaDHDaLuu { get; private set; }

        /// <summary>Một mục của danh sách chọn báo giá.</summary>
        private sealed class MucBaoGia
        {
            public DataRow Dong;

            public int Ma { get { return Convert.ToInt32(Dong["MABG"]); } }

            public override string ToString()
            {
                return Chuoi(Dong, "SOBG") + "  ·  " + Chuoi(Dong, "TENDONVI") + "  ·  " + Tien(Dec(Dong, "TONGTHANHTOAN"));
            }
        }

        public FrmTaoDonHang()
        {
            InitializeComponent();
        }

        private void FrmTaoDonHang_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dtpNgayDat.MaxDate = DateTime.Today;
            dtpNgayDat.Value = DateTime.Today;
            txtGhiChu.MaxLength = QuanLyDonHangBUS.DoDaiGhiChuToiDa;

            if (!bus.LaNhanVienKinhDoanh)
            {
                KhoaForm("Trang này chỉ dành cho Nhân viên kinh doanh.");
                return;
            }

            try
            {
                DataTable ds = bus.LayBaoGiaDeTaoDon();
                dangNap = true;
                foreach (DataRow r in ds.Rows)
                {
                    MucBaoGia m = new MucBaoGia();
                    m.Dong = r;
                    cboBaoGia.Items.Add(m);
                }
                dangNap = false;

                if (cboBaoGia.Items.Count == 0)
                {
                    KhoaForm("Hiện không có báo giá nào để tạo đơn hàng. Báo giá phải do bạn lập, khách hàng đã chấp nhận và chưa có đơn hàng.");
                    return;
                }

                cboBaoGia.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                dangNap = false;
                KhoaForm("Không tải được danh sách báo giá: " + Ngan(ex));
            }
        }

        private void KhoaForm(string thongBao)
        {
            lblLoi.Text = thongBao;
            cboBaoGia.Enabled = false;
            dtpNgayDat.Enabled = false;
            txtGhiChu.Enabled = false;
            btnLuu.Enabled = false;
        }

        private void cboBaoGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;

            MucBaoGia m = cboBaoGia.SelectedItem as MucBaoGia;
            if (m == null)
            {
                lblThongTin.Text = string.Empty;
                dgvSanPham.Rows.Clear();
                lblTong.Text = Tien(0m);
                return;
            }

            DataRow r = m.Dong;
            string maKh = Chuoi(r, "MAKHNOIBO");
            string s = Chuoi(r, "TENDONVI") + (maKh.Length > 0 ? " (" + maKh + ")" : string.Empty)
                     + "\nCơ hội: " + Chuoi(r, "TENCOHOI")
                     + "  ·  Báo giá lập ngày " + Convert.ToDateTime(r["NGAYBAOGIA"]).ToString("dd/MM/yyyy");
            if (r["THOIGIANPHANHOI"] != DBNull.Value)
                s += "  ·  khách chấp nhận ngày " + Convert.ToDateTime(r["THOIGIANPHANHOI"]).ToString("dd/MM/yyyy");
            lblThongTin.Text = s;

            lblTong.Text = Tien(Dec(r, "TONGTHANHTOAN"));
            NapSanPham(m.Ma);
        }

        private void NapSanPham(int maBG)
        {
            dgvSanPham.Rows.Clear();
            try
            {
                DataTable ct = bus.LayChiTietBaoGia(maBG);
                foreach (DataRow d in ct.Rows)
                {
                    string goi = Chuoi(d, "TENGOI");
                    string ten = Chuoi(d, "TENSP") + (goi.Length > 0 ? "  ·  " + goi : string.Empty);
                    decimal giam = Dec(d, "TYLEGIAM");

                    int i = dgvSanPham.Rows.Add(
                        ten,
                        Dec(d, "SOLUONG").ToString("0.##", ViVN),
                        Dec(d, "DONGIA").ToString("N0", ViVN),
                        giam > 0m ? giam.ToString("0.##", ViVN) + "%" : "—",
                        Dec(d, "THUESUAT").ToString("0.##", ViVN) + "%",
                        Dec(d, "THANHTIEN").ToString("N0", ViVN));

                    string moTa = Chuoi(d, "MOTATAITHOIDIEM");
                    dgvSanPham.Rows[i].Cells[0].ToolTipText = moTa.Length > 0 ? ten + "\n" + moTa : ten;
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được các dòng sản phẩm của báo giá: " + Ngan(ex);
            }
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucBaoGia m = cboBaoGia.SelectedItem as MucBaoGia;
            if (m == null)
            {
                lblLoi.Text = "Hãy chọn báo giá khách hàng đã chấp nhận.";
                return;
            }

            DialogResult hoi = MessageBox.Show(this,
                "Tạo đơn hàng từ báo giá " + Chuoi(m.Dong, "SOBG") + " của " + Chuoi(m.Dong, "TENDONVI") + "?\n" +
                "Mỗi báo giá chỉ tạo được một đơn hàng.",
                "Tạo đơn hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            string loi;
            int maDH;
            Cursor = Cursors.WaitCursor;
            try
            {
                loi = bus.TaoDon(m.Ma, dtpNgayDat.Value.Date, txtGhiChu.Text, out maDH);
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

            MaDHDaLuu = maDH;
            DialogResult = DialogResult.OK;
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

        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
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
