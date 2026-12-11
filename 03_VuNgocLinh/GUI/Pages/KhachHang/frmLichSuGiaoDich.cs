using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// 1.1.9 frmLichSuGiaoDich: Khách hàng xem lịch sử giao dịch của đơn vị mình (UC102): hóa đơn công ty đã xuất,
    /// các khoản thanh toán và điều chỉnh công nợ của mọi hợp đồng từ khi đã ký. Trang nhúng trong pnlWorkspace của FrmMain.
    ///
    /// Giao diện nằm trong frmLichSuGiaoDich.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe     : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   pnlThongKe    : bốn ô số liệu theo kết quả đang lọc (số giao dịch, hóa đơn, đã thanh toán, chờ xác nhận)
    ///   khungDanhSach : bộ lọc (loại giao dịch, khoảng thời gian, tìm kiếm), danh sách giao dịch (dgvGiaoDich)
    ///                   và phần mô tả chi tiết giao dịch đang chọn (lblChiTiet)
    ///
    /// Trang chỉ XEM: không có thao tác ghi. Chỉ hiển thị giao dịch của đơn vị gắn với tài khoản đăng nhập
    /// (TAIKHOAN.MAKH); lý do điều chỉnh công nợ, ghi chú nội bộ và đường dẫn tệp không được đưa ra cho khách.
    /// Dữ liệu tải ở luồng nền để không treo giao diện khi CSDL chậm.
    /// </summary>
    public partial class FrmLichSuGiaoDich : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color IndigoDam = Color.FromArgb(67, 56, 202);
        private static readonly Color TealDam = Color.FromArgb(15, 118, 110);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        /// <summary>Điều kiện lọc ứng với từng mục của cboLoai (null = tất cả); cùng thứ tự với Items trong Designer.</summary>
        private static readonly Func<GiaoDichKhachHangDTO, bool>[] LocLoai =
        {
            null,
            g => g.Loai == LichSuGiaoDichKhachHangBUS.HoaDon,
            g => g.Loai == LichSuGiaoDichKhachHangBUS.ThanhToan,
            g => g.Loai == LichSuGiaoDichKhachHangBUS.DieuChinh,
            g => g.Loai == LichSuGiaoDichKhachHangBUS.ThanhToan &&
                 g.TrangThai == LichSuGiaoDichKhachHangBUS.ThanhToanChoXacNhan
        };

        private readonly LichSuGiaoDichKhachHangBUS bus = new LichSuGiaoDichKhachHangBUS();
        private bool dangTai;
        private bool dangNap;                       // true khi đang nạp lại lưới: bỏ qua SelectionChanged
        private bool coDonVi;                       // false nếu tài khoản chưa gắn đơn vị
        private List<GiaoDichKhachHangDTO> tatCa = new List<GiaoDichKhachHangDTO>();

        public FrmLichSuGiaoDich()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmLichSuGiaoDich_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboLoai.SelectedIndex = 0;
            cboThoiGian.SelectedIndex = 0;
            dangNap = false;

            HienChiTiet(null);
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            ApDungLoc();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            ApDungLoc();
        }

        private void dgvGiaoDich_SelectionChanged(object sender, EventArgs e)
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
                // null = tài khoản chưa gắn đơn vị; danh sách rỗng = đơn vị chưa có giao dịch nào
                List<GiaoDichKhachHangDTO> ds = await Task.Run(() =>
                {
                    int? maKh = bus.TimMaKhachHang();
                    return maKh.HasValue ? bus.LayDanhSach(maKh.Value) : null;
                });
                if (IsDisposed) return;

                coDonVi = ds != null;
                tatCa = ds ?? new List<GiaoDichKhachHangDTO>();

                if (!coDonVi)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Tài khoản này chưa gắn với đơn vị khách hàng nào nên chưa có giao dịch để hiển thị.";
                }
                else
                {
                    lblPhuDe.ForeColor = Slate;
                    lblPhuDe.Text = "Hóa đơn, thanh toán và điều chỉnh công nợ của đơn vị bạn  ·  Cập nhật lúc " +
                                    DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
                }
                ApDungLoc();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmLichSuGiaoDich] " + ex);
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

        /// <summary>
        /// Nạp lại lưới theo bộ lọc, giữ giao dịch đang chọn nếu còn trong kết quả,
        /// và cập nhật bốn ô số liệu theo đúng kết quả đang hiển thị.
        /// </summary>
        private void ApDungLoc()
        {
            GiaoDichKhachHangDTO truoc = DongDangChon();

            Func<GiaoDichKhachHangDTO, bool> dieuKien =
                LocLoai[Math.Max(0, Math.Min(cboLoai.SelectedIndex, LocLoai.Length - 1))];
            int khoang = Math.Max(0, cboThoiGian.SelectedIndex);
            string tu = (txtTimKiem.Text ?? string.Empty).Trim().ToLower(ViVN);

            decimal tongHoaDon = 0m, daThanhToan = 0m, choXacNhan = 0m;

            dangNap = true;
            dgvGiaoDich.SuspendLayout();
            dgvGiaoDich.Rows.Clear();

            int chon = -1;
            foreach (GiaoDichKhachHangDTO g in tatCa)
            {
                if (dieuKien != null && !dieuKien(g)) continue;
                if (!TrongKhoang(g.Ngay, khoang)) continue;

                string tieuDe = LichSuGiaoDichKhachHangBUS.TieuDe(g);
                if (tu.Length > 0 &&
                    tieuDe.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0 &&
                    g.SoHopDong.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0 &&
                    g.MaGiaoDich.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0)
                    continue;

                int i = dgvGiaoDich.Rows.Add(
                    g.Ngay.ToString("dd/MM/yyyy"),
                    LichSuGiaoDichKhachHangBUS.TenLoai(g.Loai),
                    tieuDe,
                    g.SoHopDong,
                    Tien(g.SoTien),
                    LichSuGiaoDichKhachHangBUS.TenTinhTrang(g));
                DataGridViewRow dong = dgvGiaoDich.Rows[i];
                dong.Tag = g;
                dong.Cells[1].Style.ForeColor = MauLoai(g);
                dong.Cells[4].Style.ForeColor = MauLoai(g);
                dong.Cells[5].Style.ForeColor = MauTinhTrang(g);
                dong.Cells[2].ToolTipText = tieuDe;
                if (ReferenceEquals(g, truoc)) chon = i;

                if (g.Loai == LichSuGiaoDichKhachHangBUS.HoaDon) tongHoaDon += g.SoTien;
                else if (g.Loai == LichSuGiaoDichKhachHangBUS.ThanhToan)
                {
                    if (g.TrangThai == LichSuGiaoDichKhachHangBUS.ThanhToanChoXacNhan) choXacNhan += g.SoTien;
                    else daThanhToan += g.SoTien;
                }
            }

            int so = dgvGiaoDich.Rows.Count;
            dgvGiaoDich.ClearSelection();
            if (chon < 0 && so > 0) chon = 0;
            if (chon >= 0)
            {
                dgvGiaoDich.Rows[chon].Selected = true;
                dgvGiaoDich.CurrentCell = dgvGiaoDich.Rows[chon].Cells[0];
            }
            dgvGiaoDich.ResumeLayout();
            dangNap = false;

            dgvGiaoDich.Visible = so > 0;
            lblKhongGiaoDich.Visible = so == 0;
            if (!coDonVi) lblKhongGiaoDich.Text = "Chưa có đơn vị nào gắn với tài khoản này.";
            else if (tatCa.Count == 0) lblKhongGiaoDich.Text = "Đơn vị chưa có giao dịch nào được ghi nhận.";
            else lblKhongGiaoDich.Text = "Không có giao dịch nào phù hợp với bộ lọc.";

            lblTieuDeDanhSach.Text = "Giao dịch" +
                                     (tatCa.Count > 0 ? "  (" + so + " / " + tatCa.Count + ")" : string.Empty);

            // Bốn ô số liệu theo kết quả đang lọc
            lblSoGiaoDich.Text = so.ToString("N0", ViVN);
            lblTongHoaDon.Text = Tien(tongHoaDon);
            lblDaThanhToan.Text = Tien(daThanhToan);
            lblChoXacNhan.Text = Tien(choXacNhan);
            lblChoXacNhan.ForeColor = choXacNhan > 0m ? AmberDam : Ink;

            HienChiTiet(DongDangChon());
        }

        private void HienChiTiet(GiaoDichKhachHangDTO g)
        {
            if (g == null)
            {
                lblChiTiet.ForeColor = Slate;
                lblChiTiet.Text = coDonVi && tatCa.Count > 0
                    ? "Chọn một giao dịch trong danh sách để xem chi tiết."
                    : string.Empty;
                return;
            }

            lblChiTiet.ForeColor = Ink;
            lblChiTiet.Text = LichSuGiaoDichKhachHangBUS.MoTaChiTiet(g);
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private GiaoDichKhachHangDTO DongDangChon()
        {
            if (dgvGiaoDich.SelectedRows.Count == 0) return null;
            return dgvGiaoDich.SelectedRows[0].Tag as GiaoDichKhachHangDTO;
        }

        /// <summary>Khoảng thời gian ứng với từng mục của cboThoiGian: 0 tất cả, 1 là 30 ngày, 2 là 90 ngày, 3 là năm nay.</summary>
        private static bool TrongKhoang(DateTime ngay, int muc)
        {
            DateTime homNay = DateTime.Today;
            switch (muc)
            {
                case 1: return ngay.Date >= homNay.AddDays(-30);
                case 2: return ngay.Date >= homNay.AddDays(-90);
                case 3: return ngay.Year == homNay.Year;
                default: return true;
            }
        }

        /// <summary>Màu loại giao dịch: tím cho hóa đơn, xanh lá cho thanh toán, xanh ngọc cho điều chỉnh công nợ.</summary>
        private static Color MauLoai(GiaoDichKhachHangDTO g)
        {
            switch (g.Loai)
            {
                case LichSuGiaoDichKhachHangBUS.HoaDon: return IndigoDam;
                case LichSuGiaoDichKhachHangBUS.ThanhToan: return EmeraldDam;
                case LichSuGiaoDichKhachHangBUS.DieuChinh: return TealDam;
                default: return Ink;
            }
        }

        /// <summary>Màu tình trạng: cam cho khoản đang chờ công ty xác nhận, các trường hợp còn lại màu xám.</summary>
        private static Color MauTinhTrang(GiaoDichKhachHangDTO g)
        {
            return g.Loai == LichSuGiaoDichKhachHangBUS.ThanhToan &&
                   g.TrangThai == LichSuGiaoDichKhachHangBUS.ThanhToanChoXacNhan
                ? AmberDam
                : Slate;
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
