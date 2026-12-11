using System;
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
    /// frmQuanLyThanhLyHopDong: Kế toán cập nhật thanh lý, hủy hợp đồng và xem lại biên bản nghiệm thu, thanh lý (UC79, UC81 → UC83).
    ///   Thanh lý : popup FrmThanhLyHopDong (hợp đồng Đang thực hiện / Hết hạn): ngày thanh lý + tệp biên bản đã ký ngoài hệ thống;
    ///              còn công nợ chưa xử lý thì chỉ thanh lý khi kế toán tích xác nhận.
    ///   Hủy      : popup FrmHuyHopDong (hợp đồng chưa thanh lý / hết hạn): lý do bắt buộc, gỡ liên kết các đơn hàng của hợp đồng.
    ///   Xem lại  : mở biên bản thanh lý của hợp đồng; bấm đúp một dòng nghiệm thu để mở biên bản nghiệm thu của đơn hàng.
    /// Chỉ vai trò Kế toán dùng được trang này; quy tắc nghiệp vụ do QuanLyThanhLyHopDongBUS / DAL quyết định.
    ///
    /// Giao diện nằm trong frmQuanLyThanhLyHopDong.Designer.cs (mở frmQuanLyThanhLyHopDong.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tóm tắt, nút Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc nhóm trạng thái, số kết quả
    ///   dgvHopDong | khungChiTiet (thông tin, công nợ, đơn hàng, biên bản nghiệm thu; pnlNut: các nút thao tác theo trạng thái)
    /// </summary>
    public partial class FrmQuanLyThanhLyHopDong : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);
        private static readonly Color Muc = Color.FromArgb(15, 23, 42);

        private const string TextChuaChon = "Chọn một hợp đồng trong danh sách để xem chi tiết, thanh lý hoặc hủy.";

        private readonly QuanLyThanhLyHopDongBUS bus = new QuanLyThanhLyHopDongBUS();

        private DataTable dsHopDong;            // toàn bộ hợp đồng (mới tạo nhất trước)
        private bool dangTai;                   // đang tải danh sách
        private bool dangNap;                   // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng
        private bool dangNapChiTiet;            // đang đổ lưới đơn hàng / nghiệm thu của hợp đồng đang chọn

        private int maHdDaNap = -1;             // hợp đồng mà hai lưới phụ đang hiển thị (tránh truy vấn lại khi chỉ lọc)
        private DataTable dsDonHang;
        private DataTable dsNghiemThu;

        /// <summary>Kết quả tải nền danh sách hợp đồng.</summary>
        private sealed class KetQuaTai
        {
            public DataTable DanhSach;
        }

        public FrmQuanLyThanhLyHopDong()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyThanhLyHopDong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;      // mặc định: tất cả trạng thái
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

        private void cboTrangThaiLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsHopDong == null) return;
            ApDungBoLoc(LayMaHdDangChon());
        }

        private void dgvHopDong_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        /// <summary>Bấm đúp một dòng: hợp đồng thanh lý được thì mở hộp thoại thanh lý, đã thanh lý thì mở biên bản thanh lý.</summary>
        private void dgvHopDong_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRow r = LayDongDangChon();
            if (r == null) return;

            string tt = Chuoi(r, "TRANGTHAI");
            if (QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt)) btnThanhLy_Click(sender, EventArgs.Empty);
            else if (Chuoi(r, "DUONGDANTHANHLY").Length > 0) btnMoTepThanhLy_Click(sender, EventArgs.Empty);
        }

        private void dgvNghiemThu_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || dangNapChiTiet) return;
            CapNhatNut();
        }

        private void dgvNghiemThu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnMoTepNghiemThu_Click(sender, EventArgs.Empty);
        }

        private void btnThanhLy_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || !QuanLyThanhLyHopDongBUS.CoTheThanhLy(Chuoi(r, "TRANGTHAI"))) return;

            int maHd = Convert.ToInt32(r["MAHD"]);
            using (FrmThanhLyHopDong f = new FrmThanhLyHopDong(r))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
            }

            SauKhiLuu(maHd);
        }

        private void btnHuyHopDong_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || !QuanLyThanhLyHopDongBUS.CoTheHuy(Chuoi(r, "TRANGTHAI"))) return;

            int maHd = Convert.ToInt32(r["MAHD"]);
            string so = Chuoi(r, "SOHOPDONG");
            int soDonGo;
            using (FrmHuyHopDong f = new FrmHuyHopDong(r))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                soDonGo = f.SoDonDaGo;
            }

            SauKhiLuu(maHd);

            string tb = "Đã hủy hợp đồng " + so + ".";
            if (soDonGo > 0)
                tb += "\n\n" + soDonGo + " đơn hàng gắn với hợp đồng đã được gỡ liên kết, có thể lập hợp đồng khác từ các đơn hàng này.";
            MessageBox.Show(tb, "Đã hủy hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMoTepThanhLy_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            MoTep(Chuoi(r, "DUONGDANTHANHLY"));
        }

        private void btnMoTepNghiemThu_Click(object sender, EventArgs e)
        {
            DataRow nt = LayDongNghiemThuDangChon();
            if (nt == null) return;

            string duongDan = Chuoi(nt, "DUONGDANTEP");
            if (duongDan.Length == 0)
            {
                MessageBox.Show("Biên bản nghiệm thu này chưa có tệp đính kèm.", "Không mở được tệp",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MoTep(duongDan);
        }

        private static void MoTep(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan)) return;

            string loi = QuanLyThanhLyHopDongBUS.MoTep(duongDan);
            if (loi != null)
                MessageBox.Show(loi, "Không mở được tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Đã lưu ở popup: bỏ bộ lọc để chắc chắn thấy hợp đồng vừa xử lý, tải lại và chọn dòng đó.</summary>
        private void SauKhiLuu(int maHd)
        {
            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
            txtTimKiem.Text = string.Empty;
            dangNap = false;

            TaiDuLieu(maHd > 0 ? (int?)maHd : null);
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
            btnLamMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Kế toán.";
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
                KetQuaTai kq = await Task.Run(() =>
                {
                    KetQuaTai k = new KetQuaTai();
                    k.DanhSach = bus.LayDanhSach();
                    return k;
                });
                if (IsDisposed) return;

                dsHopDong = kq.DanhSach;
                maHdDaNap = -1;             // dữ liệu mới: nạp lại đơn hàng và nghiệm thu của hợp đồng đang chọn

                ApDungBoLoc(giu);
                CapNhatPhuDe();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyThanhLyHopDong] " + ex);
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

        /// <summary>Dòng tóm tắt dưới tiêu đề: số hợp đồng chờ thanh lý, số còn công nợ chưa xử lý và thời điểm cập nhật.</summary>
        private void CapNhatPhuDe()
        {
            int choThanhLy = 0, conNo = 0;
            foreach (DataRow r in dsHopDong.Rows)
            {
                if (!QuanLyThanhLyHopDongBUS.CoTheThanhLy(Chuoi(r, "TRANGTHAI"))) continue;
                choThanhLy++;
                if (CoCongNo(r)) conNo++;
            }

            StringBuilder sb = new StringBuilder();
            if (choThanhLy > 0)
            {
                sb.Append(choThanhLy).Append(" hợp đồng có thể thanh lý (đang thực hiện hoặc hết hạn)");
                if (conNo > 0) sb.Append("  ·  ").Append(conNo).Append(" còn công nợ chưa xử lý");
            }
            else
            {
                sb.Append("Không có hợp đồng nào đang chờ thanh lý");
            }
            sb.Append("  ·  cập nhật lúc ").Append(DateTime.Now.ToString("HH:mm:ss"));

            lblPhuDe.ForeColor = conNo > 0 ? Amber : Slate;
            lblPhuDe.Text = sb.ToString();
        }

        private void ApDungBoLoc(int? giuMaHd)
        {
            if (dsHopDong == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;      // 0 hoặc -1 = tất cả

            dangNap = true;
            dgvHopDong.SuspendLayout();
            try
            {
                dgvHopDong.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsHopDong.Rows)
                {
                    if (!KhopTrangThai(r, nhom)) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    string tt = Chuoi(r, "TRANGTHAI");
                    bool coSoLieuNo = CoSoLieuCongNo(tt);
                    decimal conPhaiThu = Dec(r, "CON_PHAI_THU");
                    decimal cho = Dec(r, "CHO_XAC_NHAN");
                    int soDon = (int)Dec(r, "SO_DON_HANG");
                    int soHoanThanh = (int)Dec(r, "SO_DON_HOAN_THANH");

                    int i = dgvHopDong.Rows.Add(
                        Chuoi(r, "SOHOPDONG"),
                        Chuoi(r, "TEN_KH"),
                        Dec(r, "GIATRI").ToString("N0"),
                        coSoLieuNo ? conPhaiThu.ToString("N0") : "—",
                        soDon == 0 ? "—" : soHoanThanh + " / " + soDon,
                        QuanLyThanhLyHopDongBUS.TenTrangThai(tt));

                    DataGridViewRow hang = dgvHopDong.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENHOPDONG");
                    hang.Cells[1].ToolTipText = Chuoi(r, "TEN_KH");
                    hang.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    hang.Cells[5].Style.ForeColor = MauTrangThai(tt);

                    if (coSoLieuNo && CoCongNo(r))
                    {
                        hang.Cells[3].Style.ForeColor = Amber;
                        if (cho > 0m)
                            hang.Cells[3].ToolTipText = "Có " + cho.ToString("N0") + " đ thanh toán đang chờ xác nhận";
                    }
                    if (soDon > soHoanThanh && QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt))
                        hang.Cells[4].Style.ForeColor = Amber;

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

        /// <summary>Nhóm lọc (cboTrangThaiLoc): 0 Tất cả, 1 Chờ thanh lý, 2 Còn công nợ chưa xử lý, 3 Đã thanh lý, 4 Đã hủy, 5 Chưa hiệu lực.</summary>
        private static bool KhopTrangThai(DataRow r, int nhom)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            switch (nhom)
            {
                case 1: return QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt);
                case 2: return QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt) && CoCongNo(r);
                case 3: return tt == QuanLyThanhLyHopDongBUS.TtThanhLy;
                case 4: return tt == QuanLyThanhLyHopDongBUS.TtHuy;
                case 5:
                    return tt == QuanLyThanhLyHopDongBUS.TtNhap || tt == QuanLyThanhLyHopDongBUS.TtChoDuyet
                        || tt == QuanLyThanhLyHopDongBUS.TtDaDuyet || tt == QuanLyThanhLyHopDongBUS.TtDaKy;
                default: return true;
            }
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "SOHOPDONG", "TENHOPDONG", "TEN_KH", "MAKHNOIBO" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        /// <summary>Còn công nợ chưa xử lý: còn phải thu khác 0 hoặc còn khoản thanh toán chờ xác nhận.</summary>
        private static bool CoCongNo(DataRow r)
        {
            return Dec(r, "CON_PHAI_THU") != 0m || Dec(r, "CHO_XAC_NHAN") > 0m;
        }

        /// <summary>Công nợ chỉ có nghĩa từ khi hợp đồng đã ký trở đi (và không bị hủy).</summary>
        private static bool CoSoLieuCongNo(string tt)
        {
            return tt == QuanLyThanhLyHopDongBUS.TtDaKy || tt == QuanLyThanhLyHopDongBUS.TtDangThucHien
                || tt == QuanLyThanhLyHopDongBUS.TtHetHan || tt == QuanLyThanhLyHopDongBUS.TtThanhLy;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT HỢP ĐỒNG
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            pnlNut.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsHopDong != null && dsHopDong.Rows.Count == 0
                    ? "Chưa có hợp đồng nào."
                    : TextChuaChon;
                return;
            }

            string tt = Chuoi(r, "TRANGTHAI");

            lblTenHopDong.Text = Chuoi(r, "TENHOPDONG");
            lblTrangThai.Text = Chuoi(r, "SOHOPDONG") + "  ·  " + QuanLyThanhLyHopDongBUS.TenTrangThai(tt);
            lblTrangThai.ForeColor = MauTrangThai(tt);

            string khach = Chuoi(r, "TEN_KH");
            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = maKh.Length == 0 ? khach : maKh + " – " + khach;
            lblGiaTri.Text = Tien(r, "GIATRI");
            lblHieuLuc.Text = NgayGon(r["NGAYHIEULUC"]) + "  →  "
                              + (r["NGAYHETHAN"] == DBNull.Value ? "không thời hạn" : NgayGon(r["NGAYHETHAN"]));
            lblNgayKy.Text = NgayGon(r["NGAYKY"]);

            HienCongNo(r, tt);
            NapDonHangVaNghiemThu(r);

            Color mauKq;
            lblKetQua.Text = MoTaKetThuc(r, out mauKq);
            lblKetQua.ForeColor = mauKq;

            lblBuocTiep.Text = BuocTiep(r);
            CapNhatNut();
        }

        /// <summary>Tóm tắt công nợ của hợp đồng (số liệu từ VW_CONGNO_HOPDONG).</summary>
        private void HienCongNo(DataRow r, string tt)
        {
            if (!CoSoLieuCongNo(tt))
            {
                lblCongNo.ForeColor = Slate;
                lblCongNo.Text = "Hợp đồng chưa có hiệu lực nên chưa phát sinh công nợ.";
                return;
            }

            decimal cho = Dec(r, "CHO_XAC_NHAN");
            int soHoaDon = (int)Dec(r, "SO_HOA_DON_HIEU_LUC");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Giá trị hợp đồng: " + Tien(r, "GIATRI"));
            sb.AppendLine("Đã xuất hóa đơn: " + Tien(r, "DA_XUAT_HOA_DON") + " (" + soHoaDon + " hóa đơn)");
            sb.AppendLine("Đã thu: " + Tien(r, "DA_THU"));
            sb.AppendLine("Điều chỉnh giảm: " + Tien(r, "DIEU_CHINH"));
            sb.Append("Còn phải thu: " + Tien(r, "CON_PHAI_THU"));
            if (cho > 0m) sb.AppendLine().Append("Đang chờ xác nhận: " + cho.ToString("N0") + " đ");

            lblCongNo.ForeColor = CoCongNo(r) && QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt) ? Amber : Muc;
            lblCongNo.Text = sb.ToString();
        }

        /// <summary>Đổ đơn hàng và biên bản nghiệm thu của hợp đồng vào hai lưới nhỏ (chỉ truy vấn khi đổi hợp đồng hoặc sau khi tải lại).</summary>
        private void NapDonHangVaNghiemThu(DataRow r)
        {
            int maHd = Convert.ToInt32(r["MAHD"]);

            if (maHd != maHdDaNap)
            {
                try
                {
                    dsDonHang = bus.LayDonHang(maHd);
                    dsNghiemThu = bus.LayBienBanNghiemThu(maHd);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[frmQuanLyThanhLyHopDong] Đơn hàng / nghiệm thu: " + ex);
                    dsDonHang = null;
                    dsNghiemThu = null;
                    dangNapChiTiet = true;
                    dgvDonHang.Rows.Clear();
                    dgvNghiemThu.Rows.Clear();
                    dangNapChiTiet = false;
                    lblNhanDonHang.Text = "Không tải được đơn hàng: " + Ngan(ex);
                    lblNhanNghiemThu.Text = "Biên bản nghiệm thu";
                    maHdDaNap = -1;
                    return;
                }
                maHdDaNap = maHd;
            }

            dangNapChiTiet = true;
            try
            {
                // ── Đơn hàng ──
                dgvDonHang.Rows.Clear();
                int soDon = 0, soHoanThanh = 0;
                decimal tong = 0m;
                if (dsDonHang != null)
                {
                    foreach (DataRow d in dsDonHang.Rows)
                    {
                        string ttd = Chuoi(d, "TRANGTHAI");
                        decimal tien = Dec(d, "TONGTIEN");
                        int i = dgvDonHang.Rows.Add(
                            Chuoi(d, "SODH"),
                            QuanLyThanhLyHopDongBUS.TenTrangThaiDonHang(ttd),
                            tien.ToString("N0"));
                        DataGridViewRow hang = dgvDonHang.Rows[i];
                        hang.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        hang.Cells[1].Style.ForeColor = ttd == "HOAN_THANH" ? EmeraldDam : (ttd == "HUY" ? Slate : Amber);
                        soDon++;
                        if (ttd == "HOAN_THANH") soHoanThanh++;
                        tong += tien;
                    }
                }
                dgvDonHang.ClearSelection();
                lblNhanDonHang.Text = soDon == 0
                    ? "Hợp đồng chưa có đơn hàng nào"
                    : "Đơn hàng thuộc hợp đồng: " + soHoanThanh + " / " + soDon + " hoàn thành  ·  " + tong.ToString("N0") + " đ";

                // ── Biên bản nghiệm thu ──
                dgvNghiemThu.Rows.Clear();
                int soNt = 0;
                if (dsNghiemThu != null)
                {
                    foreach (DataRow n in dsNghiemThu.Rows)
                    {
                        string kq = Chuoi(n, "KETQUA");
                        int i = dgvNghiemThu.Rows.Add(
                            Chuoi(n, "SODH"),
                            NgayGon(n["NGAYNGHIEMTHU"]),
                            QuanLyThanhLyHopDongBUS.TenKetQuaNghiemThu(kq));
                        DataGridViewRow hang = dgvNghiemThu.Rows[i];
                        hang.Tag = n;
                        hang.Cells[2].Style.ForeColor = kq == "DAT" ? EmeraldDam : RoseDam;
                        string yKien = Chuoi(n, "LYDOCHUACHAPNHAN");
                        string tep = Chuoi(n, "DUONGDANTEP").Length > 0 ? "Bấm đúp để mở biên bản" : "Chưa có tệp biên bản";
                        hang.Cells[0].ToolTipText = yKien.Length > 0 ? "Chưa chấp nhận: " + yKien + "\n" + tep : tep;
                        soNt++;
                    }
                }
                dgvNghiemThu.ClearSelection();
                if (dgvNghiemThu.Rows.Count > 0) dgvNghiemThu.Rows[0].Selected = true;
                lblNhanNghiemThu.Text = soNt == 0
                    ? "Chưa có biên bản nghiệm thu nào"
                    : "Biên bản nghiệm thu: " + soNt + " (bấm đúp để mở tệp)";
            }
            finally
            {
                dangNapChiTiet = false;
            }
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            string tt = r == null ? string.Empty : Chuoi(r, "TRANGTHAI");
            DataRow nt = LayDongNghiemThuDangChon();

            btnThanhLy.Enabled = r != null && QuanLyThanhLyHopDongBUS.CoTheThanhLy(tt);
            btnHuyHopDong.Enabled = r != null && QuanLyThanhLyHopDongBUS.CoTheHuy(tt);
            btnMoTepThanhLy.Enabled = r != null && Chuoi(r, "DUONGDANTHANHLY").Length > 0;
            btnMoTepNghiemThu.Enabled = nt != null && Chuoi(nt, "DUONGDANTEP").Length > 0;
        }

        /// <summary>Kết quả xử lý của hợp đồng đã đóng: ngày thanh lý hoặc lý do hủy; rỗng nếu chưa đóng.</summary>
        private static string MoTaKetThuc(DataRow r, out Color mau)
        {
            mau = Slate;
            string tt = Chuoi(r, "TRANGTHAI");

            if (tt == QuanLyThanhLyHopDongBUS.TtThanhLy)
            {
                mau = EmeraldDam;
                string s = "Đã thanh lý ngày " + NgayGon(r["NGAYTHANHLY"]) + ".";
                if (Chuoi(r, "DUONGDANTHANHLY").Length > 0) s += " Biên bản thanh lý đã được lưu.";
                return s;
            }
            if (tt == QuanLyThanhLyHopDongBUS.TtHuy)
            {
                mau = RoseDam;
                string ly = Chuoi(r, "LYDOHUY");
                return ly.Length == 0 ? "Hợp đồng đã bị hủy." : "Hợp đồng đã bị hủy. Lý do: " + ly;
            }
            return string.Empty;
        }

        /// <summary>Gợi ý bước tiếp theo của kế toán theo trạng thái hợp đồng.</summary>
        private static string BuocTiep(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");

            switch (tt)
            {
                case QuanLyThanhLyHopDongBUS.TtDangThucHien:
                case QuanLyThanhLyHopDongBUS.TtHetHan:
                    if (CoCongNo(r))
                        return "Còn công nợ chưa xử lý: xử lý ở trang Hóa đơn, thanh toán, công nợ, hoặc xác nhận khi thanh lý.";
                    return tt == QuanLyThanhLyHopDongBUS.TtHetHan
                        ? "Đã thu đủ và hết hạn: thanh lý hợp đồng kèm biên bản đã ký."
                        : "Đã thu đủ: thanh lý hợp đồng kèm biên bản đã ký khi hai bên hoàn tất, hoặc hủy kèm lý do.";
                case QuanLyThanhLyHopDongBUS.TtThanhLy:
                    return "Hợp đồng đã thanh lý, chỉ xem lại biên bản.";
                case QuanLyThanhLyHopDongBUS.TtHuy:
                    return "Hợp đồng đã hủy, chỉ xem.";
                default:
                    return "Hợp đồng chưa hiệu lực: chưa thanh lý được; có thể hủy kèm lý do nếu không tiếp tục.";
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvHopDong.SelectedRows.Count == 0) return null;
            return dgvHopDong.SelectedRows[0].Tag as DataRow;
        }

        private DataRow LayDongNghiemThuDangChon()
        {
            if (dgvNghiemThu.SelectedRows.Count == 0) return null;
            return dgvNghiemThu.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaHdDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MAHD"]);
        }

        private static Color MauTrangThai(string tt)
        {
            switch (tt)
            {
                case QuanLyThanhLyHopDongBUS.TtChoDuyet: return Amber;
                case QuanLyThanhLyHopDongBUS.TtDaDuyet: return Indigo;
                case QuanLyThanhLyHopDongBUS.TtDaKy:
                case QuanLyThanhLyHopDongBUS.TtDangThucHien: return EmeraldDam;
                case QuanLyThanhLyHopDongBUS.TtHetHan:
                case QuanLyThanhLyHopDongBUS.TtHuy: return RoseDam;
                default: return Slate;                       // Nháp, Đã thanh lý
            }
        }

        private static string Tien(DataRow r, string cot)
        {
            return Dec(r, cot).ToString("N0") + " đ";
        }

        private static string NgayGon(object v)
        {
            return v == null || v == DBNull.Value ? "—" : Convert.ToDateTime(v).ToString("dd/MM/yyyy");
        }

        /// <summary>Giá trị số của một cột; 0 nếu NULL hoặc cột không có trong bảng.</summary>
        private static decimal Dec(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return 0m;
            object v = r[cot];
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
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
