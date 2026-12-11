using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa khách hàng của frmQuanLyKhachHang.
    ///   Thêm mới : new FrmThemSuaKhachHang(null)  → nhập thông tin đơn vị + (tùy chọn) người liên hệ chính.
    ///   Sửa      : new FrmThemSuaKhachHang(dong)  → dong là DataRow của danh sách khách hàng; ẩn phần người liên hệ
    ///              (quản lý riêng trong trang chính) và khóa nhân viên phụ trách (đổi ở mục Phân công khách hàng).
    ///
    /// Giao diện nằm trong FrmThemSuaKhachHang.Designer.cs (mở FrmThemSuaKhachHang.cs [Design] để kéo thả / chỉnh sửa).
    /// Sau khi lưu thành công, DialogResult = OK và MaKHMoi là MAKH vừa thêm / vừa sửa.
    /// </summary>
    public partial class FrmThemSuaKhachHang : Form
    {
        // Chiều cao phần "Người liên hệ chính" (ẩn khi sửa): form thu lại đúng bằng giá trị này
        private const int ChieuCaoNhomLienHe = 148;

        private readonly QuanLyKhachHangBUS bus = new QuanLyKhachHangBUS();
        private readonly QuanLyLeadBUS leadBus = new QuanLyLeadBUS();
        private readonly DataRow dongSua;      // null = thêm mới
        private readonly DataRow dongLead;     // != null: chuyển lead này thành khách hàng (khi đó dongSua luôn null)

        public int MaKHMoi { get; private set; }

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaKhachHang() : this(null)
        {
        }

        public FrmThemSuaKhachHang(DataRow dongSua)
        {
            this.dongSua = dongSua;
            InitializeComponent();
        }

        /// <summary>
        /// Chuyển lead thành khách hàng: dongLead là DataRow của danh sách lead (QuanLyLeadBUS.LayDanhSach).
        /// Điền sẵn thông tin từ lead; bấm Lưu sẽ gọi QuanLyLeadBUS.ChuyenThanhKhachHang.
        /// </summary>
        public FrmThemSuaKhachHang(DataRow dongLead, bool chuyenTuLead)
        {
            this.dongLead = chuyenTuLead ? dongLead : null;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaKhachHang_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            NapNhanVien();

            if (dongSua == null)
            {
                cboLoaiDonVi.SelectedIndex = 0;
                if (dongLead != null) NapTuLead();
                txtTenDonVi.Focus();
                return;
            }

            // ── Chế độ sửa ──
            Text = "Sửa khách hàng";
            lblTieuDe.Text = "Sửa khách hàng";
            lblPhuDe.Text = "Cập nhật thông tin đơn vị. Người liên hệ được quản lý ở khung bên phải của trang.";
            lblNhanVien.Text = "Nhân viên phụ trách (đổi ở mục Phân công khách hàng)";
            NapDuLieuSua();
            AnNhomLienHe();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucChonKH nv = cboNhanVien.SelectedItem as MucChonKH;
            KhachHangInput kh = new KhachHangInput
            {
                MaKH = dongSua == null ? 0 : Convert.ToInt32(dongSua["MAKH"]),
                MaNV = nv == null ? 0 : nv.Ma,
                MaKHNoiBo = txtMaKHNoiBo.Text,
                TenDonVi = txtTenDonVi.Text,
                LoaiDonVi = cboLoaiDonVi.SelectedIndex == 0 ? "CONG_LAP" : (cboLoaiDonVi.SelectedIndex == 1 ? "TU_THUC" : string.Empty),
                CapHoc = cboCapHoc.Text,
                MaSoThue = txtMaSoThue.Text,
                DiaChi = txtDiaChi.Text,
                TinhThanh = txtTinhThanh.Text,
                Sdt = txtSdt.Text,
                Email = txtEmail.Text,
                NguonKhachHang = cboNguon.Text,
                LienHeHoTen = txtLhHoTen.Text,
                LienHeChucVu = txtLhChucVu.Text,
                LienHeSdt = txtLhSdt.Text,
                LienHeEmail = txtLhEmail.Text
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                if (dongSua == null)
                {
                    int maMoi;
                    loi = dongLead != null
                        ? leadBus.ChuyenThanhKhachHang(Convert.ToInt32(dongLead["MALEAD"]), kh, out maMoi)
                        : bus.ThemKhachHang(kh, out maMoi);
                    if (loi == null) MaKHMoi = maMoi;
                }
                else
                {
                    loi = bus.SuaKhachHang(kh);
                    if (loi == null) MaKHMoi = kh.MaKH;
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
        private void NapNhanVien()
        {
            cboNhanVien.Items.Clear();
            try
            {
                foreach (DataRow r in bus.LayNhanVienPhuTrach().Rows)
                {
                    cboNhanVien.Items.Add(new MucChonKH(
                        Convert.ToInt32(r["MANV"]),
                        Convert.ToString(r["HOTEN"]) + "  (" + Convert.ToString(r["MANVNOIBO"]) + ")"));
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh sách nhân viên: " + Ngan(ex);
            }

            // Sửa: nhân viên đang phụ trách. Thêm mới: nhân viên kinh doanh tự chọn chính mình; Quản lý kinh doanh phải chọn.
            int ma = 0;
            string tenDuPhong = string.Empty;
            if (dongSua != null)
            {
                ma = Convert.ToInt32(dongSua["MANV"]);
                tenDuPhong = Convert.ToString(dongSua["TEN_NV"]);
            }
            else if (dongLead != null && dongLead["MANV"] != DBNull.Value)
            {
                ma = Convert.ToInt32(dongLead["MANV"]);
                tenDuPhong = ChuoiLead("TEN_NV");
            }
            else if (bus.LaNhanVienKinhDoanh)
            {
                int? mine = bus.MaNhanVienPhamVi;
                ma = mine.HasValue ? mine.Value : 0;
                tenDuPhong = "Tôi (" + Session.UserName + ")";
            }

            if (ma > 0)
            {
                int vt = -1;
                for (int i = 0; i < cboNhanVien.Items.Count; i++)
                {
                    if (((MucChonKH)cboNhanVien.Items[i]).Ma == ma) { vt = i; break; }
                }
                if (vt < 0) vt = cboNhanVien.Items.Add(new MucChonKH(ma, tenDuPhong));
                cboNhanVien.SelectedIndex = vt;
            }

            // Chỉ Quản lý kinh doanh được chọn người phụ trách, và chỉ khi thêm mới
            cboNhanVien.Enabled = dongSua == null && !bus.LaNhanVienKinhDoanh;
        }

        private void NapDuLieuSua()
        {
            txtTenDonVi.Text = Chuoi("TENDONVI");
            cboLoaiDonVi.SelectedIndex = Chuoi("LOAIDONVI") == "TU_THUC" ? 1 : 0;
            cboCapHoc.Text = Chuoi("CAPHOC");
            txtMaSoThue.Text = Chuoi("MASOTHUE");
            txtMaKHNoiBo.Text = Chuoi("MAKHNOIBO");
            txtDiaChi.Text = Chuoi("DIACHI");
            txtTinhThanh.Text = Chuoi("TINHTHANH");
            txtSdt.Text = Chuoi("SDT");
            txtEmail.Text = Chuoi("EMAIL");
            cboNguon.Text = Chuoi("NGUONKHACHHANG");
        }

        /// <summary>
        /// Chuyển lead: điền sẵn thông tin lead. SĐT / email của lead là của người liên hệ nên điền vào nhóm
        /// "Người liên hệ chính"; thông tin chung của đơn vị (mã số thuế, địa chỉ...) để người dùng bổ sung.
        /// </summary>
        private void NapTuLead()
        {
            Text = "Chuyển lead thành khách hàng";
            lblTieuDe.Text = "Chuyển lead thành khách hàng";
            lblPhuDe.Text = "Bổ sung thông tin còn thiếu (mã số thuế, địa chỉ...). Ô có dấu * là bắt buộc.";

            txtTenDonVi.Text = ChuoiLead("TENDONVI");
            cboLoaiDonVi.SelectedIndex = ChuoiLead("LOAIDONVI") == "TU_THUC" ? 1 : 0;
            cboNguon.Text = ChuoiLead("NGUONLEAD");
            txtLhHoTen.Text = ChuoiLead("HOTENNGUOILIENHE");
            txtLhSdt.Text = ChuoiLead("SDT");
            txtLhEmail.Text = ChuoiLead("EMAIL");
        }

        private string ChuoiLead(string cot)
        {
            object v = dongLead[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
        }

        /// <summary>Sửa khách hàng: ẩn nhóm người liên hệ và thu nhỏ form (lblLoi, nút Lưu / Hủy neo đáy nên tự dời lên).</summary>
        private void AnNhomLienHe()
        {
            lblLienHeTieuDe.Visible = false;
            vachKe.Visible = false;
            lblLhHoTen.Visible = false;
            txtLhHoTen.Visible = false;
            lblLhChucVu.Visible = false;
            txtLhChucVu.Visible = false;
            lblLhSdt.Visible = false;
            txtLhSdt.Visible = false;
            lblLhEmail.Visible = false;
            txtLhEmail.Visible = false;
            ClientSize = new System.Drawing.Size(ClientSize.Width, ClientSize.Height - ChieuCaoNhomLienHe);
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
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
