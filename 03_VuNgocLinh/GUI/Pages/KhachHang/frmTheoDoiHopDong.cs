using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// 1.1.9 frmTheoDoiHopDong: Khách hàng theo dõi hợp đồng của đơn vị mình: thời hạn hiệu lực, hóa đơn,
    /// các khoản thanh toán và công nợ còn lại, trang nhúng trong pnlWorkspace của FrmMain.
    ///
    /// Giao diện nằm trong frmTheoDoiHopDong.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe     : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   khungDanhSach : danh sách hợp đồng (dgvHopDong) kèm ô lọc tình trạng và tìm kiếm
    ///   khungChiTiet  : chi tiết hợp đồng đang chọn: thông tin chung (tlpThongTin), câu giải thích thời hạn
    ///                   (lblMoTaThoiHan), tình hình thanh toán (pnlCongNo: thanh tiến độ pnlThanh, các số liệu,
    ///                   điều khoản thanh toán), hóa đơn (dgvHoaDon) và các khoản thanh toán (dgvThanhToan)
    ///
    /// Trang chỉ XEM: không có thao tác ghi. Chỉ hiển thị hợp đồng (từ khi đã ký) của đơn vị gắn với tài khoản
    /// đăng nhập (TAIKHOAN.MAKH); ghi chú nội bộ, lý do hủy và đường dẫn tệp không được đưa ra cho khách.
    /// Cảnh báo "sắp hết hạn" theo tham số hệ thống SO_NGAY_CANH_BAO_HOP_DONG (cùng trang chủ Khách hàng).
    /// Dữ liệu tải ở luồng nền để không treo giao diện khi CSDL chậm.
    /// </summary>
    public partial class FrmTheoDoiHopDong : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color IndigoDam = Color.FromArgb(67, 56, 202);
        private static readonly Color TealDam = Color.FromArgb(15, 118, 110);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");
        private const string ChuaCo = "—";

        /// <summary>Điều kiện lọc ứng với từng mục của cboTrangThai (null = tất cả); cùng thứ tự với Items trong Designer.</summary>
        private static readonly Func<HopDongKhachHangDTO, bool>[] LocTinhTrang =
        {
            null,
            d => d.DangHieuLuc,
            d => d.ThoiHan == MucThoiHanHopDong.SapHet || d.ThoiHan == MucThoiHanHopDong.QuaHan,
            d => d.ConCongNo,
            d => d.TrangThai == HopDongKhachHangBUS.HetHan,
            d => d.TrangThai == HopDongKhachHangBUS.ThanhLy
        };

        private readonly HopDongKhachHangBUS bus = new HopDongKhachHangBUS();
        private bool dangTai;
        private bool dangNap;                       // true khi đang nạp lại lưới: bỏ qua SelectionChanged
        private bool coDonVi;                       // false nếu tài khoản chưa gắn đơn vị
        private List<HopDongKhachHangDTO> tatCa = new List<HopDongKhachHangDTO>();

        public FrmTheoDoiHopDong()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmTheoDoiHopDong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThai.SelectedIndex = 0;
            dangNap = false;

            HienChiTiet(null);
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            ApDungLoc();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            ApDungLoc();
        }

        private void dgvHopDong_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet(DongDangChon());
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
                // null = tài khoản chưa gắn đơn vị; danh sách rỗng = đơn vị chưa có hợp đồng nào
                List<HopDongKhachHangDTO> ds = await Task.Run(() =>
                {
                    int? maKh = bus.TimMaKhachHang();
                    return maKh.HasValue ? bus.LayDanhSach(maKh.Value) : null;
                });
                if (IsDisposed) return;

                coDonVi = ds != null;
                tatCa = ds ?? new List<HopDongKhachHangDTO>();

                if (!coDonVi)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Tài khoản này chưa gắn với đơn vị khách hàng nào nên chưa có hợp đồng để hiển thị.";
                }
                else
                {
                    lblPhuDe.ForeColor = Slate;
                    lblPhuDe.Text = "Chỉ hiển thị hợp đồng đã ký của đơn vị bạn  ·  Cập nhật lúc " +
                                    DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
                }
                ApDungLoc();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTheoDoiHopDong] " + ex);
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

        /// <summary>Nạp lại lưới danh sách theo bộ lọc, giữ hợp đồng đang chọn nếu còn trong kết quả.</summary>
        private void ApDungLoc()
        {
            HopDongKhachHangDTO truoc = DongDangChon();
            int? giu = truoc == null ? (int?)null : truoc.MaHD;

            Func<HopDongKhachHangDTO, bool> dieuKien =
                LocTinhTrang[Math.Max(0, Math.Min(cboTrangThai.SelectedIndex, LocTinhTrang.Length - 1))];
            string tu = (txtTimKiem.Text ?? string.Empty).Trim().ToLower(ViVN);

            dangNap = true;
            dgvHopDong.SuspendLayout();
            dgvHopDong.Rows.Clear();

            int chon = -1;
            foreach (HopDongKhachHangDTO d in tatCa)
            {
                if (dieuKien != null && !dieuKien(d)) continue;
                if (tu.Length > 0 &&
                    d.SoHopDong.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0 &&
                    d.TenHopDong.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0)
                    continue;

                int i = dgvHopDong.Rows.Add(
                    d.SoHopDong,
                    Ngay(d.NgayHetHan),
                    d.ConCongNo ? Tien(d.ConPhaiThanhToan) : "Đã đủ",
                    HopDongKhachHangBUS.TenTinhTrang(d));
                dgvHopDong.Rows[i].Tag = d;
                dgvHopDong.Rows[i].Cells[2].Style.ForeColor = d.ConCongNo ? AmberDam : EmeraldDam;
                dgvHopDong.Rows[i].Cells[3].Style.ForeColor = MauTinhTrang(d);
                if (d.TenHopDong.Length > 0) dgvHopDong.Rows[i].Cells[0].ToolTipText = d.TenHopDong;
                if (giu.HasValue && d.MaHD == giu.Value) chon = i;
            }

            int so = dgvHopDong.Rows.Count;
            dgvHopDong.ClearSelection();
            if (chon < 0 && so > 0) chon = 0;
            if (chon >= 0)
            {
                dgvHopDong.Rows[chon].Selected = true;
                dgvHopDong.CurrentCell = dgvHopDong.Rows[chon].Cells[0];
            }
            dgvHopDong.ResumeLayout();
            dangNap = false;

            dgvHopDong.Visible = so > 0;
            lblKhongHopDong.Visible = so == 0;
            if (!coDonVi) lblKhongHopDong.Text = "Chưa có đơn vị nào gắn với tài khoản này.";
            else if (tatCa.Count == 0) lblKhongHopDong.Text = "Đơn vị chưa có hợp đồng nào được ký.";
            else lblKhongHopDong.Text = "Không có hợp đồng nào phù hợp với bộ lọc.";

            int conNo = 0, canhBao = 0;
            foreach (HopDongKhachHangDTO d in tatCa)
            {
                if (d.ConCongNo) conNo++;
                if (d.ThoiHan == MucThoiHanHopDong.SapHet || d.ThoiHan == MucThoiHanHopDong.QuaHan) canhBao++;
            }
            lblTieuDeDanhSach.Text = "Hợp đồng" + (tatCa.Count > 0 ? "  (" + tatCa.Count + ")" : string.Empty) +
                                     (conNo > 0 ? "  ·  " + conNo + " còn công nợ" : string.Empty) +
                                     (canhBao > 0 ? "  ·  " + canhBao + " sắp hết hạn / quá hạn" : string.Empty);

            HienChiTiet(DongDangChon());
        }

        private void HienChiTiet(HopDongKhachHangDTO d)
        {
            dgvHoaDon.Rows.Clear();
            dgvThanhToan.Rows.Clear();

            if (d == null)
            {
                lblTieuDeChiTiet.Text = "Chi tiết hợp đồng";
                Label[] cacGiaTri = { lblTen, lblLoai, lblTinhTrang, lblNgayKy, lblHieuLuc, lblNv,
                                      lblGiaTri, lblDaXuat, lblDaThanhToan, lblConLai };
                foreach (Label l in cacGiaTri)
                {
                    l.Text = ChuaCo;
                    l.ForeColor = Ink;
                }
                tip.SetToolTip(lblTen, null);
                tip.SetToolTip(lblNv, null);
                tip.SetToolTip(lblDieuKhoan, null);

                lblMoTaThoiHan.ForeColor = Slate;
                lblMoTaThoiHan.Text = coDonVi && tatCa.Count > 0
                    ? "Chọn một hợp đồng trong danh sách để xem thời hạn, hóa đơn và công nợ."
                    : string.Empty;
                pnlThanh.Dat(0d, 0d);
                lblPhanTram.Text = string.Empty;
                lblMoTaThanhToan.Text = string.Empty;
                lblDieuKhoan.Text = string.Empty;

                dgvHoaDon.Visible = false;
                lblKhongHoaDon.Visible = false;
                dgvThanhToan.Visible = false;
                lblKhongThanhToan.Visible = false;
                return;
            }

            // Thông tin chung
            lblTieuDeChiTiet.Text = "Chi tiết hợp đồng " + d.SoHopDong;
            lblTen.Text = Hoac(d.TenHopDong);
            tip.SetToolTip(lblTen, d.TenHopDong);
            lblLoai.Text = HopDongKhachHangBUS.TenLoai(d);
            lblTinhTrang.Text = HopDongKhachHangBUS.TenTinhTrang(d);
            lblTinhTrang.ForeColor = MauTinhTrang(d);
            lblNgayKy.Text = Ngay(d.NgayKy);
            lblHieuLuc.Text = d.NgayHetHan.HasValue
                ? d.NgayHieuLuc.ToString("dd/MM/yyyy") + " đến " + d.NgayHetHan.Value.ToString("dd/MM/yyyy")
                : "Từ " + d.NgayHieuLuc.ToString("dd/MM/yyyy") + " (không ghi ngày hết hạn)";
            lblNv.Text = TomTatNhanVien(d);
            tip.SetToolTip(lblNv, lblNv.Text);

            // Thời hạn
            lblMoTaThoiHan.ForeColor = MauThoiHan(d);
            lblMoTaThoiHan.Text = HopDongKhachHangBUS.MoTaThoiHan(d);

            // Tình hình thanh toán
            lblGiaTri.Text = Tien(d.GiaTri);
            lblDaXuat.Text = Tien(d.DaXuatHoaDon);
            lblDaThanhToan.Text = Tien(d.DaThanhToan);
            lblConLai.Text = Tien(d.ConPhaiThanhToan);
            lblConLai.ForeColor = d.ConCongNo ? AmberDam : EmeraldDam;
            pnlThanh.Dat(d.TyLeDaThanhToan, d.TyLeChoXacNhan);
            lblPhanTram.Text = "Đã thanh toán " + ((int)Math.Round(d.TyLeDaThanhToan * 100d)).ToString(ViVN) + "%";
            lblMoTaThanhToan.ForeColor = d.ConCongNo ? AmberDam : EmeraldDam;
            lblMoTaThanhToan.Text = HopDongKhachHangBUS.MoTaThanhToan(d);
            lblDieuKhoan.Text = "Điều khoản thanh toán: " + Hoac(d.DieuKhoanThanhToan);
            tip.SetToolTip(lblDieuKhoan, d.DieuKhoanThanhToan);

            // Hóa đơn
            dgvHoaDon.SuspendLayout();
            foreach (HoaDonHopDongKhachHangDTO h in d.HoaDon)
            {
                dgvHoaDon.Rows.Add(
                    h.KyHieu.Length > 0 ? h.KyHieu + "-" + h.SoHoaDon : h.SoHoaDon,
                    h.NgayLap.ToString("dd/MM/yyyy"),
                    Tien(h.GiaTriTruocThue),
                    Tien(h.TienThue),
                    Tien(h.TongGiaTri));
            }
            dgvHoaDon.ClearSelection();
            dgvHoaDon.ResumeLayout();

            bool coHoaDon = dgvHoaDon.Rows.Count > 0;
            dgvHoaDon.Visible = coHoaDon;
            lblKhongHoaDon.Visible = !coHoaDon;
            lblKhongHoaDon.Text = "Chưa có hóa đơn nào được ghi nhận cho hợp đồng này.";
            lblTieuDeHoaDon.Text = "Hóa đơn" + (coHoaDon ? "  (" + d.HoaDon.Count + ")" : string.Empty);

            // Các khoản thanh toán
            dgvThanhToan.SuspendLayout();
            foreach (ThanhToanHopDongKhachHangDTO t in d.ThanhToan)
            {
                bool cho = t.TrangThai == HopDongKhachHangBUS.ThanhToanChoXacNhan;
                string noiDung = t.NoiDung.Length > 0
                    ? t.NoiDung
                    : (t.SoHoaDon.Length > 0 ? "Thanh toán theo hóa đơn " + t.SoHoaDon : ChuaCo);

                int i = dgvThanhToan.Rows.Add(
                    t.NgayThanhToan.ToString("dd/MM/yyyy"),
                    Tien(t.SoTien),
                    HopDongKhachHangBUS.TenPhuongThuc(t.PhuongThuc),
                    noiDung,
                    HopDongKhachHangBUS.TenTinhTrangThanhToan(t.TrangThai));
                dgvThanhToan.Rows[i].Cells[4].Style.ForeColor = cho ? AmberDam : EmeraldDam;
                dgvThanhToan.Rows[i].Cells[3].ToolTipText = t.MaGiaoDich.Length > 0
                    ? noiDung + "\nMã giao dịch: " + t.MaGiaoDich
                    : noiDung;
            }
            dgvThanhToan.ClearSelection();
            dgvThanhToan.ResumeLayout();

            bool coThanhToan = dgvThanhToan.Rows.Count > 0;
            dgvThanhToan.Visible = coThanhToan;
            lblKhongThanhToan.Visible = !coThanhToan;
            lblKhongThanhToan.Text = "Chưa có khoản thanh toán nào được ghi nhận. Nội dung sẽ hiển thị tại đây khi công ty ghi nhận.";
            lblTieuDeThanhToan.Text = "Các khoản thanh toán" + (coThanhToan ? "  (" + d.ThanhToan.Count + ")" : string.Empty);
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private HopDongKhachHangDTO DongDangChon()
        {
            if (dgvHopDong.SelectedRows.Count == 0) return null;
            return dgvHopDong.SelectedRows[0].Tag as HopDongKhachHangDTO;
        }

        /// <summary>Màu tình trạng: cam khi sắp hết hạn, đỏ khi quá hạn, xám khi đã kết thúc.</summary>
        private static Color MauTinhTrang(HopDongKhachHangDTO d)
        {
            switch (d.TrangThai)
            {
                case HopDongKhachHangBUS.DaKy: return IndigoDam;
                case HopDongKhachHangBUS.DangThucHien:
                    if (d.ThoiHan == MucThoiHanHopDong.QuaHan) return RoseDam;
                    if (d.ThoiHan == MucThoiHanHopDong.SapHet) return AmberDam;
                    return TealDam;
                default: return Slate;
            }
        }

        /// <summary>Màu dòng giải thích thời hạn: theo mức cảnh báo, hợp đồng đã kết thúc thì màu xám.</summary>
        private static Color MauThoiHan(HopDongKhachHangDTO d)
        {
            switch (d.ThoiHan)
            {
                case MucThoiHanHopDong.QuaHan: return RoseDam;
                case MucThoiHanHopDong.SapHet: return AmberDam;
                case MucThoiHanHopDong.DaKetThuc: return Slate;
                default: return d.DangHieuLuc ? TealDam : Slate;
            }
        }

        private static string TomTatNhanVien(HopDongKhachHangDTO d)
        {
            if (string.IsNullOrWhiteSpace(d.TenNhanVien)) return ChuaCo;

            string s = d.TenNhanVien;
            if (!string.IsNullOrWhiteSpace(d.SdtNhanVien)) s += "  ·  " + d.SdtNhanVien;
            if (!string.IsNullOrWhiteSpace(d.EmailNhanVien)) s += "  ·  " + d.EmailNhanVien;
            return s;
        }

        private static string Ngay(DateTime? v)
        {
            return v.HasValue ? v.Value.ToString("dd/MM/yyyy") : ChuaCo;
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
        }

        private static string Hoac(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? ChuaCo : s;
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

    /// <summary>
    /// Thanh tiến độ thanh toán của hợp đồng, tự vẽ: phần đã thanh toán (xanh lá) và phần đã ghi nhận nhưng
    /// chờ công ty xác nhận (vàng) trên nền xám, hai đầu bo tròn.
    /// Dùng ở frmTheoDoiHopDong; tỷ lệ (0 đến 1 so với giá trị hợp đồng) do form đặt qua <see cref="Dat"/>.
    /// </summary>
    public sealed class TienDoThanhToanPanel : Panel
    {
        private static readonly Color Nen = Color.FromArgb(226, 232, 240);
        private static readonly Color DaThu = Color.FromArgb(16, 185, 129);
        private static readonly Color ChoXacNhan = Color.FromArgb(251, 191, 36);

        private double daThu;
        private double choXacNhan;

        public TienDoThanhToanPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Đặt tỷ lệ đã thanh toán và tỷ lệ chờ xác nhận (mỗi tỷ lệ từ 0 đến 1, tổng không quá 1).</summary>
        public void Dat(double tyLeDaThanhToan, double tyLeChoXacNhan)
        {
            daThu = Math.Max(0d, Math.Min(1d, tyLeDaThanhToan));
            choXacNhan = Math.Max(0d, Math.Min(1d - daThu, tyLeChoXacNhan));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            int rong = Width - 1;
            int cao = Height - 1;
            if (rong < 2 || cao < 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath nen = BoTron(new RectangleF(0, 0, rong, cao), cao / 2f))
            {
                using (Brush b = new SolidBrush(Nen)) g.FillPath(b, nen);

                // Chỉ vẽ phần tô bên trong đường bo của thanh nền
                g.SetClip(nen);

                float xaDaThu = (float)(rong * daThu);
                float xaCho = (float)(rong * choXacNhan);

                if (xaDaThu > 0f)
                {
                    using (Brush b = new SolidBrush(DaThu))
                        g.FillRectangle(b, 0, 0, xaDaThu, cao + 1);
                }
                if (xaCho > 0f)
                {
                    using (Brush b = new SolidBrush(ChoXacNhan))
                        g.FillRectangle(b, xaDaThu, 0, xaCho, cao + 1);
                }
                g.ResetClip();
            }
        }

        private static GraphicsPath BoTron(RectangleF r, float bk)
        {
            float d = Math.Min(bk * 2f, Math.Min(r.Width, r.Height));
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
