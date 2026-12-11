using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// frmDuyetHopDong: Quản lý kinh doanh duyệt hoặc từ chối hợp đồng do kế toán soạn và gửi duyệt.
    ///   Duyệt   : hợp đồng sang trạng thái Đã duyệt (kế toán ghi nhận ký kết ở trang Hợp đồng bán).
    ///   Từ chối : bắt buộc nhập lý do; hợp đồng trả về Nháp để kế toán sửa và gửi duyệt lại.
    /// Chỉ vai trò Quản lý kinh doanh dùng được trang này. Quy tắc nghiệp vụ do DuyetHopDongBUS quyết định.
    ///
    /// Giao diện nằm trong frmDuyetHopDong.Designer.cs (mở frmDuyetHopDong.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc nhóm trạng thái / loại hợp đồng, số kết quả
    ///   dgvHopDong | pnlChiTiet (thông tin hợp đồng, ô ý kiến, nút Duyệt / Từ chối / Mở tệp hợp đồng)
    /// </summary>
    public partial class FrmDuyetHopDong : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);

        private const string TextChuaChon = "Chọn một hợp đồng trong danh sách để xem chi tiết và xử lý.";

        private readonly DuyetHopDongBUS bus = new DuyetHopDongBUS();

        private DataTable dsHopDong;        // hợp đồng chờ duyệt + hợp đồng đã có quyết định duyệt / từ chối
        private bool dangTai;               // đang tải danh sách
        private bool dangNap;               // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng
        private int maHdDangHienThi = -1;   // hợp đồng đang hiện ở khung chi tiết (đổi hợp đồng thì xóa ô ý kiến)

        public FrmDuyetHopDong()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmDuyetHopDong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;      // mặc định: Chờ duyệt
            cboLoaiLoc.SelectedIndex = 0;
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
            if (dangNap || dsHopDong == null) return;
            ApDungBoLoc(LayMaHdDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsHopDong == null) return;
            ApDungBoLoc(LayMaHdDangChon());
        }

        private void dgvHopDong_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != DuyetHopDongBUS.ChoDuyet) return;

            string hoi = "Duyệt hợp đồng " + Chuoi(r, "SOHOPDONG") + " của " + Chuoi(r, "TEN_KH") + "?\n\n"
                         + "Giá trị: " + TienDong(r["GIATRI"]);
            if (MessageBox.Show(hoi, "Xác nhận duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            XuLy(r, true);
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != DuyetHopDongBUS.ChoDuyet) return;

            if (txtYKien.Text.Trim().Length == 0)
            {
                MessageBox.Show("Hãy nhập lý do từ chối vào ô “Ý kiến của bạn” để kế toán biết cần sửa gì.",
                    "Thiếu lý do", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYKien.Focus();
                return;
            }

            string hoi = "Từ chối hợp đồng " + Chuoi(r, "SOHOPDONG") + "?\n\n"
                         + "Hợp đồng sẽ trả về cho kế toán soạn lại kèm lý do bạn đã nhập.";
            if (MessageBox.Show(hoi, "Xác nhận từ chối", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            XuLy(r, false);
        }

        private void btnMoTep_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string duongDan = Chuoi(r, "DUONGDANTEP");
            if (duongDan.Length == 0) return;

            try
            {
                if (!File.Exists(duongDan))
                {
                    MessageBox.Show("Không tìm thấy tệp hợp đồng tại:\n" + duongDan, "Không mở được tệp",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Process.Start(duongDan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được tệp hợp đồng: " + Ngan(ex), "Không mở được tệp",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Gọi BUS duyệt / từ chối; thành công thì tải lại danh sách (hợp đồng đã xử lý rời khỏi mục Chờ duyệt).</summary>
        private void XuLy(DataRow r, bool duyet)
        {
            int maHd = Convert.ToInt32(r["MAHD"]);
            SetBan(true);
            string loi;
            try
            {
                loi = duyet ? bus.Duyet(maHd, txtYKien.Text) : bus.TuChoi(maHd, txtYKien.Text);
            }
            finally
            {
                SetBan(false);
            }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            maHdDangHienThi = -1;       // xóa ô ý kiến cho hợp đồng kế tiếp
            TaiDuLieu(null);
        }

        private void SetBan(bool ban)
        {
            Cursor = ban ? Cursors.WaitCursor : Cursors.Default;
            btnDuyet.Enabled = !ban && btnDuyet.Enabled;
            btnTuChoi.Enabled = !ban && btnTuChoi.Enabled;
            if (!ban) CapNhatNut();
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Quản lý kinh doanh. Vai trò khác thì khóa toàn bộ trang; trả về false nếu không được phép.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaQuanLyKinhDoanh) return true;

            pnlNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            btnLamMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuMaHd)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaHd;
            if (!giu.HasValue) giu = LayMaHdDangChon();

            try
            {
                DataTable dt = await Task.Run(() => bus.LayDanhSach());
                if (IsDisposed) return;

                dsHopDong = dt;
                ApDungBoLoc(giu);

                int soChoDuyet = 0;
                foreach (DataRow r in dsHopDong.Rows)
                {
                    if (Chuoi(r, "TRANGTHAI") == DuyetHopDongBUS.ChoDuyet) soChoDuyet++;
                }
                lblPhuDe.ForeColor = soChoDuyet > 0 ? Amber : Slate;
                lblPhuDe.Text = soChoDuyet + " hợp đồng chờ duyệt  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmDuyetHopDong] " + ex);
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

        // Nhóm trạng thái để lọc (cboTrangThaiLoc): 0 Chờ duyệt, 1 Đã duyệt, 2 Đã từ chối, 3 Tất cả
        private const int NhomChoDuyet = 0, NhomDaDuyet = 1, NhomDaTuChoi = 2;

        /// <summary>
        /// Nhóm của một hợp đồng trong danh sách: CHO_DUYET là chờ duyệt; NHAP (đã từng có quyết định) là bị từ chối;
        /// còn lại (đã duyệt và các bước sau) là đã duyệt.
        /// </summary>
        private static int NhomCua(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            if (tt == DuyetHopDongBUS.ChoDuyet) return NhomChoDuyet;
            if (tt == DuyetHopDongBUS.Nhap) return NhomDaTuChoi;
            return NhomDaDuyet;
        }

        private void ApDungBoLoc(int? giuMaHd)
        {
            if (dsHopDong == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;      // 3 hoặc -1 = tất cả
            string loai = cboLoaiLoc.SelectedIndex == 1 ? "MOI"
                        : (cboLoaiLoc.SelectedIndex == 2 ? "GIA_HAN" : (cboLoaiLoc.SelectedIndex == 3 ? "PHU_LUC" : null));

            dangNap = true;
            dgvHopDong.SuspendLayout();
            try
            {
                dgvHopDong.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsHopDong.Rows)
                {
                    if (nhom >= 0 && nhom <= NhomDaTuChoi && NhomCua(r) != nhom) continue;
                    if (loai != null && Chuoi(r, "LOAIHOPDONG") != loai) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    int i = dgvHopDong.Rows.Add(
                        Chuoi(r, "SOHOPDONG"),
                        Chuoi(r, "TEN_KH"),
                        TenLoai(Chuoi(r, "LOAIHOPDONG")),
                        Convert.ToDecimal(r["GIATRI"]).ToString("N0"),
                        Chuoi(r, "TEN_NV_SOAN"),
                        TenTrangThai(r));

                    DataGridViewRow hang = dgvHopDong.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENHOPDONG");
                    hang.Cells[1].ToolTipText = Chuoi(r, "TEN_KH");
                    hang.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[5].Style.ForeColor = MauTrangThai(r);

                    if (giuMaHd.HasValue && Convert.ToInt32(r["MAHD"]) == giuMaHd.Value) hangGiu = i;
                    soHien++;
                }

                dgvHopDong.ClearSelection();
                if (dgvHopDong.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvHopDong.Rows[idx].Selected = true;
                    dgvHopDong.CurrentCell = dgvHopDong.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvHopDong.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsHopDong.Rows.Count + " hợp đồng";
            }
            finally
            {
                dgvHopDong.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "SOHOPDONG", "TENHOPDONG", "TEN_KH", "MAKHNOIBO", "TEN_NV_SOAN" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT HỢP ĐỒNG
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsHopDong != null && dsHopDong.Rows.Count == 0
                    ? "Chưa có hợp đồng nào cần xử lý. Hợp đồng kế toán gửi duyệt sẽ hiện ở đây."
                    : (dsHopDong != null && cboTrangThaiLoc.SelectedIndex == NhomChoDuyet && string.IsNullOrEmpty(txtTimKiem.Text)
                        ? "Không có hợp đồng nào đang chờ duyệt."
                        : TextChuaChon);
                maHdDangHienThi = -1;
                return;
            }

            string tt = Chuoi(r, "TRANGTHAI");
            int maHd = Convert.ToInt32(r["MAHD"]);

            lblTenHopDong.Text = Chuoi(r, "TENHOPDONG");
            lblTrangThai.Text = Chuoi(r, "SOHOPDONG") + "  ·  " + TenTrangThai(r);
            lblTrangThai.ForeColor = MauTrangThai(r);

            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = Ghep(" – ", maKh, Chuoi(r, "TEN_KH"));
            string soGoc = Chuoi(r, "SO_HD_GOC");
            lblLoai.Text = TenLoai(Chuoi(r, "LOAIHOPDONG")) + (soGoc.Length > 0 ? " (của " + soGoc + ")" : string.Empty);
            lblGiaTri.Text = TienDong(r["GIATRI"]);
            lblHieuLuc.Text = NgayGon(r["NGAYHIEULUC"]) + "  →  "
                              + (r["NGAYHETHAN"] == DBNull.Value ? "không thời hạn" : NgayGon(r["NGAYHETHAN"]));
            lblNguoiSoan.Text = Ghep("  ·  ", Chuoi(r, "TEN_NV_SOAN"),
                r["NGAYTAO"] == DBNull.Value ? string.Empty : "soạn " + Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy"));
            lblCanCu.Text = HoacGach(Ghep("  ·  ",
                Chuoi(r, "SOBG").Length > 0 ? "Báo giá " + Chuoi(r, "SOBG") : string.Empty,
                soGoc.Length > 0 ? "HĐ gốc " + soGoc : string.Empty));

            txtDieuKhoan.Text = Chuoi(r, "DIEUKHOANTHANHTOAN");
            string canCu = Chuoi(r, "CANCUKYKET");
            string ghiChu = Chuoi(r, "GHICHU");
            txtCanCuKy.Text = ghiChu.Length == 0 ? canCu : (canCu.Length == 0 ? "Ghi chú: " + ghiChu : canCu + Environment.NewLine + "Ghi chú: " + ghiChu);

            lblKetQuaDuyet.Text = MoTaQuyetDinhTruoc(r);

            // Ô ý kiến: xóa khi chuyển sang hợp đồng khác; chỉ nhập được khi hợp đồng đang chờ duyệt
            bool choDuyet = tt == DuyetHopDongBUS.ChoDuyet;
            if (maHd != maHdDangHienThi)
            {
                txtYKien.Text = string.Empty;
                maHdDangHienThi = maHd;
            }
            if (!choDuyet) txtYKien.Text = string.Empty;
            txtYKien.Enabled = choDuyet;
            lblNhanYKien.Text = choDuyet ? "Ý kiến của bạn (bắt buộc khi từ chối)" : "Hợp đồng không còn chờ duyệt";

            btnMoTep.Enabled = Chuoi(r, "DUONGDANTEP").Length > 0;
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            bool choDuyet = r != null && Chuoi(r, "TRANGTHAI") == DuyetHopDongBUS.ChoDuyet;
            btnDuyet.Enabled = choDuyet;
            btnTuChoi.Enabled = choDuyet;
        }

        /// <summary>Quyết định gần nhất về hợp đồng (người duyệt, thời điểm, ý kiến); rỗng nếu chưa có.</summary>
        private static string MoTaQuyetDinhTruoc(DataRow r)
        {
            if (r["MANV_DUYET"] == DBNull.Value) return string.Empty;

            string tt = Chuoi(r, "TRANGTHAI");
            string ai = Chuoi(r, "TEN_NV_DUYET");
            string luc = r["NGAYDUYET"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["NGAYDUYET"]).ToString("dd/MM/yyyy HH:mm");
            string yKien = Chuoi(r, "YKIENDUYET");

            string dau;
            if (tt == DuyetHopDongBUS.Nhap) dau = "Đã từ chối";
            else if (tt == DuyetHopDongBUS.ChoDuyet) dau = "Lần xử lý trước";
            else dau = "Đã duyệt";

            string s = dau + (ai.Length > 0 ? " bởi " + ai : string.Empty) + (luc.Length > 0 ? " lúc " + luc : string.Empty);
            if (yKien.Length > 0) s += Environment.NewLine + (tt == DuyetHopDongBUS.Nhap ? "Lý do: " : "Ý kiến: ") + yKien;
            return s;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvHopDong.SelectedRows.Count == 0) return null;
            return dgvHopDong.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaHdDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MAHD"]);
        }

        private static string TenLoai(string ma)
        {
            switch (ma)
            {
                case "GIA_HAN": return "Gia hạn";
                case "PHU_LUC": return "Phụ lục";
                default: return "Hợp đồng mới";
            }
        }

        private static string TenTrangThai(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            switch (tt)
            {
                case "NHAP": return "Đã từ chối";           // chỉ hiện trong danh sách khi từng có quyết định duyệt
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

        private static Color MauTrangThai(DataRow r)
        {
            switch (Chuoi(r, "TRANGTHAI"))
            {
                case "CHO_DUYET": return Amber;
                case "NHAP": return RoseDam;
                case "DA_DUYET":
                case "DA_KY":
                case "DANG_THUC_HIEN": return EmeraldDam;
                default: return Slate;                       // Hết hạn, Thanh lý, Hủy
            }
        }

        private static string TienDong(object v)
        {
            return v == null || v == DBNull.Value ? "—" : Convert.ToDecimal(v).ToString("N0") + " đ";
        }

        private static string NgayGon(object v)
        {
            return v == null || v == DBNull.Value ? "—" : Convert.ToDateTime(v).ToString("dd/MM/yyyy");
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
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
