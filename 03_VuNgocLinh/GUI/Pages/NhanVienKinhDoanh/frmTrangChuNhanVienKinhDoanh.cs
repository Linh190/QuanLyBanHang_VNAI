using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// 1.1.7 frmTrangChuNhanVienKinhDoanh: Trang chủ của Nhân viên kinh doanh (trang nhúng trong pnlWorkspace của FrmMain).
    ///
    /// Giao diện nằm trong frmTrangChuNhanVienKinhDoanh.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   tlpThe     : 6 thẻ chỉ số (lịch hẹn hôm nay, cơ hội đang mở, báo giá chờ gửi, báo giá chờ tạo đơn,
    ///                lead đang xử lý, đạt chỉ tiêu kỳ này)
    ///   tlpNoiDung : khungViecCanLam (dgvViecCanLam), khungLichHen (dgvLichHen),
    ///                khungCoHoi (chartCoHoi), khungTienDo (tiến độ chỉ tiêu doanh thu)
    ///
    /// Mọi số liệu chỉ thuộc về nhân viên đang đăng nhập (Session.MaNhanVien).
    /// Dữ liệu tải ở luồng nền (không treo giao diện khi CSDL chậm) và tự làm mới mỗi 60 giây (tmrLamMoi).
    /// Số liệu và cách tính xem TrangChuNhanVienKinhDoanhDAL.
    /// </summary>
    public partial class FrmTrangChuNhanVienKinhDoanh : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private const int SoDongViecCanLam = 30;
        private const int SoDongLichHen = 30;

        private readonly TrangChuNhanVienKinhDoanhBUS bus = new TrangChuNhanVienKinhDoanhBUS();
        private bool dangTai;
        private decimal phanTramChiTieu;

        public FrmTrangChuNhanVienKinhDoanh()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmTrangChuNhanVienKinhDoanh_Load(object sender, EventArgs e)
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

        /// <summary>Thanh tiến độ: phần đã đạt (pnlThanhDat) rộng theo % chỉ tiêu, tối đa bằng cả thanh.</summary>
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

            int maNv;
            if (!int.TryParse(Session.MaNhanVien, out maNv))
            {
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = "Không xác định được nhân viên đang đăng nhập (tài khoản chưa gắn với hồ sơ nhân viên).";
                return;
            }

            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                TrangChuNhanVienKinhDoanhDTO dto =
                    await Task.Run(() => bus.LayDuLieu(maNv, SoDongViecCanLam, SoDongLichHen));
                if (IsDisposed) return;

                HienThi(dto);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  tự làm mới mỗi 60 giây";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTrangChuNhanVienKinhDoanh] " + ex);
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

        private void HienThi(TrangChuNhanVienKinhDoanhDTO d)
        {
            // ── Thẻ 1: lịch hẹn hôm nay, nhắc lịch quá hạn chưa cập nhật ──
            lblLichHen.Text = d.LichHenHomNay.ToString("N0");
            if (d.LichHenQuaHan > 0)
            {
                lblPhuLichHen.Text = d.LichHenQuaHan + " lịch quá hạn chưa cập nhật";
                lblPhuLichHen.ForeColor = RoseDam;
            }
            else
            {
                lblPhuLichHen.Text = "không có lịch quá hạn";
                lblPhuLichHen.ForeColor = Slate;
            }

            // ── Thẻ 2: cơ hội đang mở ──
            lblCoHoi.Text = d.CoHoiDangMo.ToString("N0");
            lblPhuCoHoi.Text = d.CoHoiDangMo > 0 ? "dự kiến " + RutGon(d.GiaTriCoHoiDangMo) : "chưa có cơ hội đang mở";

            // ── Thẻ 3–4: báo giá cần bạn xử lý ──
            DatTheCanXuLy(lblBaoGiaGui, lblPhuBaoGiaGui, d.BaoGiaChoGui, "đã duyệt, chờ gửi khách", "không có báo giá chờ gửi");
            DatTheCanXuLy(lblBaoGiaDon, lblPhuBaoGiaDon, d.BaoGiaChoTaoDon, "khách đã chấp nhận", "không có báo giá chờ tạo đơn");

            // ── Thẻ 5: lead đang xử lý ──
            lblLead.Text = d.LeadDangXuLy.ToString("N0");
            lblPhuLead.Text = d.LeadMoi > 0 ? d.LeadMoi + " lead mới chưa tư vấn" : "chưa có lead mới";

            // ── Thẻ 6: đạt chỉ tiêu kỳ này ──
            if (d.CoChiTieu)
            {
                decimal dat = d.DoanhSoKy / d.ChiTieuKy * 100m;
                lblChiTieu.Text = dat.ToString("0") + "%";
                lblChiTieu.ForeColor = MauDat(dat);
                lblPhuChiTieu.Text = RutGon(d.DoanhSoKy) + " / " + RutGon(d.ChiTieuKy);
            }
            else
            {
                lblChiTieu.Text = "—";
                lblChiTieu.ForeColor = Ink;
                lblPhuChiTieu.Text = "chưa được giao chỉ tiêu";
            }

            HienThiViecCanLam(d.ViecCanLam);
            HienThiLichHen(d.LichHenSapToi);
            HienThiCoHoi(d.CoHoiTheoGiaiDoan);
            HienThiTienDo(d);
        }

        /// <summary>Có việc tồn thì tô đỏ con số để nhân viên chú ý; không có thì ghi rõ "không có ...".</summary>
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
                string loai = Convert.ToString(r["LOAI"]);
                DateTime han = Convert.ToDateTime(r["HAN"]);

                // Lịch hẹn có giờ cụ thể; các việc còn lại chỉ có ngày
                string hanText = loai.StartsWith("Lịch hẹn", StringComparison.Ordinal)
                    ? han.ToString("dd/MM/yyyy HH:mm")
                    : han.ToString("dd/MM/yyyy");

                int i = dgvViecCanLam.Rows.Add(
                    loai,
                    Convert.ToString(r["MOTA"]),
                    Convert.ToString(r["DOITUONG"]),
                    hanText);

                // Việc gấp tô đỏ, việc cần để ý (sắp hết hạn, quá ngày chốt) tô cam
                bool canDeY = loai.Contains("sắp hết hạn") || loai.Contains("quá hạn chốt");
                dgvViecCanLam.Rows[i].Cells[0].Style.ForeColor = canDeY ? AmberDam : RoseDam;
                dgvViecCanLam.Rows[i].Cells[1].ToolTipText = Convert.ToString(r["MOTA"]);
                dgvViecCanLam.Rows[i].Cells[2].ToolTipText = Convert.ToString(r["DOITUONG"]);
            }

            dgvViecCanLam.ClearSelection();
            dgvViecCanLam.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvViecCanLam.Visible = coDong;
            lblKhongViec.Visible = !coDong;
            lblTieuDeViecCanLam.Text = "Việc cần làm" + (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
        }

        private void HienThiLichHen(DataTable dt)
        {
            dgvLichHen.SuspendLayout();
            dgvLichHen.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                DateTime tg = Convert.ToDateTime(r["THOIGIAN"]);
                int i = dgvLichHen.Rows.Add(
                    tg.ToString("dd/MM HH:mm"),
                    Convert.ToString(r["LOAI"]),
                    Convert.ToString(r["TIEUDE"]),
                    Convert.ToString(r["DOITUONG"]));

                // Lịch của hôm nay in màu nhấn để dễ thấy
                if (tg.Date == DateTime.Today) dgvLichHen.Rows[i].Cells[0].Style.ForeColor = RoseDam;
                dgvLichHen.Rows[i].Cells[2].ToolTipText = Convert.ToString(r["TIEUDE"]);
                dgvLichHen.Rows[i].Cells[3].ToolTipText = Convert.ToString(r["DOITUONG"]);
            }

            dgvLichHen.ClearSelection();
            dgvLichHen.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvLichHen.Visible = coDong;
            lblKhongLich.Visible = !coDong;
            lblTieuDeLichHen.Text = "Lịch hẹn 7 ngày tới" + (coDong ? "  (" + dt.Rows.Count + ")" : string.Empty);
        }

        private void HienThiCoHoi(DataTable dt)
        {
            List<VnaiBarItem> ds = new List<VnaiBarItem>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new VnaiBarItem(
                    Convert.ToString(r["GIAIDOAN"]),
                    Convert.ToInt32(r["SO_CH"]),
                    RutGon(Convert.ToDecimal(r["GIA_TRI"]))));
            }
            BieuDoNgang.Nap(chartCoHoi, ds);
        }

        private void HienThiTienDo(TrangChuNhanVienKinhDoanhDTO d)
        {
            bool co = d.CoChiTieu;
            pnlTienDo.Visible = co;
            lblKhongChiTieu.Visible = !co;

            if (!co)
            {
                phanTramChiTieu = 0m;
                CapNhatThanhTienDo();
                return;
            }

            decimal dat = d.DoanhSoKy / d.ChiTieuKy * 100m;
            phanTramChiTieu = dat;
            Color mau = MauDat(dat);

            lblTienDoPhanTram.Text = dat.ToString("0.#") + "%";
            lblTienDoPhanTram.ForeColor = mau;
            pnlThanhDat.BackColor = mau;

            string ky = string.Empty;
            if (d.ChiTieuTuNgay.HasValue && d.ChiTieuDenNgay.HasValue)
            {
                int conLai = (d.ChiTieuDenNgay.Value.Date - DateTime.Today).Days;
                ky = "Kỳ " + d.ChiTieuTuNgay.Value.ToString("dd/MM/yyyy") + " – " + d.ChiTieuDenNgay.Value.ToString("dd/MM/yyyy") +
                     (conLai > 0 ? "  ·  còn " + conLai + " ngày" : "  ·  hết hạn hôm nay");
            }
            lblTienDoKy.Text = ky;

            decimal chenh = d.ChiTieuKy - d.DoanhSoKy;
            lblTienDoChiTiet.Text =
                "Thực hiện: " + d.DoanhSoKy.ToString("N0") + " đ" + Environment.NewLine +
                "Chỉ tiêu: " + d.ChiTieuKy.ToString("N0") + " đ" + Environment.NewLine +
                (chenh > 0
                    ? "Còn thiếu: " + chenh.ToString("N0") + " đ"
                    : "Đã vượt chỉ tiêu: " + (-chenh).ToString("N0") + " đ");

            CapNhatThanhTienDo();
        }

        private void CapNhatThanhTienDo()
        {
            decimal pt = Math.Max(0m, Math.Min(100m, phanTramChiTieu));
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

        /// <summary>Màu theo mức đạt chỉ tiêu: từ 100% xanh, dưới 50% đỏ, còn lại cam.</summary>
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
