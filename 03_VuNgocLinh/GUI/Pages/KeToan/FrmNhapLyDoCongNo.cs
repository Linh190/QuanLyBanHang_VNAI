using System;
using System.Drawing;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>Thao tác cần nhập lý do trong hộp thoại FrmNhapLyDoCongNo.</summary>
    public enum CheDoLyDo
    {
        /// <summary>Hóa đơn Hiệu lực → Hủy / Đã thay thế / Đã điều chỉnh (kèm lý do).</summary>
        DoiTrangThaiHoaDon,
        /// <summary>Hủy một khoản thanh toán (kèm lý do).</summary>
        HuyThanhToan,
        /// <summary>Điều chỉnh giảm công nợ của hợp đồng (kèm số tiền và lý do).</summary>
        DieuChinhCongNo
    }

    /// <summary>
    /// Hộp thoại nhập lý do dùng chung của trang frmQuanLyHoaDonThanhToanCongNo (Kế toán, UC85, UC86, UC87).
    ///   DoiTrangThaiHoaDon : chọn trạng thái mới của hóa đơn (hủy / thay thế / điều chỉnh) và nhập lý do.
    ///   HuyThanhToan       : hủy khoản thanh toán ghi nhầm kèm lý do (khoản bị hủy vẫn giữ trong lịch sử).
    ///   DieuChinhCongNo    : nhập số tiền giảm công nợ (không vượt phần còn phải thu chưa nằm trong khoản chờ xác nhận) và lý do.
    /// Quy tắc nghiệp vụ do QuanLyHoaDonThanhToanBUS / DAL quyết định; hộp thoại chỉ thu thập dữ liệu và hiển thị lỗi.
    /// Giao diện nằm trong FrmNhapLyDoCongNo.Designer.cs.
    /// </summary>
    public partial class FrmNhapLyDoCongNo : Form
    {
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);

        private readonly QuanLyHoaDonThanhToanBUS bus = new QuanLyHoaDonThanhToanBUS();
        private readonly CheDoLyDo che;
        private readonly int ma;                // MAHOADON, MATT hoặc MAHD tùy chế độ
        private readonly string thongTin;
        private readonly decimal toiDa;         // chỉ dùng cho điều chỉnh công nợ: số tiền giảm tối đa

        /// <param name="che">Thao tác cần nhập lý do.</param>
        /// <param name="ma">Mã hóa đơn (đổi trạng thái), mã thanh toán (hủy) hoặc mã hợp đồng (điều chỉnh công nợ).</param>
        /// <param name="thongTin">Đoạn mô tả đối tượng đang xử lý, hiển thị ở đầu hộp thoại.</param>
        /// <param name="toiDa">Số tiền điều chỉnh tối đa (chỉ dùng khi điều chỉnh công nợ).</param>
        public FrmNhapLyDoCongNo(CheDoLyDo che, int ma, string thongTin, decimal toiDa)
        {
            this.che = che;
            this.ma = ma;
            this.thongTin = thongTin;
            this.toiDa = toiDa;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmNhapLyDoCongNo_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            lblThongTin.Text = thongTin ?? string.Empty;
            txtLyDo.MaxLength = QuanLyHoaDonThanhToanBUS.DoDaiLyDo;

            switch (che)
            {
                case CheDoLyDo.DoiTrangThaiHoaDon:
                    Text = "Đổi trạng thái hóa đơn";
                    lblTieuDe.Text = "Đổi trạng thái hóa đơn";
                    lblNhanTrangThai.Visible = true;
                    cboTrangThai.Visible = true;
                    cboTrangThai.Items.Clear();
                    cboTrangThai.Items.AddRange(new object[]
                    {
                        "Hủy hóa đơn",
                        "Đã thay thế bằng hóa đơn khác",
                        "Đã điều chỉnh"
                    });
                    cboTrangThai.SelectedIndex = 0;
                    lblNhanLyDo.Text = "Lý do (bắt buộc)";
                    btnLuu.Text = "Đổi trạng thái";
                    btnLuu.BackColor = Color.FromArgb(180, 83, 9);
                    btnLuu.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 64, 14);
                    break;

                case CheDoLyDo.HuyThanhToan:
                    Text = "Hủy khoản thanh toán";
                    lblTieuDe.Text = "Hủy khoản thanh toán";
                    lblNhanLyDo.Text = "Lý do hủy (bắt buộc)";
                    btnLuu.Text = "Hủy khoản thanh toán";
                    btnLuu.BackColor = RoseDam;
                    btnLuu.FlatAppearance.MouseOverBackColor = Color.FromArgb(159, 18, 57);
                    break;

                default:
                    Text = "Điều chỉnh công nợ";
                    lblTieuDe.Text = "Điều chỉnh giảm công nợ";
                    lblNhanSoTien.Visible = true;
                    nudSoTien.Visible = true;
                    lblNhanLyDo.Text = "Lý do điều chỉnh (bắt buộc)";
                    btnLuu.Text = "Điều chỉnh công nợ";
                    btnLuu.BackColor = Color.FromArgb(180, 83, 9);
                    btnLuu.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 64, 14);

                    if (toiDa > 0)
                    {
                        nudSoTien.Minimum = 0;
                        nudSoTien.Maximum = toiDa;
                        nudSoTien.Value = 0;
                        lblNhanSoTien.Text = "Số tiền giảm (đ), tối đa " + toiDa.ToString("N0");
                    }
                    break;
            }

            if (!bus.LaKeToan)
            {
                KhoaForm("Trang này chỉ dành cho Kế toán.");
                return;
            }
            if (ma <= 0)
            {
                KhoaForm("Không xác định được đối tượng cần xử lý. Hãy làm mới danh sách.");
                return;
            }
            if (che == CheDoLyDo.DieuChinhCongNo && toiDa <= 0)
            {
                KhoaForm("Hợp đồng không còn công nợ nào có thể điều chỉnh (phần còn lại đang nằm trong khoản thanh toán chờ xác nhận).");
            }
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string lyDo = txtLyDo.Text.Trim();
            if (lyDo.Length == 0)
            {
                HienLoi("Hãy nhập lý do.");
                txtLyDo.Focus();
                return;
            }

            string hoi;
            switch (che)
            {
                case CheDoLyDo.DoiTrangThaiHoaDon:
                    hoi = "Chuyển hóa đơn sang trạng thái “" + cboTrangThai.Text + "”?\n\nSau khi đổi, hóa đơn chỉ còn để xem và không tính vào giá trị đã xuất hóa đơn của hợp đồng.";
                    break;
                case CheDoLyDo.HuyThanhToan:
                    hoi = "Hủy khoản thanh toán này?\n\nKhoản đã hủy không tính vào số đã thu; lịch sử vẫn được giữ lại.";
                    break;
                default:
                    if (nudSoTien.Value <= 0)
                    {
                        HienLoi("Số tiền điều chỉnh phải lớn hơn 0.");
                        nudSoTien.Focus();
                        return;
                    }
                    hoi = "Giảm công nợ của hợp đồng " + nudSoTien.Value.ToString("N0") + " đ?\n\nThao tác được ghi vào nhật ký hệ thống.";
                    break;
            }

            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                switch (che)
                {
                    case CheDoLyDo.DoiTrangThaiHoaDon:
                        loi = bus.DoiTrangThaiHoaDon(ma, TrangThaiHoaDonMoi(), lyDo);
                        break;
                    case CheDoLyDo.HuyThanhToan:
                        loi = bus.HuyThanhToan(ma, lyDo);
                        break;
                    default:
                        loi = bus.DieuChinhCongNo(new DieuChinhCongNoInput { MaHD = ma, SoTien = nudSoTien.Value, LyDo = lyDo });
                        break;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLuu.Enabled = true;
            }

            if (loi != null)
            {
                HienLoi(loi);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private string TrangThaiHoaDonMoi()
        {
            switch (cboTrangThai.SelectedIndex)
            {
                case 1: return QuanLyHoaDonThanhToanBUS.HdDaThayThe;
                case 2: return QuanLyHoaDonThanhToanBUS.HdDaDieuChinh;
                default: return QuanLyHoaDonThanhToanBUS.HdHuy;
            }
        }

        private void KhoaForm(string thongBao)
        {
            cboTrangThai.Enabled = false;
            nudSoTien.Enabled = false;
            txtLyDo.Enabled = false;
            btnLuu.Enabled = false;
            HienLoi(thongBao);
        }

        private void HienLoi(string s)
        {
            lblLoi.ForeColor = RoseDam;
            lblLoi.Text = s;
        }
    }
}
