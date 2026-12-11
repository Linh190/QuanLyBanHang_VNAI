using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// 1.1.9 frmTrangChuKhachHang: Trang chủ của Khách hàng (trang nhúng trong pnlWorkspace của FrmMain).
    ///
    /// Giao diện nằm trong frmTrangChuKhachHang.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề trang, dòng cập nhật (kèm tên đơn vị), nút Làm mới
    ///   tlpThe     : 6 thẻ chỉ số (báo giá chờ phản hồi, đơn hàng đang triển khai, hợp đồng đang hiệu lực,
    ///                hợp đồng sắp hết hạn, công nợ còn phải thanh toán, đã thanh toán)
    ///   tlpNoiDung : khungViec (dgvViec), khungDonHang (dgvDonHang),
    ///                khungTrangThai (chartTrangThai), khungThanhToan (tiến độ thanh toán)
    ///
    /// Số liệu chỉ thuộc đơn vị giáo dục gắn với tài khoản đang đăng nhập (TAIKHOAN.MAKH);
    /// hợp đồng nháp / chờ duyệt / đã hủy là việc nội bộ của công ty nên không hiển thị.
    /// Dữ liệu tải ở luồng nền (không treo giao diện khi CSDL chậm) và tự làm mới mỗi 60 giây (tmrLamMoi).
    /// Số liệu và cách tính xem TrangChuKhachHangDAL.
    /// </summary>
    public partial class FrmTrangChuKhachHang : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color IndigoDam = Color.FromArgb(67, 56, 202);

        private const int SoDongViec = 30;
        private const int SoDongDonHang = 30;

        /// <summary>Thứ tự và tên hiển thị của trạng thái hợp đồng trong biểu đồ (theo vòng đời hợp đồng, từ khi đã ký).</summary>
        private static readonly KeyValuePair<string, string>[] TrangThaiHopDong =
        {
            new KeyValuePair<string, string>("DA_KY", "Đã ký"),
            new KeyValuePair<string, string>("DANG_THUC_HIEN", "Đang thực hiện"),
            new KeyValuePair<string, string>("HET_HAN", "Hết hạn"),
            new KeyValuePair<string, string>("THANH_LY", "Thanh lý")
        };

        private readonly TrangChuKhachHangBUS bus = new TrangChuKhachHangBUS();
        private bool dangTai;
        private decimal phanTramDaTra;

        public FrmTrangChuKhachHang()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmTrangChuKhachHang_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            TaiDuLieu();
            tmrLamMoi.Start();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void tmrLamMoi_Tick(object sender, EventArgs e)
        {
            if (Visible) TaiDuLieu();
        }

        /// <summary>Thanh tiến độ: phần đã thanh toán (pnlThanhDat) rộng theo % giá trị hợp đồng, tối đa bằng cả thanh.</summary>
        private void pnlThanh_Resize(object sender, EventArgs e)
        {
            CapNhatThanhTienDo();
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu()
        {
            if (dangTai) return;

            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                TrangChuKhachHangDTO dto = await Task.Run(() =>
                {
                    int? maKh = bus.TimMaKhachHang();
                    return maKh.HasValue ? bus.LayDuLieu(maKh.Value, SoDongViec, SoDongDonHang) : null;
                });
                if (IsDisposed) return;

                if (dto == null)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Tài khoản này chưa gắn với đơn vị khách hàng nào nên chưa có số liệu để hiển thị.";
                    return;
                }

                HienThi(dto);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = (string.IsNullOrWhiteSpace(dto.TenDonVi) ? string.Empty : dto.TenDonVi + "  ·  ") +
                                "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") +
                                "  ·  tự làm mới mỗi 60 giây";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTrangChuKhachHang] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được dữ liệu: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed) btnLamMoi.Enabled = true;
            }
        }

        private void HienThi(TrangChuKhachHangDTO d)
        {
            // ── Thẻ 1: báo giá chờ phản hồi, có báo giá thì tô đỏ con số để đơn vị chú ý ──
            lblBaoGia.Text = d.BaoGiaChoPhanHoi.ToString("N0");
            lblBaoGia.ForeColor = d.BaoGiaChoPhanHoi > 0 ? RoseDam : Ink;
            if (d.BaoGiaChoPhanHoi == 0)
                lblPhuBaoGia.Text = "không có báo giá chờ phản hồi";
            else if (d.BaoGiaHanSomNhat.HasValue)
                lblPhuBaoGia.Text = "hạn sớm nhất " + d.BaoGiaHanSomNhat.Value.ToString("dd/MM/yyyy");
            else
                lblPhuBaoGia.Text = "cần phản hồi";

            // ── Thẻ 2: đơn hàng đang triển khai ──
            lblDonHang.Text = d.DonHangDangTrienKhai.ToString("N0");
            lblPhuDonHang.Text = d.DonHangDangTrienKhai > 0
                ? "giá trị " + RutGon(d.GiaTriDonHangDangTrienKhai)
                : "không có đơn đang triển khai";

            // ── Thẻ 3: hợp đồng đang hiệu lực ──
            lblHopDong.Text = d.HopDongHieuLuc.ToString("N0");
            lblPhuHopDong.Text = d.HopDongHieuLuc > 0
                ? "giá trị " + RutGon(d.GiaTriHopDongHieuLuc)
                : "chưa có hợp đồng đang hiệu lực";

            // ── Thẻ 4: hợp đồng sắp hết hạn (có hợp đồng đã quá hạn thì nêu rõ) ──
            lblHetHan.Text = d.HopDongSapHetHan.ToString("N0");
            lblHetHan.ForeColor = d.HopDongSapHetHan > 0 ? RoseDam : Ink;
            if (d.HopDongSapHetHan == 0)
                lblPhuHetHan.Text = "không có hợp đồng sắp hết hạn";
            else if (d.HopDongQuaHan > 0)
                lblPhuHetHan.Text = "gồm " + d.HopDongQuaHan + " đã quá hạn";
            else
                lblPhuHetHan.Text = "trong " + d.SoNgayCanhBao + " ngày tới";

            // ── Thẻ 5: còn phải thanh toán ──
            lblCongNo.Text = RutGon(d.CongNo);
            lblPhuCongNo.Text = d.SoHopDongConCongNo > 0
                ? d.SoHopDongConCongNo + " hợp đồng còn công nợ"
                : "không còn công nợ";

            // ── Thẻ 6: đã thanh toán (khoản kế toán đã xác nhận) ──
            lblDaTra.Text = RutGon(d.DaThanhToan);
            lblPhuDaTra.Text = d.SoKhoanDaThanhToan > 0
                ? d.SoKhoanDaThanhToan + " khoản đã xác nhận"
                : "chưa có khoản thanh toán";

            HienThiViec(d.ViecCanXuLy);
            HienThiDonHang(d.DonHang);
            HienThiTrangThai(d.HopDongTheoTrangThai);
            HienThiThanhToan(d);
        }

        private void HienThiViec(DataTable dt)
        {
            dgvViec.SuspendLayout();
            dgvViec.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string soTien = r["SOTIEN"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToDecimal(r["SOTIEN"]).ToString("N0") + " đ";

                int i = dgvViec.Rows.Add(
                    Convert.ToString(r["LOAI"]),
                    Convert.ToString(r["MOTA"]),
                    soTien,
                    Convert.ToDateTime(r["HAN"]).ToString("dd/MM/yyyy"));

                // Việc gấp (UT = 1) tô đỏ, việc cần để ý tô cam
                bool gap = Convert.ToInt32(r["UT"]) == 1;
                dgvViec.Rows[i].Cells[0].Style.ForeColor = gap ? RoseDam : AmberDam;
                dgvViec.Rows[i].Cells[1].ToolTipText = Convert.ToString(r["MOTA"]);
            }

            dgvViec.ClearSelection();
            dgvViec.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvViec.Visible = coDong;
            lblKhongViec.Visible = !coDong;
            lblTieuDeViec.Text = "Việc cần bạn xử lý" + (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
        }

        private void HienThiDonHang(DataTable dt)
        {
            dgvDonHang.SuspendLayout();
            dgvDonHang.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string trangThai = Convert.ToString(r["TRANGTHAI"]);
                string nghiemThu = r["NGHIEMTHU"] == DBNull.Value ? string.Empty : Convert.ToString(r["NGHIEMTHU"]);

                int i = dgvDonHang.Rows.Add(
                    Convert.ToString(r["SODH"]),
                    Convert.ToDateTime(r["NGAYDATHANG"]).ToString("dd/MM/yyyy"),
                    Convert.ToDecimal(r["TONGTIEN"]).ToString("N0") + " đ",
                    TenTrangThaiDonHang(trangThai),
                    TenNghiemThu(nghiemThu));

                dgvDonHang.Rows[i].Cells[3].Style.ForeColor = trangThai == "HOAN_THANH" ? EmeraldDam : Ink;
                dgvDonHang.Rows[i].Cells[4].Style.ForeColor = MauNghiemThu(nghiemThu);
            }

            dgvDonHang.ClearSelection();
            dgvDonHang.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvDonHang.Visible = coDong;
            lblKhongDonHang.Visible = !coDong;
            lblTieuDeDonHang.Text = "Đơn hàng của đơn vị" + (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
        }

        private void HienThiTrangThai(DataTable dt)
        {
            List<VnaiBarItem> ds = new List<VnaiBarItem>();
            foreach (KeyValuePair<string, string> tt in TrangThaiHopDong)
            {
                foreach (DataRow r in dt.Rows)
                {
                    if (!string.Equals(Convert.ToString(r["TRANGTHAI"]), tt.Key, StringComparison.Ordinal)) continue;

                    int so = Convert.ToInt32(r["SO_HD"]);
                    if (so > 0)
                        ds.Add(new VnaiBarItem(tt.Value, so, RutGon(Convert.ToDecimal(r["GIA_TRI"]))));
                    break;
                }
            }
            BieuDoNgang.Nap(chartTrangThai, ds);
        }

        private void HienThiThanhToan(TrangChuKhachHangDTO d)
        {
            bool co = d.SoHopDongTheoDoi > 0 && d.TongGiaTriHopDong > 0;
            pnlThanhToan.Visible = co;
            lblKhongThanhToan.Visible = !co;

            if (!co)
            {
                phanTramDaTra = 0m;
                CapNhatThanhTienDo();
                return;
            }

            decimal dat = d.DaThanhToan / d.TongGiaTriHopDong * 100m;
            phanTramDaTra = dat;
            Color mau = dat >= 100m ? EmeraldDam : IndigoDam;

            lblTTPhanTram.Text = dat.ToString("0.#") + "%";
            lblTTPhanTram.ForeColor = mau;
            pnlThanhDat.BackColor = mau;

            lblTTKy.Text = "đã thanh toán / giá trị hợp đồng  ·  " + d.SoHopDongTheoDoi + " hợp đồng, " +
                           d.SoHopDongConCongNo + " còn công nợ";

            lblTTChiTiet.Text =
                "Giá trị hợp đồng: " + d.TongGiaTriHopDong.ToString("N0") + " đ" + Environment.NewLine +
                "Đã xuất hóa đơn: " + d.DaXuatHoaDon.ToString("N0") + " đ" + Environment.NewLine +
                "Đã thanh toán: " + d.DaThanhToan.ToString("N0") + " đ" + Environment.NewLine +
                "Còn phải thanh toán: " + d.CongNo.ToString("N0") + " đ" +
                (d.DieuChinhCongNo != 0m ? "  (đã trừ điều chỉnh " + d.DieuChinhCongNo.ToString("N0") + " đ)" : string.Empty) +
                (d.ChoXacNhan > 0m
                    ? Environment.NewLine + "Đang chờ kế toán xác nhận: " + d.ChoXacNhan.ToString("N0") + " đ"
                    : string.Empty);

            CapNhatThanhTienDo();
        }

        private void CapNhatThanhTienDo()
        {
            decimal pt = Math.Max(0m, Math.Min(100m, phanTramDaTra));
            pnlThanhDat.Width = (int)Math.Round(pnlThanh.ClientSize.Width * (double)pt / 100.0);
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        /// <summary>Tiền dạng gọn cho thẻ và biểu đồ: 1,25 tỷ · 12,5 tr · 850.000 đ.</summary>
        private static string RutGon(decimal v)
        {
            decimal a = Math.Abs(v);
            if (a >= 1000000000m) return (v / 1000000000m).ToString("0.##") + " tỷ";
            if (a >= 1000000m) return (v / 1000000m).ToString("0.#") + " tr";
            return v.ToString("N0") + " đ";
        }

        private static string TenTrangThaiDonHang(string trangThai)
        {
            switch (trangThai)
            {
                case "MOI": return "Mới tạo";
                case "DA_XAC_NHAN": return "Đã xác nhận";
                case "DANG_TRIEN_KHAI": return "Đang triển khai";
                case "HOAN_THANH": return "Hoàn thành";
                default: return trangThai;
            }
        }

        /// <summary>Kết quả của biên bản nghiệm thu gần nhất; chưa có biên bản thì là "Chưa nghiệm thu".</summary>
        private static string TenNghiemThu(string ketQua)
        {
            switch (ketQua)
            {
                case "DAT": return "Đạt";
                case "CHUA_CHAP_NHAN": return "Chưa chấp nhận";
                default: return "Chưa nghiệm thu";
            }
        }

        private static Color MauNghiemThu(string ketQua)
        {
            switch (ketQua)
            {
                case "DAT": return EmeraldDam;
                case "CHUA_CHAP_NHAN": return RoseDam;
                default: return Slate;
            }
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
