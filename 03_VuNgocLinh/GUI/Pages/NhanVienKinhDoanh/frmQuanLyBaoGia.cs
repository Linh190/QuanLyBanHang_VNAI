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
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// frmQuanLyBaoGia (chỉ Nhân viên kinh doanh): lập báo giá từ cơ hội, sửa nháp, gửi duyệt, xuất PDF, gửi khách hàng,
    /// ghi nhận phản hồi, xem và tìm báo giá do chính mình lập (UC59–UC65).
    /// Quyền và phạm vi dữ liệu do BaoGiaBUS quyết định; form chỉ hiển thị và gọi nghiệp vụ.
    /// Việc duyệt / từ chối do Quản lý kinh doanh làm ở frmDuyetBaoGia; không có chức năng xóa báo giá để giữ lịch sử.
    /// "Gửi khách hàng" chỉ ghi nhận trạng thái và thời điểm gửi (không gửi email): nhân viên xuất PDF rồi tự gửi.
    /// Báo giá quá hạn chỉ hiển thị cảnh báo, không tự đổi sang HET_HAN.
    ///
    /// Giao diện nằm trong frmQuanLyBaoGia.Designer.cs (mở frmQuanLyBaoGia.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tổng hợp, nút Lập báo giá / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc trạng thái / hiệu lực, số kết quả
    ///   dgvBaoGia | khungChiTiet (chi tiết, các dòng sản phẩm, tổng tiền, nút thao tác)
    /// Hộp thoại: FrmThemSuaBaoGia (lập / sửa nháp / sao chép), FrmPhanHoiBaoGia (ghi nhận phản hồi).
    /// </summary>
    public partial class FrmQuanLyBaoGia : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Sky = Color.FromArgb(2, 132, 199);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string TextChuaChon = "Chọn một báo giá trong danh sách để xem chi tiết.";

        // Thứ tự khớp với cboTrangThaiLoc: Tất cả | Nháp | Chờ duyệt | Đã duyệt | Đã gửi khách | Khách chấp nhận | Từ chối | Hết hạn
        private static readonly string[] MaTrangThaiLoc =
        {
            null, BaoGiaBUS.Nhap, BaoGiaBUS.ChoDuyet, BaoGiaBUS.DaDuyet, BaoGiaBUS.DaGui,
            BaoGiaBUS.ChapNhan, BaoGiaBUS.TuChoi, BaoGiaBUS.HetHan
        };

        private readonly BaoGiaBUS bus = new BaoGiaBUS();

        private DataTable dsBaoGia;     // toàn bộ báo giá do nhân viên đang đăng nhập lập
        private DataTable dsChiTiet;    // các dòng sản phẩm của mọi báo giá trong danh sách
        private Dictionary<int, string> chiMuc = new Dictionary<int, string>();   // MABG -> chuỗi tìm kiếm (đã bỏ dấu)
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Các điều kiện lọc đang chọn trên thanh lọc.</summary>
        private sealed class BoLoc
        {
            public string TuKhoa;       // đã bỏ dấu, chữ thường
            public string TrangThai;    // null = tất cả
            public int Han;             // 0 tất cả | 1 quá hạn | 2 sắp hết hạn trong 7 ngày
        }

        public FrmQuanLyBaoGia()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyBaoGia_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
            cboHanLoc.SelectedIndex = 0;
            dangNap = false;

            if (!CauHinhTheoVaiTro()) return;

            HienThiChiTiet();
            TaiDuLieu(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu(null);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || dsBaoGia == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsBaoGia == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void dgvBaoGia_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Nhân viên kinh doanh. Vai trò khác thì khóa toàn bộ trang; trả về false.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaNhanVienKinhDoanh) return true;

            tlpNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            btnLamMoi.Enabled = false;
            btnLapMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Nhân viên kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════

        /// <summary>Tải lại danh sách và chọn lại báo giá giuMaBG (mặc định: báo giá đang chọn).</summary>
        private async void TaiDuLieu(int? giuMaBG)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaBG.HasValue ? giuMaBG : LayMaDangChon();

            try
            {
                DataTable ds = null;
                DataTable ct = null;
                await Task.Run(() =>
                {
                    ds = bus.LayDanhSach();
                    ct = bus.LayChiTiet();
                });
                if (IsDisposed) return;

                dsBaoGia = ds;
                dsChiTiet = ct;
                DungChiMuc();
                ApDungBoLoc(giu);
                CapNhatDongTongHop();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyBaoGia] " + ex);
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

        private void CapNhatDongTongHop()
        {
            int nhap = 0, choDuyet = 0, daDuyet = 0, daGui = 0, quaHan = 0;
            foreach (DataRow r in dsBaoGia.Rows)
            {
                switch (Chuoi(r, "TRANGTHAI"))
                {
                    case BaoGiaBUS.Nhap: nhap++; break;
                    case BaoGiaBUS.ChoDuyet: choDuyet++; break;
                    case BaoGiaBUS.DaDuyet: daDuyet++; break;
                    case BaoGiaBUS.DaGui: daGui++; break;
                }
                if (QuaHan(r)) quaHan++;
            }

            string s = "Bạn đã lập " + dsBaoGia.Rows.Count + " báo giá  ·  " + nhap + " nháp  ·  " + choDuyet + " chờ duyệt  ·  "
                     + daDuyet + " đã duyệt chờ gửi  ·  " + daGui + " chờ khách phản hồi";
            if (quaHan > 0) s += "  ·  " + quaHan + " quá hạn";
            s += "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");

            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = s;
        }

        /// <summary>Dựng chuỗi tìm kiếm cho từng báo giá: số báo giá, khách hàng, cơ hội, ghi chú và tên sản phẩm / gói giá.</summary>
        private void DungChiMuc()
        {
            Dictionary<int, StringBuilder> sp = new Dictionary<int, StringBuilder>();
            foreach (DataRow r in dsChiTiet.Rows)
            {
                int maBG = Convert.ToInt32(r["MABG"]);
                StringBuilder sb;
                if (!sp.TryGetValue(maBG, out sb))
                {
                    sb = new StringBuilder();
                    sp[maBG] = sb;
                }
                sb.Append(Chuoi(r, "TENSP")).Append(' ').Append(Chuoi(r, "TENGOI")).Append(' ');
            }

            Dictionary<int, string> kq = new Dictionary<int, string>();
            foreach (DataRow r in dsBaoGia.Rows)
            {
                int maBG = Convert.ToInt32(r["MABG"]);
                StringBuilder sb;
                string tenSp = sp.TryGetValue(maBG, out sb) ? sb.ToString() : string.Empty;
                kq[maBG] = Bo(Chuoi(r, "SOBG") + " " + Chuoi(r, "TENDONVI") + " " + Chuoi(r, "MAKHNOIBO") + " " +
                              Chuoi(r, "TENCOHOI") + " " + Chuoi(r, "GHICHU") + " " + tenSp);
            }
            chiMuc = kq;
        }

        private BoLoc LayBoLoc()
        {
            BoLoc b = new BoLoc();
            b.TuKhoa = Bo(txtTimKiem.Text.Trim());

            int itt = cboTrangThaiLoc.SelectedIndex;
            b.TrangThai = itt >= 0 && itt < MaTrangThaiLoc.Length ? MaTrangThaiLoc[itt] : null;

            b.Han = Math.Max(0, cboHanLoc.SelectedIndex);
            return b;
        }

        private bool Khop(DataRow r, BoLoc b)
        {
            if (b.TrangThai != null && Chuoi(r, "TRANGTHAI") != b.TrangThai) return false;
            if (!KhopHan(r, b.Han)) return false;
            if (b.TuKhoa.Length > 0)
            {
                string chuoi;
                if (!chiMuc.TryGetValue(Convert.ToInt32(r["MABG"]), out chuoi) || !chuoi.Contains(b.TuKhoa)) return false;
            }
            return true;
        }

        /// <summary>Lọc theo hiệu lực: chỉ tính báo giá chưa chốt (nháp, chờ duyệt, đã duyệt, đã gửi).</summary>
        private static bool KhopHan(DataRow r, int han)
        {
            if (han == 0) return true;
            if (!ChuaChot(Chuoi(r, "TRANGTHAI"))) return false;

            DateTime ngay = Convert.ToDateTime(r["NGAYHETHAN"]).Date;
            DateTime homNay = DateTime.Today;
            switch (han)
            {
                case 1: return ngay < homNay;
                case 2: return ngay >= homNay && ngay <= homNay.AddDays(7);
                default: return true;
            }
        }

        private void ApDungBoLoc(int? giuMaBG)
        {
            if (dsBaoGia == null) return;

            BoLoc b = LayBoLoc();

            dangNap = true;
            dgvBaoGia.SuspendLayout();
            try
            {
                dgvBaoGia.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsBaoGia.Rows)
                {
                    if (!Khop(r, b)) continue;

                    string tt = Chuoi(r, "TRANGTHAI");
                    bool quaHan = QuaHan(r);

                    int i = dgvBaoGia.Rows.Add(
                        Chuoi(r, "SOBG"),
                        Chuoi(r, "TENDONVI"),
                        Tien(Dec(r, "TONGTHANHTOAN")),
                        Convert.ToDateTime(r["NGAYHETHAN"]).ToString("dd/MM/yyyy"),
                        TenTrangThai(r));

                    DataGridViewRow hang = dgvBaoGia.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENDONVI") + "\n" + Chuoi(r, "TENCOHOI");
                    hang.Cells[3].Style.ForeColor = quaHan ? RoseDam : Ink;
                    hang.Cells[4].Style.ForeColor = MauTrangThai(r);

                    if (giuMaBG.HasValue && Convert.ToInt32(r["MABG"]) == giuMaBG.Value) hangGiu = i;
                    soHien++;
                }

                dgvBaoGia.ClearSelection();
                if (dgvBaoGia.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvBaoGia.Rows[idx].Selected = true;
                    dgvBaoGia.CurrentCell = dgvBaoGia.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvBaoGia.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsBaoGia.Rows.Count + " báo giá";
            }
            finally
            {
                dgvBaoGia.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT BÁO GIÁ
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;
            pnlThaoTac.Enabled = co;

            if (!co)
            {
                lblChuaChon.Text = dsBaoGia != null && dsBaoGia.Rows.Count == 0
                    ? "Bạn chưa lập báo giá nào. Chọn \"Lập báo giá\" để bắt đầu từ một cơ hội kinh doanh."
                    : TextChuaChon;
                return;
            }

            pnlChiTiet.AutoScrollPosition = Point.Empty;

            string tt = Chuoi(r, "TRANGTHAI");

            lblSoBG.Text = Chuoi(r, "SOBG");
            lblTrangThai.Text = TenTrangThai(r);
            lblTrangThai.ForeColor = MauTrangThai(r);
            CapNhatCanhBao(r);

            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = HoacGach(Chuoi(r, "TENDONVI")) + (maKh.Length > 0 ? "  (" + maKh + ")" : string.Empty);
            lblCoHoi.Text = HoacGach(Chuoi(r, "TENCOHOI"));

            DateTime han = Convert.ToDateTime(r["NGAYHETHAN"]).Date;
            string hieuLuc = Convert.ToDateTime(r["NGAYBAOGIA"]).ToString("dd/MM/yyyy") + "  →  " + han.ToString("dd/MM/yyyy");
            lblHieuLuc.ForeColor = Ink;
            if (ChuaChot(tt))
            {
                if (han < DateTime.Today)
                {
                    hieuLuc += "  (quá " + (DateTime.Today - han).Days + " ngày)";
                    lblHieuLuc.ForeColor = RoseDam;
                }
                else
                {
                    hieuLuc += "  (còn " + (han - DateTime.Today).Days + " ngày)";
                }
            }
            lblHieuLuc.Text = hieuLuc;

            txtTienTrinh.Text = DungTienTrinh(r);
            txtYKien.Text = Chuoi(r, "LYDODUYET");
            txtPhanHoi.Text = DungPhanHoi(r);
            txtGhiChu.Text = Chuoi(r, "GHICHU");

            HienThiDong(Convert.ToInt32(r["MABG"]));

            lblTruocGiam.Text = Tien(Dec(r, "TONGTIENTRUOCGIAM"));
            decimal giam = Dec(r, "TIENGIAM");
            lblGiam.Text = giam > 0m ? "- " + Tien(giam) : Tien(0m);
            lblThue.Text = Tien(Dec(r, "TIENTHUE"));
            lblTong.Text = Tien(Dec(r, "TONGTHANHTOAN"));

            btnSua.Enabled = BaoGiaBUS.DuocSua(tt);
            btnGuiDuyet.Enabled = BaoGiaBUS.DuocGuiDuyet(tt);
            btnXuatPdf.Enabled = BaoGiaBUS.DuocXuatPdf(tt);
            btnGuiKhach.Enabled = BaoGiaBUS.DuocGuiKhach(tt);
            btnPhanHoi.Enabled = BaoGiaBUS.DuocGhiPhanHoi(tt);
            btnSaoChep.Enabled = true;
        }

        private void HienThiDong(int maBG)
        {
            dgvChiTiet.Rows.Clear();
            foreach (DataRow d in dsChiTiet.Select("MABG = " + maBG, "MACTBG ASC"))
            {
                string goi = Chuoi(d, "TENGOI");
                string ten = Chuoi(d, "TENSP") + (goi.Length > 0 ? "  ·  " + goi : string.Empty);
                decimal tyLeGiam = Dec(d, "TYLEGIAM");

                int i = dgvChiTiet.Rows.Add(
                    ten,
                    Dec(d, "SOLUONG").ToString("0.##", ViVN),
                    Dec(d, "DONGIA").ToString("N0", ViVN),
                    tyLeGiam > 0m ? tyLeGiam.ToString("0.##", ViVN) + "%" : "—",
                    Dec(d, "THUESUAT").ToString("0.##", ViVN) + "%",
                    Dec(d, "THANHTIEN").ToString("N0", ViVN));

                DataGridViewRow hang = dgvChiTiet.Rows[i];
                string moTa = Chuoi(d, "MOTATAITHOIDIEM");
                hang.Cells[0].ToolTipText = moTa.Length > 0 ? ten + "\n" + moTa : ten;

                if (d["HANMUCGIAMGIA"] != DBNull.Value && tyLeGiam > Convert.ToDecimal(d["HANMUCGIAMGIA"]))
                {
                    hang.Cells[3].Style.ForeColor = RoseDam;
                    hang.Cells[3].ToolTipText = "Vượt hạn mức giảm của gói giá (" +
                        Convert.ToDecimal(d["HANMUCGIAMGIA"]).ToString("0.##", ViVN) + "%)";
                }
            }
        }

        /// <summary>Một dòng cảnh báo quan trọng nhất của báo giá đang chọn.</summary>
        private void CapNhatCanhBao(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            string s = string.Empty;

            if (DaTraLai(r))
                s = "Quản lý đã trả lại báo giá: hãy chỉnh sửa theo ý kiến rồi gửi duyệt lại.";
            else if (QuaHan(r))
                s = "Báo giá đã quá hạn hiệu lực" + (tt == BaoGiaBUS.DaGui ? ": hãy hỏi lại khách hoặc lập báo giá mới trên cùng cơ hội." : ".");
            else if ((tt == BaoGiaBUS.Nhap || tt == BaoGiaBUS.ChoDuyet) && So(r, "SO_DONG_VUOT") > 0)
                s = So(r, "SO_DONG_VUOT") + " dòng giảm giá vượt hạn mức gói giá: Quản lý sẽ xem xét và ghi lý do khi duyệt.";
            else if (ChuaChot(tt) && Chuoi(r, "TT_KH") == "NGUNG_GIAO_DICH")
                s = "Khách hàng đã ngừng giao dịch nên báo giá không gửi tiếp được.";

            lblCanhBao.Text = s;
        }

        private static string DungTienTrinh(DataRow r)
        {
            List<string> dong = new List<string>();

            dong.Add("Lập: " + Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy HH:mm"));

            if (r["NGAYDUYET"] != DBNull.Value)
            {
                string nguoi = Chuoi(r, "TEN_NV_DUYET");
                dong.Add((DaTraLai(r) ? "Quản lý trả lại: " : "Quản lý duyệt: ") +
                         Convert.ToDateTime(r["NGAYDUYET"]).ToString("dd/MM/yyyy HH:mm") +
                         (nguoi.Length > 0 ? "  ·  " + nguoi : string.Empty));
            }
            else if (Chuoi(r, "TRANGTHAI") == BaoGiaBUS.ChoDuyet)
            {
                dong.Add("Đang chờ Quản lý duyệt");
            }

            string cuoi = string.Empty;
            if (r["THOIGIANGUI"] != DBNull.Value)
                cuoi = "Gửi khách: " + Convert.ToDateTime(r["THOIGIANGUI"]).ToString("dd/MM/yyyy HH:mm");
            if (r["THOIGIANPHANHOI"] != DBNull.Value)
                cuoi += (cuoi.Length > 0 ? "  ·  " : string.Empty) + "Phản hồi: " +
                        Convert.ToDateTime(r["THOIGIANPHANHOI"]).ToString("dd/MM/yyyy HH:mm");
            if (cuoi.Length > 0) dong.Add(cuoi);

            return string.Join(Environment.NewLine, dong.ToArray());
        }

        private static string DungPhanHoi(DataRow r)
        {
            string noiDung = Chuoi(r, "PHANHOIKHACHHANG");
            string loai = TenLoaiPhanHoi(Chuoi(r, "LOAIPHANHOI"));
            if (noiDung.Length == 0 && loai.Length == 0) return string.Empty;
            return loai.Length > 0 ? "[" + loai + "] " + noiDung : noiDung;
        }

        // ════════════════════════════════════════════════════════════
        //  THAO TÁC
        // ════════════════════════════════════════════════════════════
        private void btnLapMoi_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaBaoGia f = new FrmThemSuaBaoGia(null, false))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(f.MaBGDaLuu);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaBaoGia f = new FrmThemSuaBaoGia(DungDto(r), true))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(f.MaBGDaLuu);
            }
        }

        private void btnSaoChep_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaBaoGia f = new FrmThemSuaBaoGia(DungDto(r), false))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(f.MaBGDaLuu);
            }
        }

        private void btnGuiDuyet_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            DialogResult hoi = MessageBox.Show(this,
                "Gửi báo giá " + Chuoi(r, "SOBG") + " cho Quản lý kinh doanh duyệt?\n" +
                "Sau khi gửi, bạn không sửa được báo giá cho đến khi Quản lý duyệt hoặc trả lại.",
                "Gửi duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            ThucHienGhi(Convert.ToInt32(r["MABG"]), delegate (int maBG) { return bus.GuiDuyet(maBG); });
        }

        private void btnGuiKhach_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            DialogResult hoi = MessageBox.Show(this,
                "Ghi nhận đã gửi báo giá " + Chuoi(r, "SOBG") + " cho khách hàng?\n" +
                "Hệ thống chỉ ghi nhận trạng thái và thời điểm gửi, không gửi email. " +
                "Hãy xuất PDF và gửi báo giá cho nhà trường.",
                "Gửi khách hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            ThucHienGhi(Convert.ToInt32(r["MABG"]), delegate (int maBG) { return bus.GuiKhachHang(maBG); });
        }

        private void btnPhanHoi_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmPhanHoiBaoGia f = new FrmPhanHoiBaoGia(r))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(Convert.ToInt32(r["MABG"]));
            }
        }

        private async void btnXuatPdf_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maBG = Convert.ToInt32(r["MABG"]);
            string duongDan;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Xuất báo giá ra PDF";
                dlg.Filter = "Tệp PDF (*.pdf)|*.pdf";
                dlg.DefaultExt = "pdf";
                dlg.AddExtension = true;
                dlg.OverwritePrompt = true;
                dlg.FileName = "BaoGia_" + Chuoi(r, "SOBG") + ".pdf";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                duongDan = dlg.FileName;
            }

            DataRow[] dong = dsChiTiet.Select("MABG = " + maBG, "MACTBG ASC");

            btnXuatPdf.Enabled = false;
            string loi = null;
            try
            {
                loi = await Task.Run(() => bus.XuatPdf(r, dong, duongDan));
            }
            catch (Exception ex)
            {
                loi = "Không xuất được PDF: " + Ngan(ex);
            }
            finally
            {
                if (!IsDisposed) HienThiChiTiet();
            }
            if (IsDisposed) return;

            if (loi != null)
            {
                MessageBox.Show(this, loi, "Xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult mo = MessageBox.Show(this, "Đã xuất báo giá ra tệp:\n" + duongDan + "\n\nMở tệp ngay?",
                "Xuất PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (mo != DialogResult.Yes) return;

            try
            {
                Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không mở được tệp: " + Ngan(ex), "Xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Chạy một thao tác ghi của BUS (trả về chuỗi lỗi, null = thành công) rồi tải lại danh sách.</summary>
        private void ThucHienGhi(int maBG, Func<int, string> thaoTac)
        {
            string loi;
            Cursor = Cursors.WaitCursor;
            try
            {
                loi = thaoTac(maBG);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (loi != null)
            {
                MessageBox.Show(this, loi, "Báo giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TaiDuLieu(maBG);
                return;
            }
            TaiDuLieu(maBG);
        }

        /// <summary>Dựng BaoGiaDTO từ dòng báo giá và các dòng sản phẩm tương ứng (dùng khi sửa nháp hoặc sao chép).</summary>
        private BaoGiaDTO DungDto(DataRow r)
        {
            int maBG = Convert.ToInt32(r["MABG"]);
            return BaoGiaBUS.TaoDTO(r, dsChiTiet.Select("MABG = " + maBG, "MACTBG ASC"));
        }

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI & TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvBaoGia.SelectedRows.Count == 0) return null;
            return dgvBaoGia.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MABG"]);
        }

        /// <summary>Báo giá chưa chốt: còn đang soạn, chờ duyệt, đã duyệt hoặc đã gửi chờ khách phản hồi.</summary>
        private static bool ChuaChot(string tt)
        {
            return tt == BaoGiaBUS.Nhap || tt == BaoGiaBUS.ChoDuyet || tt == BaoGiaBUS.DaDuyet || tt == BaoGiaBUS.DaGui;
        }

        private static bool QuaHan(DataRow r)
        {
            return ChuaChot(Chuoi(r, "TRANGTHAI")) && Convert.ToDateTime(r["NGAYHETHAN"]).Date < DateTime.Today;
        }

        /// <summary>Báo giá về lại nháp sau khi Quản lý từ chối (còn giữ ý kiến của Quản lý).</summary>
        private static bool DaTraLai(DataRow r)
        {
            return Chuoi(r, "TRANGTHAI") == BaoGiaBUS.Nhap && Chuoi(r, "LYDODUYET").Length > 0;
        }

        private static string TenTrangThai(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            switch (tt)
            {
                case BaoGiaBUS.Nhap: return DaTraLai(r) ? "Nháp · bị trả lại" : "Nháp";
                case BaoGiaBUS.ChoDuyet: return "Chờ duyệt";
                case BaoGiaBUS.DaDuyet: return "Đã duyệt";
                case BaoGiaBUS.DaGui: return "Đã gửi khách";
                case BaoGiaBUS.ChapNhan: return "Khách chấp nhận";
                case BaoGiaBUS.TuChoi: return "Từ chối";
                case BaoGiaBUS.HetHan: return "Hết hạn";
                default: return tt;
            }
        }

        private static Color MauTrangThai(DataRow r)
        {
            switch (Chuoi(r, "TRANGTHAI"))
            {
                case BaoGiaBUS.Nhap: return DaTraLai(r) ? RoseDam : Slate;
                case BaoGiaBUS.ChoDuyet: return AmberDam;
                case BaoGiaBUS.DaDuyet: return Sky;
                case BaoGiaBUS.DaGui: return Indigo;
                case BaoGiaBUS.ChapNhan: return EmeraldDam;
                case BaoGiaBUS.TuChoi: return RoseDam;
                default: return Slate;      // Hết hạn
            }
        }

        private static string TenLoaiPhanHoi(string loai)
        {
            switch (loai)
            {
                case BaoGiaBUS.PhanHoiChapNhan: return "Chấp nhận";
                case BaoGiaBUS.PhanHoiTuChoi: return "Từ chối";
                case BaoGiaBUS.PhanHoiDieuChinh: return "Đề nghị điều chỉnh";
                default: return string.Empty;
            }
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static decimal Dec(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return 0m;
            return Convert.ToDecimal(r[cot]);
        }

        private static int So(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return 0;
            return Convert.ToInt32(r[cot]);
        }

        private static string HoacGach(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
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
