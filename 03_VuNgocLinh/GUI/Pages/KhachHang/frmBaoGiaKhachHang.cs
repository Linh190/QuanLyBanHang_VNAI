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
    /// 1.1.9 frmBaoGiaKhachHang: Xem báo giá đã gửi và gửi phản hồi của Khách hàng (UC99 / FR58),
    /// trang nhúng trong pnlWorkspace của FrmMain.
    ///
    /// Giao diện nằm trong frmBaoGiaKhachHang.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe     : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   khungDanhSach : danh sách báo giá đã gửi (dgvBaoGia) kèm ô lọc tình trạng và tìm kiếm
    ///   khungChiTiet  : chi tiết báo giá đang chọn (thông tin, dgvChiTiet, tổng tiền, phản hồi) và nút Gửi phản hồi
    ///
    /// Chỉ hiển thị báo giá ĐÃ GỬI cho đơn vị gắn với tài khoản đăng nhập (TAIKHOAN.MAKH).
    /// Phản hồi (FrmPhanHoiBaoGiaKhachHang) là kênh hỗ trợ: không đổi trạng thái báo giá, nhân viên kinh doanh sẽ
    /// xác nhận lại với nhà trường. Mỗi báo giá chỉ gửi phản hồi một lần và chỉ trong thời hạn hiệu lực.
    /// Dữ liệu tải ở luồng nền để không treo giao diện khi CSDL chậm.
    /// </summary>
    public partial class FrmBaoGiaKhachHang : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color IndigoDam = Color.FromArgb(67, 56, 202);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");
        private const string ChuaCo = "—";

        /// <summary>Tình trạng ứng với từng mục của cboTrangThai (null = tất cả); cùng thứ tự với Items trong Designer.</summary>
        private static readonly string[] LocTinhTrang =
        {
            null,
            BaoGiaKhachHangBUS.ChoPhanHoi,
            BaoGiaKhachHangBUS.DaPhanHoi,
            BaoGiaKhachHangBUS.ChapNhan,
            BaoGiaKhachHangBUS.TuChoi,
            BaoGiaKhachHangBUS.HetHan
        };

        private readonly BaoGiaKhachHangBUS bus = new BaoGiaKhachHangBUS();
        private bool dangTai;
        private bool dangNap;                       // true khi đang nạp lại lưới: bỏ qua SelectionChanged
        private bool coDonVi;                       // false nếu tài khoản chưa gắn đơn vị
        private List<BaoGiaKhachHangDTO> tatCa = new List<BaoGiaKhachHangDTO>();

        public FrmBaoGiaKhachHang()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmBaoGiaKhachHang_Load(object sender, EventArgs e)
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

        private void dgvBaoGia_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet(DongDangChon());
        }

        private void btnPhanHoi_Click(object sender, EventArgs e)
        {
            BaoGiaKhachHangDTO bg = DongDangChon();
            if (bg == null || !bg.ChoPhepPhanHoi) return;

            using (FrmPhanHoiBaoGiaKhachHang f = new FrmPhanHoiBaoGiaKhachHang(bg))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu();
            }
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
                // null = tài khoản chưa gắn đơn vị; danh sách rỗng = đơn vị chưa nhận báo giá nào
                List<BaoGiaKhachHangDTO> ds = await Task.Run(() =>
                {
                    int? maKh = bus.TimMaKhachHang();
                    return maKh.HasValue ? bus.LayDanhSach(maKh.Value) : null;
                });
                if (IsDisposed) return;

                coDonVi = ds != null;
                tatCa = ds ?? new List<BaoGiaKhachHangDTO>();

                if (!coDonVi)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Tài khoản này chưa gắn với đơn vị khách hàng nào nên chưa có báo giá để hiển thị.";
                }
                else
                {
                    lblPhuDe.ForeColor = Slate;
                    lblPhuDe.Text = "Chỉ hiển thị báo giá đã gửi cho đơn vị bạn  ·  Cập nhật lúc " +
                                    DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
                }
                ApDungLoc();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmBaoGiaKhachHang] " + ex);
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

        /// <summary>Nạp lại lưới danh sách theo bộ lọc, giữ báo giá đang chọn nếu còn trong kết quả.</summary>
        private void ApDungLoc()
        {
            BaoGiaKhachHangDTO truoc = DongDangChon();
            int? giu = truoc == null ? (int?)null : truoc.MaBG;

            string tinhTrang = LocTinhTrang[Math.Max(0, Math.Min(cboTrangThai.SelectedIndex, LocTinhTrang.Length - 1))];
            string tu = (txtTimKiem.Text ?? string.Empty).Trim().ToLower(ViVN);

            dangNap = true;
            dgvBaoGia.SuspendLayout();
            dgvBaoGia.Rows.Clear();

            int chon = -1;
            foreach (BaoGiaKhachHangDTO d in tatCa)
            {
                if (tinhTrang != null && d.TinhTrang != tinhTrang) continue;
                if (tu.Length > 0 &&
                    d.SoBG.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0 &&
                    d.TenCoHoi.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0)
                    continue;

                int i = dgvBaoGia.Rows.Add(
                    d.SoBG,
                    d.TenCoHoi,
                    d.NgayBaoGia.ToString("dd/MM/yyyy"),
                    d.NgayHetHan.ToString("dd/MM/yyyy"),
                    Tien(d.TongThanhToan),
                    BaoGiaKhachHangBUS.TenTinhTrang(d.TinhTrang));
                dgvBaoGia.Rows[i].Tag = d;
                dgvBaoGia.Rows[i].Cells[5].Style.ForeColor = MauTinhTrang(d.TinhTrang);
                if (giu.HasValue && d.MaBG == giu.Value) chon = i;
            }

            int so = dgvBaoGia.Rows.Count;
            dgvBaoGia.ClearSelection();
            if (chon < 0 && so > 0) chon = 0;
            if (chon >= 0)
            {
                dgvBaoGia.Rows[chon].Selected = true;
                dgvBaoGia.CurrentCell = dgvBaoGia.Rows[chon].Cells[0];
            }
            dgvBaoGia.ResumeLayout();
            dangNap = false;

            dgvBaoGia.Visible = so > 0;
            lblKhongBaoGia.Visible = so == 0;
            if (!coDonVi) lblKhongBaoGia.Text = "Chưa có đơn vị nào gắn với tài khoản này.";
            else if (tatCa.Count == 0) lblKhongBaoGia.Text = "Đơn vị chưa nhận được báo giá nào.";
            else lblKhongBaoGia.Text = "Không có báo giá nào phù hợp với bộ lọc.";

            int choPhanHoi = 0;
            foreach (BaoGiaKhachHangDTO d in tatCa)
            {
                if (d.ChoPhepPhanHoi) choPhanHoi++;
            }
            lblTieuDeDanhSach.Text = "Báo giá đã gửi" + (tatCa.Count > 0 ? "  (" + tatCa.Count + ")" : string.Empty) +
                                     (choPhanHoi > 0 ? "  ·  " + choPhanHoi + " báo giá chờ phản hồi" : string.Empty);

            HienChiTiet(DongDangChon());
        }

        private void HienChiTiet(BaoGiaKhachHangDTO d)
        {
            dgvChiTiet.Rows.Clear();

            if (d == null)
            {
                lblTieuDeChiTiet.Text = "Chi tiết báo giá";
                Label[] cacGiaTri = { lblNgay, lblHan, lblTrangThai, lblNv };
                foreach (Label l in cacGiaTri)
                {
                    l.Text = ChuaCo;
                    l.ForeColor = Ink;
                }
                lblTongPhu.Text = string.Empty;
                lblTongThanhToan.Text = string.Empty;
                lblPhanHoi.ForeColor = Slate;
                lblPhanHoi.Text = coDonVi && tatCa.Count > 0 ? "Chọn một báo giá trong danh sách để xem chi tiết." : string.Empty;
                btnPhanHoi.Enabled = false;
                return;
            }

            lblTieuDeChiTiet.Text = "Chi tiết báo giá " + d.SoBG;
            lblNgay.Text = d.NgayBaoGia.ToString("dd/MM/yyyy");
            lblHan.Text = d.NgayHetHan.ToString("dd/MM/yyyy");
            lblTrangThai.Text = BaoGiaKhachHangBUS.TenTinhTrang(d.TinhTrang);
            lblTrangThai.ForeColor = MauTinhTrang(d.TinhTrang);
            lblNv.Text = TomTatNhanVien(d);

            dgvChiTiet.SuspendLayout();
            foreach (ChiTietBaoGiaKhachHangDTO c in d.ChiTiet)
            {
                int i = dgvChiTiet.Rows.Add(
                    c.TenSP,
                    Hoac(c.TenGoi),
                    c.SoLuong.ToString("#,##0.##", ViVN) + (c.DonViTinh.Length > 0 ? " " + c.DonViTinh : string.Empty),
                    Tien(c.DonGia),
                    c.TyLeGiam > 0m ? c.TyLeGiam.ToString("0.##", ViVN) + "%" : ChuaCo,
                    c.ThueSuat.ToString("0.##", ViVN) + "%",
                    Tien(c.ThanhTien));
                if (c.MoTa.Length > 0) dgvChiTiet.Rows[i].Cells[0].ToolTipText = c.MoTa;
            }
            dgvChiTiet.ClearSelection();
            dgvChiTiet.ResumeLayout();

            lblTongPhu.Text = "Trước giảm: " + Tien(d.TongTienTruocGiam) +
                              "   ·   Giảm: " + Tien(d.TienGiam) +
                              "   ·   Thuế: " + Tien(d.TienThue);
            lblTongThanhToan.Text = "Thanh toán: " + Tien(d.TongThanhToan);

            HienPhanHoi(d);
            btnPhanHoi.Enabled = d.ChoPhepPhanHoi;
        }

        /// <summary>Dòng hướng dẫn / kết quả phản hồi ở cuối khung chi tiết.</summary>
        private void HienPhanHoi(BaoGiaKhachHangDTO d)
        {
            switch (d.TinhTrang)
            {
                case BaoGiaKhachHangBUS.ChoPhanHoi:
                    lblPhanHoi.ForeColor = AmberDam;
                    lblPhanHoi.Text = "Báo giá còn hiệu lực đến " + d.NgayHetHan.ToString("dd/MM/yyyy") +
                                      (d.SoNgayConLai == 0 ? " (hết hạn hôm nay)" : " (còn " + d.SoNgayConLai + " ngày)") +
                                      ". Nhấn \"Gửi phản hồi\" để chấp nhận, đề nghị điều chỉnh hoặc từ chối. " +
                                      "Phản hồi trên hệ thống là kênh hỗ trợ; nhân viên phụ trách sẽ xác nhận lại với nhà trường.";
                    break;

                case BaoGiaKhachHangBUS.DaPhanHoi:
                    lblPhanHoi.ForeColor = IndigoDam;
                    lblPhanHoi.Text = "Bạn đã gửi phản hồi \"" + BaoGiaKhachHangBUS.TenPhanHoi(d.LoaiPhanHoi) + "\"" +
                                      ThoiGianPhanHoi(d) + NoiDungPhanHoi(d) +
                                      "  Nhân viên phụ trách sẽ xác nhận lại với nhà trường; nếu cần thay đổi, vui lòng liên hệ trực tiếp.";
                    break;

                case BaoGiaKhachHangBUS.ChapNhan:
                    lblPhanHoi.ForeColor = EmeraldDam;
                    lblPhanHoi.Text = "Báo giá đã được ghi nhận chấp nhận." + KetQuaPhanHoiCu(d);
                    break;

                case BaoGiaKhachHangBUS.TuChoi:
                    lblPhanHoi.ForeColor = RoseDam;
                    lblPhanHoi.Text = "Báo giá đã được ghi nhận từ chối." + KetQuaPhanHoiCu(d);
                    break;

                default:    // HET_HAN
                    lblPhanHoi.ForeColor = Slate;
                    lblPhanHoi.Text = "Báo giá đã hết hạn hiệu lực từ ngày " + d.NgayHetHan.ToString("dd/MM/yyyy") +
                                      ". Nếu vẫn quan tâm hoặc cần điều chỉnh, vui lòng liên hệ nhân viên phụ trách để được lập báo giá mới." +
                                      KetQuaPhanHoiCu(d);
                    break;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private BaoGiaKhachHangDTO DongDangChon()
        {
            if (dgvBaoGia.SelectedRows.Count == 0) return null;
            return dgvBaoGia.SelectedRows[0].Tag as BaoGiaKhachHangDTO;
        }

        private static string ThoiGianPhanHoi(BaoGiaKhachHangDTO d)
        {
            return d.ThoiGianPhanHoi.HasValue ? " lúc " + d.ThoiGianPhanHoi.Value.ToString("HH:mm dd/MM/yyyy") : string.Empty;
        }

        private static string NoiDungPhanHoi(BaoGiaKhachHangDTO d)
        {
            return d.NoiDungPhanHoi.Length > 0 ? ": " + d.NoiDungPhanHoi + "." : ".";
        }

        /// <summary>Phản hồi bạn đã gửi trước đó (nếu có) cho báo giá đã có kết quả cuối cùng.</summary>
        private static string KetQuaPhanHoiCu(BaoGiaKhachHangDTO d)
        {
            if (d.LoaiPhanHoi == null) return string.Empty;
            return "  Phản hồi của bạn: " + BaoGiaKhachHangBUS.TenPhanHoi(d.LoaiPhanHoi) + ThoiGianPhanHoi(d) +
                   NoiDungPhanHoi(d);
        }

        private static Color MauTinhTrang(string tinhTrang)
        {
            switch (tinhTrang)
            {
                case BaoGiaKhachHangBUS.ChoPhanHoi: return AmberDam;
                case BaoGiaKhachHangBUS.DaPhanHoi: return IndigoDam;
                case BaoGiaKhachHangBUS.ChapNhan: return EmeraldDam;
                case BaoGiaKhachHangBUS.TuChoi: return RoseDam;
                default: return Slate;
            }
        }

        private static string TomTatNhanVien(BaoGiaKhachHangDTO d)
        {
            if (string.IsNullOrWhiteSpace(d.TenNhanVien)) return ChuaCo;

            string s = d.TenNhanVien;
            if (!string.IsNullOrWhiteSpace(d.SdtNhanVien)) s += "  ·  " + d.SdtNhanVien;
            if (!string.IsNullOrWhiteSpace(d.EmailNhanVien)) s += "  ·  " + d.EmailNhanVien;
            return s;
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
}
