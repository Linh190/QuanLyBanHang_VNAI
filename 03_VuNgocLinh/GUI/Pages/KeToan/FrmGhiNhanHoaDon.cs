using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// Popup ghi nhận / cập nhật hóa đơn điện tử của một hợp đồng (UC85). Hóa đơn phát hành ngoài hệ thống; kế toán nhập
    /// ký hiệu, số, ngày lập, giá trị, thuế và chọn tệp hóa đơn (PDF, XML hoặc hình ảnh).
    /// Tạo mới: hoaDonSua = null, maHdGoiY là hợp đồng chọn sẵn (0 = chưa chọn). Cập nhật: hoaDonSua là dòng hóa đơn đang hiệu lực.
    /// Kiểm tra giá trị không vượt hợp đồng nằm ở DAL; popup hiển thị lỗi tại chỗ và chỉ đóng khi lưu thành công (MaHoaDonDaLuu).
    /// </summary>
    public partial class FrmGhiNhanHoaDon : Form
    {
        private static readonly decimal[] ThueSuat = { 0m, 5m, 8m, 10m };      // khớp với 4 mục đầu của cboThueSuat; mục 5 là "Khác"

        private sealed class MucHopDong
        {
            public int MaHD;
            public string Text;
            public decimal GiaTri;
            public decimal DaXuat;
            public override string ToString() { return Text; }
        }

        private readonly QuanLyHoaDonThanhToanBUS bus = new QuanLyHoaDonThanhToanBUS();
        private readonly DataRow hoaDonSua;
        private readonly int maHdGoiY;
        private bool dangNap;

        /// <summary>MAHOADON vừa lưu (0 nếu chưa lưu).</summary>
        public int MaHoaDonDaLuu { get; private set; }

        public FrmGhiNhanHoaDon(DataRow hoaDonSua, int maHdGoiY)
        {
            this.hoaDonSua = hoaDonSua;
            this.maHdGoiY = maHdGoiY;
            InitializeComponent();
        }

        private bool CheDoSua { get { return hoaDonSua != null; } }

        private void FrmGhiNhanHoaDon_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            dtpNgayLap.MaxDate = DateTime.Today;
            dtpNgayLap.Value = DateTime.Today;
            cboThueSuat.SelectedIndex = 3;
            txtTienThue.ReadOnly = true;

            try
            {
                DataTable ds = bus.LayHopDongGhiNhan();
                foreach (DataRow r in ds.Rows)
                {
                    cboHopDong.Items.Add(new MucHopDong
                    {
                        MaHD = Convert.ToInt32(r["MAHD"]),
                        Text = Convert.ToString(r["SOHOPDONG"]).Trim() + " – " + Convert.ToString(r["TEN_KH"]).Trim(),
                        GiaTri = Convert.ToDecimal(r["GIATRI"]),
                        DaXuat = Convert.ToDecimal(r["DA_XUAT_HOA_DON"])
                    });
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh sách hợp đồng: " + Ngan(ex);
            }

            if (CheDoSua) NapDuLieuSua();
            else
            {
                Text = "Ghi nhận hóa đơn";
                lblTieuDe.Text = "Ghi nhận hóa đơn điện tử";
                lblGoiYTep.Text = "PDF, XML, PNG hoặc JPG, tối đa " + QuanLyHoaDonThanhToanBUS.DungLuongTepToiDaMB + " MB. Bắt buộc chọn tệp.";
                ChonHopDong(maHdGoiY);
            }
            dangNap = false;

            CapNhatThongTinHopDong();
            TinhTong();
            if (cboHopDong.Items.Count == 0 && lblLoi.Text.Length == 0)
                lblLoi.Text = "Chưa có hợp đồng nào đã ký để ghi nhận hóa đơn.";
        }

        private void NapDuLieuSua()
        {
            Text = "Cập nhật hóa đơn";
            lblTieuDe.Text = "Cập nhật hóa đơn điện tử";
            lblGoiYTep.Text = "Để trống để giữ tệp hiện tại; chọn tệp mới sẽ thay tệp cũ.";
            cboHopDong.Enabled = false;

            int maHd = Convert.ToInt32(hoaDonSua["MAHD"]);
            if (!ChonHopDong(maHd))
            {
                MucHopDong m = new MucHopDong
                {
                    MaHD = maHd,
                    Text = Convert.ToString(hoaDonSua["SOHOPDONG"]).Trim() + " – " + Convert.ToString(hoaDonSua["TEN_KH"]).Trim(),
                    GiaTri = 0m,
                    DaXuat = 0m
                };
                cboHopDong.Items.Add(m);
                cboHopDong.SelectedItem = m;
            }

            txtKyHieu.Text = Convert.ToString(hoaDonSua["KYHIEU"]).Trim();
            txtSoHoaDon.Text = Convert.ToString(hoaDonSua["SOHOADON"]).Trim();

            DateTime ngay = Convert.ToDateTime(hoaDonSua["NGAYLAP"]).Date;
            if (ngay > dtpNgayLap.MaxDate) ngay = dtpNgayLap.MaxDate;
            if (ngay < dtpNgayLap.MinDate) ngay = dtpNgayLap.MinDate;
            dtpNgayLap.Value = ngay;

            decimal truoc = Convert.ToDecimal(hoaDonSua["GIATRITRUOCTHUE"]);
            decimal thue = Convert.ToDecimal(hoaDonSua["TIENTHUE"]);
            txtTruocThue.Text = truoc.ToString("N0");
            txtTienThue.Text = thue.ToString("N0");

            int chon = ThueSuat.Length;                         // mặc định "Khác"
            for (int i = 0; i < ThueSuat.Length; i++)
            {
                if (Math.Abs(Math.Round(truoc * ThueSuat[i] / 100m, 0, MidpointRounding.AwayFromZero) - thue) < 1m) { chon = i; break; }
            }
            cboThueSuat.SelectedIndex = chon;
            txtTienThue.ReadOnly = chon < ThueSuat.Length;

            object gc = hoaDonSua["GHICHU"];
            txtGhiChu.Text = gc == DBNull.Value ? string.Empty : Convert.ToString(gc);
        }

        private bool ChonHopDong(int maHd)
        {
            if (maHd <= 0) return false;
            foreach (object o in cboHopDong.Items)
            {
                MucHopDong m = (MucHopDong)o;
                if (m.MaHD == maHd)
                {
                    cboHopDong.SelectedItem = m;
                    return true;
                }
            }
            return false;
        }

        private void cboHopDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatThongTinHopDong();
        }

        /// <summary>Dòng gợi ý dưới ô hợp đồng: giá trị hợp đồng và số còn có thể ghi nhận hóa đơn.</summary>
        private void CapNhatThongTinHopDong()
        {
            MucHopDong m = cboHopDong.SelectedItem as MucHopDong;
            if (m == null || m.GiaTri <= 0m)
            {
                lblThongTinHd.Text = string.Empty;
                return;
            }

            decimal daXuat = m.DaXuat;
            if (CheDoSua && m.MaHD == Convert.ToInt32(hoaDonSua["MAHD"]))
                daXuat -= Convert.ToDecimal(hoaDonSua["TONGGIATRI"]);

            decimal con = m.GiaTri - daXuat;
            lblThongTinHd.Text = "Giá trị hợp đồng " + m.GiaTri.ToString("N0") + " đ  ·  " + (CheDoSua ? "hóa đơn khác đã xuất " : "đã xuất hóa đơn ")
                                 + daXuat.ToString("N0") + " đ  ·  còn tối đa " + (con < 0 ? 0m : con).ToString("N0") + " đ";
        }

        private void txtTruocThue_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            TinhTong();
        }

        private void cboThueSuat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            txtTienThue.ReadOnly = cboThueSuat.SelectedIndex < ThueSuat.Length;
            TinhTong();
        }

        private void txtTienThue_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            TinhTong();
        }

        /// <summary>Rời ô tiền: định dạng lại có dấu phân cách hàng nghìn nếu nhập hợp lệ.</summary>
        private void txtTien_Leave(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            decimal v;
            if (QuanLyHoaDonThanhToanBUS.TryDocSoTien(t.Text, out v) && !t.ReadOnly)
            {
                dangNap = true;
                t.Text = v.ToString("N0");
                dangNap = false;
            }
        }

        /// <summary>Tính tiền thuế theo thuế suất (nếu không chọn "Khác") và tổng giá trị hóa đơn.</summary>
        private void TinhTong()
        {
            decimal truoc;
            bool coTruoc = QuanLyHoaDonThanhToanBUS.TryDocSoTien(txtTruocThue.Text, out truoc);

            decimal thue = 0m;
            if (cboThueSuat.SelectedIndex >= 0 && cboThueSuat.SelectedIndex < ThueSuat.Length)
            {
                thue = coTruoc ? Math.Round(truoc * ThueSuat[cboThueSuat.SelectedIndex] / 100m, 0, MidpointRounding.AwayFromZero) : 0m;
                dangNap = true;
                txtTienThue.Text = coTruoc ? thue.ToString("N0") : string.Empty;
                dangNap = false;
            }
            else if (!string.IsNullOrWhiteSpace(txtTienThue.Text))
            {
                if (!QuanLyHoaDonThanhToanBUS.TryDocSoTien(txtTienThue.Text, out thue)) thue = 0m;
            }

            lblTong.Text = coTruoc ? (truoc + thue).ToString("N0") + " đ" : "—";
        }

        private void btnChonTep_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog f = new OpenFileDialog())
            {
                f.Title = "Chọn tệp hóa đơn điện tử";
                f.Filter = "Hóa đơn điện tử (*.pdf;*.xml;*.png;*.jpg;*.jpeg)|*.pdf;*.xml;*.png;*.jpg;*.jpeg";
                if (f.ShowDialog(this) == DialogResult.OK) txtTep.Text = f.FileName;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucHopDong m = cboHopDong.SelectedItem as MucHopDong;
            if (m == null) { lblLoi.Text = "Hãy chọn hợp đồng."; cboHopDong.Focus(); return; }

            decimal truoc;
            if (!QuanLyHoaDonThanhToanBUS.TryDocSoTien(txtTruocThue.Text, out truoc))
            {
                lblLoi.Text = "Giá trị trước thuế không hợp lệ (nhập số tiền, đơn vị đồng).";
                txtTruocThue.Focus();
                return;
            }

            decimal thue = 0m;
            if (!string.IsNullOrWhiteSpace(txtTienThue.Text) && !QuanLyHoaDonThanhToanBUS.TryDocSoTien(txtTienThue.Text, out thue))
            {
                lblLoi.Text = "Tiền thuế không hợp lệ (nhập số tiền, đơn vị đồng).";
                txtTienThue.Focus();
                return;
            }

            HoaDonInput x = new HoaDonInput
            {
                MaHoaDon = CheDoSua ? Convert.ToInt32(hoaDonSua["MAHOADON"]) : 0,
                MaHD = m.MaHD,
                SoHoaDon = txtSoHoaDon.Text,
                KyHieu = txtKyHieu.Text,
                NgayLap = dtpNgayLap.Value.Date,
                GiaTriTruocThue = truoc,
                TienThue = thue,
                GhiChu = txtGhiChu.Text
            };

            string loi;
            int ma;
            Cursor = Cursors.WaitCursor;
            btnLuu.Enabled = false;
            try
            {
                if (CheDoSua)
                {
                    loi = bus.CapNhatHoaDon(x, txtTep.Text.Trim());
                    ma = x.MaHoaDon;
                }
                else
                {
                    loi = bus.GhiNhanHoaDon(x, txtTep.Text.Trim(), out ma);
                }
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

            MaHoaDonDaLuu = ma;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string Ngan(Exception ex)
        {
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
