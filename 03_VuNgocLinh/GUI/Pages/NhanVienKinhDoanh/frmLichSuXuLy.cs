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

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// frmLichSuXuLy (chỉ Nhân viên kinh doanh): xem lịch sử xử lý của từng khách hàng do mình phụ trách, gồm các lần
    /// làm việc, báo giá, đơn hàng và nghiệm thu, để phục vụ các lần tư vấn tiếp theo (FR21, UC46).
    /// Trang chỉ xem. Quyền và phạm vi dữ liệu do LichSuXuLyBUS quyết định; form chỉ hiển thị.
    ///
    /// Giao diện nằm trong frmLichSuXuLy.Designer.cs:
    ///   pnlTieuDe : tiêu đề, dòng tổng hợp, nút Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc theo khách hàng và loại sự kiện, số kết quả
    ///   dgvLichSu | khungChiTiet (chi tiết sự kiện, tổng hợp quá trình làm việc với khách hàng, nút xem riêng khách hàng)
    /// </summary>
    public partial class FrmLichSuXuLy : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color Indigo = Color.FromArgb(67, 56, 202);
        private static readonly Color Violet = Color.FromArgb(109, 40, 217);
        private static readonly Color Teal = Color.FromArgb(15, 118, 110);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string TextChuaChon = "Chọn một sự kiện trong danh sách để xem chi tiết.";

        private readonly LichSuXuLyBUS bus = new LichSuXuLyBUS();

        private DataTable dsLichSu;      // mọi sự kiện của khách hàng do nhân viên đang đăng nhập phụ trách
        private DataTable dsKhach;       // các khách hàng đó
        private Dictionary<string, string> chiMuc = new Dictionary<string, string>();   // LOAI|MA -> chuỗi tìm kiếm (đã bỏ dấu)
        private bool dangTai;            // đang tải danh sách
        private bool dangNap;            // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Một mục của ô chọn khách hàng (Ma = null: tất cả khách hàng của nhân viên).</summary>
        private sealed class MucKhach
        {
            public int? Ma;
            public string Ten;
            public override string ToString() { return Ten; }
        }

        /// <summary>Các điều kiện lọc đang chọn trên thanh lọc.</summary>
        private sealed class BoLoc
        {
            public string TuKhoa;        // đã bỏ dấu, chữ thường
            public int? MaKH;            // null = tất cả khách hàng
            public string Loai;          // null = tất cả loại sự kiện
        }

        public FrmLichSuXuLy()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmLichSuXuLy_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboLoaiLoc.SelectedIndex = 0;
            cboKhachHang.Items.Add(new MucKhach { Ma = null, Ten = "Tất cả khách hàng của tôi" });
            cboKhachHang.SelectedIndex = 0;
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
            if (dangNap || dsLichSu == null) return;
            ApDungBoLoc(LayKhoaDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsLichSu == null) return;
            ApDungBoLoc(LayKhoaDangChon());
        }

        private void dgvLichSu_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        /// <summary>Lọc riêng khách hàng của sự kiện đang chọn để xem toàn bộ quá trình làm việc với khách hàng đó.</summary>
        private void btnXemKhach_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maKH = Convert.ToInt32(r["MAKH"]);
            string khoa = LayKhoaDangChon();

            dangNap = true;
            try
            {
                cboLoaiLoc.SelectedIndex = 0;
                txtTimKiem.Text = string.Empty;
                for (int i = 0; i < cboKhachHang.Items.Count; i++)
                {
                    MucKhach m = (MucKhach)cboKhachHang.Items[i];
                    if (m.Ma.HasValue && m.Ma.Value == maKH) { cboKhachHang.SelectedIndex = i; break; }
                }
            }
            finally
            {
                dangNap = false;
            }
            ApDungBoLoc(khoa);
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
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Nhân viên kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════

        /// <summary>Tải lại danh sách và chọn lại sự kiện giuKhoa (mặc định: sự kiện đang chọn).</summary>
        private async void TaiDuLieu(string giuKhoa)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            string giu = giuKhoa ?? LayKhoaDangChon();

            try
            {
                DataTable ds = null;
                DataTable khach = null;
                await Task.Run(() =>
                {
                    ds = bus.LayLichSu();
                    khach = bus.LayKhachHang();
                });
                if (IsDisposed) return;

                dsLichSu = ds;
                dsKhach = khach;
                NapKhachHang();
                DungChiMuc();
                ApDungBoLoc(giu);
                CapNhatDongTongHop();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmLichSuXuLy] " + ex);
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

        /// <summary>Đổ lại danh sách khách hàng vào ô chọn, giữ khách hàng đang chọn nếu còn.</summary>
        private void NapKhachHang()
        {
            int? dangChon = null;
            MucKhach cu = cboKhachHang.SelectedItem as MucKhach;
            if (cu != null) dangChon = cu.Ma;

            dangNap = true;
            try
            {
                cboKhachHang.BeginUpdate();
                cboKhachHang.Items.Clear();
                cboKhachHang.Items.Add(new MucKhach { Ma = null, Ten = "Tất cả khách hàng của tôi" });

                int chon = 0;
                foreach (DataRow r in dsKhach.Rows)
                {
                    int ma = Convert.ToInt32(r["MAKH"]);
                    string maNoiBo = Chuoi(r, "MAKHNOIBO");
                    int i = cboKhachHang.Items.Add(new MucKhach
                    {
                        Ma = ma,
                        Ten = Chuoi(r, "TENDONVI") + (maNoiBo.Length > 0 ? "  (" + maNoiBo + ")" : string.Empty)
                    });
                    if (dangChon.HasValue && dangChon.Value == ma) chon = i;
                }
                cboKhachHang.SelectedIndex = chon;
            }
            finally
            {
                cboKhachHang.EndUpdate();
                dangNap = false;
            }
        }

        private void CapNhatDongTongHop()
        {
            int lam = 0, bg = 0, dh = 0, nt = 0;
            foreach (DataRow r in dsLichSu.Rows)
            {
                switch (Chuoi(r, "LOAI"))
                {
                    case LichSuXuLyBUS.HoatDong: lam++; break;
                    case LichSuXuLyBUS.BaoGia: bg++; break;
                    case LichSuXuLyBUS.DonHang: dh++; break;
                    case LichSuXuLyBUS.NghiemThu: nt++; break;
                }
            }

            string s = "Bạn phụ trách " + dsKhach.Rows.Count + " khách hàng  ·  " + lam + " lần làm việc  ·  " + bg + " báo giá  ·  " +
                       dh + " đơn hàng  ·  " + nt + " lần nghiệm thu  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");

            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = s;
        }

        /// <summary>Dựng chuỗi tìm kiếm cho từng sự kiện: tiêu đề, nội dung, kết quả, khách hàng, người xử lý, người tham dự.</summary>
        private void DungChiMuc()
        {
            Dictionary<string, string> kq = new Dictionary<string, string>();
            foreach (DataRow r in dsLichSu.Rows)
            {
                string loai = Chuoi(r, "LOAI");
                kq[Khoa(r)] = Bo(
                    LichSuXuLyBUS.TenLoai(loai) + " " + Chuoi(r, "TIEUDE") + " " + LichSuXuLyBUS.TenHinhThuc(Chuoi(r, "PHANLOAI")) + " " +
                    Chuoi(r, "NOIDUNG") + " " + Chuoi(r, "KETQUA") + " " + Chuoi(r, "TENDONVI") + " " + Chuoi(r, "MAKHNOIBO") + " " +
                    Chuoi(r, "TEN_NV") + " " + Chuoi(r, "THAMGIA"));
            }
            chiMuc = kq;
        }

        private BoLoc LayBoLoc()
        {
            BoLoc b = new BoLoc();
            b.TuKhoa = Bo(txtTimKiem.Text.Trim());

            MucKhach m = cboKhachHang.SelectedItem as MucKhach;
            b.MaKH = m != null ? m.Ma : null;

            // Thứ tự khớp với cboLoaiLoc: Tất cả loại | Làm việc | Báo giá | Đơn hàng | Nghiệm thu
            switch (cboLoaiLoc.SelectedIndex)
            {
                case 1: b.Loai = LichSuXuLyBUS.HoatDong; break;
                case 2: b.Loai = LichSuXuLyBUS.BaoGia; break;
                case 3: b.Loai = LichSuXuLyBUS.DonHang; break;
                case 4: b.Loai = LichSuXuLyBUS.NghiemThu; break;
                default: b.Loai = null; break;
            }
            return b;
        }

        private bool Khop(DataRow r, BoLoc b)
        {
            if (b.MaKH.HasValue && Convert.ToInt32(r["MAKH"]) != b.MaKH.Value) return false;
            if (b.Loai != null && Chuoi(r, "LOAI") != b.Loai) return false;
            if (b.TuKhoa.Length > 0)
            {
                string chuoi;
                if (!chiMuc.TryGetValue(Khoa(r), out chuoi) || !chuoi.Contains(b.TuKhoa)) return false;
            }
            return true;
        }

        private void ApDungBoLoc(string giuKhoa)
        {
            if (dsLichSu == null) return;

            BoLoc b = LayBoLoc();

            dangNap = true;
            dgvLichSu.SuspendLayout();
            try
            {
                dgvLichSu.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsLichSu.Rows)
                {
                    if (!Khop(r, b)) continue;

                    string loai = Chuoi(r, "LOAI");
                    string tt = Chuoi(r, "TRANGTHAI");

                    int i = dgvLichSu.Rows.Add(
                        ThoiDiem(r),
                        LichSuXuLyBUS.TenLoai(loai),
                        Chuoi(r, "TENDONVI"),
                        Chuoi(r, "TIEUDE"),
                        LichSuXuLyBUS.TenTrangThai(loai, tt));

                    DataGridViewRow hang = dgvLichSu.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].Style.ForeColor = MauLoai(loai);
                    hang.Cells[2].ToolTipText = Chuoi(r, "TENDONVI");
                    hang.Cells[3].ToolTipText = Chuoi(r, "TIEUDE") + "\n" + Chuoi(r, "NOIDUNG");
                    hang.Cells[4].Style.ForeColor = MauTrangThai(loai, tt);

                    if (giuKhoa != null && Khoa(r) == giuKhoa) hangGiu = i;
                    soHien++;
                }

                dgvLichSu.ClearSelection();
                if (dgvLichSu.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvLichSu.Rows[idx].Selected = true;
                    dgvLichSu.CurrentCell = dgvLichSu.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvLichSu.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsLichSu.Rows.Count + " sự kiện";
            }
            finally
            {
                dgvLichSu.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT SỰ KIỆN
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
                lblChuaChon.Text = dsLichSu != null && dsLichSu.Rows.Count == 0
                    ? "Chưa có lịch sử xử lý nào. Các lần làm việc, báo giá, đơn hàng và nghiệm thu của khách hàng bạn phụ trách sẽ hiện ở đây."
                    : (dsLichSu != null && dgvLichSu.Rows.Count == 0 ? "Không có sự kiện nào khớp với bộ lọc." : TextChuaChon);
                btnXemKhach.Enabled = false;
                return;
            }

            pnlChiTiet.AutoScrollPosition = Point.Empty;

            string loai = Chuoi(r, "LOAI");
            string tt = Chuoi(r, "TRANGTHAI");

            lblLoai.Text = LichSuXuLyBUS.TenLoai(loai).ToUpperInvariant();
            lblLoai.ForeColor = MauLoai(loai);
            lblTieuDeCT.Text = HoacGach(Chuoi(r, "TIEUDE"));

            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = HoacGach(Chuoi(r, "TENDONVI")) + (maKh.Length > 0 ? "  (" + maKh + ")" : string.Empty);
            lblThoiDiem.Text = ThoiDiem(r);
            lblNguoiXuLy.Text = HoacGach(Chuoi(r, "TEN_NV"));

            bool laHoatDong = loai == LichSuXuLyBUS.HoatDong;
            lblNhanHinhThuc.Visible = lblHinhThuc.Visible = laHoatDong;
            lblNhanThamDu.Visible = lblThamDu.Visible = laHoatDong;
            if (laHoatDong)
            {
                lblHinhThuc.Text = HoacGach(LichSuXuLyBUS.TenHinhThuc(Chuoi(r, "PHANLOAI")));
                lblThamDu.Text = HoacGach(Chuoi(r, "THAMGIA"));
            }

            bool coGiaTri = r["GIATRI"] != DBNull.Value;
            lblNhanGiaTri.Visible = lblGiaTri.Visible = coGiaTri;
            if (coGiaTri) lblGiaTri.Text = Tien(Dec(r, "GIATRI"));

            lblTrangThai.Text = LichSuXuLyBUS.TenTrangThai(loai, tt);
            lblTrangThai.ForeColor = MauTrangThai(loai, tt);

            lblNhanNoiDung.Text = laHoatDong ? "Nội dung làm việc" : "Nội dung";
            txtNoiDung.Text = Chuoi(r, "NOIDUNG");
            lblNhanKetQua.Text = NhanKetQua(loai);
            txtKetQua.Text = Chuoi(r, "KETQUA");

            lblTongHop.Text = TongHopKhachHang(Convert.ToInt32(r["MAKH"]));

            // Chọn lọc riêng khách hàng chỉ có ý nghĩa khi danh sách đang hiện nhiều khách hàng
            MucKhach m = cboKhachHang.SelectedItem as MucKhach;
            btnXemKhach.Enabled = m == null || !m.Ma.HasValue;
        }

        private static string NhanKetQua(string loai)
        {
            switch (loai)
            {
                case LichSuXuLyBUS.HoatDong: return "Kết quả";
                case LichSuXuLyBUS.BaoGia: return "Phản hồi của khách hàng / lý do duyệt";
                case LichSuXuLyBUS.DonHang: return "Ghi chú";
                case LichSuXuLyBUS.NghiemThu: return "Kết quả nghiệm thu / lý do chưa chấp nhận";
                default: return "Kết quả";
            }
        }

        /// <summary>Tóm tắt toàn bộ quá trình làm việc với một khách hàng, tính từ các sự kiện đã tải.</summary>
        private string TongHopKhachHang(int maKH)
        {
            int lam = 0, lamXong = 0, lichSapToi = 0, bg = 0, bgChapNhan = 0, bgDangCho = 0, dh = 0, dhHoanThanh = 0, nt = 0;
            DateTime? gan = null;
            DateTime bayGio = DateTime.Now;

            foreach (DataRow r in dsLichSu.Select("MAKH = " + maKH))
            {
                string loai = Chuoi(r, "LOAI");
                string tt = Chuoi(r, "TRANGTHAI");
                DateTime td = Convert.ToDateTime(r["THOIDIEM"]);

                // Mốc "gần nhất" chỉ tính các sự kiện đã xảy ra, không tính lịch hẹn sắp tới
                bool daXayRa = !(loai == LichSuXuLyBUS.HoatDong && tt == "LEN_LICH" && td > bayGio);
                if (daXayRa && (!gan.HasValue || td > gan.Value)) gan = td;

                switch (loai)
                {
                    case LichSuXuLyBUS.HoatDong:
                        lam++;
                        if (tt == "HOAN_THANH") lamXong++;
                        else if (tt == "LEN_LICH" && td > bayGio) lichSapToi++;
                        break;
                    case LichSuXuLyBUS.BaoGia:
                        bg++;
                        if (tt == "CHAP_NHAN") bgChapNhan++;
                        else if (tt == "CHO_DUYET" || tt == "DA_DUYET" || tt == "DA_GUI") bgDangCho++;
                        break;
                    case LichSuXuLyBUS.DonHang:
                        dh++;
                        if (tt == "HOAN_THANH") dhHoanThanh++;
                        break;
                    case LichSuXuLyBUS.NghiemThu:
                        nt++;
                        break;
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("Làm việc: " + lam + " lần (" + lamXong + " hoàn thành");
            if (lichSapToi > 0) sb.Append(", " + lichSapToi + " lịch hẹn sắp tới");
            sb.AppendLine(")");
            sb.Append("Báo giá: " + bg + " (" + bgChapNhan + " được chấp nhận");
            if (bgDangCho > 0) sb.Append(", " + bgDangCho + " đang chờ xử lý");
            sb.AppendLine(")");
            sb.AppendLine("Đơn hàng: " + dh + " (" + dhHoanThanh + " hoàn thành)  ·  Nghiệm thu: " + nt + " lần");
            sb.Append("Lần xử lý gần nhất: " + (gan.HasValue ? gan.Value.ToString("dd/MM/yyyy") : "—"));
            return sb.ToString();
        }

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI & TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvLichSu.SelectedRows.Count == 0) return null;
            return dgvLichSu.SelectedRows[0].Tag as DataRow;
        }

        private string LayKhoaDangChon()
        {
            DataRow r = LayDongDangChon();
            return r == null ? null : Khoa(r);
        }

        /// <summary>Khóa của sự kiện: loại và mã (mã chỉ duy nhất trong từng loại).</summary>
        private static string Khoa(DataRow r)
        {
            return Chuoi(r, "LOAI") + "|" + Convert.ToString(r["MA"], CultureInfo.InvariantCulture);
        }

        private static Color MauLoai(string loai)
        {
            switch (loai)
            {
                case LichSuXuLyBUS.HoatDong: return Indigo;
                case LichSuXuLyBUS.BaoGia: return Violet;
                case LichSuXuLyBUS.DonHang: return Teal;
                case LichSuXuLyBUS.NghiemThu: return EmeraldDam;
                default: return Ink;
            }
        }

        private static Color MauTrangThai(string loai, string tt)
        {
            switch (tt)
            {
                case "HUY":
                case "TU_CHOI":
                case "HET_HAN":
                    return RoseDam;
                case "HOAN_THANH":
                case "CHAP_NHAN":
                case "DAT":
                    return EmeraldDam;
                case "CHUA_CHAP_NHAN":
                case "CHO_DUYET":
                case "LEN_LICH":
                    return AmberDam;
                default:
                    return Ink;
            }
        }

        private static string ThoiDiem(DataRow r)
        {
            if (r["THOIDIEM"] == DBNull.Value) return "—";
            return Convert.ToDateTime(r["THOIDIEM"]).ToString("dd/MM/yyyy HH:mm");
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
