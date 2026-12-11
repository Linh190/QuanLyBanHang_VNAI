using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// 1.1.8 frmTrangChuKeToan: Trang chủ của Kế toán (trang nhúng trong pnlWorkspace của FrmMain).
    ///
    /// Giao diện nằm trong frmTrangChuKeToan.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   tlpThe     : 6 thẻ chỉ số (đơn hàng chờ lập hợp đồng, hóa đơn cần ghi nhận, thanh toán chờ xác nhận,
    ///                hợp đồng sắp hết hạn, công nợ còn phải thu, hợp đồng đang thực hiện)
    ///   tlpNoiDung : khungViecCanLam (dgvViecCanLam), khungHetHan (dgvHetHan),
    ///                khungTrangThai (chartTrangThai), khungThuTien (tiến độ thu tiền)
    ///
    /// Số liệu tính trên toàn bộ hợp đồng, hóa đơn và thanh toán của công ty (bộ phận kế toán dùng chung).
    /// Dữ liệu tải ở luồng nền (không treo giao diện khi CSDL chậm) và tự làm mới mỗi 60 giây (tmrLamMoi).
    /// Số liệu và cách tính xem TrangChuKeToanDAL.
    /// </summary>
    public partial class FrmTrangChuKeToan : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private const int SoDongViecCanLam = 30;
        private const int SoDongHetHan = 30;

        /// <summary>Thứ tự và tên hiển thị của trạng thái hợp đồng trong biểu đồ (theo vòng đời hợp đồng).</summary>
        private static readonly KeyValuePair<string, string>[] TrangThaiHopDong =
        {
            new KeyValuePair<string, string>("NHAP", "Nháp"),
            new KeyValuePair<string, string>("CHO_DUYET", "Chờ duyệt"),
            new KeyValuePair<string, string>("DA_DUYET", "Đã duyệt"),
            new KeyValuePair<string, string>("DA_KY", "Đã ký"),
            new KeyValuePair<string, string>("DANG_THUC_HIEN", "Đang thực hiện"),
            new KeyValuePair<string, string>("HET_HAN", "Hết hạn"),
            new KeyValuePair<string, string>("THANH_LY", "Thanh lý"),
            new KeyValuePair<string, string>("HUY", "Đã hủy")
        };

        private readonly TrangChuKeToanBUS bus = new TrangChuKeToanBUS();
        private bool dangTai;
        private decimal phanTramThu;

        public FrmTrangChuKeToan()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmTrangChuKeToan_Load(object sender, EventArgs e)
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

        /// <summary>Thanh tiến độ: phần đã thu (pnlThanhDat) rộng theo % giá trị hợp đồng, tối đa bằng cả thanh.</summary>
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
                TrangChuKeToanDTO dto = await Task.Run(() => bus.LayDuLieu(SoDongViecCanLam, SoDongHetHan));
                if (IsDisposed) return;

                HienThi(dto);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  tự làm mới mỗi 60 giây";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTrangChuKeToan] " + ex);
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

        private void HienThi(TrangChuKeToanDTO d)
        {
            // ── Thẻ 1–3: việc cần xử lý, có việc tồn thì tô đỏ con số ──
            DatTheCanXuLy(lblDonHang, lblPhuDonHang, d.DonHangChoLapHopDong,
                "tổng giá trị " + RutGon(d.GiaTriDonHangChoLapHopDong), "không có đơn chờ lập HĐ");
            DatTheCanXuLy(lblHoaDon, lblPhuHoaDon, d.HoaDonCanGhiNhan,
                "đã nghiệm thu, chưa xuất đủ", "không có hợp đồng cần ghi");
            DatTheCanXuLy(lblThanhToan, lblPhuThanhToan, d.ThanhToanChoXacNhan,
                "tổng " + RutGon(d.GiaTriThanhToanChoXacNhan), "không có khoản chờ xác nhận");

            // ── Thẻ 4: hợp đồng sắp hết hạn (có hợp đồng đã quá hạn thì nêu rõ) ──
            lblHetHan.Text = d.HopDongSapHetHan.ToString("N0");
            lblHetHan.ForeColor = d.HopDongSapHetHan > 0 ? RoseDam : Ink;
            if (d.HopDongSapHetHan == 0)
                lblPhuHetHan.Text = "không có hợp đồng sắp hết hạn";
            else if (d.HopDongQuaHan > 0)
                lblPhuHetHan.Text = "gồm " + d.HopDongQuaHan + " đã quá hạn";
            else
                lblPhuHetHan.Text = "trong " + d.SoNgayCanhBao + " ngày tới";

            // ── Thẻ 5: công nợ còn phải thu ──
            lblCongNo.Text = RutGon(d.CongNo);
            lblPhuCongNo.Text = d.SoHopDongConCongNo > 0
                ? d.SoHopDongConCongNo + " hợp đồng còn công nợ"
                : "không còn công nợ";

            // ── Thẻ 6: hợp đồng đang thực hiện ──
            lblDangTH.Text = d.HopDongDangThucHien.ToString("N0");
            lblPhuDangTH.Text = d.HopDongDangThucHien > 0
                ? "giá trị " + RutGon(d.GiaTriHopDongDangThucHien)
                : "chưa có hợp đồng đang thực hiện";

            HienThiViecCanLam(d.ViecCanLam);
            HienThiHetHan(d);
            HienThiTrangThai(d.HopDongTheoTrangThai);
            HienThiThuTien(d);
        }

        /// <summary>Có việc tồn thì tô đỏ con số để kế toán chú ý; không có thì ghi rõ "không có ...".</summary>
        private static void DatTheCanXuLy(Label so, Label phu, int soLuong, string loiNhac, string khongCo)
        {
            so.Text = soLuong.ToString("N0");
            so.ForeColor = soLuong > 0 ? RoseDam : Ink;
            phu.Text = soLuong > 0 ? loiNhac : khongCo;
        }

        private void HienThiViecCanLam(DataTable dt)
        {
            dgvViecCanLam.SuspendLayout();
            dgvViecCanLam.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string moTa = Convert.ToString(r["MOTA"]);
                if (r["SOTIEN"] != DBNull.Value)
                    moTa += "  ·  " + Convert.ToDecimal(r["SOTIEN"]).ToString("N0") + " đ";

                int i = dgvViecCanLam.Rows.Add(
                    Convert.ToString(r["LOAI"]),
                    moTa,
                    Convert.ToString(r["DOITUONG"]),
                    Convert.ToDateTime(r["HAN"]).ToString("dd/MM/yyyy"));

                // Việc gấp (UT = 1) tô đỏ, việc cần để ý tô cam
                bool gap = Convert.ToInt32(r["UT"]) == 1;
                dgvViecCanLam.Rows[i].Cells[0].Style.ForeColor = gap ? RoseDam : AmberDam;
                dgvViecCanLam.Rows[i].Cells[1].ToolTipText = moTa;
                dgvViecCanLam.Rows[i].Cells[2].ToolTipText = Convert.ToString(r["DOITUONG"]);
            }

            dgvViecCanLam.ClearSelection();
            dgvViecCanLam.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvViecCanLam.Visible = coDong;
            lblKhongViec.Visible = !coDong;
            lblTieuDeViecCanLam.Text = "Việc cần làm" + (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
        }

        private void HienThiHetHan(TrangChuKeToanDTO d)
        {
            DataTable dt = d.HopDongSapHetHanDanhSach;

            dgvHetHan.SuspendLayout();
            dgvHetHan.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                DateTime han = Convert.ToDateTime(r["NGAYHETHAN"]);
                int conLai = Convert.ToInt32(r["CON_LAI"]);

                string conLaiText;
                Color mau;
                if (conLai < 0)
                {
                    conLaiText = "quá " + (-conLai) + " ngày";
                    mau = RoseDam;
                }
                else if (conLai == 0)
                {
                    conLaiText = "hôm nay";
                    mau = RoseDam;
                }
                else
                {
                    conLaiText = conLai + " ngày";
                    mau = conLai <= 7 ? AmberDam : Ink;
                }

                int i = dgvHetHan.Rows.Add(
                    Convert.ToString(r["SOHOPDONG"]),
                    Convert.ToString(r["DOITUONG"]),
                    han.ToString("dd/MM/yyyy"),
                    conLaiText);

                dgvHetHan.Rows[i].Cells[3].Style.ForeColor = mau;
                dgvHetHan.Rows[i].Cells[1].ToolTipText = Convert.ToString(r["DOITUONG"]);
            }

            dgvHetHan.ClearSelection();
            dgvHetHan.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvHetHan.Visible = coDong;
            lblKhongHetHan.Visible = !coDong;
            lblTieuDeHetHan.Text = "Hợp đồng sắp hết hạn trong " + d.SoNgayCanhBao + " ngày" +
                                   (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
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

        private void HienThiThuTien(TrangChuKeToanDTO d)
        {
            bool co = d.SoHopDongTheoDoiCongNo > 0 && d.TongGiaTriHopDong > 0;
            pnlThuTien.Visible = co;
            lblKhongThuTien.Visible = !co;

            if (!co)
            {
                phanTramThu = 0m;
                CapNhatThanhTienDo();
                return;
            }

            decimal dat = d.DaThu / d.TongGiaTriHopDong * 100m;
            phanTramThu = dat;
            Color mau = MauDat(dat);

            lblThuTienPhanTram.Text = dat.ToString("0.#") + "%";
            lblThuTienPhanTram.ForeColor = mau;
            pnlThanhDat.BackColor = mau;

            lblThuTienKy.Text = "đã thu / giá trị hợp đồng  ·  " + d.SoHopDongTheoDoiCongNo + " hợp đồng, " +
                                d.SoHopDongConCongNo + " còn công nợ";

            lblThuTienChiTiet.Text =
                "Giá trị hợp đồng: " + d.TongGiaTriHopDong.ToString("N0") + " đ" + Environment.NewLine +
                "Đã xuất hóa đơn: " + d.DaXuatHoaDon.ToString("N0") + " đ" + Environment.NewLine +
                "Đã thu: " + d.DaThu.ToString("N0") + " đ" + Environment.NewLine +
                "Còn phải thu: " + d.CongNo.ToString("N0") + " đ" +
                (d.DieuChinhCongNo != 0m ? "  (đã trừ điều chỉnh " + d.DieuChinhCongNo.ToString("N0") + " đ)" : string.Empty);

            CapNhatThanhTienDo();
        }

        private void CapNhatThanhTienDo()
        {
            decimal pt = Math.Max(0m, Math.Min(100m, phanTramThu));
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

        /// <summary>Màu theo tỷ lệ đã thu: từ 100% xanh, dưới 50% đỏ, còn lại cam.</summary>
        private static Color MauDat(decimal phanTram)
        {
            if (phanTram >= 100m) return EmeraldDam;
            if (phanTram < 50m) return RoseDam;
            return AmberDam;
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
