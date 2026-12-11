using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa gói giá của frmQuanLyGoiGia.
    ///   Thêm mới : new FrmThemSuaGoiGia(null)
    ///   Sửa      : new FrmThemSuaGoiGia(dong)  → dong là DataRow của danh sách gói giá (GoiGiaBUS.LayDanhSach).
    /// Thêm mới chỉ chọn được sản phẩm đang bán; khi sửa, sản phẩm của gói được giữ nguyên (không đổi được).
    /// Ô nhập theo loại sản phẩm: phần mềm giải pháp nhập số học sinh, giáo viên tối đa; gói Credit AI nhập số Credit;
    /// dịch vụ không dùng các ô này. Để trống là không giới hạn. BUS / DAL kiểm tra lại khi lưu.
    /// Đổi đơn giá chỉ áp dụng cho báo giá lập sau.
    ///
    /// Giao diện nằm trong FrmThemSuaGoiGia.Designer.cs (mở FrmThemSuaGoiGia.cs [Design] để kéo thả / chỉnh sửa).
    /// Sau khi lưu thành công, DialogResult = OK và MaGoiMoi là MAGOIGIA vừa thêm / vừa sửa.
    /// </summary>
    public partial class FrmThemSuaGoiGia : Form
    {
        private static readonly CultureInfo ViVn = new CultureInfo("vi-VN");

        private readonly GoiGiaBUS bus = new GoiGiaBUS();
        private readonly DataRow dongSua;      // null = thêm mới

        public int MaGoiMoi { get; private set; }

        /// <summary>Mục của ô chọn sản phẩm: mã sản phẩm, loại + chữ hiển thị.</summary>
        private sealed class MucSanPham
        {
            public readonly int Ma;
            public readonly string Loai;
            private readonly string ten;

            public MucSanPham(int ma, string loai, string ten)
            {
                Ma = ma;
                Loai = loai;
                this.ten = ten;
            }

            public override string ToString()
            {
                return ten;
            }
        }

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaGoiGia() : this(null)
        {
        }

        public FrmThemSuaGoiGia(DataRow dongSua)
        {
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaGoiGia_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            NapSanPham();

            if (dongSua == null)
            {
                cboTrangThai.SelectedIndex = 0;
                if (cboSanPham.Items.Count > 0) txtTen.Focus();
                return;
            }

            // ── Chế độ sửa ──
            Text = "Sửa gói giá";
            lblTieuDe.Text = "Sửa gói giá";
            lblPhuDe.Text = "Cập nhật thông tin gói giá. Sản phẩm của gói không đổi được.";

            txtTen.Text = Chuoi("TENGOI");
            if (txtHocSinh.Enabled) txtHocSinh.Text = SoHienThi("SOHOCSINHTOIDA");
            if (txtGiaoVien.Enabled) txtGiaoVien.Text = SoHienThi("SOGIAOVIENTOIDA");
            if (txtCredit.Enabled) txtCredit.Text = SoHienThi("SOCREDIT");
            txtThoiHan.Text = SoHienThi("THOIHANTHANG");
            cboTrangThai.SelectedIndex = Chuoi("TRANGTHAI") == GoiGiaBUS.Ngung ? 1 : 0;
            nudDonGia.Value = Gioi(Dec("DONGIA"), nudDonGia.Minimum, nudDonGia.Maximum);
            nudHanMuc.Value = Gioi(Dec("HANMUCGIAMGIA"), nudHanMuc.Minimum, nudHanMuc.Maximum);
            txtTen.Focus();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatOTheoLoai();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucSanPham sp = cboSanPham.SelectedItem as MucSanPham;
            if (sp == null)
            {
                lblLoi.Text = "Hãy chọn sản phẩm của gói giá.";
                return;
            }

            int? hs, gv, th, cr;
            string loi;
            if (!DocSo(txtHocSinh, "Số học sinh tối đa", out hs, out loi)
                || !DocSo(txtGiaoVien, "Số giáo viên tối đa", out gv, out loi)
                || !DocSo(txtThoiHan, "Thời hạn (tháng)", out th, out loi)
                || !DocSo(txtCredit, "Số Credit", out cr, out loi))
            {
                lblLoi.Text = loi;
                return;
            }

            int iTt = cboTrangThai.SelectedIndex;
            GoiGiaInput g = new GoiGiaInput
            {
                MaGoi = dongSua == null ? 0 : Convert.ToInt32(dongSua["MAGOIGIA"]),
                MaSp = sp.Ma,
                TenGoi = txtTen.Text,
                SoHocSinhToiDa = hs,
                SoGiaoVienToiDa = gv,
                ThoiHanThang = th,
                SoCredit = cr,
                DonGia = nudDonGia.Value,
                HanMucGiamGia = nudHanMuc.Value,
                TrangThai = iTt == 0 ? GoiGiaBUS.ApDung : (iTt == 1 ? GoiGiaBUS.Ngung : string.Empty)
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loiLuu;
            try
            {
                if (dongSua == null)
                {
                    int maMoi;
                    loiLuu = bus.ThemGoiGia(g, out maMoi);
                    if (loiLuu == null) MaGoiMoi = maMoi;
                }
                else
                {
                    loiLuu = bus.SuaGoiGia(g);
                    if (loiLuu == null) MaGoiMoi = g.MaGoi;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLuu.Enabled = true;
            }

            if (loiLuu != null)
            {
                lblLoi.Text = loiLuu;
                return;
            }
            DialogResult = DialogResult.OK;
        }

        // ════════════════════════════════════════════════════════════
        //  NẠP DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private void NapSanPham()
        {
            cboSanPham.Items.Clear();

            // Sửa: chỉ có sản phẩm hiện tại của gói, không đổi được
            if (dongSua != null)
            {
                cboSanPham.Items.Add(new MucSanPham(
                    Convert.ToInt32(dongSua["MASP"]), Chuoi("LOAISP"),
                    Chuoi("TENSP") + "  (" + Chuoi("MASPNOIBO") + ")"));
                cboSanPham.SelectedIndex = 0;
                cboSanPham.Enabled = false;
                return;
            }

            try
            {
                // Thêm mới: chỉ sản phẩm đang bán
                foreach (DataRow r in bus.LaySanPham().Rows)
                {
                    if (Convert.ToString(r["TRANGTHAI"]) != SanPhamBUS.DangBan) continue;
                    cboSanPham.Items.Add(new MucSanPham(
                        Convert.ToInt32(r["MASP"]), Convert.ToString(r["LOAISP"]),
                        Convert.ToString(r["TENSP"]) + "  (" + Convert.ToString(r["MASPNOIBO"]) + ")"));
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh sách sản phẩm: " + Ngan(ex);
                btnLuu.Enabled = false;
                return;
            }

            if (cboSanPham.Items.Count == 0)
            {
                lblLoi.Text = "Chưa có sản phẩm nào đang bán. Hãy tạo sản phẩm ở trang Sản phẩm trước.";
                btnLuu.Enabled = false;
                return;
            }
            cboSanPham.SelectedIndex = 0;
        }

        /// <summary>Bật / tắt các ô nhập theo loại sản phẩm đang chọn (ô bị tắt được xóa trống).</summary>
        private void CapNhatOTheoLoai()
        {
            MucSanPham sp = cboSanPham.SelectedItem as MucSanPham;
            string loai = sp == null ? string.Empty : sp.Loai;

            bool giaiPhap = loai == SanPhamBUS.LoaiGiaiPhap;
            bool credit = loai == SanPhamBUS.LoaiCreditAi;

            txtHocSinh.Enabled = giaiPhap;
            txtGiaoVien.Enabled = giaiPhap;
            txtCredit.Enabled = credit;
            if (!giaiPhap) { txtHocSinh.Clear(); txtGiaoVien.Clear(); }
            if (!credit) txtCredit.Clear();

            lblCredit.Text = credit ? "Số Credit của gói *" : "Số Credit của gói";

            string huongDan;
            if (giaiPhap)
                huongDan = "Nhập số học sinh, giáo viên tối đa và thời hạn; để trống là không giới hạn.";
            else if (credit)
                huongDan = "Gói Credit AI: nhập số Credit của gói và thời hạn sử dụng.";
            else
                huongDan = "Dịch vụ: chỉ cần tên gói và đơn giá; thời hạn để trống nếu không có.";
            lblHuongDan.Text = huongDan + " Đổi đơn giá chỉ áp dụng cho báo giá lập sau.";
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════

        /// <summary>Đọc ô số nguyên dương (cho phép dấu chấm / phẩy ngăn cách nghìn); để trống = null.</summary>
        private static bool DocSo(TextBox t, string ten, out int? v, out string loi)
        {
            v = null;
            loi = null;
            string s = (t.Text ?? string.Empty).Trim().Replace(".", string.Empty).Replace(",", string.Empty).Replace(" ", string.Empty);
            if (s.Length == 0) return true;

            int n;
            if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out n) || n <= 0)
            {
                loi = ten + " phải là số nguyên lớn hơn 0 (hoặc để trống).";
                return false;
            }
            v = n;
            return true;
        }

        private string SoHienThi(string cot)
        {
            if (dongSua == null || !dongSua.Table.Columns.Contains(cot)) return string.Empty;
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToInt32(v).ToString("N0", ViVn);
        }

        private decimal Dec(string cot)
        {
            if (dongSua == null || !dongSua.Table.Columns.Contains(cot)) return 0m;
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }

        private string Chuoi(string cot)
        {
            if (dongSua == null || !dongSua.Table.Columns.Contains(cot)) return string.Empty;
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static decimal Gioi(decimal v, decimal min, decimal max)
        {
            return v < min ? min : (v > max ? max : v);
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
