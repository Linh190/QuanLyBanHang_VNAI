using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// 1.1.8 frmQuanLyNhanVienKinhDoanh (chỉ Quản lý kinh doanh): xem danh sách nhân viên kinh doanh,
    /// phân công khách hàng / cơ hội, giao chỉ tiêu và theo dõi tiến độ hoàn thành chỉ tiêu.
    ///
    /// Giao diện nằm trong FrmQuanLyNhanVienKinhDoanh.Designer.cs (mở FrmQuanLyNhanVienKinhDoanh.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Làm mới
    ///   pnlLoc    : tìm kiếm, lọc trạng thái làm việc và mức đạt chỉ tiêu, số kết quả
    ///   khungDanhSach (dgvNhanVien) | khungChiTiet (hồ sơ, khối lượng phụ trách, tiến độ kỳ hiện tại, dgvChiTieu)
    /// Hộp thoại: FrmPhanCongNhanVien (phân công), FrmGiaoChiTieu (giao / sửa chỉ tiêu).
    ///
    /// Tiến độ = tổng giá trị đơn hàng (không tính đơn hủy) nhân viên lập trong kỳ / chỉ tiêu doanh thu của kỳ,
    /// cùng cách tính với trang Tổng quan (xem QuanLyNhanVienKinhDoanhDAL).
    /// </summary>
    public partial class FrmQuanLyNhanVienKinhDoanh : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private static readonly Color ThanhXanh = Color.FromArgb(16, 185, 129);
        private static readonly Color ThanhCam = Color.FromArgb(245, 158, 11);
        private static readonly Color ThanhDo = Color.FromArgb(244, 63, 94);

        private const string DangLam = "DANG_LAM";
        private const string NgungHoatDong = "NGUNG_HOAT_DONG";
        private const string TextChuaChon = "Chọn một nhân viên trong danh sách để xem khối lượng phụ trách, tiến độ chỉ tiêu và phân công.";

        private readonly QuanLyNhanVienKinhDoanhBUS bus = new QuanLyNhanVienKinhDoanhBUS();

        private DataTable dsNhanVien;       // toàn bộ nhân viên kinh doanh
        private bool dangTai;               // đang tải danh sách
        private bool dangNap;               // đang đổ dữ liệu vào lưới: bỏ qua sự kiện chọn dòng
        private int phienChiTieu;           // số thứ tự lần tải lịch sử chỉ tiêu gần nhất (bỏ kết quả cũ về muộn)
        private decimal tienDoHienTai;      // % hoàn thành kỳ hiện tại của nhân viên đang chọn (vẽ thanh tiến độ)
        private Color mauTienDo = ThanhXanh;

        public FrmQuanLyNhanVienKinhDoanh()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyNhanVienKinhDoanh_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;      // mặc định: đang làm việc
            cboTienDoLoc.SelectedIndex = 0;
            dangNap = false;

            if (!KiemTraQuyen()) return;

            HienThiChiTiet();
            TaiDuLieu(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu(null);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || dsNhanVien == null) return;
            ApDungBoLoc(LayMaNvDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsNhanVien == null) return;
            ApDungBoLoc(LayMaNvDangChon());
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvChiTieu_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNutChiTieu();
        }

        private void pnlTienDoNen_Resize(object sender, EventArgs e)
        {
            CapNhatThanhTienDo();
        }

        private void btnPhanCongKH_Click(object sender, EventArgs e)
        {
            MoPhanCong(true);
        }

        private void btnPhanCongCH_Click(object sender, EventArgs e)
        {
            MoPhanCong(false);
        }

        private void btnGiaoChiTieu_Click(object sender, EventArgs e)
        {
            DataRow nv = LayDongDangChon();
            if (nv == null) return;

            int maNV = Convert.ToInt32(nv["MANV"]);
            using (FrmGiaoChiTieu f = new FrmGiaoChiTieu(maNV, Chuoi(nv, "HOTEN"), null))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(maNV);
            }
        }

        private void btnSuaChiTieu_Click(object sender, EventArgs e)
        {
            DataRow nv = LayDongDangChon();
            DataRow ct = LayDongChiTieuDangChon();
            if (nv == null || ct == null) return;

            int maNV = Convert.ToInt32(nv["MANV"]);
            using (FrmGiaoChiTieu f = new FrmGiaoChiTieu(maNV, Chuoi(nv, "HOTEN"), ct))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(maNV);
            }
        }

        private void btnXoaChiTieu_Click(object sender, EventArgs e)
        {
            DataRow nv = LayDongDangChon();
            DataRow ct = LayDongChiTieuDangChon();
            if (nv == null || ct == null) return;

            string ky = Convert.ToDateTime(ct["TUNGAY"]).ToString("dd/MM/yyyy") + " – " +
                        Convert.ToDateTime(ct["DENNGAY"]).ToString("dd/MM/yyyy");
            if (MessageBox.Show("Xóa chỉ tiêu kỳ " + ky + " của " + Chuoi(nv, "HOTEN") + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi = bus.XoaChiTieu(Convert.ToInt32(ct["MACHITIEU"]));
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(Convert.ToInt32(nv["MANV"]));
        }

        private void MoPhanCong(bool cheDoKhachHang)
        {
            DataRow nv = LayDongDangChon();
            if (nv == null) return;

            int maNV = Convert.ToInt32(nv["MANV"]);
            using (FrmPhanCongNhanVien f = new FrmPhanCongNhanVien(maNV, Chuoi(nv, "HOTEN"), cheDoKhachHang))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(maNV);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Quản lý kinh doanh; vai trò khác thì khóa toàn bộ trang. Trả về false nếu không được phép.</summary>
        private bool KiemTraQuyen()
        {
            if (bus.LaQuanLyKinhDoanh) return true;

            tlpNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            btnLamMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuMaNV)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaNV;
            if (!giu.HasValue) giu = LayMaNvDangChon();

            try
            {
                DataTable dt = await Task.Run(() => bus.LayDanhSach());
                if (IsDisposed) return;

                dsNhanVien = dt;
                ApDungBoLoc(giu);

                lblPhuDe.ForeColor = Slate;
                if (dt.Rows.Count == 0)
                {
                    // Danh sách rỗng ngay từ CSDL (không phải do bộ lọc): thường do VAITRO.KYHIEUVAITRO không có 'NVKD'
                    // hoặc TAIKHOAN.MAVAITRO của nhân viên chưa trỏ đúng về vai trò đó.
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không có nhân viên nào có tài khoản vai trò NVKD. Hãy kiểm tra VAITRO.KYHIEUVAITRO và TAIKHOAN.MAVAITRO.";
                }
                else
                {
                    lblPhuDe.Text = "Nhân viên kinh doanh  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyNhanVienKinhDoanh] " + ex);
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

        private void ApDungBoLoc(int? giuMaNV)
        {
            if (dsNhanVien == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            string tt = cboTrangThaiLoc.SelectedIndex == 0 ? DangLam
                      : (cboTrangThaiLoc.SelectedIndex == 1 ? NgungHoatDong : null);
            int mucDat = cboTienDoLoc.SelectedIndex;

            dangNap = true;
            dgvNhanVien.SuspendLayout();
            try
            {
                dgvNhanVien.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsNhanVien.Rows)
                {
                    if (tt != null && Chuoi(r, "TRANGTHAILAMVIEC") != tt) continue;

                    decimal? dat = PhanTramDat(r);
                    if (mucDat == 1 && dat.HasValue) continue;                                  // chưa đặt chỉ tiêu
                    if (mucDat == 2 && !(dat.HasValue && dat.Value < 50m)) continue;
                    if (mucDat == 3 && !(dat.HasValue && dat.Value >= 50m && dat.Value < 100m)) continue;
                    if (mucDat == 4 && !(dat.HasValue && dat.Value >= 100m)) continue;

                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    bool coChiTieu = dat.HasValue;
                    int i = dgvNhanVien.Rows.Add(
                        Chuoi(r, "MANVNOIBO"),
                        Chuoi(r, "HOTEN"),
                        Convert.ToInt32(r["SO_KH"]).ToString("N0"),
                        Convert.ToInt32(r["SO_CH_MO"]).ToString("N0"),
                        coChiTieu ? RutGon(Convert.ToDecimal(r["CHI_TIEU"])) : "Chưa đặt",
                        coChiTieu ? dat.Value.ToString("0") + "%" : "—");

                    DataGridViewRow hang = dgvNhanVien.Rows[i];
                    hang.Tag = r;
                    if (!coChiTieu) hang.Cells[4].Style.ForeColor = Slate;
                    hang.Cells[5].Style.ForeColor = coChiTieu ? MauDat(dat.Value) : Slate;
                    if (Chuoi(r, "TRANGTHAILAMVIEC") != DangLam) hang.DefaultCellStyle.ForeColor = Slate;

                    if (giuMaNV.HasValue && Convert.ToInt32(r["MANV"]) == giuMaNV.Value) hangGiu = i;
                    soHien++;
                }

                dgvNhanVien.ClearSelection();
                if (dgvNhanVien.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvNhanVien.Rows[idx].Selected = true;
                    dgvNhanVien.CurrentCell = dgvNhanVien.Rows[idx].Cells[1];
                    if (hangGiu >= 0)
                    {
                        try { dgvNhanVien.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsNhanVien.Rows.Count + " nhân viên";
            }
            finally
            {
                dgvNhanVien.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "MANVNOIBO", "HOTEN", "EMAILCONGVIEC", "SDT", "PHONGBAN" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        /// <summary>% hoàn thành chỉ tiêu kỳ hiện tại; null nếu chưa đặt chỉ tiêu cho kỳ chứa hôm nay.</summary>
        private static decimal? PhanTramDat(DataRow r)
        {
            if (r["MACHITIEU"] == DBNull.Value) return null;
            decimal chiTieu = Convert.ToDecimal(r["CHI_TIEU"]);
            if (chiTieu <= 0) return null;
            return Convert.ToDecimal(r["THUC_HIEN"]) / chiTieu * 100m;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT NHÂN VIÊN
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsNhanVien != null && dsNhanVien.Rows.Count == 0
                    ? "Chưa có nhân viên kinh doanh nào. Nhân viên cần có tài khoản thuộc vai trò Nhân viên kinh doanh."
                    : TextChuaChon;
                phienChiTieu++;
                dgvChiTieu.Rows.Clear();
                return;
            }

            string ten = Chuoi(r, "HOTEN");
            bool dangLam = Chuoi(r, "TRANGTHAILAMVIEC") == DangLam;

            badgeAvatar.Text = VietTat(ten);
            lblHoTen.Text = ten;
            lblMaChucVu.Text = Ghep("  ·  ", Chuoi(r, "MANVNOIBO"), Chuoi(r, "CHUCVU"), Chuoi(r, "PHONGBAN"));
            lblEmail.Text = HoacGach(Chuoi(r, "EMAILCONGVIEC"));
            lblSdt.Text = HoacGach(Chuoi(r, "SDT"));
            lblNgayVao.Text = r["NGAYVAOLAM"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYVAOLAM"]).ToString("dd/MM/yyyy");
            lblLamViec.Text = dangLam ? "Đang làm việc" : "Ngừng hoạt động";
            lblLamViec.ForeColor = dangLam ? EmeraldDam : RoseDam;

            int soCh = Convert.ToInt32(r["SO_CH_MO"]);
            decimal giaTriCh = Convert.ToDecimal(r["GIATRI_CH_MO"]);
            lblSoKH.Text = Convert.ToInt32(r["SO_KH"]).ToString("N0") + " đang phụ trách";
            lblSoCH.Text = soCh.ToString("N0") + (soCh > 0 ? "  ·  dự kiến " + RutGon(giaTriCh) : string.Empty);
            lblSoLead.Text = Convert.ToInt32(r["SO_LEAD"]).ToString("N0");

            // Nhân viên đã nghỉ thì không phân công / giao chỉ tiêu mới (DAL cũng chặn)
            btnPhanCongKH.Enabled = dangLam;
            btnPhanCongCH.Enabled = dangLam;
            btnGiaoChiTieu.Enabled = dangLam;

            HienThiTienDo(r);
            TaiChiTieu(Convert.ToInt32(r["MANV"]));
        }

        private void HienThiTienDo(DataRow r)
        {
            decimal? dat = PhanTramDat(r);
            if (!dat.HasValue)
            {
                lblKyHienTai.Text = "Chưa đặt chỉ tiêu cho kỳ hiện tại";
                lblTienDo.Text = "—";
                lblTienDo.ForeColor = Slate;
                tienDoHienTai = 0m;
                mauTienDo = ThanhXanh;
                CapNhatThanhTienDo();
                return;
            }

            decimal chiTieu = Convert.ToDecimal(r["CHI_TIEU"]);
            decimal thucHien = Convert.ToDecimal(r["THUC_HIEN"]);
            lblKyHienTai.Text = Convert.ToDateTime(r["TUNGAY"]).ToString("dd/MM/yyyy") + " – " +
                                Convert.ToDateTime(r["DENNGAY"]).ToString("dd/MM/yyyy");
            lblTienDo.Text = "Thực hiện " + RutGon(thucHien) + " / " + RutGon(chiTieu) + "  ·  " + dat.Value.ToString("0.#") + "%";
            lblTienDo.ForeColor = MauDat(dat.Value);

            tienDoHienTai = dat.Value;
            mauTienDo = dat.Value >= 100m ? ThanhXanh : (dat.Value < 50m ? ThanhDo : ThanhCam);
            CapNhatThanhTienDo();
        }

        private void CapNhatThanhTienDo()
        {
            decimal p = Math.Max(0m, Math.Min(100m, tienDoHienTai));
            pnlTienDoDat.BackColor = mauTienDo;
            pnlTienDoDat.Width = (int)Math.Round(pnlTienDoNen.ClientSize.Width * (double)p / 100.0);
        }

        private async void TaiChiTieu(int maNV)
        {
            int phien = ++phienChiTieu;
            dgvChiTieu.Rows.Clear();
            CapNhatNutChiTieu();

            DataTable dt;
            try
            {
                dt = await Task.Run(() => bus.LayChiTieu(maNV));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyNhanVienKinhDoanh] LayChiTieu: " + ex);
                if (phien == phienChiTieu && !IsDisposed) lblNhanLichSu.Text = "Các kỳ chỉ tiêu đã giao (không tải được)";
                return;
            }

            // Người dùng đã chọn nhân viên khác trong lúc chờ: bỏ kết quả cũ
            if (phien != phienChiTieu || IsDisposed) return;

            dgvChiTieu.SuspendLayout();
            foreach (DataRow r in dt.Rows)
            {
                decimal chiTieu = Convert.ToDecimal(r["CHI_TIEU"]);
                decimal thucHien = Convert.ToDecimal(r["THUC_HIEN"]);
                bool dangChay = Convert.ToInt32(r["DANG_CHAY"]) == 1;
                bool chuaBatDau = Convert.ToInt32(r["CHUA_BAT_DAU"]) == 1;

                string ky = Convert.ToDateTime(r["TUNGAY"]).ToString("dd/MM/yy") + " – " +
                            Convert.ToDateTime(r["DENNGAY"]).ToString("dd/MM/yy");
                if (dangChay) ky += " (đang chạy)";
                else if (chuaBatDau) ky += " (chưa bắt đầu)";

                decimal dat = chiTieu > 0 ? thucHien / chiTieu * 100m : 0m;
                int i = dgvChiTieu.Rows.Add(ky, RutGon(chiTieu), RutGon(thucHien),
                    chuaBatDau ? "—" : dat.ToString("0") + "%");

                DataGridViewRow hang = dgvChiTieu.Rows[i];
                hang.Tag = r;
                hang.Cells[3].Style.ForeColor = chuaBatDau ? Slate : MauDat(dat);

                string ghiChu = r["GHICHU"] == DBNull.Value ? string.Empty : Convert.ToString(r["GHICHU"]);
                string tip = "Người giao: " + Chuoi(r, "NGUOI_THIETLAP") + (ghiChu.Length > 0 ? "\n" + ghiChu : string.Empty);
                hang.Cells[0].ToolTipText = tip;
            }
            dgvChiTieu.ClearSelection();
            dgvChiTieu.ResumeLayout();

            lblNhanLichSu.Text = "Các kỳ chỉ tiêu đã giao (" + dt.Rows.Count + ")";
            CapNhatNutChiTieu();
        }

        /// <summary>Sửa: cần chọn một kỳ. Xóa: chỉ kỳ chưa bắt đầu (khớp quy tắc của DAL, tránh bấm rồi mới bị từ chối).</summary>
        private void CapNhatNutChiTieu()
        {
            DataRow ct = LayDongChiTieuDangChon();
            btnSuaChiTieu.Enabled = ct != null;
            btnXoaChiTieu.Enabled = ct != null && Convert.ToInt32(ct["CHUA_BAT_DAU"]) == 1;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvNhanVien.SelectedRows.Count == 0) return null;
            return dgvNhanVien.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaNvDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MANV"]);
        }

        private DataRow LayDongChiTieuDangChon()
        {
            if (dgvChiTieu.SelectedRows.Count == 0) return null;
            return dgvChiTieu.SelectedRows[0].Tag as DataRow;
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static string HoacGach(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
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
            return sb.ToString();
        }

        /// <summary>Tiền dạng gọn: 1,25 tỷ · 12,5 tr · 850.000 đ.</summary>
        private static string RutGon(decimal v)
        {
            decimal a = Math.Abs(v);
            if (a >= 1000000000m) return (v / 1000000000m).ToString("0.##") + " tỷ";
            if (a >= 1000000m) return (v / 1000000m).ToString("0.#") + " tr";
            return v.ToString("N0") + " đ";
        }

        /// <summary>Màu chữ theo mức đạt chỉ tiêu: từ 100% xanh, dưới 50% đỏ, còn lại cam.</summary>
        private static Color MauDat(decimal phanTram)
        {
            if (phanTram >= 100m) return EmeraldDam;
            if (phanTram < 50m) return RoseDam;
            return AmberDam;
        }

        /// <summary>Chữ viết tắt cho avatar: chữ cái đầu của hai từ cuối trong họ tên.</summary>
        private static string VietTat(string ten)
        {
            string[] tu = (ten ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 0) return "NV";
            if (tu.Length == 1) return tu[0].Substring(0, 1).ToUpper();
            return (tu[tu.Length - 2].Substring(0, 1) + tu[tu.Length - 1].Substring(0, 1)).ToUpper();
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
