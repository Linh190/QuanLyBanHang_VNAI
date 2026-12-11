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
    /// frmQuanLyDonHang (chỉ Nhân viên kinh doanh): tạo đơn hàng từ báo giá khách đã chấp nhận, cập nhật trạng thái,
    /// xem danh sách / chi tiết và tìm đơn hàng do chính mình lập (UC67–UC71).
    /// Quyền và phạm vi dữ liệu do QuanLyDonHangBUS quyết định; form chỉ hiển thị và gọi nghiệp vụ.
    /// Luồng trạng thái: Mới → Đã xác nhận → Đang triển khai → Hoàn thành; Hủy khi đơn còn đang xử lý và chưa gắn hợp đồng.
    /// Sau khi đơn hàng được xác nhận, Kế toán lập hợp đồng (trang frmQuanLyHopDongBan); đơn đã gắn hợp đồng không hủy được.
    /// Mỗi báo giá chỉ có một đơn hàng; không có chức năng xóa đơn hàng để giữ lịch sử giao dịch.
    ///
    /// Giao diện nằm trong frmQuanLyDonHang.Designer.cs (mở frmQuanLyDonHang.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tổng hợp, nút Tạo đơn hàng / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc trạng thái / hợp đồng, số kết quả
    ///   dgvDonHang | khungChiTiet (chi tiết, các dòng sản phẩm, tổng tiền, nút thao tác)
    /// Hộp thoại: FrmTaoDonHang (chọn báo giá đã chấp nhận, xem trước sản phẩm, ngày đặt, ghi chú).
    /// </summary>
    public partial class FrmQuanLyDonHang : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color Sky = Color.FromArgb(2, 132, 199);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private const string TextChuaChon = "Chọn một đơn hàng trong danh sách để xem chi tiết.";
        private const string TextTaoMoi = "+  Tạo đơn hàng";

        // Thứ tự khớp với cboTrangThaiLoc: Tất cả | Mới | Đã xác nhận | Đang triển khai | Hoàn thành | Đã hủy
        private static readonly string[] MaTrangThaiLoc =
        {
            null, QuanLyDonHangBUS.Moi, QuanLyDonHangBUS.DaXacNhan, QuanLyDonHangBUS.DangTrienKhai,
            QuanLyDonHangBUS.HoanThanh, QuanLyDonHangBUS.Huy
        };

        private readonly QuanLyDonHangBUS bus = new QuanLyDonHangBUS();

        private DataTable dsDonHang;    // toàn bộ đơn hàng do nhân viên đang đăng nhập lập
        private DataTable dsChiTiet;    // các dòng sản phẩm của mọi đơn hàng trong danh sách
        private Dictionary<int, string> chiMuc = new Dictionary<int, string>();   // MADH -> chuỗi tìm kiếm (đã bỏ dấu)
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Các điều kiện lọc đang chọn trên thanh lọc.</summary>
        private sealed class BoLoc
        {
            public string TuKhoa;       // đã bỏ dấu, chữ thường
            public string TrangThai;    // null = tất cả
            public int HopDong;         // 0 tất cả | 1 chờ lập hợp đồng | 2 đã gắn hợp đồng
        }

        public FrmQuanLyDonHang()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyDonHang_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
            cboHopDongLoc.SelectedIndex = 0;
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
            if (dangNap || dsDonHang == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsDonHang == null) return;
            ApDungBoLoc(LayMaDangChon());
        }

        private void dgvDonHang_SelectionChanged(object sender, EventArgs e)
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
            btnTaoMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Nhân viên kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════

        /// <summary>Tải lại danh sách và chọn lại đơn hàng giuMaDH (mặc định: đơn hàng đang chọn).</summary>
        private async void TaiDuLieu(int? giuMaDH)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaDH.HasValue ? giuMaDH : LayMaDangChon();

            try
            {
                DataTable ds = null;
                DataTable ct = null;
                int soBaoGiaCho = 0;
                await Task.Run(() =>
                {
                    ds = bus.LayDanhSach();
                    ct = bus.LayChiTiet();
                    soBaoGiaCho = bus.LayBaoGiaDeTaoDon().Rows.Count;
                });
                if (IsDisposed) return;

                dsDonHang = ds;
                dsChiTiet = ct;
                DungChiMuc();
                ApDungBoLoc(giu);
                CapNhatDongTongHop(soBaoGiaCho);
                btnTaoMoi.Text = soBaoGiaCho > 0 ? TextTaoMoi + " (" + soBaoGiaCho + ")" : TextTaoMoi;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyDonHang] " + ex);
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

        private void CapNhatDongTongHop(int soBaoGiaCho)
        {
            int moi = 0, daXacNhan = 0, dangTrienKhai = 0, hoanThanh = 0, huy = 0, choHopDong = 0;
            foreach (DataRow r in dsDonHang.Rows)
            {
                switch (Chuoi(r, "TRANGTHAI"))
                {
                    case QuanLyDonHangBUS.Moi: moi++; break;
                    case QuanLyDonHangBUS.DaXacNhan: daXacNhan++; break;
                    case QuanLyDonHangBUS.DangTrienKhai: dangTrienKhai++; break;
                    case QuanLyDonHangBUS.HoanThanh: hoanThanh++; break;
                    case QuanLyDonHangBUS.Huy: huy++; break;
                }
                if (ChoLapHopDong(r)) choHopDong++;
            }

            string s = "Bạn đã lập " + dsDonHang.Rows.Count + " đơn hàng  ·  " + moi + " mới  ·  " + daXacNhan + " đã xác nhận  ·  "
                     + dangTrienKhai + " đang triển khai  ·  " + hoanThanh + " hoàn thành  ·  " + huy + " đã hủy";
            if (choHopDong > 0) s += "  ·  " + choHopDong + " chờ lập hợp đồng";
            if (soBaoGiaCho > 0) s += "  ·  " + soBaoGiaCho + " báo giá khách đã chấp nhận chưa tạo đơn";
            s += "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");

            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = s;
        }

        /// <summary>Dựng chuỗi tìm kiếm cho từng đơn hàng: số đơn, số báo giá, khách hàng, cơ hội, hợp đồng, ghi chú và tên sản phẩm / gói giá.</summary>
        private void DungChiMuc()
        {
            Dictionary<int, StringBuilder> sp = new Dictionary<int, StringBuilder>();
            foreach (DataRow r in dsChiTiet.Rows)
            {
                int maDH = Convert.ToInt32(r["MADH"]);
                StringBuilder sb;
                if (!sp.TryGetValue(maDH, out sb))
                {
                    sb = new StringBuilder();
                    sp[maDH] = sb;
                }
                sb.Append(Chuoi(r, "TENSP")).Append(' ').Append(Chuoi(r, "TENGOI")).Append(' ');
            }

            Dictionary<int, string> kq = new Dictionary<int, string>();
            foreach (DataRow r in dsDonHang.Rows)
            {
                int maDH = Convert.ToInt32(r["MADH"]);
                StringBuilder sb;
                string tenSp = sp.TryGetValue(maDH, out sb) ? sb.ToString() : string.Empty;
                kq[maDH] = Bo(Chuoi(r, "SODH") + " " + Chuoi(r, "SOBG") + " " + Chuoi(r, "TENDONVI") + " " + Chuoi(r, "MAKHNOIBO") + " " +
                              Chuoi(r, "TENCOHOI") + " " + Chuoi(r, "SOHOPDONG") + " " + Chuoi(r, "GHICHU") + " " + tenSp);
            }
            chiMuc = kq;
        }

        private BoLoc LayBoLoc()
        {
            BoLoc b = new BoLoc();
            b.TuKhoa = Bo(txtTimKiem.Text.Trim());

            int itt = cboTrangThaiLoc.SelectedIndex;
            b.TrangThai = itt >= 0 && itt < MaTrangThaiLoc.Length ? MaTrangThaiLoc[itt] : null;

            b.HopDong = Math.Max(0, cboHopDongLoc.SelectedIndex);
            return b;
        }

        private bool Khop(DataRow r, BoLoc b)
        {
            if (b.TrangThai != null && Chuoi(r, "TRANGTHAI") != b.TrangThai) return false;
            if (b.HopDong == 1 && !ChoLapHopDong(r)) return false;
            if (b.HopDong == 2 && !CoHopDong(r)) return false;
            if (b.TuKhoa.Length > 0)
            {
                string chuoi;
                if (!chiMuc.TryGetValue(Convert.ToInt32(r["MADH"]), out chuoi) || !chuoi.Contains(b.TuKhoa)) return false;
            }
            return true;
        }

        private void ApDungBoLoc(int? giuMaDH)
        {
            if (dsDonHang == null) return;

            BoLoc b = LayBoLoc();

            dangNap = true;
            dgvDonHang.SuspendLayout();
            try
            {
                dgvDonHang.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsDonHang.Rows)
                {
                    if (!Khop(r, b)) continue;

                    int i = dgvDonHang.Rows.Add(
                        Chuoi(r, "SODH"),
                        Chuoi(r, "TENDONVI"),
                        Tien(Dec(r, "TONGTIEN")),
                        Convert.ToDateTime(r["NGAYDATHANG"]).ToString("dd/MM/yyyy"),
                        TenTrangThai(r));

                    DataGridViewRow hang = dgvDonHang.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENDONVI") + "\n" + Chuoi(r, "TENCOHOI");
                    hang.Cells[4].Style.ForeColor = MauTrangThai(r);

                    if (giuMaDH.HasValue && Convert.ToInt32(r["MADH"]) == giuMaDH.Value) hangGiu = i;
                    soHien++;
                }

                dgvDonHang.ClearSelection();
                if (dgvDonHang.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvDonHang.Rows[idx].Selected = true;
                    dgvDonHang.CurrentCell = dgvDonHang.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvDonHang.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsDonHang.Rows.Count + " đơn hàng";
            }
            finally
            {
                dgvDonHang.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT ĐƠN HÀNG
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
                lblChuaChon.Text = dsDonHang != null && dsDonHang.Rows.Count == 0
                    ? "Bạn chưa lập đơn hàng nào. Chọn \"Tạo đơn hàng\" để bắt đầu từ một báo giá khách đã chấp nhận."
                    : TextChuaChon;
                return;
            }

            pnlChiTiet.AutoScrollPosition = Point.Empty;

            string tt = Chuoi(r, "TRANGTHAI");

            lblSoDH.Text = Chuoi(r, "SODH");
            lblTrangThai.Text = TenTrangThai(r);
            lblTrangThai.ForeColor = MauTrangThai(r);
            CapNhatCanhBao(r);

            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = HoacGach(Chuoi(r, "TENDONVI")) + (maKh.Length > 0 ? "  (" + maKh + ")" : string.Empty);
            lblCoHoi.Text = HoacGach(Chuoi(r, "TENCOHOI"));
            lblBaoGia.Text = HoacGach(Chuoi(r, "SOBG")) + "  ·  lập ngày " + Convert.ToDateTime(r["NGAYBAOGIA"]).ToString("dd/MM/yyyy");
            lblNgayDat.Text = Convert.ToDateTime(r["NGAYDATHANG"]).ToString("dd/MM/yyyy");

            if (CoHopDong(r))
            {
                string tenTt = TenTrangThaiHopDong(Chuoi(r, "TT_HOPDONG"));
                lblHopDong.Text = Chuoi(r, "SOHOPDONG") + (tenTt.Length > 0 ? "  ·  " + tenTt : string.Empty);
            }
            else if (tt == QuanLyDonHangBUS.Huy)
            {
                lblHopDong.Text = "Không có (đơn đã hủy)";
            }
            else if (tt == QuanLyDonHangBUS.Moi)
            {
                lblHopDong.Text = "Chưa có (đơn chưa xác nhận)";
            }
            else
            {
                lblHopDong.Text = "Chưa có (chờ Kế toán lập hợp đồng)";
            }

            int soNt = So(r, "SO_NGHIEMTHU");
            lblNghiemThu.Text = soNt > 0 ? soNt + " biên bản nghiệm thu" : "Chưa có biên bản nghiệm thu";

            txtGhiChu.Text = Chuoi(r, "GHICHU");

            int maDH = Convert.ToInt32(r["MADH"]);
            decimal tamTinh = HienThiDong(maDH);
            decimal tong = Dec(r, "TONGTIEN");
            decimal thue = Math.Max(0m, tong - tamTinh);

            lblTamTinh.Text = Tien(tamTinh);
            lblThue.Text = Tien(thue);
            lblTong.Text = Tien(tong);

            string tiep = QuanLyDonHangBUS.TrangThaiTiepTheo(tt);
            btnTienTrinh.Enabled = tiep != null;
            btnTienTrinh.Text = tiep != null ? QuanLyDonHangBUS.TenBuocTiepTheo(tt) : "Không còn bước tiếp theo";
            btnTienTrinh.BackColor = tiep != null ? Indigo : Color.FromArgb(203, 213, 225);
            btnHuyDon.Enabled = QuanLyDonHangBUS.DuocHuy(tt, CoHopDong(r));
            btnSuaGhiChu.Enabled = QuanLyDonHangBUS.DuocSuaGhiChu(tt);
        }

        /// <summary>Đổ các dòng sản phẩm của đơn hàng vào lưới; trả về tổng thành tiền (sau giảm giá, trước thuế).</summary>
        private decimal HienThiDong(int maDH)
        {
            decimal tamTinh = 0m;
            dgvChiTiet.Rows.Clear();
            foreach (DataRow d in dsChiTiet.Select("MADH = " + maDH, "MACTDH ASC"))
            {
                string goi = Chuoi(d, "TENGOI");
                string ten = Chuoi(d, "TENSP") + (goi.Length > 0 ? "  ·  " + goi : string.Empty);
                decimal tyLeGiam = Dec(d, "TYLEGIAM");
                decimal thanhTien = Dec(d, "THANHTIEN");
                tamTinh += thanhTien;

                int i = dgvChiTiet.Rows.Add(
                    ten,
                    Dec(d, "SOLUONG").ToString("0.##", ViVN),
                    Dec(d, "DONGIA").ToString("N0", ViVN),
                    tyLeGiam > 0m ? tyLeGiam.ToString("0.##", ViVN) + "%" : "—",
                    Dec(d, "THUESUAT").ToString("0.##", ViVN) + "%",
                    thanhTien.ToString("N0", ViVN));

                DataGridViewRow hang = dgvChiTiet.Rows[i];
                string moTa = Chuoi(d, "MOTATAITHOIDIEM");
                hang.Cells[0].ToolTipText = moTa.Length > 0 ? ten + "\n" + moTa : ten;
            }
            return tamTinh;
        }

        /// <summary>Một dòng nhắc việc / cảnh báo quan trọng nhất của đơn hàng đang chọn.</summary>
        private void CapNhatCanhBao(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            string s = string.Empty;
            Color mau = Slate;

            if (tt == QuanLyDonHangBUS.Huy)
            {
                s = "Đơn hàng đã hủy. Báo giá của đơn này không tạo lại đơn được: hãy lập báo giá mới nếu nhà trường vẫn muốn mua.";
                mau = RoseDam;
            }
            else if (QuanLyDonHangBUS.TrangThaiTiepTheo(tt) != null && Chuoi(r, "TT_KH") == "NGUNG_GIAO_DICH")
            {
                s = "Khách hàng đã ngừng giao dịch: hãy xem lại đơn hàng này.";
                mau = RoseDam;
            }
            else if (tt == QuanLyDonHangBUS.Moi)
            {
                s = "Đơn mới: kiểm tra thông tin rồi xác nhận để chuyển cho Kế toán lập hợp đồng.";
                mau = AmberDam;
            }
            else if (ChoLapHopDong(r))
            {
                s = "Đơn đã xác nhận, đang chờ Kế toán lập hợp đồng.";
                mau = Sky;
            }

            lblCanhBao.ForeColor = mau;
            lblCanhBao.Text = s;
        }

        // ════════════════════════════════════════════════════════════
        //  THAO TÁC
        // ════════════════════════════════════════════════════════════
        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            using (FrmTaoDonHang f = new FrmTaoDonHang())
            {
                if (f.ShowDialog(this) == DialogResult.OK) TaiDuLieu(f.MaDHDaLuu);
            }
        }

        private void btnTienTrinh_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string tt = Chuoi(r, "TRANGTHAI");
            string tiep = QuanLyDonHangBUS.TrangThaiTiepTheo(tt);
            if (tiep == null) return;

            string hoi = "Chuyển đơn hàng " + Chuoi(r, "SODH") + " sang \"" + QuanLyDonHangBUS.TenTrangThai(tiep) + "\"?";
            if (tiep == QuanLyDonHangBUS.DaXacNhan)
                hoi += "\nThông tin đơn hàng sẽ được chuyển đến Kế toán để lập hợp đồng.";
            else if (tiep == QuanLyDonHangBUS.HoanThanh)
                hoi += "\nĐơn hàng hoàn thành sẽ không sửa được trạng thái và ghi chú nữa.";

            DialogResult kq = MessageBox.Show(this, hoi, "Cập nhật trạng thái", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            int maDH = Convert.ToInt32(r["MADH"]);
            ThucHienGhi(maDH, delegate (int id) { return bus.CapNhatTrangThai(id, tiep, null); });
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string lyDo = HoiChuoi(this, "Hủy đơn hàng " + Chuoi(r, "SODH"),
                "Nhập lý do hủy (bắt buộc). Báo giá của đơn này sẽ không tạo lại đơn hàng được; muốn bán tiếp phải lập báo giá mới.",
                string.Empty, true, QuanLyDonHangBUS.DoDaiLyDoHuyToiDa);
            if (lyDo == null) return;

            DialogResult kq = MessageBox.Show(this,
                "Hủy đơn hàng " + Chuoi(r, "SODH") + "? Thao tác này không hoàn tác được.",
                "Hủy đơn hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (kq != DialogResult.Yes) return;

            int maDH = Convert.ToInt32(r["MADH"]);
            ThucHienGhi(maDH, delegate (int id) { return bus.CapNhatTrangThai(id, QuanLyDonHangBUS.Huy, lyDo); });
        }

        private void btnSuaGhiChu_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string moi = HoiChuoi(this, "Sửa ghi chú đơn hàng " + Chuoi(r, "SODH"),
                "Ghi chú đơn hàng (ví dụ hồ sơ mua sắm đã nhận, thỏa thuận với nhà trường).",
                Chuoi(r, "GHICHU"), false, QuanLyDonHangBUS.DoDaiGhiChuToiDa);
            if (moi == null) return;

            int maDH = Convert.ToInt32(r["MADH"]);
            ThucHienGhi(maDH, delegate (int id) { return bus.SuaGhiChu(id, moi); });
        }

        /// <summary>Chạy một thao tác ghi của BUS (trả về chuỗi lỗi, null = thành công) rồi tải lại danh sách.</summary>
        private void ThucHienGhi(int maDH, Func<int, string> thaoTac)
        {
            string loi;
            Cursor = Cursors.WaitCursor;
            try
            {
                loi = thaoTac(maDH);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (loi != null)
                MessageBox.Show(this, loi, "Đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            TaiDuLieu(maDH);
        }

        /// <summary>
        /// Hộp thoại nhập một đoạn văn bản (lý do hủy, ghi chú). Trả về chuỗi đã cắt khoảng trắng,
        /// hoặc null nếu người dùng bấm Hủy bỏ. batBuoc = true: không cho để trống.
        /// </summary>
        private static string HoiChuoi(IWin32Window chu, string tieuDe, string huongDan, string giaTriDau, bool batBuoc, int toiDa)
        {
            using (Form f = new Form())
            {
                f.Text = tieuDe;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.ClientSize = new Size(480, 244);
                f.Font = new Font("Segoe UI", 10F);

                Label lbl = new Label();
                lbl.Text = huongDan;
                lbl.ForeColor = Slate;
                lbl.Location = new Point(16, 14);
                lbl.Size = new Size(448, 44);

                TextBox txt = new TextBox();
                txt.Multiline = true;
                txt.ScrollBars = ScrollBars.Vertical;
                txt.MaxLength = toiDa;
                txt.Text = giaTriDau ?? string.Empty;
                txt.Location = new Point(16, 64);
                txt.Size = new Size(448, 110);

                Button btnOk = new Button();
                btnOk.Text = "Lưu";
                btnOk.Location = new Point(262, 190);
                btnOk.Size = new Size(96, 36);
                btnOk.FlatStyle = FlatStyle.Flat;
                btnOk.FlatAppearance.BorderSize = 0;
                btnOk.BackColor = Indigo;
                btnOk.ForeColor = Color.White;
                btnOk.Font = new Font("Segoe UI Semibold", 9.5F);
                btnOk.Click += delegate
                {
                    if (batBuoc && txt.Text.Trim().Length == 0)
                    {
                        MessageBox.Show(f, "Hãy nhập nội dung.", tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt.Focus();
                        return;
                    }
                    f.DialogResult = DialogResult.OK;
                };

                Button btnBo = new Button();
                btnBo.Text = "Hủy bỏ";
                btnBo.Location = new Point(368, 190);
                btnBo.Size = new Size(96, 36);
                btnBo.FlatStyle = FlatStyle.Flat;
                btnBo.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
                btnBo.BackColor = Color.White;
                btnBo.ForeColor = Ink;
                btnBo.Font = new Font("Segoe UI Semibold", 9.5F);
                btnBo.DialogResult = DialogResult.Cancel;

                f.Controls.Add(lbl);
                f.Controls.Add(txt);
                f.Controls.Add(btnOk);
                f.Controls.Add(btnBo);
                f.CancelButton = btnBo;

                if (f.ShowDialog(chu) != DialogResult.OK) return null;
                return txt.Text.Trim();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI & TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvDonHang.SelectedRows.Count == 0) return null;
            return dgvDonHang.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MADH"]);
        }

        private static bool CoHopDong(DataRow r)
        {
            return r.Table.Columns.Contains("MAHD") && r["MAHD"] != DBNull.Value;
        }

        /// <summary>Đơn đã xác nhận trở đi (không phải hủy) nhưng chưa được gắn vào hợp đồng.</summary>
        private static bool ChoLapHopDong(DataRow r)
        {
            string tt = Chuoi(r, "TRANGTHAI");
            bool daXacNhanTroDi = tt == QuanLyDonHangBUS.DaXacNhan || tt == QuanLyDonHangBUS.DangTrienKhai || tt == QuanLyDonHangBUS.HoanThanh;
            return daXacNhanTroDi && !CoHopDong(r);
        }

        private static string TenTrangThai(DataRow r)
        {
            return QuanLyDonHangBUS.TenTrangThai(Chuoi(r, "TRANGTHAI"));
        }

        private static Color MauTrangThai(DataRow r)
        {
            switch (Chuoi(r, "TRANGTHAI"))
            {
                case QuanLyDonHangBUS.Moi: return Slate;
                case QuanLyDonHangBUS.DaXacNhan: return Sky;
                case QuanLyDonHangBUS.DangTrienKhai: return Indigo;
                case QuanLyDonHangBUS.HoanThanh: return EmeraldDam;
                case QuanLyDonHangBUS.Huy: return RoseDam;
                default: return Slate;
            }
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
