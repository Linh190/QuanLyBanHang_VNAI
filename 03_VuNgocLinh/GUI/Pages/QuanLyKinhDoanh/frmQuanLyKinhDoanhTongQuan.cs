using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// 1.1.6 frmQuanLyKinhDoanhTongQuan: Tổng quan của Quản lý kinh doanh (trang nhúng trong pnlWorkspace của FrmMain).
    ///
    /// Giao diện nằm trong frmQuanLyKinhDoanhTongQuan.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   tlpThe     : 6 thẻ chỉ số (doanh thu tháng, đạt chỉ tiêu, cơ hội mở, báo giá / hợp đồng chờ duyệt, lead chưa phân công)
    ///   tlpNoiDung : khungDoanhThu (chartDoanhThu), khungCanXuLy (dgvCanXuLy),
    ///                khungCoHoi (chartCoHoi), khungChiTieu (dgvChiTieu)
    ///
    /// Dữ liệu tải ở luồng nền (không treo giao diện khi CSDL chậm) và tự làm mới mỗi 60 giây (tmrLamMoi).
    /// Số liệu và cách tính xem QuanLyKinhDoanhTongQuanDAL.
    /// </summary>
    public partial class FrmQuanLyKinhDoanhTongQuan : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private const int SoDongCanXuLy = 20;

        private readonly QuanLyKinhDoanhTongQuanBUS bus = new QuanLyKinhDoanhTongQuanBUS();
        private bool dangTai;

        public FrmQuanLyKinhDoanhTongQuan()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyKinhDoanhTongQuan_Load(object sender, EventArgs e)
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
                QuanLyKinhDoanhTongQuanDTO dto = await Task.Run(() => bus.LayDuLieu(SoDongCanXuLy));
                if (IsDisposed) return;

                HienThi(dto);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  tự làm mới mỗi 60 giây";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyKinhDoanhTongQuan] " + ex);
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

        private void HienThi(QuanLyKinhDoanhTongQuanDTO d)
        {
            // ── Thẻ 1: doanh thu tháng này so với tháng trước ──
            lblDoanhThu.Text = RutGon(d.DoanhThuThangNay);
            if (d.DoanhThuThangTruoc > 0)
            {
                decimal pt = (d.DoanhThuThangNay - d.DoanhThuThangTruoc) / d.DoanhThuThangTruoc * 100m;
                lblPhuDoanhThu.Text = (pt >= 0 ? "+" : string.Empty) + pt.ToString("0.#") + "% so với tháng trước";
                lblPhuDoanhThu.ForeColor = pt >= 0 ? EmeraldDam : RoseDam;
            }
            else
            {
                lblPhuDoanhThu.Text = "Tháng trước: " + RutGon(d.DoanhThuThangTruoc);
                lblPhuDoanhThu.ForeColor = Slate;
            }

            // ── Thẻ 2: đạt chỉ tiêu của kỳ hiện tại ──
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
                lblPhuChiTieu.Text = "chưa đặt chỉ tiêu kỳ này";
            }

            // ── Thẻ 3–6: số lượng ──
            lblCoHoi.Text = d.CoHoiDangMo.ToString("N0");
            lblPhuCoHoi.Text = d.CoHoiDangMo > 0 ? "dự kiến " + RutGon(d.GiaTriCoHoiDangMo) : "chưa có cơ hội đang mở";

            DatTheCanXuLy(lblBaoGia, lblPhuBaoGia, d.BaoGiaChoDuyet, "cần bạn duyệt");
            DatTheCanXuLy(lblHopDong, lblPhuHopDong, d.HopDongChoDuyet, "cần bạn duyệt");
            DatTheCanXuLy(lblLead, lblPhuLead, d.LeadChuaPhanCong, "cần phân công nhân viên");

            HienThiDoanhThu(d.DoanhThu6Thang);
            HienThiCoHoi(d.CoHoiTheoGiaiDoan);
            HienThiCanXuLy(d.CanXuLy, d.BaoGiaChoDuyet + d.HopDongChoDuyet);
            HienThiChiTieu(d.ChiTieuNhanVien);
        }

        /// <summary>Có việc tồn thì tô đỏ con số để quản lý chú ý; không có thì ghi rõ "không có việc tồn".</summary>
        private static void DatTheCanXuLy(Label so, Label phu, int soLuong, string loiNhac)
        {
            so.Text = soLuong.ToString("N0");
            so.ForeColor = soLuong > 0 ? RoseDam : Ink;
            phu.Text = soLuong > 0 ? loiNhac : "không có việc tồn";
        }

        private void HienThiDoanhThu(DataTable dt)
        {
            List<VnaiBarItem> ds = new List<VnaiBarItem>();
            foreach (DataRow r in dt.Rows)
            {
                DateTime thang = Convert.ToDateTime(r["THANG"]);
                decimal tien = Convert.ToDecimal(r["DOANH_THU"]);
                ds.Add(new VnaiBarItem
                {
                    Label = "Tháng " + thang.ToString("MM/yyyy"),
                    Value = (int)Math.Round(tien / 1000000m),   // độ dài thanh theo triệu đồng
                    ValueText = RutGon(tien)
                });
            }
            BieuDoNgang.Nap(chartDoanhThu, ds);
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

        private void HienThiCanXuLy(DataTable dt, int tongChoDuyet)
        {
            dgvCanXuLy.SuspendLayout();
            dgvCanXuLy.Rows.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string loai = Convert.ToString(r["LOAI"]);
                int i = dgvCanXuLy.Rows.Add(
                    loai,
                    Convert.ToString(r["SO"]),
                    Convert.ToString(r["KHACHHANG"]),
                    Convert.ToDecimal(r["GIATRI"]).ToString("N0"),
                    Convert.ToDateTime(r["NGAY"]).ToString("dd/MM/yyyy"));

                // Hợp đồng sắp hết hạn: tô cam để phân biệt với việc chờ duyệt
                if (loai.Contains("hết hạn")) dgvCanXuLy.Rows[i].Cells[0].Style.ForeColor = AmberDam;
                dgvCanXuLy.Rows[i].Cells[2].ToolTipText = Convert.ToString(r["KHACHHANG"]);
            }

            dgvCanXuLy.ClearSelection();
            dgvCanXuLy.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvCanXuLy.Visible = coDong;
            lblKhongCanXuLy.Visible = !coDong;
            lblTieuDeCanXuLy.Text = "Cần xử lý" + (tongChoDuyet > 0 ? "  (" + tongChoDuyet + " chờ duyệt)" : string.Empty);
        }

        private void HienThiChiTieu(DataTable dt)
        {
            dgvChiTieu.SuspendLayout();
            dgvChiTieu.Rows.Clear();

            DateTime? tu = null, den = null;
            foreach (DataRow r in dt.Rows)
            {
                decimal chiTieu = Convert.ToDecimal(r["CHI_TIEU"]);
                decimal thucHien = Convert.ToDecimal(r["THUC_HIEN"]);
                tu = Convert.ToDateTime(r["TUNGAY"]);
                den = Convert.ToDateTime(r["DENNGAY"]);

                string datText = "—";
                Color mau = Slate;
                if (chiTieu > 0)
                {
                    decimal dat = thucHien / chiTieu * 100m;
                    datText = dat.ToString("0") + "%";
                    mau = MauDat(dat);
                }

                int i = dgvChiTieu.Rows.Add(
                    Convert.ToString(r["HOTEN"]),
                    chiTieu.ToString("N0"),
                    thucHien.ToString("N0"),
                    datText);
                dgvChiTieu.Rows[i].Cells[3].Style.ForeColor = mau;
                dgvChiTieu.Rows[i].Cells[0].ToolTipText =
                    Convert.ToString(r["MANVNOIBO"]) + "  ·  " +
                    Convert.ToDateTime(r["TUNGAY"]).ToString("dd/MM/yyyy") + " – " +
                    Convert.ToDateTime(r["DENNGAY"]).ToString("dd/MM/yyyy");
            }

            dgvChiTieu.ClearSelection();
            dgvChiTieu.ResumeLayout();

            bool coDong = dt.Rows.Count > 0;
            dgvChiTieu.Visible = coDong;
            lblKhongChiTieu.Visible = !coDong;
            lblTieuDeChiTieu.Text = "Chỉ tiêu theo nhân viên" +
                (coDong && tu.HasValue && den.HasValue
                    ? "  (" + tu.Value.ToString("dd/MM") + " – " + den.Value.ToString("dd/MM/yyyy") + ")"
                    : string.Empty);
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
