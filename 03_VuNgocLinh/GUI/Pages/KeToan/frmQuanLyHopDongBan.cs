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
    /// frmQuanLyHopDongBan: Kế toán soạn, cập nhật, gửi duyệt, ghi nhận ký kết và gia hạn hợp đồng bán (UC72 → UC77).
    ///   Soạn mới   : popup FrmThemSuaHopDongBan (chế độ Tạo) từ các đơn hàng đã xác nhận của một khách hàng.
    ///   Cập nhật   : popup FrmThemSuaHopDongBan (chế độ Sửa), chỉ với hợp đồng Nháp (kể cả hợp đồng bị Quản lý kinh doanh từ chối).
    ///   Gửi duyệt  : Nháp → Chờ duyệt; Quản lý kinh doanh duyệt ở trang Duyệt hợp đồng.
    ///   Ghi nhận ký: popup FrmGhiNhanKyHopDong, hợp đồng Đã duyệt → Đã ký (hoặc Đang thực hiện nếu đã đến ngày hiệu lực).
    ///   Gia hạn    : popup FrmThemSuaHopDongBan (chế độ Gia hạn) từ hợp đồng đang thực hiện hoặc đã hết hạn.
    /// Mỗi lần tải trang, hệ thống đồng bộ trạng thái theo thời hạn (đến ngày hiệu lực → Đang thực hiện; quá hạn chưa gia hạn → Hết hạn)
    /// và cảnh báo hợp đồng sắp hết hạn theo tham số hệ thống. Chỉ vai trò Kế toán dùng được trang này; quy tắc do HopDongBanBUS quyết định.
    ///
    /// Giao diện nằm trong frmQuanLyHopDongBan.Designer.cs (mở frmQuanLyHopDongBan.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tóm tắt, nút Soạn hợp đồng / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc trạng thái / loại hợp đồng, số kết quả
    ///   dgvHopDong | khungChiTiet (thông tin hợp đồng, đơn hàng, điều khoản; pnlNut: các nút thao tác theo trạng thái)
    /// </summary>
    public partial class FrmQuanLyHopDongBan : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);

        private const string TextChuaChon = "Chọn một hợp đồng trong danh sách để xem chi tiết và xử lý.";

        private readonly HopDongBanBUS bus = new HopDongBanBUS();

        private DataTable dsHopDong;            // toàn bộ hợp đồng (mới tạo nhất trước)
        private int soNgayCanhBao = 30;         // số ngày cảnh báo hợp đồng sắp hết hạn (tham số hệ thống)
        private bool dangTai;                   // đang tải danh sách
        private bool dangNap;                   // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        private int maHdDonDaNap = -1;          // hợp đồng mà lưới đơn hàng đang hiển thị (tránh truy vấn lại khi chỉ lọc)
        private DataTable dsDonHang;

        /// <summary>Kết quả tải nền: đồng bộ trạng thái, danh sách hợp đồng, số ngày cảnh báo.</summary>
        private sealed class KetQuaTai
        {
            public DataTable DanhSach;
            public int SoNgayCanhBao;
            public int SoChuyen;
            public string LoiDongBo;
        }

        public FrmQuanLyHopDongBan()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyHopDongBan_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;      // mặc định: tất cả trạng thái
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

        private void btnSoanMoi_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaHopDongBan f = new FrmThemSuaHopDongBan(CheDoHopDong.Tao, null, 0))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(f.MaHDDaLuu);
            }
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

        /// <summary>Bấm đúp một dòng: mở thao tác phù hợp nhất với trạng thái hợp đồng.</summary>
        private void dgvHopDong_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRow r = LayDongDangChon();
            if (r == null) return;

            string tt = Chuoi(r, "TRANGTHAI");
            if (tt == HopDongBanBUS.Nhap) btnCapNhat_Click(sender, EventArgs.Empty);
            else if (tt == HopDongBanBUS.DaDuyet) btnGhiNhanKy_Click(sender, EventArgs.Empty);
            else if (Chuoi(r, "DUONGDANTEP").Length > 0) btnMoTep_Click(sender, EventArgs.Empty);
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != HopDongBanBUS.Nhap) return;

            using (FrmThemSuaHopDongBan f = new FrmThemSuaHopDongBan(CheDoHopDong.Sua, r, 0))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(f.MaHDDaLuu);
            }
        }

        private void btnGuiDuyet_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != HopDongBanBUS.Nhap) return;

            string hoi = "Gửi hợp đồng " + Chuoi(r, "SOHOPDONG") + " của " + Chuoi(r, "TEN_KH") + " đến Quản lý kinh doanh duyệt?\n\n"
                         + "Giá trị: " + TienDong(r["GIATRI"]) + "\n"
                         + "Sau khi gửi duyệt bạn không sửa được hợp đồng cho đến khi có kết quả.";
            if (MessageBox.Show(hoi, "Xác nhận gửi duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int maHd = Convert.ToInt32(r["MAHD"]);
            SetBan(true);
            string loi;
            try
            {
                loi = bus.GuiDuyet(maHd);
            }
            finally
            {
                SetBan(false);
            }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không gửi duyệt được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TaiDuLieu(maHd);        // trạng thái có thể đã đổi: tải lại để khớp với CSDL
                return;
            }

            TaiDuLieu(maHd);
        }

        private void btnGhiNhanKy_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || Chuoi(r, "TRANGTHAI") != HopDongBanBUS.DaDuyet) return;

            using (FrmGhiNhanKyHopDong f = new FrmGhiNhanKyHopDong(r))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(f.MaHDDaLuu);
            }
        }

        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null || !CoTheGiaHan(r)) return;

            using (FrmThemSuaHopDongBan f = new FrmThemSuaHopDongBan(CheDoHopDong.GiaHan, r, 0))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiLuu(f.MaHDDaLuu);
            }
        }

        private void btnMoTep_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string duongDan = Chuoi(r, "DUONGDANTEP");
            if (duongDan.Length == 0) return;

            string loi = HopDongBanBUS.MoTep(duongDan);
            if (loi != null)
                MessageBox.Show(loi, "Không mở được tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Đã lưu ở popup: bỏ bộ lọc để chắc chắn thấy hợp đồng vừa lưu, tải lại và chọn dòng đó.</summary>
        private void SauKhiLuu(int maHd)
        {
            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
            cboLoaiLoc.SelectedIndex = 0;
            txtTimKiem.Text = string.Empty;
            dangNap = false;

            TaiDuLieu(maHd > 0 ? (int?)maHd : null);
        }

        private void SetBan(bool ban)
        {
            Cursor = ban ? Cursors.WaitCursor : Cursors.Default;
            if (ban)
            {
                btnCapNhat.Enabled = false;
                btnGuiDuyet.Enabled = false;
                btnGhiNhanKy.Enabled = false;
                btnGiaHan.Enabled = false;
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
            btnLamMoi.Enabled = false;
            btnSoanMoi.Enabled = false;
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
            btnSoanMoi.Enabled = false;

            int? giu = giuMaHd;
            if (!giu.HasValue) giu = LayMaHdDangChon();

            try
            {
                KetQuaTai kq = await Task.Run(() =>
                {
                    KetQuaTai k = new KetQuaTai();
                    int soChuyen;
                    k.LoiDongBo = bus.DongBoTrangThai(out soChuyen);
                    k.SoChuyen = soChuyen;
                    k.DanhSach = bus.LayDanhSach();
                    k.SoNgayCanhBao = bus.LaySoNgayCanhBao();
                    return k;
                });
                if (IsDisposed) return;

                dsHopDong = kq.DanhSach;
                soNgayCanhBao = kq.SoNgayCanhBao > 0 ? kq.SoNgayCanhBao : 30;
                maHdDonDaNap = -1;          // dữ liệu mới: nạp lại đơn hàng của hợp đồng đang chọn

                ApDungBoLoc(giu);
                CapNhatPhuDe(kq);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyHopDongBan] " + ex);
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
                    btnSoanMoi.Enabled = bus.LaKeToan;
                }
            }
        }

        /// <summary>Dòng tóm tắt dưới tiêu đề: số hợp đồng cần xử lý và thời điểm cập nhật.</summary>
        private void CapNhatPhuDe(KetQuaTai kq)
        {
            int nhap = 0, choDuyet = 0, daDuyet = 0, sapHetHan = 0;
            foreach (DataRow r in dsHopDong.Rows)
            {
                switch (Chuoi(r, "TRANGTHAI"))
                {
                    case HopDongBanBUS.Nhap: nhap++; break;
                    case HopDongBanBUS.ChoDuyet: choDuyet++; break;
                    case HopDongBanBUS.DaDuyet: daDuyet++; break;
                }
                if (LaSapHetHan(r)) sapHetHan++;
            }

            StringBuilder sb = new StringBuilder();
            if (nhap > 0) Noi(sb, nhap + " bản nháp");
            if (choDuyet > 0) Noi(sb, choDuyet + " chờ duyệt");
            if (daDuyet > 0) Noi(sb, daDuyet + " đã duyệt, chờ ký kết");
            if (sapHetHan > 0) Noi(sb, sapHetHan + " sắp hết hạn (trong " + soNgayCanhBao + " ngày) chưa gia hạn");
            bool canXuLy = sb.Length > 0;
            if (!canXuLy) sb.Append("Không có hợp đồng nào cần xử lý");

            sb.Append("  ·  cập nhật lúc ").Append(DateTime.Now.ToString("HH:mm:ss"));
            if (kq.SoChuyen > 0) sb.Append("  ·  đã tự cập nhật trạng thái theo thời hạn cho ").Append(kq.SoChuyen).Append(" hợp đồng");
            if (!string.IsNullOrEmpty(kq.LoiDongBo)) sb.Append("  ·  ").Append(kq.LoiDongBo);

            lblPhuDe.ForeColor = (canXuLy || !string.IsNullOrEmpty(kq.LoiDongBo)) ? Amber : Slate;
            lblPhuDe.Text = sb.ToString();
        }

        private static void Noi(StringBuilder sb, string s)
        {
            if (sb.Length > 0) sb.Append("  ·  ");
            sb.Append(s);
        }

        private void ApDungBoLoc(int? giuMaHd)
        {
            if (dsHopDong == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            int nhom = cboTrangThaiLoc.SelectedIndex;      // 0 hoặc -1 = tất cả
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
                    if (!KhopTrangThai(r, nhom)) continue;
                    if (loai != null && Chuoi(r, "LOAIHOPDONG") != loai) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    Color mauConLai;
                    string conLai = ConLai(r, out mauConLai);

                    int i = dgvHopDong.Rows.Add(
                        Chuoi(r, "SOHOPDONG"),
                        Chuoi(r, "TEN_KH"),
                        HopDongBanBUS.TenLoai(Chuoi(r, "LOAIHOPDONG")),
                        Convert.ToDecimal(r["GIATRI"]).ToString("N0"),
                        r["NGAYHETHAN"] == DBNull.Value ? "Không thời hạn" : NgayGon(r["NGAYHETHAN"]),
                        conLai,
                        HopDongBanBUS.TenTrangThai(Chuoi(r, "TRANGTHAI")));

                    DataGridViewRow hang = dgvHopDong.Rows[i];
                    hang.Tag = r;
                    hang.Cells[0].ToolTipText = Chuoi(r, "TENHOPDONG");
                    hang.Cells[1].ToolTipText = Chuoi(r, "TEN_KH");
                    hang.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[5].Style.ForeColor = mauConLai;
                    hang.Cells[6].Style.ForeColor = MauTrangThai(r);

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

        /// <summary>Nhóm trạng thái của bộ lọc (cboTrangThaiLoc): 0 Tất cả, 1 Nháp, 2 Chờ duyệt, 3 Đã duyệt, 4 Đã ký, 5 Đang thực hiện, 6 Sắp hết hạn, 7 Hết hạn, 8 Thanh lý / hủy.</summary>
        private bool KhopTrangThai(DataRow r, int nhom)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            switch (nhom)
            {
                case 1: return tt == HopDongBanBUS.Nhap;
                case 2: return tt == HopDongBanBUS.ChoDuyet;
                case 3: return tt == HopDongBanBUS.DaDuyet;
                case 4: return tt == HopDongBanBUS.DaKy;
                case 5: return tt == HopDongBanBUS.DangThucHien;
                case 6: return LaSapHetHan(r);
                case 7: return tt == HopDongBanBUS.HetHan;
                case 8: return tt == "THANH_LY" || tt == "HUY";
                default: return true;
            }
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "SOHOPDONG", "TENHOPDONG", "TEN_KH", "MAKHNOIBO", "TEN_NV_SOAN", "SO_HD_GOC", "SO_HD_GIA_HAN" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        /// <summary>Hợp đồng đang thực hiện, còn không quá số ngày cảnh báo nữa là hết hạn và chưa có hợp đồng gia hạn.</summary>
        private bool LaSapHetHan(DataRow r)
        {
            if (Chuoi(r, "TRANGTHAI") != HopDongBanBUS.DangThucHien) return false;
            if (r["CON_LAI"] == DBNull.Value) return false;
            if (Chuoi(r, "SO_HD_GIA_HAN").Length > 0) return false;

            int con = Convert.ToInt32(r["CON_LAI"]);
            return con >= 0 && con <= soNgayCanhBao;
        }

        /// <summary>Hợp đồng gốc có thể lập gia hạn: đang thực hiện hoặc hết hạn, có ngày hết hạn và chưa có hợp đồng gia hạn.</summary>
        private static bool CoTheGiaHan(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            if (tt != HopDongBanBUS.DangThucHien && tt != HopDongBanBUS.HetHan) return false;
            if (r["NGAYHETHAN"] == DBNull.Value) return false;
            return Chuoi(r, "SO_HD_GIA_HAN").Length == 0;
        }

        /// <summary>Số ngày còn lại tới hạn của hợp đồng (chỉ có nghĩa với hợp đồng đang thực hiện) kèm màu hiển thị.</summary>
        private string ConLai(DataRow r, out Color mau)
        {
            mau = Slate;
            string tt = Chuoi(r, "TRANGTHAI");

            if (tt == HopDongBanBUS.HetHan) { mau = RoseDam; return "Đã hết hạn"; }
            if (tt != HopDongBanBUS.DangThucHien) return "—";
            if (r["CON_LAI"] == DBNull.Value) return "Không thời hạn";

            int con = Convert.ToInt32(r["CON_LAI"]);
            bool daGiaHan = Chuoi(r, "SO_HD_GIA_HAN").Length > 0;

            if (con < 0)
            {
                mau = daGiaHan ? Slate : RoseDam;
                return "Quá " + (-con) + " ngày";
            }
            if (con == 0)
            {
                mau = daGiaHan ? Slate : Amber;
                return "Hết hạn hôm nay";
            }
            if (con <= soNgayCanhBao && !daGiaHan) mau = Amber;
            return con + " ngày";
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
                    ? "Chưa có hợp đồng nào. Bấm “+ Soạn hợp đồng” để lập hợp đồng từ các đơn hàng đã xác nhận."
                    : TextChuaChon;
                return;
            }

            string tt = Chuoi(r, "TRANGTHAI");
            string loai = Chuoi(r, "LOAIHOPDONG");
            string soGoc = Chuoi(r, "SO_HD_GOC");
            string soGiaHan = Chuoi(r, "SO_HD_GIA_HAN");

            lblTenHopDong.Text = Chuoi(r, "TENHOPDONG");
            lblTrangThai.Text = Chuoi(r, "SOHOPDONG") + "  ·  " + HopDongBanBUS.TenTrangThai(tt);
            lblTrangThai.ForeColor = MauTrangThai(r);

            lblKhachHang.Text = Ghep(" – ", Chuoi(r, "MAKHNOIBO"), Chuoi(r, "TEN_KH"));
            lblLoai.Text = HopDongBanBUS.TenLoai(loai);
            lblGiaTri.Text = TienDong(r["GIATRI"]);
            lblHieuLuc.Text = NgayGon(r["NGAYHIEULUC"]) + "  →  "
                              + (r["NGAYHETHAN"] == DBNull.Value ? "không thời hạn" : NgayGon(r["NGAYHETHAN"]));
            lblNguoiSoan.Text = Ghep("  ·  ", Chuoi(r, "TEN_NV_SOAN"),
                r["NGAYTAO"] == DBNull.Value ? string.Empty : "soạn " + Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy"));

            if (soGoc.Length > 0) lblLienQuan.Text = "Gia hạn của " + soGoc;
            else if (soGiaHan.Length > 0) lblLienQuan.Text = "Đã có HĐ gia hạn " + soGiaHan;
            else lblLienQuan.Text = "—";

            txtDieuKhoan.Text = Chuoi(r, "DIEUKHOANTHANHTOAN");
            string canCu = Chuoi(r, "CANCUKYKET");
            string ghiChu = Chuoi(r, "GHICHU");
            txtCanCuKy.Text = ghiChu.Length == 0 ? canCu : (canCu.Length == 0 ? "Ghi chú: " + ghiChu : canCu + Environment.NewLine + "Ghi chú: " + ghiChu);

            NapDonHang(r, loai);

            Color mauKq;
            lblKetQuaDuyet.Text = MoTaXuLy(r, out mauKq);
            lblKetQuaDuyet.ForeColor = mauKq;

            lblBuocTiep.Text = BuocTiep(r);

            btnMoTep.Enabled = Chuoi(r, "DUONGDANTEP").Length > 0;
            CapNhatNut();
        }

        /// <summary>Đổ các đơn hàng thuộc hợp đồng vào lưới nhỏ (chỉ truy vấn khi đổi sang hợp đồng khác hoặc sau khi tải lại).</summary>
        private void NapDonHang(DataRow r, string loai)
        {
            int maHd = Convert.ToInt32(r["MAHD"]);

            if (loai == HopDongBanBUS.LoaiGiaHan)
            {
                lblNhanDonHang.Text = "Hợp đồng gia hạn không gắn đơn hàng";
                dgvDonHang.Rows.Clear();
                maHdDonDaNap = maHd;
                return;
            }

            if (maHd != maHdDonDaNap)
            {
                try
                {
                    dsDonHang = bus.LayDonHangCuaHopDong(maHd);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[frmQuanLyHopDongBan] Đơn hàng: " + ex);
                    dsDonHang = null;
                    dgvDonHang.Rows.Clear();
                    lblNhanDonHang.Text = "Không tải được đơn hàng: " + Ngan(ex);
                    maHdDonDaNap = -1;
                    return;
                }
                maHdDonDaNap = maHd;
            }

            dgvDonHang.Rows.Clear();
            int soDon = 0;
            decimal tong = 0m;
            if (dsDonHang != null)
            {
                foreach (DataRow d in dsDonHang.Rows)
                {
                    decimal tien = d["TONGTIEN"] == DBNull.Value ? 0m : Convert.ToDecimal(d["TONGTIEN"]);
                    int i = dgvDonHang.Rows.Add(
                        Chuoi(d, "SODH"),
                        NgayGon(d["NGAYDATHANG"]),
                        tien.ToString("N0"));
                    dgvDonHang.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDonHang.Rows[i].Cells[0].ToolTipText = Ghep(" · ", Chuoi(d, "SOBG"), Chuoi(d, "TENCOHOI"));
                    soDon++;
                    tong += tien;
                }
            }
            dgvDonHang.ClearSelection();

            lblNhanDonHang.Text = soDon == 0
                ? "Hợp đồng chưa có đơn hàng nào"
                : "Đơn hàng thuộc hợp đồng: " + soDon + " đơn  ·  " + tong.ToString("N0") + " đ";
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            string tt = r == null ? string.Empty : Chuoi(r, "TRANGTHAI");

            btnCapNhat.Enabled = r != null && tt == HopDongBanBUS.Nhap;
            btnGuiDuyet.Enabled = r != null && tt == HopDongBanBUS.Nhap;
            btnGhiNhanKy.Enabled = r != null && tt == HopDongBanBUS.DaDuyet;
            btnGiaHan.Enabled = r != null && CoTheGiaHan(r);
            btnMoTep.Enabled = r != null && Chuoi(r, "DUONGDANTEP").Length > 0;
        }

        /// <summary>Quyết định gần nhất của Quản lý kinh doanh (duyệt / từ chối, ý kiến) và ngày ký kết; rỗng nếu chưa có.</summary>
        private static string MoTaXuLy(DataRow r, out Color mau)
        {
            mau = Slate;
            StringBuilder sb = new StringBuilder();
            string tt = Chuoi(r, "TRANGTHAI");

            if (r["MANV_DUYET"] != DBNull.Value)
            {
                string ai = Chuoi(r, "TEN_NV_DUYET");
                string luc = r["NGAYDUYET"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["NGAYDUYET"]).ToString("dd/MM/yyyy HH:mm");
                string yKien = Chuoi(r, "YKIENDUYET");

                bool biTuChoi = tt == HopDongBanBUS.Nhap;
                string dau = biTuChoi ? "Quản lý kinh doanh đã từ chối" : (tt == HopDongBanBUS.ChoDuyet ? "Lần xử lý trước" : "Đã duyệt");
                sb.Append(dau);
                if (ai.Length > 0) sb.Append(" bởi ").Append(ai);
                if (luc.Length > 0) sb.Append(" lúc ").Append(luc);
                if (yKien.Length > 0) sb.Append(Environment.NewLine).Append(biTuChoi ? "Lý do: " : "Ý kiến: ").Append(yKien);

                if (biTuChoi) mau = RoseDam;
            }

            if (r["NGAYKY"] != DBNull.Value)
            {
                if (sb.Length > 0) sb.Append(Environment.NewLine);
                sb.Append("Ký ngày ").Append(NgayGon(r["NGAYKY"]));
            }
            return sb.ToString();
        }

        /// <summary>Gợi ý bước tiếp theo của kế toán theo trạng thái hợp đồng.</summary>
        private string BuocTiep(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            bool coGiaHan = Chuoi(r, "SO_HD_GIA_HAN").Length > 0;

            switch (tt)
            {
                case HopDongBanBUS.Nhap:
                    return r["MANV_DUYET"] != DBNull.Value
                        ? "Hợp đồng bị từ chối: sửa theo ý kiến rồi gửi duyệt lại."
                        : "Bản nháp: kiểm tra nội dung, cập nhật nếu cần rồi gửi Quản lý kinh doanh duyệt.";
                case HopDongBanBUS.ChoDuyet:
                    return "Đang chờ Quản lý kinh doanh duyệt, chưa sửa được hợp đồng.";
                case HopDongBanBUS.DaDuyet:
                    return "Đã duyệt: in hợp đồng, ký ngoài hệ thống rồi ghi nhận ký kết kèm tệp đã ký.";
                case HopDongBanBUS.DaKy:
                    return "Đã ký: hợp đồng chuyển sang đang thực hiện khi đến ngày hiệu lực.";
                case HopDongBanBUS.DangThucHien:
                    if (coGiaHan) return "Đã lập hợp đồng gia hạn cho hợp đồng này.";
                    return r["NGAYHETHAN"] == DBNull.Value
                        ? "Hợp đồng không thời hạn đang thực hiện."
                        : "Theo dõi thời hạn; lập hợp đồng gia hạn trước khi hết hạn.";
                case HopDongBanBUS.HetHan:
                    return coGiaHan
                        ? "Đã có hợp đồng gia hạn cho hợp đồng này."
                        : "Đã hết hạn: lập hợp đồng gia hạn nếu khách hàng tiếp tục sử dụng.";
                default:
                    return "Hợp đồng đã đóng, chỉ xem.";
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

        private int? LayMaHdDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MAHD"]);
        }

        private static Color MauTrangThai(DataRow r)
        {
            switch (Chuoi(r, "TRANGTHAI"))
            {
                case HopDongBanBUS.Nhap: return Slate;
                case HopDongBanBUS.ChoDuyet: return Amber;
                case HopDongBanBUS.DaDuyet: return Indigo;
                case HopDongBanBUS.DaKy:
                case HopDongBanBUS.DangThucHien: return EmeraldDam;
                case HopDongBanBUS.HetHan: return RoseDam;
                default: return Slate;                       // Thanh lý, Hủy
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
