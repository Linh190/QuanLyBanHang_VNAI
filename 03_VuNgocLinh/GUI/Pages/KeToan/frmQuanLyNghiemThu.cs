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

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>
    /// frmQuanLyNghiemThu (chỉ Kế toán): xem lại biên bản bàn giao, nghiệm thu của mọi đơn hàng và đối chiếu công nợ hợp đồng
    /// để thu khoản thanh toán theo đợt nghiệm thu, phát hành hóa đơn (UC79, UC83; quy trình 3.1.2.9, bước 4).
    /// Trang chỉ đọc: Kế toán không ghi nhận, sửa hay xóa biên bản (việc ghi nhận thuộc Nhân viên kinh doanh,
    /// form cùng tên ở GUI\Pages\NhanVienKinhDoanh). Thu tiền và hóa đơn làm ở trang Hóa đơn, thanh toán, công nợ.
    /// Quyền do QuanLyNghiemThuKeToanBUS quyết định; form chỉ hiển thị và gọi nghiệp vụ.
    ///
    /// Giao diện nằm trong frmQuanLyNghiemThu.Designer.cs (mở frmQuanLyNghiemThu.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng tổng hợp, nút Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc kết quả / công nợ hợp đồng, số kết quả
    ///   dgvNghiemThu | khungChiTiet (chi tiết biên bản, công nợ hợp đồng, các lần ghi nhận của đơn hàng, nút mở biên bản)
    /// Bấm đúp một dòng trong danh sách để mở tệp biên bản đã ký.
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

        private readonly QuanLyNghiemThuKeToanBUS bus = new QuanLyNghiemThuKeToanBUS();

        private DataTable dsNghiemThu;   // mọi biên bản nghiệm thu (mới nhất trước)
        private Dictionary<int, string> chiMuc = new Dictionary<int, string>();   // MANT -> chuỗi tìm kiếm (đã bỏ dấu)
        private bool dangTai;            // đang tải danh sách
        private bool dangNap;            // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        /// <summary>Các điều kiện lọc đang chọn trên thanh lọc.</summary>
        private sealed class BoLoc
        {
            public string TuKhoa;        // đã bỏ dấu, chữ thường
            public string KetQua;        // null = tất cả
            public int CongNo;           // 0 tất cả, 1 hợp đồng còn phải thu, 2 hợp đồng đã thu đủ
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
            cboCongNoLoc.SelectedIndex = 0;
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

        /// <summary>Bấm đúp một dòng: mở biên bản đã ký của dòng đó.</summary>
        private void dgvNghiemThu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MoBienBan();
        }

        private void btnMoTep_Click(object sender, EventArgs e)
        {
            MoBienBan();
        }

        private void MoBienBan()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string tep = Chuoi(r, "DUONGDANTEP");
            if (tep.Length == 0)
            {
                MessageBox.Show(this, "Biên bản nghiệm thu này chưa có tệp đính kèm.", "Biên bản nghiệm thu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string loi = QuanLyNghiemThuKeToanBUS.MoTep(tep);
            if (loi != null)
                MessageBox.Show(this, loi, "Biên bản nghiệm thu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Kế toán. Vai trò khác thì khóa toàn bộ trang; trả về false.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaKeToan) return true;

            tlpNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            btnLamMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Kế toán.";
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
                await Task.Run(() => { ds = bus.LayDanhSach(); });
                if (IsDisposed) return;

                dsNghiemThu = ds;
                DungChiMuc();
                ApDungBoLoc(giu);
                CapNhatDongTongHop();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyNghiemThu/KeToan] " + ex);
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

        /// <summary>Dòng tổng hợp dưới tiêu đề: số biên bản, đạt / chưa chấp nhận và số hợp đồng đã nghiệm thu đạt còn phải thu.</summary>
        private void CapNhatDongTongHop()
        {
            int dat = 0, chua = 0;
            HashSet<int> hopDongConNo = new HashSet<int>();
            foreach (DataRow r in dsNghiemThu.Rows)
            {
                if (Chuoi(r, "KETQUA") == QuanLyNghiemThuKeToanBUS.Dat)
                {
                    dat++;
                    if (ConPhaiThu(r) && r["MAHD"] != DBNull.Value) hopDongConNo.Add(Convert.ToInt32(r["MAHD"]));
                }
                else
                {
                    chua++;
                }
            }

            string s = dsNghiemThu.Rows.Count + " biên bản  ·  " + dat + " đạt  ·  " + chua + " chưa chấp nhận";
            if (hopDongConNo.Count > 0) s += "  ·  " + hopDongConNo.Count + " hợp đồng đã nghiệm thu đạt còn phải thu";
            s += "  ·  cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");

            lblPhuDe.ForeColor = hopDongConNo.Count > 0 ? AmberDam : Slate;
            lblPhuDe.Text = s;
        }

        /// <summary>Dựng chuỗi tìm kiếm cho từng biên bản: số đơn hàng, khách hàng, hợp đồng, người ghi nhận, nội dung, lý do và tên tệp.</summary>
        private void DungChiMuc()
        {
            Dictionary<int, string> kq = new Dictionary<int, string>();
            foreach (DataRow r in dsNghiemThu.Rows)
            {
                string tep = Chuoi(r, "DUONGDANTEP");
                string tenTep = tep.Length > 0 ? Path.GetFileName(tep.Replace('/', '\\')) : string.Empty;

                kq[Convert.ToInt32(r["MANT"])] = Bo(
                    Chuoi(r, "SODH") + " " + Chuoi(r, "TENDONVI") + " " + Chuoi(r, "MAKHNOIBO") + " " + Chuoi(r, "SOHOPDONG") + " " +
                    Chuoi(r, "TENCOHOI") + " " + Chuoi(r, "TEN_NV") + " " + Chuoi(r, "NOIDUNG") + " " +
                    Chuoi(r, "LYDOCHUACHAPNHAN") + " " + tenTep);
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
                case 1: b.KetQua = QuanLyNghiemThuKeToanBUS.Dat; break;
                case 2: b.KetQua = QuanLyNghiemThuKeToanBUS.ChuaChapNhan; break;
                default: b.KetQua = null; break;
            }

            // Thứ tự khớp với cboCongNoLoc: Tất cả | Hợp đồng còn phải thu | Hợp đồng đã thu đủ
            b.CongNo = cboCongNoLoc.SelectedIndex > 0 ? cboCongNoLoc.SelectedIndex : 0;
            return b;
        }

        private bool Khop(DataRow r, BoLoc b)
        {
            if (b.KetQua != null && Chuoi(r, "KETQUA") != b.KetQua) return false;
            if (b.CongNo == 1 && !ConPhaiThu(r)) return false;
            if (b.CongNo == 2 && !DaThuDu(r)) return false;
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
                        QuanLyNghiemThuKeToanBUS.TenKetQua(Chuoi(r, "KETQUA")));

                    DataGridViewRow hang = dgvNghiemThu.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENDONVI") + "\n" + Chuoi(r, "TENCOHOI");
                    hang.Cells[4].Style.ForeColor = MauKetQua(Chuoi(r, "KETQUA"));
                    if (Chuoi(r, "KETQUA") == QuanLyNghiemThuKeToanBUS.Dat && ConPhaiThu(r))
                        hang.Cells[4].ToolTipText = "Hợp đồng còn phải thu " + Tien(Dec(r, "CON_PHAI_THU"));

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
                    ? "Chưa có biên bản nghiệm thu nào. Biên bản do Nhân viên kinh doanh ghi nhận khi đơn hàng được bàn giao cho nhà trường."
                    : TextChuaChon;
                btnMoTep.Enabled = false;
                return;
            }

            pnlChiTiet.AutoScrollPosition = Point.Empty;

            string kq = Chuoi(r, "KETQUA");
            int maDH = Convert.ToInt32(r["MADH"]);

            lblSoDH.Text = Chuoi(r, "SODH");
            lblKetQua.Text = QuanLyNghiemThuKeToanBUS.TenKetQua(kq);
            lblKetQua.ForeColor = MauKetQua(kq);
            CapNhatCanhBao(r);

            string maKh = Chuoi(r, "MAKHNOIBO");
            lblKhachHang.Text = HoacGach(Chuoi(r, "TENDONVI")) + (maKh.Length > 0 ? "  (" + maKh + ")" : string.Empty);

            string ttHd = QuanLyNghiemThuKeToanBUS.TenTrangThaiHopDong(Chuoi(r, "TT_HOPDONG"));
            lblHopDong.Text = HoacGach(Chuoi(r, "SOHOPDONG")) + (ttHd.Length > 0 ? "  ·  " + ttHd : string.Empty);

            lblDonHang.Text = Chuoi(r, "SODH") + "  ·  " + QuanLyNghiemThuKeToanBUS.TenTrangThaiDonHang(Chuoi(r, "TT_DONHANG")) + "  ·  " + Tien(Dec(r, "TONGTIEN"));

            lblCongNo.Text = MoTaCongNo(r);
            lblCongNo.ForeColor = kq == QuanLyNghiemThuKeToanBUS.Dat && ConPhaiThu(r) ? AmberDam : Ink;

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
                bool tonTai = QuanLyNghiemThuKeToanBUS.TepTonTai(tep);
                lblTep.Text = ten + (tonTai ? string.Empty : "  (không tìm thấy trên máy này)");
                lblTep.ForeColor = tonTai ? Ink : AmberDam;
            }

            txtNoiDung.Text = Chuoi(r, "NOIDUNG");
            bool dat = kq == QuanLyNghiemThuKeToanBUS.Dat;
            lblNhanLyDo.Visible = !dat;
            txtLyDo.Visible = !dat;
            txtLyDo.Text = Chuoi(r, "LYDOCHUACHAPNHAN");

            HienThiLichSu(maDH, Convert.ToInt32(r["MANT"]));

            btnMoTep.Enabled = tep.Length > 0;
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
                    QuanLyNghiemThuKeToanBUS.TenKetQua(Chuoi(d, "KETQUA")));

                DataGridViewRow hang = dgvLichSu.Rows[i];
                hang.Cells[3].Style.ForeColor = MauKetQua(Chuoi(d, "KETQUA"));
                if (Convert.ToInt32(d["MANT"]) == maNTDangXem)
                    hang.DefaultCellStyle.Font = new Font(dgvLichSu.Font, FontStyle.Bold);
            }
        }

        /// <summary>Một dòng nhắc việc cho Kế toán theo biên bản đang chọn và công nợ hiện tại của hợp đồng.</summary>
        private void CapNhatCanhBao(DataRow r)
        {
            string kq = Chuoi(r, "KETQUA");
            string ttDon = Chuoi(r, "TT_DONHANG");
            string s;
            Color mau = Slate;

            if (kq == QuanLyNghiemThuKeToanBUS.Dat)
            {
                if (ConPhaiThu(r))
                {
                    s = "Nghiệm thu đạt: đơn hàng đã hoàn thành, hợp đồng còn phải thu " + Tien(Dec(r, "CON_PHAI_THU")) +
                        ". Ghi nhận hóa đơn và thanh toán theo đợt nghiệm thu ở trang Hóa đơn, thanh toán, công nợ.";
                    mau = AmberDam;
                }
                else if (CoSoLieuCongNo(r))
                {
                    s = "Nghiệm thu đạt: đơn hàng đã hoàn thành, hợp đồng đã thu đủ.";
                    mau = EmeraldDam;
                }
                else
                {
                    s = "Nghiệm thu đạt: đơn hàng đã hoàn thành. Hợp đồng không còn số liệu công nợ (chưa hiệu lực hoặc đã hủy).";
                }
            }
            else if (ttDon == "DANG_TRIEN_KHAI")
            {
                s = "Nhà trường chưa chấp nhận: đơn hàng giữ trạng thái đang triển khai, chưa phát sinh khoản thu theo đợt nghiệm thu.";
                mau = AmberDam;
            }
            else if (ttDon == "HOAN_THANH")
            {
                s = "Lần này nhà trường chưa chấp nhận; đơn hàng đã được nghiệm thu đạt ở lần ghi nhận sau.";
            }
            else
            {
                s = "Lần này nhà trường chưa chấp nhận; đơn hàng hiện ở trạng thái " +
                    QuanLyNghiemThuKeToanBUS.TenTrangThaiDonHang(ttDon) + ".";
            }

            lblCanhBao.ForeColor = mau;
            lblCanhBao.Text = s;
        }

        /// <summary>Tóm tắt công nợ hiện tại của hợp đồng (số liệu từ VW_CONGNO_HOPDONG).</summary>
        private static string MoTaCongNo(DataRow r)
        {
            if (!CoSoLieuCongNo(r)) return "— (hợp đồng chưa hiệu lực hoặc đã hủy)";

            string s = "Còn phải thu " + Tien(Dec(r, "CON_PHAI_THU")) +
                       "  ·  đã thu " + Tien(Dec(r, "DA_THU")) + " / " + Tien(Dec(r, "GIATRI_HD"));
            decimal cho = Dec(r, "CHO_XAC_NHAN");
            if (cho > 0m) s += "  ·  chờ xác nhận " + Tien(cho);
            return s;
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

        /// <summary>Hợp đồng của đơn hàng còn số liệu công nợ (đã ký trở đi, chưa hủy).</summary>
        private static bool CoSoLieuCongNo(DataRow r)
        {
            return Dec(r, "CO_CONG_NO") > 0m;
        }

        private static bool ConPhaiThu(DataRow r)
        {
            return CoSoLieuCongNo(r) && Dec(r, "CON_PHAI_THU") > 0m;
        }

        private static bool DaThuDu(DataRow r)
        {
            return CoSoLieuCongNo(r) && Dec(r, "CON_PHAI_THU") <= 0m;
        }

        private static Color MauKetQua(string kq)
        {
            return kq == QuanLyNghiemThuKeToanBUS.Dat ? EmeraldDam : AmberDam;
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
