using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Tạo / Sửa cơ hội kinh doanh của frmQuanLyCoHoi (chỉ Quản lý kinh doanh).
    ///   Tạo mới : new FrmThemSuaCoHoi(null)
    ///   Sửa     : new FrmThemSuaCoHoi(dong) — dong là một dòng của QuanLyCoHoiBUS.LayDanhSach (cơ hội đang mở).
    ///             Khách hàng và nhân viên phụ trách bị khóa (đổi người phụ trách ở mục Nhân viên kinh doanh).
    ///
    /// Giao diện nằm trong FrmThemSuaCoHoi.Designer.cs (mở FrmThemSuaCoHoi.cs [Design] để kéo thả / chỉnh sửa).
    /// Sau khi lưu thành công, DialogResult = OK và MaCoHoi là MACH vừa tạo / vừa sửa.
    /// </summary>
    public partial class FrmThemSuaCoHoi : Form
    {
        private readonly QuanLyCoHoiBUS bus = new QuanLyCoHoiBUS();
        private readonly DataRow dongSua;      // null = tạo mới

        public int MaCoHoi { get; private set; }

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaCoHoi() : this(null)
        {
        }

        public FrmThemSuaCoHoi(DataRow dongSua)
        {
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaCoHoi_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            bool sua = dongSua != null;
            if (!NapDanhMuc(sua)) return;

            if (!sua)
            {
                cboGiaiDoan.Text = "Tiếp cận";
                dtpNgayChot.Value = DateTime.Today.AddDays(30);
                dtpNgayChot.Checked = true;
                txtTenCoHoi.Focus();
                return;
            }

            // ── Chế độ sửa ──
            Text = "Sửa cơ hội";
            lblTieuDe.Text = "Sửa cơ hội";
            lblPhuDe.Text = "Cập nhật thông tin cơ hội đang mở. Khách hàng và người phụ trách không đổi ở đây.";
            lblKhachHang.Text = "Khách hàng";
            lblNhanVien.Text = "Nhân viên phụ trách";

            txtTenCoHoi.Text = Chuoi("TENCOHOI");
            cboGiaiDoan.Text = Chuoi("GIAIDOAN");
            cboNguon.Text = Chuoi("NGUONCOHOI");
            txtNhuCau.Text = Chuoi("NHUCAU");
            txtGhiChu.Text = Chuoi("GHICHU");

            decimal gt = dongSua["GIATRIDUKIEN"] == DBNull.Value ? 0m : Convert.ToDecimal(dongSua["GIATRIDUKIEN"]);
            nudGiaTri.Value = Math.Min(Math.Max(gt, nudGiaTri.Minimum), nudGiaTri.Maximum);

            decimal tl = dongSua["TYLETHANHCONG"] == DBNull.Value ? 0m : Convert.ToDecimal(dongSua["TYLETHANHCONG"]);
            nudTyLe.Value = Math.Min(Math.Max(Math.Round(tl), nudTyLe.Minimum), nudTyLe.Maximum);

            if (dongSua["NGAYDUKIENCHOT"] == DBNull.Value)
            {
                dtpNgayChot.Checked = false;
            }
            else
            {
                dtpNgayChot.Value = Convert.ToDateTime(dongSua["NGAYDUKIENCHOT"]).Date;
                dtpNgayChot.Checked = true;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;
            bool sua = dongSua != null;

            CoHoiInput ch = new CoHoiInput
            {
                MaCH = sua ? Convert.ToInt32(dongSua["MACH"]) : 0,
                TenCoHoi = txtTenCoHoi.Text,
                NhuCau = txtNhuCau.Text,
                GiaTriDuKien = nudGiaTri.Value,
                NgayDuKienChot = dtpNgayChot.Checked ? (DateTime?)dtpNgayChot.Value.Date : null,
                GiaiDoan = cboGiaiDoan.Text,
                TyLeThanhCong = nudTyLe.Value,
                NguonCoHoi = cboNguon.Text,
                GhiChu = txtGhiChu.Text,
                DanhSachMaSP = LaySanPhamDaTich()
            };

            if (!sua)
            {
                MucChonKH kh = ChonTheoChu(cboKhachHang);
                MucChonKH nv = cboNhanVien.SelectedItem as MucChonKH;
                ch.MaKH = kh == null ? 0 : kh.Ma;
                ch.MaNVPhuTrach = nv == null ? 0 : nv.Ma;
            }

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                if (sua)
                {
                    loi = bus.SuaCoHoi(ch);
                    if (loi == null) MaCoHoi = ch.MaCH;
                }
                else
                {
                    int maMoi;
                    loi = bus.ThemCoHoi(ch, out maMoi);
                    if (loi == null) MaCoHoi = maMoi;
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
        //  NẠP DANH MỤC
        // ════════════════════════════════════════════════════════════
        /// <summary>Nạp khách hàng, nhân viên phụ trách và sản phẩm. Trả về false (và khóa nút Lưu) nếu không tải được.</summary>
        private bool NapDanhMuc(bool sua)
        {
            int maCH = sua ? Convert.ToInt32(dongSua["MACH"]) : 0;
            try
            {
                DataTable kh = bus.LayKhachHang();
                DataTable nv = bus.LayNhanVienPhuTrach();
                DataTable sp = bus.LaySanPham(maCH);
                DataTable daChon = sua ? bus.LaySanPhamDaChon(maCH) : null;

                // ── Khách hàng ──
                cboKhachHang.Items.Clear();
                foreach (DataRow r in kh.Rows)
                {
                    string ma = r["MAKHNOIBO"] == DBNull.Value ? string.Empty : "  (" + Convert.ToString(r["MAKHNOIBO"]) + ")";
                    cboKhachHang.Items.Add(new MucChonKH(Convert.ToInt32(r["MAKH"]), Convert.ToString(r["TENDONVI"]) + ma));
                }

                // ── Nhân viên phụ trách ──
                cboNhanVien.Items.Clear();
                foreach (DataRow r in nv.Rows)
                {
                    cboNhanVien.Items.Add(new MucChonKH(
                        Convert.ToInt32(r["MANV"]),
                        Convert.ToString(r["HOTEN"]) + "  (" + Convert.ToString(r["MANVNOIBO"]) + ")"));
                }

                if (sua)
                {
                    ChonHoacThem(cboKhachHang, Convert.ToInt32(dongSua["MAKH"]), Chuoi("TENDONVI"));
                    ChonHoacThem(cboNhanVien, Convert.ToInt32(dongSua["MANV"]), Chuoi("TEN_NV"));
                }
                cboKhachHang.Enabled = !sua;
                cboNhanVien.Enabled = !sua;

                // ── Sản phẩm quan tâm ──
                HashSet<int> da = new HashSet<int>();
                if (daChon != null)
                {
                    foreach (DataRow r in daChon.Rows) da.Add(Convert.ToInt32(r["MASP"]));
                }
                clbSanPham.Items.Clear();
                foreach (DataRow r in sp.Rows)
                {
                    int masp = Convert.ToInt32(r["MASP"]);
                    string ma = r["MASPNOIBO"] == DBNull.Value ? string.Empty : "  (" + Convert.ToString(r["MASPNOIBO"]) + ")";
                    clbSanPham.Items.Add(new MucChonKH(masp, Convert.ToString(r["TENSP"]) + ma), da.Contains(masp));
                }
                return true;
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh mục: " + Ngan(ex);
                btnLuu.Enabled = false;
                return false;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private List<int> LaySanPhamDaTich()
        {
            List<int> ds = new List<int>();
            foreach (object o in clbSanPham.CheckedItems)
            {
                MucChonKH m = o as MucChonKH;
                if (m != null) ds.Add(m.Ma);
            }
            return ds;
        }

        /// <summary>Mục đang chọn của ComboBox; nếu chỉ gõ chữ khớp đúng tên một mục thì lấy mục đó.</summary>
        private static MucChonKH ChonTheoChu(ComboBox cbo)
        {
            MucChonKH m = cbo.SelectedItem as MucChonKH;
            if (m != null) return m;

            string t = (cbo.Text ?? string.Empty).Trim();
            if (t.Length == 0) return null;
            foreach (object o in cbo.Items)
            {
                MucChonKH x = o as MucChonKH;
                if (x != null && string.Equals(x.Ten, t, StringComparison.CurrentCultureIgnoreCase)) return x;
            }
            return null;
        }

        /// <summary>Chọn mục có mã ma; nếu danh sách không có (ví dụ khách đã ngừng giao dịch) thì thêm vào bằng tên dự phòng.</summary>
        private static void ChonHoacThem(ComboBox cbo, int ma, string tenDuPhong)
        {
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                MucChonKH m = cbo.Items[i] as MucChonKH;
                if (m != null && m.Ma == ma) { cbo.SelectedIndex = i; return; }
            }
            cbo.SelectedIndex = cbo.Items.Add(new MucChonKH(ma, tenDuPhong));
        }

        private string Chuoi(string cot)
        {
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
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
