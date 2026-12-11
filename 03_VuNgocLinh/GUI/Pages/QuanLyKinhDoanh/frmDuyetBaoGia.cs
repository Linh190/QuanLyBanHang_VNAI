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
    /// frmDuyetBaoGia: Quản lý kinh doanh duyệt hoặc từ chối báo giá do nhân viên kinh doanh gửi duyệt.
    ///   Duyệt   : báo giá sang trạng thái Đã duyệt (nhân viên kinh doanh gửi khách ở trang Báo giá).
    ///             Báo giá có dòng giảm giá vượt hạn mức của gói giá bắt buộc ghi lý do chấp thuận.
    ///   Từ chối : bắt buộc nhập lý do; báo giá trả về Nháp để nhân viên chỉnh sửa và gửi duyệt lại.
    /// Chỉ vai trò Quản lý kinh doanh dùng được trang này. Quy tắc nghiệp vụ do DuyetBaoGiaBUS / DuyetBaoGiaDAL quyết định.
    ///
    /// Giao diện nằm trong frmDuyetBaoGia.Designer.cs (mở frmDuyetBaoGia.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc nhóm trạng thái / mức giảm, số kết quả
    ///   dgvBaoGia | pnlChiTiet (thông tin báo giá, lưới dòng sản phẩm dgvChiTiet, ô ý kiến, nút Duyệt / Từ chối)
    /// </summary>
    public partial class FrmDuyetBaoGia : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);

        private const string TextChuaChon = "Chọn một báo giá trong danh sách để xem chi tiết và xử lý.";

        private readonly DuyetBaoGiaBUS bus = new DuyetBaoGiaBUS();

        private DataTable dsBaoGia;         // báo giá chờ duyệt + báo giá đã có quyết định duyệt / từ chối
        private DataTable dsChiTiet;        // các dòng sản phẩm của những báo giá trên (lọc theo MABG khi hiển thị)
        private bool dangTai;               // đang tải danh sách
        private bool dangNap;               // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng
        private int maBgDangHienThi = -1;   // báo giá đang hiện ở khung chi tiết (đổi báo giá thì xóa ô ý kiến)

        public FrmDuyetBaoGia()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmDuyetBaoGia_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;      // mặc định: Chờ duyệt
            cboMucGiamLoc.SelectedIndex = 0;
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
            ApDungBoLoc(LayMaBgDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsBaoGia == null) return;
            ApDungBoLoc(LayMaBgDangChon());
        }

        private void dgvBaoGia_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != DuyetBaoGiaBUS.ChoDuyet) return;

            int soDongVuot = SoDongVuot(r);
            if (soDongVuot > 0 && txtYKien.Text.Trim().Length == 0)
            {
                MessageBox.Show("Báo giá có " + soDongVuot + " dòng giảm giá vượt hạn mức của gói giá.\n\n"
                                + "Hãy ghi lý do chấp thuận vào ô “Ý kiến của bạn” trước khi duyệt.",
                    "Thiếu lý do chấp thuận", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYKien.Focus();
                return;
            }

            string hoi = "Duyệt báo giá " + Chuoi(r, "SOBG") + " của " + Chuoi(r, "TEN_KH") + "?\n\n"
                         + "Tổng thanh toán: " + TienDong(r["TONGTHANHTOAN"]);
            if (soDongVuot > 0)
                hoi += "\n\nBáo giá có dòng giảm vượt hạn mức; lý do chấp thuận của bạn sẽ được ghi nhận.";
            if (MessageBox.Show(hoi, "Xác nhận duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            XuLy(r, true);
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != DuyetBaoGiaBUS.ChoDuyet) return;

            if (txtYKien.Text.Trim().Length == 0)
            {
                MessageBox.Show("Hãy nhập lý do từ chối vào ô “Ý kiến của bạn” để nhân viên kinh doanh biết cần sửa gì.",
                    "Thiếu lý do", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYKien.Focus();
                return;
            }

            string hoi = "Từ chối báo giá " + Chuoi(r, "SOBG") + "?\n\n"
                         + "Báo giá sẽ trả về nhân viên kinh doanh chỉnh sửa kèm lý do bạn đã nhập.";
            if (MessageBox.Show(hoi, "Xác nhận từ chối", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            XuLy(r, false);
        }

        /// <summary>Gọi BUS duyệt / từ chối; thành công thì tải lại danh sách (báo giá đã xử lý rời khỏi mục Chờ duyệt).</summary>
        private void XuLy(DataRow r, bool duyet)
        {
            int maBg = Convert.ToInt32(r["MABG"]);
            SetBan(true);
            string loi;
            try
            {
                loi = duyet ? bus.Duyet(maBg, txtYKien.Text) : bus.TuChoi(maBg, txtYKien.Text);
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

            maBgDangHienThi = -1;       // xóa ô ý kiến cho báo giá kế tiếp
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
        private async void TaiDuLieu(int? giuMaBg)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaBg;
            if (!giu.HasValue) giu = LayMaBgDangChon();

            try
            {
                DataTable dt = null;
                DataTable ct = null;
                await Task.Run(() =>
                {
                    dt = bus.LayDanhSach();
                    ct = bus.LayChiTiet();
                });
                if (IsDisposed) return;

                dsBaoGia = dt;
                dsChiTiet = ct;
                ApDungBoLoc(giu);

                int soChoDuyet = 0;
                foreach (DataRow r in dsBaoGia.Rows)
                {
                    if (Chuoi(r, "TRANGTHAI") == DuyetBaoGiaBUS.ChoDuyet) soChoDuyet++;
                }
                lblPhuDe.ForeColor = soChoDuyet > 0 ? Amber : Slate;
                lblPhuDe.Text = soChoDuyet + " báo giá chờ duyệt  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmDuyetBaoGia] " + ex);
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
        /// Nhóm của một báo giá trong danh sách: CHO_DUYET là chờ duyệt; NHAP (đã từng có quyết định) là bị từ chối;
        /// còn lại (đã duyệt và các bước sau: đã gửi khách, khách chấp nhận / từ chối, hết hạn) là đã duyệt.
        /// </summary>
        private static int NhomCua(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            if (tt == DuyetBaoGiaBUS.ChoDuyet) return NhomChoDuyet;
            if (tt == DuyetBaoGiaBUS.Nhap) return NhomDaTuChoi;
            return NhomDaDuyet;
        }

        private void ApDungBoLoc(int? giuMaBg)
        {
            if (dsBaoGia == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;       // 3 hoặc -1 = tất cả
            int mucGiam = cboMucGiamLoc.SelectedIndex;      // 0 hoặc -1 = tất cả, 1 = vượt hạn mức, 2 = trong hạn mức

            dangNap = true;
            dgvBaoGia.SuspendLayout();
            try
            {
                dgvBaoGia.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsBaoGia.Rows)
                {
                    if (nhom >= 0 && nhom <= NhomDaTuChoi && NhomCua(r) != nhom) continue;
                    int soVuot = SoDongVuot(r);
                    if (mucGiam == 1 && soVuot == 0) continue;
                    if (mucGiam == 2 && soVuot > 0) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    int i = dgvBaoGia.Rows.Add(
                        Chuoi(r, "SOBG"),
                        Chuoi(r, "TEN_KH"),
                        Convert.ToDecimal(r["TONGTHANHTOAN"]).ToString("N0"),
                        Phan(r["GIAM_TOI_DA"]),
                        Chuoi(r, "TEN_NV_LAP"),
                        TenTrangThai(r));

                    DataGridViewRow hang = dgvBaoGia.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENCOHOI");
                    hang.Cells[1].ToolTipText = Chuoi(r, "TEN_KH");
                    hang.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    if (soVuot > 0)
                    {
                        hang.Cells[3].Style.ForeColor = RoseDam;
                        hang.Cells[3].ToolTipText = soVuot + " dòng giảm vượt hạn mức gói giá";
                    }
                    hang.Cells[5].Style.ForeColor = MauTrangThai(r);

                    if (giuMaBg.HasValue && Convert.ToInt32(r["MABG"]) == giuMaBg.Value) hangGiu = i;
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

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "SOBG", "TENCOHOI", "TEN_KH", "MAKHNOIBO", "TEN_NV_LAP" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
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

            if (!co)
            {
                lblChuaChon.Text = dsBaoGia != null && dsBaoGia.Rows.Count == 0
                    ? "Chưa có báo giá nào cần xử lý. Báo giá nhân viên kinh doanh gửi duyệt sẽ hiện ở đây."
                    : (dsBaoGia != null && cboTrangThaiLoc.SelectedIndex == NhomChoDuyet && string.IsNullOrEmpty(txtTimKiem.Text)
                        ? "Không có báo giá nào đang chờ duyệt."
                        : TextChuaChon);
                maBgDangHienThi = -1;
                return;
            }

            string tt = Chuoi(r, "TRANGTHAI");
            int maBg = Convert.ToInt32(r["MABG"]);
            bool choDuyet = tt == DuyetBaoGiaBUS.ChoDuyet;
            int soVuot = SoDongVuot(r);

            lblTenCoHoi.Text = Chuoi(r, "TENCOHOI");
            lblTrangThai.Text = Chuoi(r, "SOBG") + "  ·  " + TenTrangThai(r);
            lblTrangThai.ForeColor = MauTrangThai(r);

            lblKhachHang.Text = Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH"));
            lblHieuLuc.Text = NgayGon(r["NGAYBAOGIA"]) + "  →  " + NgayGon(r["NGAYHETHAN"])
                              + (choDuyet && QuaHan(r) ? "  (đã quá hạn)" : string.Empty);
            lblHieuLuc.ForeColor = choDuyet && QuaHan(r) ? RoseDam : Color.FromArgb(15, 23, 42);
            lblNguoiLap.Text = Ghep("  ·  ", Chuoi(r, "TEN_NV_LAP"),
                r["NGAYTAO"] == DBNull.Value ? string.Empty : "lập " + Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy"));
            lblTongTien.Text = TienDong(r["TONGTHANHTOAN"]);

            NapChiTiet(maBg);

            lblTongHop.Text = "Trước giảm: " + TienDong(r["TONGTIENTRUOCGIAM"]) + "  ·  Giảm: " + TienDong(r["TIENGIAM"])
                              + Environment.NewLine + "Thuế: " + TienDong(r["TIENTHUE"]) + "  ·  Tổng: " + TienDong(r["TONGTHANHTOAN"]);

            if (soVuot > 0)
            {
                lblCanhBao.Text = choDuyet
                    ? "Có " + soVuot + " dòng giảm giá vượt hạn mức gói giá. Chỉ duyệt khi ghi lý do chấp thuận vào ô ý kiến."
                    : "Có " + soVuot + " dòng giảm giá vượt hạn mức gói giá.";
            }
            else
            {
                lblCanhBao.Text = string.Empty;
            }

            txtGhiChu.Text = Chuoi(r, "GHICHU");
            lblKetQuaDuyet.Text = MoTaQuyetDinhTruoc(r, soVuot);

            // Ô ý kiến: xóa khi chuyển sang báo giá khác; chỉ nhập được khi báo giá đang chờ duyệt
            if (maBg != maBgDangHienThi)
            {
                txtYKien.Text = string.Empty;
                maBgDangHienThi = maBg;
            }
            if (!choDuyet) txtYKien.Text = string.Empty;
            txtYKien.Enabled = choDuyet;
            lblNhanYKien.Text = choDuyet
                ? "Ý kiến của bạn (bắt buộc khi từ chối hoặc khi giảm vượt hạn mức)"
                : "Báo giá không còn chờ duyệt";

            CapNhatNut();
        }

        /// <summary>Đổ các dòng sản phẩm của báo giá vào lưới chi tiết; dòng giảm vượt hạn mức tô đỏ.</summary>
        private void NapChiTiet(int maBg)
        {
            dgvChiTiet.Rows.Clear();
            if (dsChiTiet == null) return;

            DataRow[] dong = dsChiTiet.Select("MABG = " + maBg);
            foreach (DataRow d in dong)
            {
                string ten = Chuoi(d, "TENSP");
                string goi = Chuoi(d, "TENGOI");
                string hienThi = goi.Length > 0 ? ten + " – " + goi : ten;
                string donVi = Chuoi(d, "DONVITINH");

                int i = dgvChiTiet.Rows.Add(
                    hienThi,
                    Convert.ToDecimal(d["SOLUONG"]).ToString("0.##"),
                    Convert.ToDecimal(d["DONGIA"]).ToString("N0"),
                    Phan(d["TYLEGIAM"]),
                    Phan(d["HANMUCGIAMGIA"]),
                    Convert.ToDecimal(d["THANHTIEN"]).ToString("N0"));

                DataGridViewRow hang = dgvChiTiet.Rows[i];
                hang.Cells[0].ToolTipText = Ghep(" · ", Chuoi(d, "MASPNOIBO"), hienThi, donVi.Length > 0 ? "ĐVT: " + donVi : string.Empty)
                                            + "  ·  Thuế suất " + Phan(d["THUESUAT"]);
                for (int c = 1; c <= 5; c++) hang.Cells[c].Style.Alignment = DataGridViewContentAlignment.MiddleRight;

                if (d["HANMUCGIAMGIA"] != DBNull.Value
                    && Convert.ToDecimal(d["TYLEGIAM"]) > Convert.ToDecimal(d["HANMUCGIAMGIA"]))
                {
                    hang.Cells[3].Style.ForeColor = RoseDam;
                    hang.Cells[3].Style.Font = new Font(dgvChiTiet.Font, FontStyle.Bold);
                    hang.Cells[4].Style.ForeColor = RoseDam;
                }
            }
            dgvChiTiet.ClearSelection();
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            bool choDuyet = r != null && Chuoi(r, "TRANGTHAI") == DuyetBaoGiaBUS.ChoDuyet;
            btnDuyet.Enabled = choDuyet;
            btnTuChoi.Enabled = choDuyet;
        }

        /// <summary>Quyết định gần nhất về báo giá (người duyệt, thời điểm, ý kiến); rỗng nếu chưa có.</summary>
        private static string MoTaQuyetDinhTruoc(DataRow r, int soDongVuot)
        {
            if (r["MANV_DUYET"] == DBNull.Value) return string.Empty;

            string tt = Chuoi(r, "TRANGTHAI");
            string ai = Chuoi(r, "TEN_NV_DUYET");
            string luc = r["NGAYDUYET"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["NGAYDUYET"]).ToString("dd/MM/yyyy HH:mm");
            string yKien = Chuoi(r, "LYDODUYET");

            string dau;
            if (tt == DuyetBaoGiaBUS.Nhap) dau = "Đã từ chối";
            else if (tt == DuyetBaoGiaBUS.ChoDuyet) dau = "Lần xử lý trước";
            else dau = "Đã duyệt";

            string s = dau + (ai.Length > 0 ? " bởi " + ai : string.Empty) + (luc.Length > 0 ? " lúc " + luc : string.Empty);
            if (yKien.Length > 0)
            {
                string nhan = tt == DuyetBaoGiaBUS.Nhap ? "Lý do: " : (soDongVuot > 0 ? "Lý do chấp thuận: " : "Ý kiến: ");
                s += Environment.NewLine + nhan + yKien;
            }
            return s;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvBaoGia.SelectedRows.Count == 0) return null;
            return dgvBaoGia.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaBgDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MABG"]);
        }

        /// <summary>Số dòng giảm giá vượt hạn mức gói giá của báo giá (0 nếu không có).</summary>
        private static int SoDongVuot(DataRow r)
        {
            if (!r.Table.Columns.Contains("SO_DONG_VUOT")) return 0;
            object v = r["SO_DONG_VUOT"];
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        /// <summary>Báo giá đã quá ngày hết hạn (so với hôm nay).</summary>
        private static bool QuaHan(DataRow r)
        {
            return r["NGAYHETHAN"] != DBNull.Value && Convert.ToDateTime(r["NGAYHETHAN"]).Date < DateTime.Today;
        }

        private static string TenTrangThai(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            switch (tt)
            {
                case "NHAP": return "Đã từ chối";           // chỉ hiện trong danh sách khi từng có quyết định duyệt
                case "CHO_DUYET": return "Chờ duyệt";
                case "DA_DUYET": return "Đã duyệt";
                case "DA_GUI": return "Đã gửi khách";
                case "CHAP_NHAN": return "Khách chấp nhận";
                case "TU_CHOI": return "Khách từ chối";     // khách hàng từ chối báo giá (khác với quản lý từ chối = NHAP)
                case "HET_HAN": return "Hết hạn";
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
                case "DA_GUI":
                case "CHAP_NHAN": return EmeraldDam;
                default: return Slate;                       // Khách từ chối, Hết hạn
            }
        }

        /// <summary>Tỷ lệ phần trăm gọn (15% / 7,5%); "—" nếu NULL.</summary>
        private static string Phan(object v)
        {
            return v == null || v == DBNull.Value ? "—" : Convert.ToDecimal(v).ToString("0.##") + "%";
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
