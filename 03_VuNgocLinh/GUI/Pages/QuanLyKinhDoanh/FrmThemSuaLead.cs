using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa lead của frmQuanLyLead.
    ///   Thêm mới : new FrmThemSuaLead(null)
    ///   Sửa      : new FrmThemSuaLead(dong)  → dong là DataRow của danh sách lead (QuanLyLeadBUS.LayDanhSach).
    /// Quản lý kinh doanh chọn được nhân viên phụ trách (hoặc để chưa phân công);
    /// nhân viên kinh doanh luôn là người phụ trách lead của chính mình (ô bị khóa).
    /// Trạng thái "Đã chuyển đổi" không chọn ở đây: lead chỉ chuyển đổi bằng nút "Chuyển thành khách hàng".
    ///
    /// Giao diện nằm trong FrmThemSuaLead.Designer.cs (mở FrmThemSuaLead.cs [Design] để kéo thả / chỉnh sửa).
    /// Sau khi lưu thành công, DialogResult = OK và MaLeadMoi là MALEAD vừa thêm / vừa sửa.
    /// </summary>
    public partial class FrmThemSuaLead : Form
    {
        private readonly QuanLyLeadBUS bus = new QuanLyLeadBUS();
        private readonly DataRow dongSua;      // null = thêm mới

        public int MaLeadMoi { get; private set; }

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaLead() : this(null)
        {
        }

        public FrmThemSuaLead(DataRow dongSua)
        {
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaLead_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            NapNhanVien();

            if (dongSua == null)
            {
                cboLoaiDonVi.SelectedIndex = 0;
                cboTrangThai.SelectedIndex = 0;
                txtTenDonVi.Focus();
                return;
            }

            // ── Chế độ sửa ──
            Text = "Sửa lead";
            lblTieuDe.Text = "Sửa lead";
            lblPhuDe.Text = "Cập nhật thông tin lead. Các ô có dấu * là bắt buộc.";
            NapDuLieuSua();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucChonKH nv = cboNhanVien.SelectedItem as MucChonKH;
            int iTt = cboTrangThai.SelectedIndex;
            LeadInput lead = new LeadInput
            {
                MaLead = dongSua == null ? 0 : Convert.ToInt32(dongSua["MALEAD"]),
                MaNV = (nv == null || nv.Ma <= 0) ? (int?)null : nv.Ma,
                TenDonVi = txtTenDonVi.Text,
                LoaiDonVi = cboLoaiDonVi.SelectedIndex == 0 ? "CONG_LAP" : (cboLoaiDonVi.SelectedIndex == 1 ? "TU_THUC" : string.Empty),
                HoTenNguoiLienHe = txtNguoiLienHe.Text,
                Sdt = txtSdt.Text,
                Email = txtEmail.Text,
                NguonLead = cboNguon.Text,
                TrangThai = iTt < 0 ? string.Empty : LeadTen.MaTrangThaiNhap[iTt],
                GhiChu = txtGhiChu.Text
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                if (dongSua == null)
                {
                    int maMoi;
                    loi = bus.ThemLead(lead, out maMoi);
                    if (loi == null) MaLeadMoi = maMoi;
                }
                else
                {
                    loi = bus.SuaLead(lead);
                    if (loi == null) MaLeadMoi = lead.MaLead;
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
            cboNhanVien.Items.Add(new MucChonKH(0, "(Chưa phân công)"));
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

            // Sửa: nhân viên đang phụ trách lead. Thêm mới: nhân viên kinh doanh là chính mình; Quản lý kinh doanh chọn tùy ý.
            int ma = 0;
            string tenDuPhong = string.Empty;
            if (dongSua != null)
            {
                if (dongSua["MANV"] != DBNull.Value)
                {
                    ma = Convert.ToInt32(dongSua["MANV"]);
                    tenDuPhong = Chuoi("TEN_NV");
                }
            }
            else if (bus.LaNhanVienKinhDoanh)
            {
                int? mine = bus.MaNhanVienPhamVi;
                ma = mine.HasValue ? mine.Value : 0;
                tenDuPhong = "Tôi (" + Session.UserName + ")";
            }

            int vt = 0;
            if (ma > 0)
            {
                vt = -1;
                for (int i = 0; i < cboNhanVien.Items.Count; i++)
                {
                    if (((MucChonKH)cboNhanVien.Items[i]).Ma == ma) { vt = i; break; }
                }
                if (vt < 0) vt = cboNhanVien.Items.Add(new MucChonKH(ma, tenDuPhong));
            }
            cboNhanVien.SelectedIndex = vt;

            // Nhân viên kinh doanh luôn là người phụ trách lead của chính mình
            cboNhanVien.Enabled = !bus.LaNhanVienKinhDoanh;
        }

        private void NapDuLieuSua()
        {
            txtTenDonVi.Text = Chuoi("TENDONVI");
            cboLoaiDonVi.SelectedIndex = Chuoi("LOAIDONVI") == "TU_THUC" ? 1 : 0;
            txtNguoiLienHe.Text = Chuoi("HOTENNGUOILIENHE");
            txtSdt.Text = Chuoi("SDT");
            txtEmail.Text = Chuoi("EMAIL");
            cboNguon.Text = Chuoi("NGUONLEAD");
            txtGhiChu.Text = Chuoi("GHICHU");

            int iTt = Array.IndexOf(LeadTen.MaTrangThaiNhap, Chuoi("TRANGTHAI"));
            cboTrangThai.SelectedIndex = iTt < 0 ? 0 : iTt;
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

    /// <summary>Mã ↔ tên hiển thị của trạng thái lead (cùng thứ tự với ComboBox trạng thái trong Designer).</summary>
    internal static class LeadTen
    {
        /// <summary>Các trạng thái chọn được khi thêm / sửa lead (không có DA_CHUYEN_DOI).</summary>
        public static readonly string[] MaTrangThaiNhap = { "MOI_TIEP_NHAN", "DANG_TU_VAN", "TIEM_NANG", "KHONG_PHU_HOP" };

        public static string TrangThai(string ma)
        {
            switch (ma)
            {
                case "MOI_TIEP_NHAN": return "Mới tiếp nhận";
                case "DANG_TU_VAN": return "Đang tư vấn";
                case "TIEM_NANG": return "Tiềm năng";
                case "KHONG_PHU_HOP": return "Không phù hợp";
                case "DA_CHUYEN_DOI": return "Đã chuyển đổi";
                default: return ma ?? string.Empty;
            }
        }

        public static string LoaiDonVi(string ma)
        {
            return ma == "TU_THUC" ? "Tư thục" : "Công lập";
        }
    }
}
