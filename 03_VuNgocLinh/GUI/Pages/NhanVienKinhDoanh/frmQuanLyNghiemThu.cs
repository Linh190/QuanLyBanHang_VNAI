using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.NhanVienKinhDoanh
{
    /// <summary>
    /// frmQuanLyNghiemThu (chỉ Nhân viên kinh doanh): ghi nhận bàn giao, nghiệm thu kèm biên bản đã ký
    /// và xem lại các lần nghiệm thu của đơn hàng do chính mình lập (FR41, UC79, UC80, UC83).
    /// Quyền và phạm vi dữ liệu do QuanLyNghiemThuBUS quyết định; form chỉ hiển thị và gọi nghiệp vụ.
    /// Luồng: đơn hàng đang triển khai + hợp đồng có hiệu lực → ghi nhận biên bản.
    ///   Kết quả Đạt: đơn hàng chuyển sang Hoàn thành (Kế toán thu khoản thanh toán theo đợt nghiệm thu).
    ///   Kết quả Chưa chấp nhận: ghi lý do, đơn hàng giữ trạng thái Đang triển khai, được ghi nhận lần tiếp theo.
    /// Mỗi lần ghi nhận là một biên bản riêng; không có chức năng sửa hoặc xóa để giữ lịch sử.
    ///
    /// Giao diện nằm trong frmQuanLyNghiemThu.Designer.cs:
    ///   pnlTieuDe : tiêu đề, dòng tổng hợp, nút Ghi nhận nghiệm thu / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc kết quả / tình trạng đơn hàng, số kết quả
    ///   dgvNghiemThu | khungChiTiet (chi tiết biên bản, các lần ghi nhận của đơn hàng, nút thao tác)
    /// Hộp thoại: FrmGhiNhanNghiemThu (chọn đơn hàng, ngày, kết quả, nội dung, tệp biên bản).
    /// </summary>
    public partial class FrmQuanLyNghiemThu : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string TextChuaChon = "Chọn một biên bản trong danh sách để xem chi tiết.";
        private const string TextGhiNhan = "+  Ghi nhận nghiệm thu";

        private readonly QuanLyNghiemThuBUS bus = new QuanLyNghiemThuBUS();

        private DataTable dsNghiemThu;   // mọi biên bản của đơn hàng do nhân viên đang đăng nhập lập
        private DataTable dsCan;         // đơn hàng còn ghi nhận nghiệm thu được
        private Dictionary<int, string> chiMuc = new Dictionary<int, string>();   // MANT -> chuỗi tìm kiếm (đã bỏ dấu)
        private bool dangTai;            // đang tải danh sách
        private bool dangNap;            // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Các điều kiện lọc đang chọn trên thanh lọc.</summary>
        private sealed class BoLoc
        {
            public string TuKhoa;        // đã bỏ dấu, chữ thường
            public string KetQua;        // null = tất cả
            public string TrangThaiDon;  // null = tất cả
        }

        public FrmQuanLyNghiemThu()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyNghiemThu_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboKetQuaLoc.SelectedIndex = 0;
            cboDonHangLoc.SelectedIndex = 0;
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
            if (dangNap || dsNghiemThu == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsNghiemThu == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void dgvNghiemThu_SelectionChanged(object sender, EventArgs e)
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
            btnGhiNhan.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Nhân viên kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════

        /// <summary>Tải lại danh sách và chọn lại biên bản giuMaNT (mặc định: biên bản đang chọn).</summary>
        private async void TaiDuLieu(int? giuMaNT)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaNT.HasValue ? giuMaNT : LayMaDangChon();

            try
            {
                DataTable ds = null;
                DataTable can = null;
                await Task.Run(() =>
                {
                    ds = bus.LayDanhSach();
                    can = bus.LayDonHangCanNghiemThu();
                });
                if (IsDisposed) return;

                dsNghiemThu = ds;
                dsCan = can;
                DungChiMuc();
                ApDungBoLoc(giu);
                CapNhatDongTongHop();
                btnGhiNhan.Text = can.Rows.Count > 0 ? TextGhiNhan + " (" + can.Rows.Count + ")" : TextGhiNhan;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyNghiemThu] " + ex);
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
            int dat = 0, chua = 0;
            foreach (DataRow r in dsNghiemThu.Rows)
            {
                if (Chuoi(r, "KETQUA") == QuanLyNghiemThuBUS.Dat) dat++;
                else chua++;
            }

            string s = "Bạn có " + dsNghiemThu.Rows.Count + " biên bản  ·  " + dat + " đạt  ·  " + chua + " chưa chấp nhận";
            if (dsCan.Rows.Count > 0) s += "  ·  " + dsCan.Rows.Count + " đơn hàng đang chờ ghi nhận nghiệm thu";
            s += "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");

            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = s;
        }

        /// <summary>Dựng chuỗi tìm kiếm cho từng biên bản: số đơn hàng, khách hàng, hợp đồng, nội dung, lý do và tên tệp.</summary>
        private void DungChiMuc()
        {
            Dictionary<int, string> kq = new Dictionary<int, string>();
            foreach (DataRow r in dsNghiemThu.Rows)
            {
                string tep = Chuoi(r, "DUONGDANTEP");
                string tenTep = tep.Length > 0 ? Path.GetFileName(tep.Replace('/', '\\')) : string.Empty;

                kq[Convert.ToInt32(r["MANT"])] = Bo(
                    Chuoi(r, "SODH") + " " + Chuoi(r, "TENDONVI") + " " + Chuoi(r, "MAKHNOIBO") + " " + Chuoi(r, "SOHOPDONG") + " " +
                    Chuoi(r, "TENCOHOI") + " " + Chuoi(r, "NOIDUNG") + " " + Chuoi(r, "LYDOCHUACHAPNHAN") + " " + tenTep);
            }
            chiMuc = kq;
        }

        private BoLoc LayBoLoc()
        {
            BoLoc b = new BoLoc();
            b.TuKhoa = Bo(txtTimKiem.Text.Trim());

            // Thứ tự khớp với cboKetQuaLoc: Tất cả kết quả | Đạt | Chưa chấp nhận
            switch (cboKetQuaLoc.SelectedIndex)
            {
                case 1: b.KetQua = QuanLyNghiemThuBUS.Dat; break;
                case 2: b.KetQua = QuanLyNghiemThuBUS.ChuaChapNhan; break;
                default: b.KetQua = null; break;
            }

            // Thứ tự khớp với cboDonHangLoc: Tất cả | Đang triển khai | Đã hoàn thành
            switch (cboDonHangLoc.SelectedIndex)
            {
                case 1: b.TrangThaiDon = QuanLyDonHangBUS.DangTrienKhai; break;
                case 2: b.TrangThaiDon = QuanLyDonHangBUS.HoanThanh; break;
                default: b.TrangThaiDon = null; break;
            }
            return b;
        }

        private bool Khop(DataRow r, BoLoc b)
        {
            if (b.KetQua != null && Chuoi(r, "KETQUA") != b.KetQua) return false;
            if (b.TrangThaiDon != null && Chuoi(r, "TT_DONHANG") != b.TrangThaiDon) return false;
            if (b.TuKhoa.Length > 0)
            {
                string chuoi;
                if (!chiMuc.TryGetValue(Convert.ToInt32(r["MANT"]), out chuoi) || !chuoi.Contains(b.TuKhoa)) return false;
            }
            return true;
        }

        private void ApDungBoLoc(int? giuMaNT)
        {
            if (dsNghiemThu == null) return;

            BoLoc b = LayBoLoc();

            dangNap = true;
            dgvNghiemThu.SuspendLayout();
            try
            {
                dgvNghiemThu.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsNghiemThu.Rows)
                {
                    if (!Khop(r, b)) continue;

                    int i = dgvNghiemThu.Rows.Add(
                        Chuoi(r, "SODH"),
                        Chuoi(r, "TENDONVI"),
                        NgayHoacGach(r, "NGAYBANGIAO"),
                        NgayHoacGach(r, "NGAYNGHIEMTHU"),
                        QuanLyNghiemThuBUS.TenKetQua(Chuoi(r, "KETQUA")));

                    DataGridViewRow hang = dgvNghiemThu.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENDONVI") + "\n" + Chuoi(r, "TENCOHOI");
                    hang.Cells[4].Style.ForeColor = MauKetQua(Chuoi(r, "KETQUA"));

                    if (giuMaNT.HasValue && Convert.ToInt32(r["MANT"]) == giuMaNT.Value) hangGiu = i;
                    soHien++;
                }

                dgvNghiemThu.ClearSelection();
                if (dgvNghiemThu.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvNghiemThu.Rows[idx].Selected = true;
                    dgvNghiemThu.CurrentCell = dgvNghiemThu.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvNghiemThu.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsNghiemThu.Rows.Count + " biên bản";
            }
            finally
            {
                dgvNghiemThu.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT BIÊN BẢN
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
                lblChuaChon.Text = dsNghiemThu != null && dsNghiemThu.Rows.Count == 0
                    ? "Chưa có biên bản nghiệm thu nào. Chọn \"Ghi nhận nghiệm thu\" khi đơn hàng đang triển khai đã bàn giao cho nhà trường."
                    : TextChuaChon;
                btnMoTep.Enabled = false;
                btnGhiNhanTiep.Enabled = false;
                return;
            }

            pnlChiTiet.AutoScrollPosition = Point.Empty;

            string kq = Chuoi(r, "KETQUA");
            bool dat = kq == QuanLyNghiemThuBUS.Dat;
            int maDH = Convert.ToInt32(r["MADH"]);

            lblSoDH.Text = Chuoi(r, "SODH");
            lblKetQua.Text = QuanLyNghiemThuBUS.TenKetQua(kq);
            lblKetQua.ForeColor = MauKetQua(kq);
            CapNhatCanhBao(r, maDH);

            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = HoacGach(Chuoi(r, "TENDONVI")) + (maKh.Length > 0 ? "  (" + maKh + ")" : string.Empty);

            string ttHd = TenTrangThaiHopDong(Chuoi(r, "TT_HOPDONG"));
            lblHopDong.Text = HoacGach(Chuoi(r, "SOHOPDONG")) + (ttHd.Length > 0 ? "  ·  " + ttHd : string.Empty);

            lblDonHang.Text = Chuoi(r, "SODH") + "  ·  " + QuanLyDonHangBUS.TenTrangThai(Chuoi(r, "TT_DONHANG")) + "  ·  " + Tien(Dec(r, "TONGTIEN"));
            lblNgayBanGiao.Text = NgayHoacGach(r, "NGAYBANGIAO");
            lblNgayNghiemThu.Text = r["NGAYNGHIEMTHU"] == DBNull.Value ? "— (chưa nghiệm thu)" : NgayHoacGach(r, "NGAYNGHIEMTHU");
            lblNguoiGhi.Text = HoacGach(Chuoi(r, "TEN_NV"));
            lblNgayGhi.Text = r["NGAYTAO"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy HH:mm");

            string tep = Chuoi(r, "DUONGDANTEP");
            if (tep.Length == 0)
            {
                lblTep.Text = "Chưa có tệp";
                lblTep.ForeColor = Slate;
            }
            else
            {
                string ten = Path.GetFileName(tep.Replace('/', '\\'));
                bool tonTai = QuanLyNghiemThuBUS.TepTonTai(tep);
                lblTep.Text = ten + (tonTai ? string.Empty : "  (không tìm thấy trên máy này)");
                lblTep.ForeColor = tonTai ? Ink : AmberDam;
            }

            txtNoiDung.Text = Chuoi(r, "NOIDUNG");
            lblNhanLyDo.Visible = !dat;
            txtLyDo.Visible = !dat;
            txtLyDo.Text = Chuoi(r, "LYDOCHUACHAPNHAN");

            HienThiLichSu(maDH, Convert.ToInt32(r["MANT"]));

            btnMoTep.Enabled = tep.Length > 0;
            btnGhiNhanTiep.Enabled = CoTheGhiTiep(maDH);
        }

        /// <summary>Các lần ghi nhận của đơn hàng, theo thứ tự thời gian; lần đang xem được in đậm.</summary>
        private void HienThiLichSu(int maDH, int maNTDangXem)
        {
            dgvLichSu.Rows.Clear();
            int lan = 0;
            foreach (DataRow d in dsNghiemThu.Select("MADH = " + maDH, "MANT ASC"))
            {
                lan++;
                int i = dgvLichSu.Rows.Add(
                    lan.ToString(ViVN),
                    NgayHoacGach(d, "NGAYBANGIAO"),
                    NgayHoacGach(d, "NGAYNGHIEMTHU"),
                    QuanLyNghiemThuBUS.TenKetQua(Chuoi(d, "KETQUA")));

                DataGridViewRow hang = dgvLichSu.Rows[i];
                hang.Cells[3].Style.ForeColor = MauKetQua(Chuoi(d, "KETQUA"));
                if (Convert.ToInt32(d["MANT"]) == maNTDangXem)
                    hang.DefaultCellStyle.Font = new Font(dgvLichSu.Font, FontStyle.Bold);
            }
        }

        /// <summary>Một dòng nhắc việc / cảnh báo quan trọng nhất của biên bản đang chọn.</summary>
        private void CapNhatCanhBao(DataRow r, int maDH)
        {
            string kq = Chuoi(r, "KETQUA");
            string ttDon = Chuoi(r, "TT_DONHANG");
            string s;
            Color mau = Slate;

            if (kq == QuanLyNghiemThuBUS.Dat)
            {
                s = "Nghiệm thu đạt: đơn hàng đã hoàn thành. Kế toán thu khoản thanh toán theo đợt nghiệm thu và phát hành hóa đơn.";
                mau = EmeraldDam;
            }
            else if (CoTheGhiTiep(maDH))
            {
                s = "Nhà trường chưa chấp nhận: đơn hàng giữ trạng thái đang triển khai. Hãy ghi nhận lần nghiệm thu tiếp theo khi nhà trường chấp nhận.";
                mau = AmberDam;
            }
            else if (ttDon == QuanLyDonHangBUS.DangTrienKhai)
            {
                s = "Đơn hàng chưa được nghiệm thu đạt nhưng không ghi nhận thêm được: hợp đồng không còn hiệu lực. Hãy liên hệ Kế toán.";
                mau = RoseDam;
            }
            else
            {
                s = "Lần này nhà trường chưa chấp nhận; đơn hàng đã được nghiệm thu đạt ở lần ghi nhận sau.";
            }

            lblCanhBao.ForeColor = mau;
            lblCanhBao.Text = s;
        }

        // ════════════════════════════════════════════════════════════
        //  THAO TÁC
        // ════════════════════════════════════════════════════════════
        private void btnGhiNhan_Click(object sender, EventArgs e)
        {
            MoHopThoaiGhiNhan(0);
        }

        private void btnGhiNhanTiep_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            MoHopThoaiGhiNhan(Convert.ToInt32(r["MADH"]));
        }

        private void MoHopThoaiGhiNhan(int maDHChon)
        {
            using (FrmGhiNhanNghiemThu f = new FrmGhiNhanNghiemThu(maDHChon))
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(f.MaNTDaLuu);
            }
        }

        private void btnMoTep_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string loi = QuanLyNghiemThuBUS.MoTep(Chuoi(r, "DUONGDANTEP"));
            if (loi != null)
                MessageBox.Show(this, loi, "Biên bản nghiệm thu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI & TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvNghiemThu.SelectedRows.Count == 0) return null;
            return dgvNghiemThu.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MANT"]);
        }

        /// <summary>Đơn hàng còn nằm trong danh sách có thể ghi nhận nghiệm thu (đang triển khai, hợp đồng có hiệu lực, chưa đạt).</summary>
        private bool CoTheGhiTiep(int maDH)
        {
            return dsCan != null && dsCan.Select("MADH = " + maDH).Length > 0;
        }

        private static Color MauKetQua(string kq)
        {
            return kq == QuanLyNghiemThuBUS.Dat ? EmeraldDam : AmberDam;
        }

        private static string TenTrangThaiHopDong(string tt)
        {
            switch (tt)
            {
                case "NHAP": return "Nháp";
                case "CHO_DUYET": return "Chờ duyệt";
                case "DA_DUYET": return "Đã duyệt";
                case "DA_KY": return "Đã ký";
                case "DANG_THUC_HIEN": return "Đang thực hiện";
                case "HET_HAN": return "Hết hạn";
                case "THANH_LY": return "Đã thanh lý";
                case "HUY": return "Đã hủy";
                default: return tt;
            }
        }

        private static string NgayHoacGach(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return "—";
            return Convert.ToDateTime(r[cot]).ToString("dd/MM/yyyy");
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
