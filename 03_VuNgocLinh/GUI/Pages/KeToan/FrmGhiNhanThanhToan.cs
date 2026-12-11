using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// Popup ghi nhận một khoản thanh toán của khách hàng theo hợp đồng (UC86). Mỗi lần thu tiền là một bản ghi riêng.
    /// Có thể gắn với một hóa đơn còn hiệu lực của hợp đồng đó. Tick "xác nhận ngay" khi đã nhận tiền; bỏ tick thì khoản ở
    /// trạng thái Chờ xác nhận (chưa tính vào số đã thu) cho đến khi kế toán xác nhận ở trang chính.
    /// maHdGoiY / maHoaDonGoiY: hợp đồng và hóa đơn chọn sẵn (0 / null = chưa chọn). Hiển thị lỗi tại chỗ, chỉ đóng khi lưu thành công (MaTTDaLuu).
    /// </summary>
    public partial class FrmGhiNhanThanhToan : Form
    {
        private const string KhongGanHoaDon = "Không gắn hóa đơn";

        private sealed class MucHopDong
        {
            public int MaHD;
            public string Text;
            public decimal GiaTri, DaThu, DieuChinh, ConPhaiThu;
            public override string ToString() { return Text; }
        }

        private sealed class MucHoaDon
        {
            public int? MaHoaDon;
            public string Text;
            public decimal ConLai;
            public override string ToString() { return Text; }
        }

        private readonly QuanLyHoaDonThanhToanBUS bus = new QuanLyHoaDonThanhToanBUS();
        private readonly int maHdGoiY;
        private readonly int? maHoaDonGoiY;
        private bool dangNap;

        /// <summary>MATT vừa lưu (0 nếu chưa lưu).</summary>
        public int MaTTDaLuu { get; private set; }

        public FrmGhiNhanThanhToan(int maHdGoiY, int? maHoaDonGoiY)
        {
            this.maHdGoiY = maHdGoiY;
            this.maHoaDonGoiY = maHoaDonGoiY;
            InitializeComponent();
        }

        private void FrmGhiNhanThanhToan_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            dtpNgay.MaxDate = DateTime.Today;
            dtpNgay.Value = DateTime.Today;
            cboPhuongThuc.SelectedIndex = 1;                    // Chuyển khoản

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
                        DaThu = Convert.ToDecimal(r["DA_THU"]),
                        DieuChinh = Convert.ToDecimal(r["DIEU_CHINH"]),
                        ConPhaiThu = Convert.ToDecimal(r["CON_PHAI_THU"])
                    });
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh sách hợp đồng: " + Ngan(ex);
            }

            foreach (object o in cboHopDong.Items)
            {
                if (((MucHopDong)o).MaHD == maHdGoiY) { cboHopDong.SelectedItem = o; break; }
            }
            dangNap = false;

            NapHoaDon();
            if (cboHopDong.Items.Count == 0 && lblLoi.Text.Length == 0)
                lblLoi.Text = "Chưa có hợp đồng nào đã ký để ghi nhận thanh toán.";
        }

        private void cboHopDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            NapHoaDon();
        }

        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            GoiYSoTien();
        }

        /// <summary>Đổ hóa đơn còn hiệu lực của hợp đồng đang chọn vào cboHoaDon và cập nhật dòng gợi ý công nợ.</summary>
        private void NapHoaDon()
        {
            MucHopDong m = cboHopDong.SelectedItem as MucHopDong;

            dangNap = true;
            cboHoaDon.Items.Clear();
            cboHoaDon.Items.Add(new MucHoaDon { MaHoaDon = null, Text = KhongGanHoaDon });
            cboHoaDon.SelectedIndex = 0;

            if (m == null)
            {
                lblThongTinHd.Text = string.Empty;
                dangNap = false;
                return;
            }

            lblThongTinHd.Text = "Giá trị hợp đồng " + m.GiaTri.ToString("N0") + " đ  ·  đã thu " + m.DaThu.ToString("N0") + " đ"
                                 + (m.DieuChinh > 0 ? "  ·  điều chỉnh giảm " + m.DieuChinh.ToString("N0") + " đ" : string.Empty)
                                 + "  ·  còn phải thu " + (m.ConPhaiThu < 0 ? 0m : m.ConPhaiThu).ToString("N0") + " đ";

            try
            {
                DataTable hd = bus.LayHoaDonHieuLucCuaHopDong(m.MaHD);
                foreach (DataRow r in hd.Rows)
                {
                    decimal conLai = Convert.ToDecimal(r["CON_LAI"]);
                    MucHoaDon h = new MucHoaDon
                    {
                        MaHoaDon = Convert.ToInt32(r["MAHOADON"]),
                        ConLai = conLai,
                        Text = Convert.ToString(r["KYHIEU"]).Trim() + " / " + Convert.ToString(r["SOHOADON"]).Trim()
                               + " · " + Convert.ToDecimal(r["TONGGIATRI"]).ToString("N0") + " đ"
                               + " · còn " + (conLai < 0 ? 0m : conLai).ToString("N0") + " đ"
                    };
                    cboHoaDon.Items.Add(h);
                    if (maHoaDonGoiY.HasValue && maHoaDonGoiY.Value == h.MaHoaDon.Value && m.MaHD == maHdGoiY) cboHoaDon.SelectedItem = h;
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được hóa đơn của hợp đồng: " + Ngan(ex);
            }
            dangNap = false;

            GoiYSoTien();
        }

        /// <summary>Gợi ý số tiền (chỉ khi ô còn trống): phần hóa đơn chưa thu, nhưng không vượt công nợ còn lại của hợp đồng.</summary>
        private void GoiYSoTien()
        {
            if (txtSoTien.Text.Trim().Length > 0) return;

            MucHopDong m = cboHopDong.SelectedItem as MucHopDong;
            MucHoaDon h = cboHoaDon.SelectedItem as MucHoaDon;
            if (m == null) return;

            decimal goiY = m.ConPhaiThu;
            if (h != null && h.MaHoaDon.HasValue && h.ConLai < goiY) goiY = h.ConLai;
            if (goiY > 0) txtSoTien.Text = goiY.ToString("N0");
        }

        private void txtSoTien_Leave(object sender, EventArgs e)
        {
            decimal v;
            if (QuanLyHoaDonThanhToanBUS.TryDocSoTien(txtSoTien.Text, out v)) txtSoTien.Text = v.ToString("N0");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucHopDong m = cboHopDong.SelectedItem as MucHopDong;
            if (m == null) { lblLoi.Text = "Hãy chọn hợp đồng."; cboHopDong.Focus(); return; }

            decimal soTien;
            if (!QuanLyHoaDonThanhToanBUS.TryDocSoTien(txtSoTien.Text, out soTien))
            {
                lblLoi.Text = "Số tiền không hợp lệ (nhập số tiền, đơn vị đồng).";
                txtSoTien.Focus();
                return;
            }

            MucHoaDon h = cboHoaDon.SelectedItem as MucHoaDon;
            string phuongThuc = cboPhuongThuc.SelectedIndex == 0 ? QuanLyHoaDonThanhToanBUS.PtTienMat
                              : (cboPhuongThuc.SelectedIndex == 1 ? QuanLyHoaDonThanhToanBUS.PtChuyenKhoan
                              : (cboPhuongThuc.SelectedIndex == 2 ? QuanLyHoaDonThanhToanBUS.PtKhac : string.Empty));

            ThanhToanInput x = new ThanhToanInput
            {
                MaHD = m.MaHD,
                MaHoaDon = h == null ? null : h.MaHoaDon,
                SoTien = soTien,
                NgayThanhToan = dtpNgay.Value.Date,
                PhuongThuc = phuongThuc,
                MaGiaoDich = txtMaGiaoDich.Text,
                NoiDung = txtNoiDung.Text,
                XacNhanNgay = chkXacNhanNgay.Checked
            };

            string loi;
            int ma;
            Cursor = Cursors.WaitCursor;
            btnLuu.Enabled = false;
            try
            {
                loi = bus.GhiNhanThanhToan(x, out ma);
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

            MaTTDaLuu = ma;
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
