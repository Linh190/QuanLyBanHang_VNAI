using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// 1.1.5 FrmThamSoHeThong: Tham số hệ thống (trang nhúng trong pnlWorkspace của FrmMain, vai trò ADMIN).
    ///
    ///   Chỉnh sửa : nudSaiMK     (SO_LAN_SAI_MAT_KHAU: số lần đăng nhập sai trước khi khóa tài khoản)
    ///               nudHopDong   (SO_NGAY_CANH_BAO_HOP_DONG : số ngày cảnh báo hợp đồng sắp hết hạn)
    ///               btnMacDinhSaiMK / btnMacDinhHopDong đặt ô nhập về giá trị mặc định (chưa lưu)
    ///   Lưu       : btnLuu (hỏi xác nhận, ghi một giao dịch kèm NHATKY, phát hiện người khác vừa sửa)
    ///   Xem       : dgvThamSo hiện toàn bộ dòng THAMSO_HETHONG đang lưu trong CSDL
    ///
    /// Giao diện ở frmThamSoHeThong.Designer.cs; nghiệp vụ ở ThamSoBUS; truy vấn ở ThamSoDAL.
    /// Dữ liệu tải / lưu ở luồng nền.
    /// </summary>
    public partial class FrmThamSoHeThong : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color IndigoNhat = Color.FromArgb(165, 180, 252);

        private readonly ThamSoBUS bus = new ThamSoBUS();
        private readonly bool laQuanTri =
            string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase);

        private ThamSoCauHinh daTai;     // dữ liệu gốc lần tải gần nhất (null = chưa tải được)
        private bool dangNap;            // true: đang nạp giá trị vào ô nhập, bỏ qua sự kiện thay đổi
        private bool dangBan;            // true: đang tải / lưu

        public FrmThamSoHeThong()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThamSoHeThong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            // Khoảng cho phép lấy từ ThamSoBUS để form và nghiệp vụ luôn khớp nhau
            dangNap = true;
            nudSaiMK.Minimum = ThamSoBUS.SaiToiThieu;
            nudSaiMK.Maximum = ThamSoBUS.SaiToiDa;
            nudHopDong.Minimum = ThamSoBUS.NgayToiThieu;
            nudHopDong.Maximum = ThamSoBUS.NgayToiDa;
            dangNap = false;

            CapNhatTrangThaiNhap();

            if (!laQuanTri)
            {
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = "Chỉ quản trị viên hệ thống mới được xem và thay đổi tham số hệ thống.";
                return;
            }

            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (dangBan) return;

            if (CoThayDoi() &&
                MessageBox.Show(this, "Các thay đổi chưa lưu sẽ bị bỏ. Tiếp tục làm mới?",
                    "Tham số hệ thống", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            TaiDuLieu();
        }

        private void nud_ValueChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            CapNhatNutLuu();
            if (CoThayDoi())
            {
                lblPhuDe.ForeColor = AmberDam;
                lblPhuDe.Text = "Có thay đổi chưa lưu. Nhấn \"Lưu thay đổi\" để áp dụng.";
            }
            else
            {
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Không có thay đổi nào chưa lưu.";
            }
        }

        private void btnMacDinhSaiMK_Click(object sender, EventArgs e)
        {
            nudSaiMK.Value = ThamSoBUS.SaiMacDinh;
        }

        private void btnMacDinhHopDong_Click(object sender, EventArgs e)
        {
            nudHopDong.Value = ThamSoBUS.NgayMacDinh;
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (!laQuanTri || dangBan || daTai == null) return;

            if (!CoThayDoi())
            {
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = "Không có thay đổi nào để lưu.";
                return;
            }

            int sai = (int)nudSaiMK.Value;
            int ngay = (int)nudHopDong.Value;
            ThamSoCauHinh goc = daTai;

            // Xác nhận: liệt kê giá trị cũ -> mới của các tham số sẽ đổi
            StringBuilder sb = new StringBuilder("Lưu các thay đổi sau?\n");
            if (goc.CanLuuSoLanSai || sai != goc.SoLanSaiToiDa)
                sb.Append("\n• Số lần đăng nhập sai tối đa: ").Append(MoTaCu(goc.CoSoLanSai, goc.GocSoLanSai))
                  .Append(" → ").Append(sai.ToString(CultureInfo.InvariantCulture));
            if (goc.CanLuuSoNgay || ngay != goc.SoNgayCanhBao)
                sb.Append("\n• Số ngày cảnh báo hợp đồng: ").Append(MoTaCu(goc.CoSoNgay, goc.GocSoNgay))
                  .Append(" → ").Append(ngay.ToString(CultureInfo.InvariantCulture));
            sb.Append("\n\nThay đổi có hiệu lực ngay và được ghi vào nhật ký hệ thống.");

            if (MessageBox.Show(this, sb.ToString(), "Tham số hệ thống",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            dangBan = true;
            DatBan(true);
            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = "Đang lưu…";

            KetQuaThamSo kq = null;
            try
            {
                kq = await Task.Run(() => bus.Luu(sai, ngay, goc));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmThamSoHeThong] lưu: " + ex);
                kq = new KetQuaThamSo { Loi = "Không lưu được: " + Ngan(ex) };
            }

            if (IsDisposed) return;

            dangBan = false;
            DatBan(false);

            if (kq.ThanhCong)
            {
                thongBaoSauTai = kq.ThongBao;        // TaiDuLieu hiện câu này thay cho dòng "Cập nhật lúc…"
                TaiDuLieu();                         // tải lại để lấy giá trị gốc mới
            }
            else
            {
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = kq.Loi;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private string thongBaoSauTai;   // thông báo "Đã lưu…" hiện thay cho dòng "Cập nhật lúc…" sau khi tải lại

        private async void TaiDuLieu()
        {
            if (!laQuanTri || dangBan) return;

            dangBan = true;
            DatBan(true);

            try
            {
                ThamSoCauHinh ch = await Task.Run(() => bus.Doc());
                if (IsDisposed) return;

                daTai = ch;

                dangNap = true;
                nudSaiMK.Value = ch.SoLanSaiToiDa;
                nudHopDong.Value = ch.SoNgayCanhBao;
                dangNap = false;

                HienThiBang(ch.TatCa);
                HienThongTin(ch);

                string tb = thongBaoSauTai;
                thongBaoSauTai = null;
                if (tb != null)
                {
                    lblPhuDe.ForeColor = EmeraldDam;
                    lblPhuDe.Text = tb;
                }
                else
                {
                    lblPhuDe.ForeColor = Slate;
                    lblPhuDe.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy", CultureInfo.InvariantCulture)
                                    + "  ·  mọi thay đổi được ghi vào nhật ký hệ thống";
                }
            }
            catch (Exception ex)
            {
                dangNap = false;
                Debug.WriteLine("[frmThamSoHeThong] " + ex);
                if (!IsDisposed)
                {
                    daTai = null;
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được tham số: " + Ngan(ex);
                }
            }
            finally
            {
                dangBan = false;
                if (!IsDisposed) DatBan(false);
            }
        }

        private void HienThiBang(DataTable dt)
        {
            dgvThamSo.SuspendLayout();
            dgvThamSo.Rows.Clear();
            foreach (DataRow r in dt.Rows)
            {
                dgvThamSo.Rows.Add(
                    Convert.ToString(r["TENTHAMSO"]),
                    r["GIATRI"] == DBNull.Value ? string.Empty : Convert.ToString(r["GIATRI"]),
                    r["MOTA"] == DBNull.Value ? string.Empty : Convert.ToString(r["MOTA"]));
            }
            dgvThamSo.ClearSelection();
            dgvThamSo.ResumeLayout();
        }

        /// <summary>Dòng chú thích dưới mỗi ô nhập: giá trị đang lưu, mặc định, khoảng cho phép; cảnh báo nếu thiếu / sai.</summary>
        private void HienThongTin(ThamSoCauHinh ch)
        {
            string khoangSai = "Cho phép " + ThamSoBUS.SaiToiThieu + " – " + ThamSoBUS.SaiToiDa;
            string khoangNgay = "Cho phép " + ThamSoBUS.NgayToiThieu + " – " + ThamSoBUS.NgayToiDa;

            MoTaTrangThai(lblThongTinSaiMK, ch.CoSoLanSai, ch.HopLeSoLanSai, ch.GocSoLanSai,
                ch.SoLanSaiToiDa, ThamSoBUS.SaiMacDinh, khoangSai);
            MoTaTrangThai(lblThongTinHopDong, ch.CoSoNgay, ch.HopLeSoNgay, ch.GocSoNgay,
                ch.SoNgayCanhBao, ThamSoBUS.NgayMacDinh, khoangNgay);
        }

        private static void MoTaTrangThai(Label lbl, bool co, bool hopLe, string goc, int hienThi, int macDinh, string khoang)
        {
            if (!co)
            {
                lbl.ForeColor = AmberDam;
                lbl.Text = "Chưa có trong cơ sở dữ liệu, sẽ được tạo khi lưu  ·  Mặc định " + macDinh + "  ·  " + khoang;
            }
            else if (!hopLe)
            {
                lbl.ForeColor = AmberDam;
                lbl.Text = "Giá trị đang lưu \"" + (goc ?? string.Empty).Trim() + "\" không hợp lệ, hãy chọn lại và lưu  ·  Mặc định " + macDinh + "  ·  " + khoang;
            }
            else
            {
                lbl.ForeColor = Slate;
                lbl.Text = "Đang lưu " + hienThi + "  ·  Mặc định " + macDinh + "  ·  " + khoang;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI NÚT / Ô NHẬP
        // ════════════════════════════════════════════════════════════
        private bool CoThayDoi()
        {
            if (daTai == null) return false;
            return daTai.CanLuuSoLanSai || daTai.CanLuuSoNgay
                || (int)nudSaiMK.Value != daTai.SoLanSaiToiDa
                || (int)nudHopDong.Value != daTai.SoNgayCanhBao;
        }

        private void DatBan(bool ban)
        {
            CapNhatTrangThaiNhap();
            if (!ban) CapNhatNutLuu();
        }

        private void CapNhatTrangThaiNhap()
        {
            bool choPhep = laQuanTri && !dangBan && daTai != null;
            nudSaiMK.Enabled = choPhep;
            nudHopDong.Enabled = choPhep;
            btnMacDinhSaiMK.Enabled = choPhep;
            btnMacDinhHopDong.Enabled = choPhep;
            btnLamMoi.Enabled = laQuanTri && !dangBan;
            btnLuu.Enabled = laQuanTri && !dangBan && daTai != null;
        }

        /// <summary>
        /// Nút Lưu luôn bấm được khi có dữ liệu; chỉ đổi sắc độ để báo có / không có thay đổi chưa lưu
        /// (nút Flat bị vô hiệu hóa sẽ vẽ chữ xám khó đọc nên không tắt hẳn).
        /// </summary>
        private void CapNhatNutLuu()
        {
            btnLuu.BackColor = CoThayDoi() ? Indigo : IndigoNhat;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string MoTaCu(bool co, string goc)
        {
            if (!co) return "(chưa có)";
            string g = (goc ?? string.Empty).Trim();
            return g.Length == 0 ? "(trống)" : g;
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
