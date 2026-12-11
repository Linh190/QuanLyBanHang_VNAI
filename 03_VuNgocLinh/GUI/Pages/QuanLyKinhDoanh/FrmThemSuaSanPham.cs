using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa sản phẩm của frmQuanLySanPham.
    ///   Thêm mới : new FrmThemSuaSanPham(null)
    ///   Sửa      : new FrmThemSuaSanPham(dong)  → dong là DataRow của danh sách sản phẩm (SanPhamBUS.LayDanhSach).
    /// Thêm mới chỉ chọn được nhóm đang kinh doanh; khi sửa, nhóm hiện tại luôn có trong danh sách (kể cả nhóm đã ngừng).
    /// Sản phẩm đang bán phải thuộc nhóm đang kinh doanh (BUS / DAL kiểm tra lại khi lưu).
    /// Đổi đơn giá mặc định chỉ áp dụng cho báo giá lập sau.
    ///
    /// Giao diện nằm trong FrmThemSuaSanPham.Designer.cs (mở FrmThemSuaSanPham.cs [Design] để kéo thả / chỉnh sửa).
    /// Sau khi lưu thành công, DialogResult = OK và MaSpMoi là MASP vừa thêm / vừa sửa.
    /// </summary>
    public partial class FrmThemSuaSanPham : Form
    {
        private static readonly string[] MaLoai = { SanPhamBUS.LoaiGiaiPhap, SanPhamBUS.LoaiCreditAi, SanPhamBUS.LoaiDichVu };

        private readonly SanPhamBUS bus = new SanPhamBUS();
        private readonly DataRow dongSua;      // null = thêm mới

        public int MaSpMoi { get; private set; }

        /// <summary>Mục của ô chọn nhóm: mã nhóm + chữ hiển thị.</summary>
        private sealed class MucNhom
        {
            public readonly int Ma;
            private readonly string ten;

            public MucNhom(int ma, string ten)
            {
                Ma = ma;
                this.ten = ten;
            }

            public override string ToString()
            {
                return ten;
            }
        }

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaSanPham() : this(null)
        {
        }

        public FrmThemSuaSanPham(DataRow dongSua)
        {
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaSanPham_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            NapNhom();

            if (dongSua == null)
            {
                cboLoai.SelectedIndex = 0;
                cboTrangThai.SelectedIndex = 0;
                if (cboNhom.Items.Count > 0) txtMa.Focus();
                return;
            }

            // ── Chế độ sửa ──
            Text = "Sửa sản phẩm";
            lblTieuDe.Text = "Sửa sản phẩm";
            lblPhuDe.Text = "Cập nhật thông tin sản phẩm. Ô có dấu * là bắt buộc.";

            txtMa.Text = Chuoi("MASPNOIBO");
            txtTen.Text = Chuoi("TENSP");
            txtDonVi.Text = Chuoi("DONVITINH");
            txtMoTa.Text = Chuoi("MOTA");
            cboLoai.SelectedIndex = Math.Max(0, Array.IndexOf(MaLoai, Chuoi("LOAISP")));
            cboTrangThai.SelectedIndex = Chuoi("TRANGTHAI") == SanPhamBUS.NgungBan ? 1 : 0;
            nudDonGia.Value = Gioi(Convert.ToDecimal(dongSua["DONGIAMACDINH"]), nudDonGia.Minimum, nudDonGia.Maximum);
            nudThue.Value = Gioi(Convert.ToDecimal(dongSua["THUESUAT"]), nudThue.Minimum, nudThue.Maximum);
            txtTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucNhom nhom = cboNhom.SelectedItem as MucNhom;
            int iLoai = cboLoai.SelectedIndex;
            int iTt = cboTrangThai.SelectedIndex;
            SanPhamInput sp = new SanPhamInput
            {
                MaSp = dongSua == null ? 0 : Convert.ToInt32(dongSua["MASP"]),
                MaNhom = nhom == null ? 0 : nhom.Ma,
                MaNoiBo = txtMa.Text,
                TenSp = txtTen.Text,
                Loai = iLoai < 0 ? string.Empty : MaLoai[iLoai],
                MoTa = txtMoTa.Text,
                DonViTinh = txtDonVi.Text,
                DonGiaMacDinh = nudDonGia.Value,
                ThueSuat = nudThue.Value,
                TrangThai = iTt == 0 ? SanPhamBUS.DangBan : (iTt == 1 ? SanPhamBUS.NgungBan : string.Empty)
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                if (dongSua == null)
                {
                    int maMoi;
                    loi = bus.ThemSanPham(sp, out maMoi);
                    if (loi == null) MaSpMoi = maMoi;
                }
                else
                {
                    loi = bus.SuaSanPham(sp);
                    if (loi == null) MaSpMoi = sp.MaSp;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLuu.Enabled = true;
            }

            if (loi != null)
            {
                lblLoi.Text = loi;
                return;
            }
            DialogResult = DialogResult.OK;
        }

        // ════════════════════════════════════════════════════════════
        //  NẠP DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private void NapNhom()
        {
            cboNhom.Items.Clear();
            int maHienTai = dongSua == null ? 0 : Convert.ToInt32(dongSua["MANHOM"]);

            try
            {
                foreach (DataRow r in bus.LayNhom().Rows)
                {
                    int ma = Convert.ToInt32(r["MANHOM"]);
                    bool ngung = Convert.ToString(r["TRANGTHAI"]) == NhomGiaiPhapBUS.Ngung;

                    // Thêm mới: chỉ nhóm đang kinh doanh. Sửa: thêm nhóm hiện tại dù đã ngừng.
                    if (ngung && ma != maHienTai) continue;

                    string chu = Convert.ToString(r["TENGIAIPHAP"]) + "  (" + Convert.ToString(r["MAGIAIPHAPNOIBO"]) + ")"
                                 + (ngung ? " – ngừng kinh doanh" : string.Empty);
                    cboNhom.Items.Add(new MucNhom(ma, chu));
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh sách nhóm giải pháp: " + Ngan(ex);
                btnLuu.Enabled = false;
                return;
            }

            if (cboNhom.Items.Count == 0)
            {
                lblLoi.Text = "Chưa có nhóm giải pháp nào đang kinh doanh. Hãy tạo nhóm ở trang Nhóm giải pháp trước.";
                btnLuu.Enabled = false;
                return;
            }

            int vt = 0;
            for (int i = 0; i < cboNhom.Items.Count; i++)
            {
                if (((MucNhom)cboNhom.Items[i]).Ma == maHienTai) { vt = i; break; }
            }
            cboNhom.SelectedIndex = vt;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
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
