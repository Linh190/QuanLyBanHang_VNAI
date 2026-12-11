using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// frmQuanLyHoaDonThanhToanCongNo: Kế toán ghi nhận hóa đơn điện tử, ghi nhận / xác nhận / hủy thanh toán, điều chỉnh công nợ,
    /// xem lịch sử thanh toán, lập phiếu thu và theo dõi công nợ theo hợp đồng và theo khách hàng (UC84 → UC90).
    ///   Tab Hóa đơn   : hóa đơn điện tử đã phát hành ngoài hệ thống; ghi nhận, cập nhật, đổi trạng thái (hủy / thay thế / điều chỉnh), mở tệp.
    ///   Tab Thanh toán: từng lần thu tiền theo hợp đồng; ghi nhận, xác nhận, hủy kèm lý do, lập phiếu thu.
    ///   Tab Công nợ   : giá trị hợp đồng − đã thu − điều chỉnh giảm; xem theo hợp đồng hoặc tổng hợp theo khách hàng; điều chỉnh công nợ.
    /// Dữ liệu tải một lần cho cả ba tab rồi lọc trong bộ nhớ. Quy tắc nghiệp vụ do QuanLyHoaDonThanhToanBUS / DAL quyết định.
    ///
    /// Giao diện nằm trong frmQuanLyHoaDonThanhToanCongNo.Designer.cs (mở frmQuanLyHoaDonThanhToanCongNo.cs [Design] để chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tóm tắt, nút + Hóa đơn / + Thanh toán / Làm mới
    ///   pnlTab    : ba nút chuyển tab    |    pnlLoc : tìm kiếm, lọc trạng thái, khoảng ngày, chế độ xem công nợ
    ///   danh sách (dgvHoaDon | dgvThanhToan | dgvCongNo | dgvKhachHang) | khungChiTiet (thông tin, lịch sử dgvPhu, ghi chú, nút thao tác)
    /// </summary>
    public partial class FrmQuanLyHoaDonThanhToanCongNo : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);
        private static readonly Color NenForm = Color.FromArgb(243, 244, 248);

        private enum Tab { HoaDon, ThanhToan, CongNo }

        /// <summary>Tổng hợp công nợ của một khách hàng (cộng các hợp đồng của khách hàng đó).</summary>
        private sealed class TongKhachHang
        {
            public int MaKH;
            public string TenKH;
            public string MaKHNoiBo;
            public int SoHopDong;
            public decimal GiaTri, DaXuat, DaThu, ChoXacNhan, DieuChinh, ConPhaiThu;
            public bool CoHetHanConNo;
        }

        /// <summary>Một dòng lịch sử của hợp đồng (thanh toán hoặc điều chỉnh công nợ) để hiển thị chung một lưới.</summary>
        private sealed class DongLichSu
        {
            public DateTime Ngay;
            public string Loai;
            public decimal SoTien;
            public string TrangThai;
            public Color Mau;
            public string GhiChu;
        }

        private sealed class KetQuaTai
        {
            public DataTable HoaDon, ThanhToan, CongNo, DieuChinh;
        }

        private static readonly string[] CotTimHoaDon = { "SOHOADON", "KYHIEU", "SOHOPDONG", "TENHOPDONG", "TEN_KH", "MAKHNOIBO", "TEN_NV" };
        private static readonly string[] CotTimThanhToan = { "SOHOPDONG", "TENHOPDONG", "TEN_KH", "MAKHNOIBO", "SOHOADON", "KYHIEU", "MAGIAODICH", "NOIDUNG", "TEN_NV" };
        private static readonly string[] CotTimCongNo = { "SOHOPDONG", "TENHOPDONG", "TEN_KH", "MAKHNOIBO" };

        private readonly QuanLyHoaDonThanhToanBUS bus = new QuanLyHoaDonThanhToanBUS();

        private DataTable dtHoaDon, dtThanhToan, dtCongNo, dtDieuChinh;
        private List<TongKhachHang> dsKhachHang = new List<TongKhachHang>();

        private Tab tabHienTai = Tab.HoaDon;
        private bool dangTai;                   // đang tải dữ liệu
        private bool dangNap;                   // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng
        private int soHienTai, tongHienTai;     // kết quả của lần lọc gần nhất (hiển thị ở lblSoKetQua)

        private Label[] nhanChiTiet;            // lblNhan1..8
        private Label[] giaTriChiTiet;          // lblGiaTri1..8
        private readonly ToolTip goiY = new ToolTip();

        public FrmQuanLyHoaDonThanhToanCongNo()
        {
            InitializeComponent();
            nhanChiTiet = new[] { lblNhan1, lblNhan2, lblNhan3, lblNhan4, lblNhan5, lblNhan6, lblNhan7, lblNhan8 };
            giaTriChiTiet = new[] { lblGiaTri1, lblGiaTri2, lblGiaTri3, lblGiaTri4, lblGiaTri5, lblGiaTri6, lblGiaTri7, lblGiaTri8 };
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyHoaDonThanhToanCongNo_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboCheDoXem.SelectedIndex = 0;
            dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Today;
            dangNap = false;

            if (!CauHinhTheoVaiTro()) return;

            ChuyenTab(Tab.HoaDon, null);
            HienThiChiTiet();
            TaiDuLieu(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu(null);
        }

        private void btnTabHoaDon_Click(object sender, EventArgs e) { ChuyenTab(Tab.HoaDon, null); }
        private void btnTabThanhToan_Click(object sender, EventArgs e) { ChuyenTab(Tab.ThanhToan, null); }
        private void btnTabCongNo_Click(object sender, EventArgs e) { ChuyenTab(Tab.CongNo, null); }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || dtHoaDon == null) return;
            ApDungBoLoc(LayKhoaDangChon());
        }

        private void cboTrangThaiLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dtHoaDon == null) return;
            ApDungBoLoc(LayKhoaDangChon());
        }

        private void cboCheDoXem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dtHoaDon == null) return;
            HienLuoi();
            ApDungBoLoc(null);
        }

        private void chkLocNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkLocNgay.Checked;
            dtpDenNgay.Enabled = chkLocNgay.Checked;
            if (dangNap || dtHoaDon == null) return;
            ApDungBoLoc(LayKhoaDangChon());
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dangNap || dtHoaDon == null || !chkLocNgay.Checked) return;
            ApDungBoLoc(LayKhoaDangChon());
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || sender != LuoiHienTai()) return;
            HienThiChiTiet();
        }

        /// <summary>Bấm đúp một dòng: mở thao tác phù hợp nhất với dòng đó.</summary>
        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || sender != LuoiHienTai()) return;

            object tag = LayTagDangChon();
            if (tag == null) return;

            switch (tabHienTai)
            {
                case Tab.HoaDon:
                    if (btnSuaHoaDon.Enabled) btnSuaHoaDon_Click(sender, EventArgs.Empty);
                    else if (btnMoTepHoaDon.Enabled) btnMoTepHoaDon_Click(sender, EventArgs.Empty);
                    break;
                case Tab.ThanhToan:
                    if (btnXacNhanThanhToan.Enabled) btnXacNhanThanhToan_Click(sender, EventArgs.Empty);
                    else if (btnPhieuThu.Enabled) btnPhieuThu_Click(sender, EventArgs.Empty);
                    break;
                default:
                    if (btnXemThanhToan.Visible && btnXemThanhToan.Enabled) btnXemThanhToan_Click(sender, EventArgs.Empty);
                    else if (btnXemTheoHopDong.Visible && btnXemTheoHopDong.Enabled) btnXemTheoHopDong_Click(sender, EventArgs.Empty);
                    break;
            }
        }

        // ── Nút trên tiêu đề ──
        private void btnGhiNhanHoaDon_Click(object sender, EventArgs e)
        {
            int? maHd = LayMaHdDangChon();
            using (FrmGhiNhanHoaDon f = new FrmGhiNhanHoaDon(null, maHd.HasValue ? maHd.Value : 0))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(Tab.HoaDon, f.MaHoaDonDaLuu);
            }
        }

        private void btnGhiNhanThanhToan_Click(object sender, EventArgs e)
        {
            int? maHd = LayMaHdDangChon();
            int? maHoaDon = null;
            if (tabHienTai == Tab.HoaDon)
            {
                DataRow r = LayDongDangChon();
                if (r != null && Chuoi(r, "TRANGTHAI") == QuanLyHoaDonThanhToanBUS.HdHieuLuc) maHoaDon = Convert.ToInt32(r["MAHOADON"]);
            }

            using (FrmGhiNhanThanhToan f = new FrmGhiNhanThanhToan(maHd.HasValue ? maHd.Value : 0, maHoaDon))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(Tab.ThanhToan, f.MaTTDaLuu);
            }
        }

        // ── Nút thao tác: hóa đơn ──
        private void btnSuaHoaDon_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != QuanLyHoaDonThanhToanBUS.HdHieuLuc) return;

            using (FrmGhiNhanHoaDon f = new FrmGhiNhanHoaDon(r, 0))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(Tab.HoaDon, f.MaHoaDonDaLuu);
            }
        }

        private void btnDoiTrangThaiHoaDon_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != QuanLyHoaDonThanhToanBUS.HdHieuLuc) return;

            string thongTin = "Hóa đơn " + Ghep(" / ", Chuoi(r, "KYHIEU"), Chuoi(r, "SOHOADON")) + "\n"
                              + Chuoi(r, "TEN_KH") + "  ·  hợp đồng " + Chuoi(r, "SOHOPDONG") + "\n"
                              + "Giá trị " + TienDong(r["TONGGIATRI"]);
            using (FrmNhapLyDoCongNo f = new FrmNhapLyDoCongNo(CheDoLyDo.DoiTrangThaiHoaDon, Convert.ToInt32(r["MAHOADON"]), thongTin, 0m))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(null);
            }
        }

        private void btnMoTepHoaDon_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string duongDan = Chuoi(r, "DUONGDANTEP");
            if (duongDan.Length == 0) return;

            string loi = QuanLyHoaDonThanhToanBUS.MoTep(duongDan);
            if (loi != null) MessageBox.Show(loi, "Không mở được tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ── Nút thao tác: thanh toán ──
        private void btnXacNhanThanhToan_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != QuanLyHoaDonThanhToanBUS.TtChoXacNhan) return;

            string hoi = "Xác nhận đã nhận " + TienDong(r["SOTIEN"]) + " từ " + Chuoi(r, "TEN_KH") + "?\n\n"
                         + "Hợp đồng: " + Chuoi(r, "SOHOPDONG") + "\n"
                         + "Ngày thanh toán: " + NgayGon(r["NGAYTHANHTOAN"]) + "\n"
                         + "Sau khi xác nhận, khoản này được tính vào số đã thu và giảm công nợ của hợp đồng.";
            if (MessageBox.Show(hoi, "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int maTT = Convert.ToInt32(r["MATT"]);
            SetBan(true);
            string loi;
            try
            {
                loi = bus.XacNhanThanhToan(maTT);
            }
            finally
            {
                SetBan(false);
            }

            if (loi != null)
                MessageBox.Show(loi, "Không xác nhận được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            TaiDuLieu(maTT);
        }

        private void btnHuyThanhToan_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") == QuanLyHoaDonThanhToanBUS.TtHuy) return;

            string thongTin = "Khoản thanh toán " + TienDong(r["SOTIEN"]) + " ngày " + NgayGon(r["NGAYTHANHTOAN"]) + "\n"
                              + Chuoi(r, "TEN_KH") + "  ·  hợp đồng " + Chuoi(r, "SOHOPDONG") + "\n"
                              + "Trạng thái hiện tại: " + QuanLyHoaDonThanhToanBUS.TenTrangThaiThanhToan(Chuoi(r, "TRANGTHAI"));
            using (FrmNhapLyDoCongNo f = new FrmNhapLyDoCongNo(CheDoLyDo.HuyThanhToan, Convert.ToInt32(r["MATT"]), thongTin, 0m))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(Convert.ToInt32(r["MATT"]));
            }
        }

        private void btnPhieuThu_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != QuanLyHoaDonThanhToanBUS.TtDaXacNhan) return;

            string tuongDoi;
            string loi;
            Cursor = Cursors.WaitCursor;
            try
            {
                loi = bus.XuatPhieuThu(Convert.ToInt32(r["MATT"]), out tuongDoi);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (loi == null) loi = QuanLyHoaDonThanhToanBUS.MoTep(tuongDoi);
            if (loi != null) MessageBox.Show(loi, "Không lập được phiếu thu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ── Nút thao tác: công nợ ──
        private void btnDieuChinhCongNo_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || !CoTheDieuChinh(r)) return;

            decimal toiDa = Convert.ToDecimal(r["CON_PHAI_THU"]) - Convert.ToDecimal(r["CHO_XAC_NHAN"]);
            string thongTin = "Hợp đồng " + Chuoi(r, "SOHOPDONG") + "  ·  " + Chuoi(r, "TEN_KH") + "\n"
                              + "Giá trị " + TienDong(r["GIATRI"]) + "  ·  đã thu " + TienDong(r["DA_THU"]) + "\n"
                              + "Còn phải thu " + TienDong(r["CON_PHAI_THU"]);
            int maHd = Convert.ToInt32(r["MAHD"]);
            using (FrmNhapLyDoCongNo f = new FrmNhapLyDoCongNo(CheDoLyDo.DieuChinhCongNo, maHd, thongTin, toiDa < 0 ? 0m : toiDa))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(maHd);
            }
        }

        private void btnXemThanhToan_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            ChuyenTab(Tab.ThanhToan, Chuoi(r, "SOHOPDONG"));
        }

        private void btnXemHoaDon_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            ChuyenTab(Tab.HoaDon, Chuoi(r, "SOHOPDONG"));
        }

        private void btnXemTheoHopDong_Click(object sender, EventArgs e)
        {
            TongKhachHang kh = LayTagDangChon() as TongKhachHang;
            if (kh == null) return;

            dangNap = true;
            cboCheDoXem.SelectedIndex = 0;
            txtTimKiem.Text = kh.TenKH;
            cboTrangThaiLoc.SelectedIndex = 0;
            dangNap = false;

            HienLuoi();
            ApDungBoLoc(null);
        }

        /// <summary>Đã lưu ở popup: bỏ bộ lọc để chắc chắn thấy bản ghi vừa lưu, tải lại và chọn dòng đó.</summary>
        private void SauKhiLuu(Tab tab, int ma)
        {
            dangNap = true;
            tabHienTai = tab;
            CauHinhBoLoc();
            txtTimKiem.Text = string.Empty;
            chkLocNgay.Checked = false;
            dangNap = false;

            HienLuoi();
            TaoNutTab();
            TaiDuLieu(ma > 0 ? (int?)ma : null);
        }

        private void SetBan(bool ban)
        {
            Cursor = ban ? Cursors.WaitCursor : Cursors.Default;
            if (ban)
            {
                foreach (Control c in flpNut.Controls) c.Enabled = false;
            }
            else
            {
                CapNhatNut();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Kế toán. Vai trò khác thì khóa toàn bộ trang; trả về false nếu không được phép.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaKeToan) return true;

            pnlNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            pnlTab.Enabled = false;
            btnLamMoi.Enabled = false;
            btnGhiNhanHoaDon.Enabled = false;
            btnGhiNhanThanhToan.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Kế toán.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TAB VÀ BỘ LỌC
        // ════════════════════════════════════════════════════════════
        private void ChuyenTab(Tab tab, string timKiem)
        {
            dangNap = true;
            tabHienTai = tab;
            CauHinhBoLoc();
            txtTimKiem.Text = timKiem ?? string.Empty;
            dangNap = false;

            HienLuoi();
            TaoNutTab();
            if (dtHoaDon != null) ApDungBoLoc(null);
            else HienThiChiTiet();
        }

        /// <summary>Đặt danh sách lọc trạng thái và các ô lọc theo tab đang chọn (gọi khi dangNap = true).</summary>
        private void CauHinhBoLoc()
        {
            string[] muc;
            switch (tabHienTai)
            {
                case Tab.HoaDon:
                    muc = new[] { "Tất cả trạng thái", "Hiệu lực", "Đã hủy", "Đã thay thế", "Đã điều chỉnh" };
                    break;
                case Tab.ThanhToan:
                    muc = new[] { "Tất cả trạng thái", "Chờ xác nhận", "Đã xác nhận", "Đã hủy" };
                    break;
                default:
                    muc = new[] { "Tất cả tình trạng", "Chưa thanh toán", "Thanh toán một phần", "Đã thanh toán đủ", "Còn công nợ", "Hết hạn còn nợ" };
                    break;
            }

            cboTrangThaiLoc.Items.Clear();
            cboTrangThaiLoc.Items.AddRange(muc);
            cboTrangThaiLoc.SelectedIndex = 0;

            bool locNgay = tabHienTai != Tab.CongNo;
            chkLocNgay.Visible = locNgay;
            dtpTuNgay.Visible = locNgay;
            lblDenNgay.Visible = locNgay;
            dtpDenNgay.Visible = locNgay;
            chkLocNgay.Text = tabHienTai == Tab.HoaDon ? "Ngày lập" : "Ngày thanh toán";
            cboCheDoXem.Visible = tabHienTai == Tab.CongNo;
        }

        /// <summary>Hiện đúng lưới của tab / chế độ xem đang chọn và đặt tiêu đề danh sách.</summary>
        private void HienLuoi()
        {
            bool khachHang = tabHienTai == Tab.CongNo && cboCheDoXem.SelectedIndex == 1;

            dgvHoaDon.Visible = tabHienTai == Tab.HoaDon;
            dgvThanhToan.Visible = tabHienTai == Tab.ThanhToan;
            dgvCongNo.Visible = tabHienTai == Tab.CongNo && !khachHang;
            dgvKhachHang.Visible = khachHang;

            switch (tabHienTai)
            {
                case Tab.HoaDon: lblTieuDeDanhSach.Text = "Danh sách hóa đơn"; break;
                case Tab.ThanhToan: lblTieuDeDanhSach.Text = "Lịch sử thanh toán"; break;
                default: lblTieuDeDanhSach.Text = khachHang ? "Công nợ theo khách hàng" : "Công nợ theo hợp đồng"; break;
            }
        }

        private void TaoNutTab()
        {
            DatNutTab(btnTabHoaDon, tabHienTai == Tab.HoaDon);
            DatNutTab(btnTabThanhToan, tabHienTai == Tab.ThanhToan);
            DatNutTab(btnTabCongNo, tabHienTai == Tab.CongNo);
        }

        private static void DatNutTab(Button b, bool chon)
        {
            b.BackColor = chon ? Color.White : NenForm;
            b.ForeColor = chon ? Indigo : Slate;
            b.Font = new Font("Segoe UI Semibold", 10F, chon ? FontStyle.Bold : FontStyle.Regular);
            b.FlatAppearance.BorderColor = chon ? Color.FromArgb(199, 210, 254) : NenForm;
        }

        private DataGridView LuoiHienTai()
        {
            switch (tabHienTai)
            {
                case Tab.HoaDon: return dgvHoaDon;
                case Tab.ThanhToan: return dgvThanhToan;
                default: return cboCheDoXem.SelectedIndex == 1 ? dgvKhachHang : dgvCongNo;
            }
        }

        private void LayKhoangNgay(out DateTime? tu, out DateTime? den)
        {
            tu = null;
            den = null;
            if (tabHienTai == Tab.CongNo || !chkLocNgay.Checked) return;
            tu = dtpTuNgay.Value.Date;
            den = dtpDenNgay.Value.Date;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuKhoa)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;
            btnGhiNhanHoaDon.Enabled = false;
            btnGhiNhanThanhToan.Enabled = false;

            int? giu = giuKhoa;
            if (!giu.HasValue) giu = LayKhoaDangChon();

            try
            {
                KetQuaTai kq = await Task.Run(() => new KetQuaTai
                {
                    HoaDon = bus.LayHoaDon(),
                    ThanhToan = bus.LayThanhToan(),
                    CongNo = bus.LayCongNoHopDong(),
                    DieuChinh = bus.LayDieuChinh()
                });
                if (IsDisposed) return;

                dtHoaDon = kq.HoaDon;
                dtThanhToan = kq.ThanhToan;
                dtCongNo = kq.CongNo;
                dtDieuChinh = kq.DieuChinh;
                TinhTheoKhachHang();

                ApDungBoLoc(giu);
                CapNhatPhuDe();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyHoaDonThanhToanCongNo] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được dữ liệu: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed)
                {
                    btnLamMoi.Enabled = true;
                    btnGhiNhanHoaDon.Enabled = bus.LaKeToan;
                    btnGhiNhanThanhToan.Enabled = bus.LaKeToan;
                }
            }
        }

        /// <summary>Cộng công nợ các hợp đồng theo khách hàng (từ chính dữ liệu theo hợp đồng nên hai cách xem luôn khớp nhau).</summary>
        private void TinhTheoKhachHang()
        {
            Dictionary<int, TongKhachHang> theoMa = new Dictionary<int, TongKhachHang>();
            List<TongKhachHang> ds = new List<TongKhachHang>();

            foreach (DataRow r in dtCongNo.Rows)
            {
                int maKh = Convert.ToInt32(r["MAKH"]);
                TongKhachHang kh;
                if (!theoMa.TryGetValue(maKh, out kh))
                {
                    kh = new TongKhachHang { MaKH = maKh, TenKH = Chuoi(r, "TEN_KH"), MaKHNoiBo = Chuoi(r, "MAKHNOIBO") };
                    theoMa[maKh] = kh;
                    ds.Add(kh);
                }

                decimal conPhaiThu = Convert.ToDecimal(r["CON_PHAI_THU"]);
                kh.SoHopDong++;
                kh.GiaTri += Convert.ToDecimal(r["GIATRI"]);
                kh.DaXuat += Convert.ToDecimal(r["DA_XUAT_HOA_DON"]);
                kh.DaThu += Convert.ToDecimal(r["DA_THU"]);
                kh.ChoXacNhan += Convert.ToDecimal(r["CHO_XAC_NHAN"]);
                kh.DieuChinh += Convert.ToDecimal(r["DIEU_CHINH"]);
                kh.ConPhaiThu += conPhaiThu;
                if (Chuoi(r, "TRANGTHAI") == "HET_HAN" && conPhaiThu > 0) kh.CoHetHanConNo = true;
            }

            ds.Sort((a, b) => string.Compare(a.TenKH, b.TenKH, StringComparison.CurrentCultureIgnoreCase));
            dsKhachHang = ds;
        }

        /// <summary>Dòng tóm tắt dưới tiêu đề và số lượng trên các nút tab.</summary>
        private void CapNhatPhuDe()
        {
            int cho = 0;
            foreach (DataRow r in dtThanhToan.Rows)
            {
                if (Chuoi(r, "TRANGTHAI") == QuanLyHoaDonThanhToanBUS.TtChoXacNhan) cho++;
            }

            decimal phaiThu = 0m;
            int hopDongConNo = 0, hetHanConNo = 0;
            foreach (DataRow r in dtCongNo.Rows)
            {
                decimal con = Convert.ToDecimal(r["CON_PHAI_THU"]);
                if (con <= 0) continue;
                phaiThu += con;
                hopDongConNo++;
                if (Chuoi(r, "TRANGTHAI") == "HET_HAN") hetHanConNo++;
            }

            StringBuilder sb = new StringBuilder();
            if (cho > 0) Noi(sb, cho + " khoản thanh toán chờ xác nhận");
            Noi(sb, "Còn phải thu " + phaiThu.ToString("N0") + " đ (" + hopDongConNo + " hợp đồng)");
            if (hetHanConNo > 0) Noi(sb, hetHanConNo + " hợp đồng đã hết hạn còn công nợ");
            Noi(sb, "cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss"));

            lblPhuDe.ForeColor = (cho > 0 || hetHanConNo > 0) ? Amber : Slate;
            lblPhuDe.Text = sb.ToString();

            btnTabHoaDon.Text = "Hóa đơn (" + dtHoaDon.Rows.Count + ")";
            btnTabThanhToan.Text = "Thanh toán (" + dtThanhToan.Rows.Count + ")";
            btnTabCongNo.Text = "Công nợ (" + hopDongConNo + ")";
        }

        private static void Noi(StringBuilder sb, string s)
        {
            if (sb.Length > 0) sb.Append("  ·  ");
            sb.Append(s);
        }

        // ════════════════════════════════════════════════════════════
        //  LỌC VÀ ĐỔ DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private void ApDungBoLoc(int? giu)
        {
            if (dtHoaDon == null) return;

            DataGridView g = LuoiHienTai();
            dangNap = true;
            g.SuspendLayout();
            try
            {
                g.Rows.Clear();
                int hangGiu;
                switch (tabHienTai)
                {
                    case Tab.HoaDon: hangGiu = NapHoaDon(giu); break;
                    case Tab.ThanhToan: hangGiu = NapThanhToan(giu); break;
                    default: hangGiu = cboCheDoXem.SelectedIndex == 1 ? NapKhachHang(giu) : NapCongNo(giu); break;
                }

                g.ClearSelection();
                if (g.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    g.Rows[idx].Selected = true;
                    g.CurrentCell = g.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { g.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                string don = tabHienTai == Tab.HoaDon ? "hóa đơn"
                           : (tabHienTai == Tab.ThanhToan ? "khoản thanh toán"
                           : (cboCheDoXem.SelectedIndex == 1 ? "khách hàng" : "hợp đồng"));
                lblSoKetQua.Text = soHienTai + " / " + tongHienTai + " " + don;
            }
            finally
            {
                g.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private int NapHoaDon(int? giu)
        {
            string tk = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;
            DateTime? tu, den;
            LayKhoangNgay(out tu, out den);

            int hangGiu = -1;
            soHienTai = 0;
            tongHienTai = dtHoaDon.Rows.Count;

            foreach (DataRow r in dtHoaDon.Rows)
            {
                string tt = Chuoi(r, "TRANGTHAI");
                if (nhom > 0 && tt != TrangThaiHoaDonTheoNhom(nhom)) continue;

                DateTime ngay = Convert.ToDateTime(r["NGAYLAP"]).Date;
                if (tu.HasValue && ngay < tu.Value) continue;
                if (den.HasValue && ngay > den.Value) continue;
                if (tk.Length > 0 && !KhopTuKhoa(r, tk, CotTimHoaDon)) continue;

                int i = dgvHoaDon.Rows.Add(
                    Ghep(" / ", Chuoi(r, "KYHIEU"), Chuoi(r, "SOHOADON")),
                    Chuoi(r, "TEN_KH"),
                    Chuoi(r, "SOHOPDONG"),
                    NgayGon(r["NGAYLAP"]),
                    Convert.ToDecimal(r["TONGGIATRI"]).ToString("N0"),
                    QuanLyHoaDonThanhToanBUS.TenTrangThaiHoaDon(tt));

                DataGridViewRow hang = dgvHoaDon.Rows[i];
                hang.Tag = r;
                hang.Cells[1].ToolTipText = Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH"));
                hang.Cells[2].ToolTipText = Chuoi(r, "TENHOPDONG");
                hang.Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                hang.Cells[5].Style.ForeColor = MauTrangThaiHoaDon(tt);

                if (giu.HasValue && Convert.ToInt32(r["MAHOADON"]) == giu.Value) hangGiu = i;
                soHienTai++;
            }
            return hangGiu;
        }

        private int NapThanhToan(int? giu)
        {
            string tk = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;
            DateTime? tu, den;
            LayKhoangNgay(out tu, out den);

            int hangGiu = -1;
            soHienTai = 0;
            tongHienTai = dtThanhToan.Rows.Count;

            foreach (DataRow r in dtThanhToan.Rows)
            {
                string tt = Chuoi(r, "TRANGTHAI");
                if (nhom > 0 && tt != TrangThaiThanhToanTheoNhom(nhom)) continue;

                DateTime ngay = Convert.ToDateTime(r["NGAYTHANHTOAN"]).Date;
                if (tu.HasValue && ngay < tu.Value) continue;
                if (den.HasValue && ngay > den.Value) continue;
                if (tk.Length > 0 && !KhopTuKhoa(r, tk, CotTimThanhToan)) continue;

                string hoaDon = r["MAHOADON"] == DBNull.Value ? "—" : Ghep(" / ", Chuoi(r, "KYHIEU"), Chuoi(r, "SOHOADON"));
                int i = dgvThanhToan.Rows.Add(
                    NgayGon(r["NGAYTHANHTOAN"]),
                    Chuoi(r, "TEN_KH"),
                    Chuoi(r, "SOHOPDONG"),
                    Convert.ToDecimal(r["SOTIEN"]).ToString("N0"),
                    QuanLyHoaDonThanhToanBUS.TenPhuongThuc(Chuoi(r, "PHUONGTHUC")),
                    hoaDon,
                    QuanLyHoaDonThanhToanBUS.TenTrangThaiThanhToan(tt));

                DataGridViewRow hang = dgvThanhToan.Rows[i];
                hang.Tag = r;
                hang.Cells[1].ToolTipText = Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH"));
                hang.Cells[2].ToolTipText = Chuoi(r, "TENHOPDONG");
                hang.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                hang.Cells[6].Style.ForeColor = MauTrangThaiThanhToan(tt);
                if (tt == QuanLyHoaDonThanhToanBUS.TtHuy) hang.Cells[3].Style.ForeColor = Slate;

                if (giu.HasValue && Convert.ToInt32(r["MATT"]) == giu.Value) hangGiu = i;
                soHienTai++;
            }
            return hangGiu;
        }

        private int NapCongNo(int? giu)
        {
            string tk = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;

            int hangGiu = -1;
            soHienTai = 0;
            tongHienTai = dtCongNo.Rows.Count;

            foreach (DataRow r in dtCongNo.Rows)
            {
                decimal con = Convert.ToDecimal(r["CON_PHAI_THU"]);
                decimal daThu = Convert.ToDecimal(r["DA_THU"]);
                decimal dieuChinh = Convert.ToDecimal(r["DIEU_CHINH"]);
                string phanLoai = QuanLyHoaDonThanhToanBUS.PhanLoaiCongNo(con, daThu, dieuChinh);
                bool hetHanConNo = Chuoi(r, "TRANGTHAI") == "HET_HAN" && con > 0;

                if (!KhopTinhTrang(nhom, phanLoai, con, hetHanConNo)) continue;
                if (tk.Length > 0 && !KhopTuKhoa(r, tk, CotTimCongNo)) continue;

                int i = dgvCongNo.Rows.Add(
                    Chuoi(r, "SOHOPDONG"),
                    Chuoi(r, "TEN_KH"),
                    Convert.ToDecimal(r["GIATRI"]).ToString("N0"),
                    Convert.ToDecimal(r["DA_XUAT_HOA_DON"]).ToString("N0"),
                    daThu.ToString("N0"),
                    dieuChinh.ToString("N0"),
                    con.ToString("N0"),
                    phanLoai);

                DataGridViewRow hang = dgvCongNo.Rows[i];
                hang.Tag = r;
                hang.Cells[0].ToolTipText = Chuoi(r, "TENHOPDONG");
                hang.Cells[1].ToolTipText = Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH"));
                for (int c = 2; c <= 6; c++) hang.Cells[c].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                hang.Cells[6].Style.ForeColor = hetHanConNo ? RoseDam : (con > 0 ? Amber : EmeraldDam);
                hang.Cells[7].Style.ForeColor = MauCongNo(phanLoai);

                if (giu.HasValue && Convert.ToInt32(r["MAHD"]) == giu.Value) hangGiu = i;
                soHienTai++;
            }
            return hangGiu;
        }

        private int NapKhachHang(int? giu)
        {
            string tk = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;

            int hangGiu = -1;
            soHienTai = 0;
            tongHienTai = dsKhachHang.Count;

            foreach (TongKhachHang kh in dsKhachHang)
            {
                string phanLoai = QuanLyHoaDonThanhToanBUS.PhanLoaiCongNo(kh.ConPhaiThu, kh.DaThu, kh.DieuChinh);
                if (!KhopTinhTrang(nhom, phanLoai, kh.ConPhaiThu, kh.CoHetHanConNo)) continue;
                if (tk.Length > 0 && !Bo(kh.TenKH).Contains(tk) && !Bo(kh.MaKHNoiBo).Contains(tk)) continue;

                int i = dgvKhachHang.Rows.Add(
                    kh.TenKH,
                    kh.SoHopDong.ToString(),
                    kh.GiaTri.ToString("N0"),
                    kh.DaXuat.ToString("N0"),
                    kh.DaThu.ToString("N0"),
                    kh.ConPhaiThu.ToString("N0"),
                    phanLoai);

                DataGridViewRow hang = dgvKhachHang.Rows[i];
                hang.Tag = kh;
                hang.Cells[0].ToolTipText = Ghep(" – ", kh.MaKHNoiBo, kh.TenKH);
                for (int c = 1; c <= 5; c++) hang.Cells[c].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                hang.Cells[5].Style.ForeColor = kh.CoHetHanConNo ? RoseDam : (kh.ConPhaiThu > 0 ? Amber : EmeraldDam);
                hang.Cells[6].Style.ForeColor = MauCongNo(phanLoai);

                if (giu.HasValue && kh.MaKH == giu.Value) hangGiu = i;
                soHienTai++;
            }
            return hangGiu;
        }

        private static string TrangThaiHoaDonTheoNhom(int nhom)
        {
            switch (nhom)
            {
                case 1: return QuanLyHoaDonThanhToanBUS.HdHieuLuc;
                case 2: return QuanLyHoaDonThanhToanBUS.HdHuy;
                case 3: return QuanLyHoaDonThanhToanBUS.HdDaThayThe;
                default: return QuanLyHoaDonThanhToanBUS.HdDaDieuChinh;
            }
        }

        private static string TrangThaiThanhToanTheoNhom(int nhom)
        {
            switch (nhom)
            {
                case 1: return QuanLyHoaDonThanhToanBUS.TtChoXacNhan;
                case 2: return QuanLyHoaDonThanhToanBUS.TtDaXacNhan;
                default: return QuanLyHoaDonThanhToanBUS.TtHuy;
            }
        }

        /// <summary>Nhóm lọc công nợ: 0 Tất cả, 1 Chưa thanh toán, 2 Thanh toán một phần, 3 Đã thanh toán đủ, 4 Còn công nợ, 5 Hết hạn còn nợ.</summary>
        private static bool KhopTinhTrang(int nhom, string phanLoai, decimal conPhaiThu, bool hetHanConNo)
        {
            switch (nhom)
            {
                case 1: return phanLoai == QuanLyHoaDonThanhToanBUS.CnChuaThanhToan;
                case 2: return phanLoai == QuanLyHoaDonThanhToanBUS.CnMotPhan;
                case 3: return phanLoai == QuanLyHoaDonThanhToanBUS.CnDaDu;
                case 4: return conPhaiThu > 0;
                case 5: return hetHanConNo;
                default: return true;
            }
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa, string[] cot)
        {
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            object tag = LayTagDangChon();
            bool co = tag != null;
            pnlChiTiet.Visible = co;
            pnlNut.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = TextChuaChon();
                return;
            }

            TongKhachHang kh = tag as TongKhachHang;
            if (kh != null) ChiTietKhachHang(kh);
            else if (tabHienTai == Tab.HoaDon) ChiTietHoaDon((DataRow)tag);
            else if (tabHienTai == Tab.ThanhToan) ChiTietThanhToan((DataRow)tag);
            else ChiTietCongNo((DataRow)tag);

            CapNhatNut();
        }

        private string TextChuaChon()
        {
            bool rong = dtHoaDon != null && LuoiHienTai().Rows.Count == 0
                        && ((tabHienTai == Tab.HoaDon && dtHoaDon.Rows.Count == 0)
                         || (tabHienTai == Tab.ThanhToan && dtThanhToan.Rows.Count == 0)
                         || (tabHienTai == Tab.CongNo && dtCongNo.Rows.Count == 0));
            if (rong)
            {
                switch (tabHienTai)
                {
                    case Tab.HoaDon: return "Chưa có hóa đơn nào. Bấm “+ Hóa đơn” để ghi nhận hóa đơn điện tử của một hợp đồng đã ký.";
                    case Tab.ThanhToan: return "Chưa có khoản thanh toán nào. Bấm “+ Thanh toán” để ghi nhận khoản khách hàng đã trả.";
                    default: return "Chưa có hợp đồng nào đã ký để theo dõi công nợ.";
                }
            }

            switch (tabHienTai)
            {
                case Tab.HoaDon: return "Chọn một hóa đơn trong danh sách để xem chi tiết và xử lý.";
                case Tab.ThanhToan: return "Chọn một khoản thanh toán trong danh sách để xem chi tiết và xử lý.";
                default: return cboCheDoXem.SelectedIndex == 1
                    ? "Chọn một khách hàng để xem công nợ tổng hợp và danh sách hợp đồng."
                    : "Chọn một hợp đồng để xem công nợ, lịch sử thanh toán và điều chỉnh.";
            }
        }

        private void ChiTietHoaDon(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            lblTenChiTiet.Text = Ghep(" / ", Chuoi(r, "KYHIEU"), Chuoi(r, "SOHOADON"));
            lblTrangThaiChiTiet.Text = "Hóa đơn điện tử  ·  " + QuanLyHoaDonThanhToanBUS.TenTrangThaiHoaDon(tt);
            lblTrangThaiChiTiet.ForeColor = MauTrangThaiHoaDon(tt);

            int soTt = Convert.ToInt32(r["SO_THANH_TOAN"]);
            Dat(0, "Khách hàng", Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH")));
            Dat(1, "Hợp đồng", Ghep(" · ", Chuoi(r, "SOHOPDONG"), Chuoi(r, "TENHOPDONG")));
            Dat(2, "Ngày lập", NgayGon(r["NGAYLAP"]));
            Dat(3, "Trước thuế", TienDong(r["GIATRITRUOCTHUE"]));
            Dat(4, "Tiền thuế", TienDong(r["TIENTHUE"]));
            Dat(5, "Tổng giá trị", TienDong(r["TONGGIATRI"]));
            Dat(6, "Đã thu (gắn HĐ)", TienDong(r["DA_THU_HOADON"]) + (soTt > 0 ? "  ·  " + soTt + " khoản" : string.Empty));
            Dat(7, "Ghi nhận", Ghep("  ·  ", Chuoi(r, "TEN_NV"), r["NGAYTAO"] == DBNull.Value ? string.Empty : NgayGon(r["NGAYTAO"])));

            NapThanhToanCuaHoaDon(Convert.ToInt32(r["MAHOADON"]));

            lblNhanGhiChu.Text = "Ghi chú";
            txtGhiChu.Text = Chuoi(r, "GHICHU");

            string tep = Chuoi(r, "DUONGDANTEP");
            if (tt == QuanLyHoaDonThanhToanBUS.HdHieuLuc)
                lblBuocTiep.Text = "Hóa đơn đang hiệu lực. Cập nhật nếu nhập sai; hóa đơn cần điều chỉnh hoặc thay thế thì làm trên phần mềm hóa đơn điện tử rồi cập nhật trạng thái ở đây.";
            else
                lblBuocTiep.Text = "Hóa đơn " + QuanLyHoaDonThanhToanBUS.TenTrangThaiHoaDon(tt).ToLowerInvariant() + ", chỉ để xem.";
            btnMoTepHoaDon.Enabled = tep.Length > 0;
        }

        private void ChiTietThanhToan(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            lblTenChiTiet.Text = "Thanh toán " + TienDong(r["SOTIEN"]);
            lblTrangThaiChiTiet.Text = "PT-" + Convert.ToInt32(r["MATT"]).ToString("000000") + "  ·  " + QuanLyHoaDonThanhToanBUS.TenTrangThaiThanhToan(tt);
            lblTrangThaiChiTiet.ForeColor = MauTrangThaiThanhToan(tt);

            string maGd = Chuoi(r, "MAGIAODICH");
            Dat(0, "Khách hàng", Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH")));
            Dat(1, "Hợp đồng", Ghep(" · ", Chuoi(r, "SOHOPDONG"), Chuoi(r, "TENHOPDONG")));
            Dat(2, "Hóa đơn", r["MAHOADON"] == DBNull.Value ? "Không gắn hóa đơn" : Ghep(" / ", Chuoi(r, "KYHIEU"), Chuoi(r, "SOHOADON")));
            Dat(3, "Ngày thanh toán", NgayGon(r["NGAYTHANHTOAN"]));
            Dat(4, "Số tiền", TienDong(r["SOTIEN"]));
            Dat(5, "Phương thức", QuanLyHoaDonThanhToanBUS.TenPhuongThuc(Chuoi(r, "PHUONGTHUC")));
            Dat(6, "Mã giao dịch", maGd.Length > 0 ? maGd : "—");
            Dat(7, "Ghi nhận", Ghep("  ·  ", Chuoi(r, "TEN_NV"), r["NGAYTAO"] == DBNull.Value ? string.Empty : NgayGon(r["NGAYTAO"])));

            AnLichSu();

            lblNhanGhiChu.Text = "Nội dung thanh toán";
            string noiDung = Chuoi(r, "NOIDUNG");
            string lyDoHuy = Chuoi(r, "LYDOHUY");
            txtGhiChu.Text = lyDoHuy.Length == 0 ? noiDung
                           : (noiDung.Length == 0 ? "Đã hủy: " + lyDoHuy : noiDung + Environment.NewLine + "Đã hủy: " + lyDoHuy);

            switch (tt)
            {
                case QuanLyHoaDonThanhToanBUS.TtChoXacNhan:
                    lblBuocTiep.Text = "Đối chiếu sao kê hoặc tiền mặt rồi xác nhận khi đã nhận tiền. Khoản chưa xác nhận chưa được tính vào số đã thu.";
                    break;
                case QuanLyHoaDonThanhToanBUS.TtDaXacNhan:
                    lblBuocTiep.Text = "Đã tính vào số đã thu của hợp đồng. Có thể lập phiếu thu; ghi nhầm thì hủy kèm lý do.";
                    break;
                default:
                    lblBuocTiep.Text = "Khoản đã hủy, không tính vào công nợ. Lịch sử vẫn được giữ lại.";
                    break;
            }
        }

        private void ChiTietCongNo(DataRow r)
        {
            decimal con = Convert.ToDecimal(r["CON_PHAI_THU"]);
            decimal daThu = Convert.ToDecimal(r["DA_THU"]);
            decimal dieuChinh = Convert.ToDecimal(r["DIEU_CHINH"]);
            string phanLoai = QuanLyHoaDonThanhToanBUS.PhanLoaiCongNo(con, daThu, dieuChinh);
            string ttHd = Chuoi(r, "TRANGTHAI");

            lblTenChiTiet.Text = Chuoi(r, "TENHOPDONG");
            lblTrangThaiChiTiet.Text = Chuoi(r, "SOHOPDONG") + "  ·  " + QuanLyHoaDonThanhToanBUS.TenTrangThaiHopDong(ttHd) + "  ·  " + phanLoai;
            lblTrangThaiChiTiet.ForeColor = MauCongNo(phanLoai);

            Dat(0, "Khách hàng", Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH")));
            Dat(1, "Giá trị hợp đồng", TienDong(r["GIATRI"]));
            Dat(2, "Đã xuất hóa đơn", TienDong(r["DA_XUAT_HOA_DON"]));
            Dat(3, "Đã thu", TienDong(r["DA_THU"]));
            Dat(4, "Chờ xác nhận", TienDong(r["CHO_XAC_NHAN"]));
            Dat(5, "Điều chỉnh giảm", TienDong(r["DIEU_CHINH"]));
            Dat(6, "Còn phải thu", TienDong(r["CON_PHAI_THU"]));
            giaTriChiTiet[6].ForeColor = ttHd == "HET_HAN" && con > 0 ? RoseDam : (con > 0 ? Amber : EmeraldDam);
            Dat(7, "Hiệu lực đến", r["NGAYHETHAN"] == DBNull.Value ? "Không thời hạn" : NgayGon(r["NGAYHETHAN"]));

            NapLichSuHopDong(Convert.ToInt32(r["MAHD"]));

            lblNhanGhiChu.Text = "Ghi chú";
            StringBuilder gc = new StringBuilder();
            gc.Append(r["NGAY_THU_CUOI"] == DBNull.Value ? "Chưa có khoản thu nào được xác nhận." : "Lần thu gần nhất: " + NgayGon(r["NGAY_THU_CUOI"]) + ".");
            decimal xuatThieu = Convert.ToDecimal(r["GIATRI"]) - Convert.ToDecimal(r["DA_XUAT_HOA_DON"]);
            if (xuatThieu > 0 && (ttHd == "DANG_THUC_HIEN" || ttHd == "DA_KY"))
                gc.Append(Environment.NewLine).Append("Còn ").Append(xuatThieu.ToString("N0")).Append(" đ giá trị hợp đồng chưa xuất hóa đơn.");
            txtGhiChu.Text = gc.ToString();

            if (ttHd == "THANH_LY" || ttHd == "HUY")
                lblBuocTiep.Text = "Hợp đồng đã đóng, chỉ xem.";
            else if (con <= 0)
                lblBuocTiep.Text = "Hợp đồng đã thanh toán đủ.";
            else if (ttHd == "HET_HAN")
                lblBuocTiep.Text = "Hợp đồng đã hết hạn nhưng còn công nợ: đối chiếu với khách hàng, thu tiền hoặc điều chỉnh có lý do.";
            else
                lblBuocTiep.Text = "Còn phải thu " + con.ToString("N0") + " đ. Ghi nhận thanh toán khi khách hàng chuyển tiền.";
        }

        private void ChiTietKhachHang(TongKhachHang kh)
        {
            string phanLoai = QuanLyHoaDonThanhToanBUS.PhanLoaiCongNo(kh.ConPhaiThu, kh.DaThu, kh.DieuChinh);

            lblTenChiTiet.Text = kh.TenKH;
            lblTrangThaiChiTiet.Text = Ghep("  ·  ", kh.MaKHNoiBo, kh.SoHopDong + " hợp đồng", phanLoai);
            lblTrangThaiChiTiet.ForeColor = MauCongNo(phanLoai);

            Dat(0, "Số hợp đồng", kh.SoHopDong.ToString());
            Dat(1, "Tổng giá trị", kh.GiaTri.ToString("N0") + " đ");
            Dat(2, "Đã xuất hóa đơn", kh.DaXuat.ToString("N0") + " đ");
            Dat(3, "Đã thu", kh.DaThu.ToString("N0") + " đ");
            Dat(4, "Chờ xác nhận", kh.ChoXacNhan.ToString("N0") + " đ");
            Dat(5, "Điều chỉnh giảm", kh.DieuChinh.ToString("N0") + " đ");
            Dat(6, "Còn phải thu", kh.ConPhaiThu.ToString("N0") + " đ");
            giaTriChiTiet[6].ForeColor = kh.CoHetHanConNo ? RoseDam : (kh.ConPhaiThu > 0 ? Amber : EmeraldDam);
            Dat(7, null, null);

            NapHopDongCuaKhachHang(kh.MaKH);

            lblNhanGhiChu.Text = "Ghi chú";
            txtGhiChu.Text = kh.CoHetHanConNo ? "Khách hàng có hợp đồng đã hết hạn nhưng còn công nợ." : string.Empty;
            lblBuocTiep.Text = kh.ConPhaiThu > 0
                ? "Bấm “Xem theo hợp đồng” để ghi nhận thanh toán hoặc điều chỉnh từng hợp đồng của khách hàng này."
                : "Khách hàng không còn công nợ.";
        }

        /// <summary>Đặt tiêu đề và giá trị cho dòng thông tin thứ i (0..7); nhan = null để ẩn dòng.</summary>
        private void Dat(int i, string nhan, string giaTri)
        {
            bool hien = nhan != null;
            nhanChiTiet[i].Visible = hien;
            giaTriChiTiet[i].Visible = hien;
            if (!hien) return;

            nhanChiTiet[i].Text = nhan;
            giaTriChiTiet[i].Text = giaTri;
            giaTriChiTiet[i].ForeColor = Color.FromArgb(15, 23, 42);
            goiY.SetToolTip(giaTriChiTiet[i], giaTri);
        }

        // ── Lưới phụ (lịch sử) ──
        private void AnLichSu()
        {
            lblNhanPhu.Visible = false;
            dgvPhu.Visible = false;
            lblNhanGhiChu.Top = lblNhanPhu.Top;
            txtGhiChu.Top = lblNhanGhiChu.Bottom + 2;
        }

        private void HienLichSu(string tieuDe, string c1, string c2, string c3, string c4)
        {
            lblNhanPhu.Text = tieuDe;
            colPhu1.HeaderText = c1;
            colPhu2.HeaderText = c2;
            colPhu3.HeaderText = c3;
            colPhu4.HeaderText = c4;
            lblNhanPhu.Visible = true;
            dgvPhu.Visible = true;
            dgvPhu.Rows.Clear();

            lblNhanGhiChu.Top = dgvPhu.Bottom + 10;
            txtGhiChu.Top = lblNhanGhiChu.Bottom + 2;
        }

        /// <summary>Thanh toán gắn với một hóa đơn.</summary>
        private void NapThanhToanCuaHoaDon(int maHoaDon)
        {
            HienLichSu("Thanh toán gắn với hóa đơn", "Ngày", "Phương thức", "Số tiền (đ)", "Trạng thái");
            foreach (DataRow t in dtThanhToan.Rows)
            {
                if (t["MAHOADON"] == DBNull.Value || Convert.ToInt32(t["MAHOADON"]) != maHoaDon) continue;

                string tt = Chuoi(t, "TRANGTHAI");
                int i = dgvPhu.Rows.Add(
                    NgayGon(t["NGAYTHANHTOAN"]),
                    QuanLyHoaDonThanhToanBUS.TenPhuongThuc(Chuoi(t, "PHUONGTHUC")),
                    Convert.ToDecimal(t["SOTIEN"]).ToString("N0"),
                    QuanLyHoaDonThanhToanBUS.TenTrangThaiThanhToan(tt));
                dgvPhu.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPhu.Rows[i].Cells[3].Style.ForeColor = MauTrangThaiThanhToan(tt);
            }
            dgvPhu.ClearSelection();
        }

        /// <summary>Lịch sử thanh toán và điều chỉnh công nợ của một hợp đồng (mới nhất trước).</summary>
        private void NapLichSuHopDong(int maHD)
        {
            HienLichSu("Lịch sử thanh toán và điều chỉnh", "Ngày", "Nội dung", "Số tiền (đ)", "Trạng thái");

            List<DongLichSu> ds = new List<DongLichSu>();
            foreach (DataRow t in dtThanhToan.Rows)
            {
                if (Convert.ToInt32(t["MAHD"]) != maHD) continue;
                string tt = Chuoi(t, "TRANGTHAI");
                ds.Add(new DongLichSu
                {
                    Ngay = Convert.ToDateTime(t["NGAYTHANHTOAN"]),
                    Loai = "Thanh toán " + QuanLyHoaDonThanhToanBUS.TenPhuongThuc(Chuoi(t, "PHUONGTHUC")).ToLowerInvariant(),
                    SoTien = Convert.ToDecimal(t["SOTIEN"]),
                    TrangThai = QuanLyHoaDonThanhToanBUS.TenTrangThaiThanhToan(tt),
                    Mau = MauTrangThaiThanhToan(tt),
                    GhiChu = Ghep(" · ", Chuoi(t, "NOIDUNG"), Chuoi(t, "LYDOHUY").Length > 0 ? "Hủy: " + Chuoi(t, "LYDOHUY") : string.Empty)
                });
            }
            foreach (DataRow d in dtDieuChinh.Rows)
            {
                if (Convert.ToInt32(d["MAHD"]) != maHD) continue;
                ds.Add(new DongLichSu
                {
                    Ngay = Convert.ToDateTime(d["NGAYTAO"]),
                    Loai = "Điều chỉnh giảm",
                    SoTien = Convert.ToDecimal(d["SOTIEN"]),
                    TrangThai = "Đã ghi",
                    Mau = Amber,
                    GhiChu = Chuoi(d, "LYDO")
                });
            }

            ds.Sort((a, b) => b.Ngay.CompareTo(a.Ngay));
            foreach (DongLichSu x in ds)
            {
                int i = dgvPhu.Rows.Add(x.Ngay.ToString("dd/MM/yyyy"), x.Loai, x.SoTien.ToString("N0"), x.TrangThai);
                DataGridViewRow hang = dgvPhu.Rows[i];
                hang.Cells[1].ToolTipText = x.GhiChu;
                hang.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                hang.Cells[3].Style.ForeColor = x.Mau;
                if (x.TrangThai == "Đã hủy") hang.Cells[2].Style.ForeColor = Slate;
            }
            dgvPhu.ClearSelection();
        }

        /// <summary>Danh sách hợp đồng của một khách hàng kèm công nợ còn lại.</summary>
        private void NapHopDongCuaKhachHang(int maKH)
        {
            HienLichSu("Hợp đồng của khách hàng", "Hợp đồng", "Trạng thái HĐ", "Còn phải thu (đ)", "Tình trạng");
            foreach (DataRow r in dtCongNo.Rows)
            {
                if (Convert.ToInt32(r["MAKH"]) != maKH) continue;

                decimal con = Convert.ToDecimal(r["CON_PHAI_THU"]);
                string phanLoai = QuanLyHoaDonThanhToanBUS.PhanLoaiCongNo(con, Convert.ToDecimal(r["DA_THU"]), Convert.ToDecimal(r["DIEU_CHINH"]));
                int i = dgvPhu.Rows.Add(
                    Chuoi(r, "SOHOPDONG"),
                    QuanLyHoaDonThanhToanBUS.TenTrangThaiHopDong(Chuoi(r, "TRANGTHAI")),
                    con.ToString("N0"),
                    phanLoai);
                DataGridViewRow hang = dgvPhu.Rows[i];
                hang.Cells[0].ToolTipText = Chuoi(r, "TENHOPDONG");
                hang.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                hang.Cells[3].Style.ForeColor = MauCongNo(phanLoai);
            }
            dgvPhu.ClearSelection();
        }

        // ── Nút thao tác theo tab và dòng đang chọn ──
        private void CapNhatNut()
        {
            bool hd = tabHienTai == Tab.HoaDon;
            bool tt = tabHienTai == Tab.ThanhToan;
            bool cn = tabHienTai == Tab.CongNo;
            bool khachHang = cn && cboCheDoXem.SelectedIndex == 1;

            btnSuaHoaDon.Visible = hd;
            btnDoiTrangThaiHoaDon.Visible = hd;
            btnMoTepHoaDon.Visible = hd;
            btnXacNhanThanhToan.Visible = tt;
            btnHuyThanhToan.Visible = tt;
            btnPhieuThu.Visible = tt;
            btnDieuChinhCongNo.Visible = cn && !khachHang;
            btnXemThanhToan.Visible = cn && !khachHang;
            btnXemHoaDon.Visible = cn && !khachHang;
            btnXemTheoHopDong.Visible = khachHang;

            DataRow r = LayDongDangChon();
            string trangThai = r == null ? string.Empty : Chuoi(r, "TRANGTHAI");

            btnSuaHoaDon.Enabled = hd && r != null && trangThai == QuanLyHoaDonThanhToanBUS.HdHieuLuc;
            btnDoiTrangThaiHoaDon.Enabled = btnSuaHoaDon.Enabled;
            btnMoTepHoaDon.Enabled = hd && r != null && Chuoi(r, "DUONGDANTEP").Length > 0;

            btnXacNhanThanhToan.Enabled = tt && r != null && trangThai == QuanLyHoaDonThanhToanBUS.TtChoXacNhan;
            btnHuyThanhToan.Enabled = tt && r != null && trangThai != QuanLyHoaDonThanhToanBUS.TtHuy;
            btnPhieuThu.Enabled = tt && r != null && trangThai == QuanLyHoaDonThanhToanBUS.TtDaXacNhan;

            btnDieuChinhCongNo.Enabled = cn && !khachHang && r != null && CoTheDieuChinh(r);
            btnXemThanhToan.Enabled = cn && !khachHang && r != null;
            btnXemHoaDon.Enabled = cn && !khachHang && r != null;
            btnXemTheoHopDong.Enabled = khachHang && LayTagDangChon() != null;
        }

        /// <summary>Hợp đồng đã ký / đang thực hiện / hết hạn và còn công nợ chưa nằm trong khoản chờ xác nhận.</summary>
        private static bool CoTheDieuChinh(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            if (tt != "DA_KY" && tt != "DANG_THUC_HIEN" && tt != "HET_HAN") return false;
            return Convert.ToDecimal(r["CON_PHAI_THU"]) - Convert.ToDecimal(r["CHO_XAC_NHAN"]) > 0;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════

        /// <summary>Tag của dòng đang chọn: DataRow (hóa đơn, thanh toán, hợp đồng) hoặc TongKhachHang.</summary>
        private object LayTagDangChon()
        {
            DataGridView g = LuoiHienTai();
            if (g.SelectedRows.Count == 0) return null;
            return g.SelectedRows[0].Tag;
        }

        private DataRow LayDongDangChon()
        {
            return LayTagDangChon() as DataRow;
        }

        /// <summary>Khóa của dòng đang chọn theo tab: MAHOADON, MATT, MAHD hoặc MAKH.</summary>
        private int? LayKhoaDangChon()
        {
            object tag = LayTagDangChon();
            if (tag == null) return null;

            TongKhachHang kh = tag as TongKhachHang;
            if (kh != null) return kh.MaKH;

            DataRow r = (DataRow)tag;
            switch (tabHienTai)
            {
                case Tab.HoaDon: return Convert.ToInt32(r["MAHOADON"]);
                case Tab.ThanhToan: return Convert.ToInt32(r["MATT"]);
                default: return Convert.ToInt32(r["MAHD"]);
            }
        }

        /// <summary>Hợp đồng của dòng đang chọn (null nếu đang chọn khách hàng hoặc chưa chọn dòng) để gợi ý sẵn trong popup.</summary>
        private int? LayMaHdDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null || !r.Table.Columns.Contains("MAHD")) return null;
            return Convert.ToInt32(r["MAHD"]);
        }

        private static Color MauTrangThaiHoaDon(string tt)
        {
            switch (tt)
            {
                case QuanLyHoaDonThanhToanBUS.HdHieuLuc: return EmeraldDam;
                case QuanLyHoaDonThanhToanBUS.HdHuy: return RoseDam;
                case QuanLyHoaDonThanhToanBUS.HdDaThayThe: return Amber;
                default: return Slate;                       // Đã điều chỉnh
            }
        }

        private static Color MauTrangThaiThanhToan(string tt)
        {
            switch (tt)
            {
                case QuanLyHoaDonThanhToanBUS.TtChoXacNhan: return Amber;
                case QuanLyHoaDonThanhToanBUS.TtDaXacNhan: return EmeraldDam;
                default: return Slate;                       // Đã hủy
            }
        }

        private static Color MauCongNo(string phanLoai)
        {
            if (phanLoai == QuanLyHoaDonThanhToanBUS.CnDaDu) return EmeraldDam;
            if (phanLoai == QuanLyHoaDonThanhToanBUS.CnMotPhan) return Indigo;
            return Amber;                                    // Chưa thanh toán
        }

        private static string TienDong(object v)
        {
            return v == null || v == DBNull.Value ? "—" : Convert.ToDecimal(v).ToString("N0") + " đ";
        }

        private static string NgayGon(object v)
        {
            return v == null || v == DBNull.Value ? "—" : Convert.ToDateTime(v).ToString("dd/MM/yyyy");
        }

        private void dgvPhu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        /// <summary>Nối các phần không rỗng bằng dấu phân cách.</summary>
        private static string Ghep(string phanCach, params string[] cacPhan)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string p in cacPhan)
            {
                if (string.IsNullOrWhiteSpace(p)) continue;
                if (sb.Length > 0) sb.Append(phanCach);
                sb.Append(p.Trim());
            }
            return sb.Length == 0 ? "—" : sb.ToString();
        }

        /// <summary>Bỏ dấu tiếng Việt + chữ thường, để tìm kiếm không phân biệt dấu.</summary>
        private static string Bo(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string d = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().ToLowerInvariant().Replace('đ', 'd');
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
