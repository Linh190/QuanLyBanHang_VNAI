using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// frmQuanLyNhomGiaiPhap (UC27): Quản lý kinh doanh thêm, sửa, ngừng kinh doanh (hoặc kinh doanh lại) và xóa nhóm giải pháp.
    ///   Ngừng kinh doanh nhóm kéo theo ngừng bán các sản phẩm đang bán của nhóm (có hỏi xác nhận).
    ///   Chỉ xóa được nhóm chưa có sản phẩm nào; nhóm đã có sản phẩm chuyển sang ngừng kinh doanh thay vì xóa.
    /// Chỉ vai trò Quản lý kinh doanh dùng được trang này. Quy tắc nghiệp vụ do NhomGiaiPhapBUS / NhomGiaiPhapDAL quyết định.
    ///
    /// Giao diện nằm trong frmQuanLyNhomGiaiPhap.Designer.cs (mở frmQuanLyNhomGiaiPhap.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe : tiêu đề, dòng cập nhật, nút Thêm nhóm / Làm mới
    ///   pnlLoc    : ô tìm kiếm, lọc trạng thái, số kết quả
    ///   dgvNhom | pnlChiTiet (thông tin chi tiết, nút Sửa / Ngừng kinh doanh (Kinh doanh lại) / Xóa)
    /// Thêm / sửa nhóm: FrmThemSuaNhomGiaiPhap.
    /// </summary>
    public partial class FrmQuanLyNhomGiaiPhap : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);

        private const string TextChuaChon = "Chọn một nhóm giải pháp trong danh sách để xem chi tiết và thao tác.";

        private readonly NhomGiaiPhapBUS bus = new NhomGiaiPhapBUS();

        private DataTable dsNhom;       // toàn bộ nhóm giải pháp
        private bool dangTai;           // đang tải danh sách
        private bool dangNap;           // đang đổ dữ liệu vào lưới / bộ lọc: bỏ qua sự kiện chọn dòng

        public FrmQuanLyNhomGiaiPhap()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmQuanLyNhomGiaiPhap_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThaiLoc.SelectedIndex = 0;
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
            if (dangNap || dsNhom == null) return;
            ApDungBoLoc(LayMaNhomDangChon());
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || dsNhom == null) return;
            ApDungBoLoc(LayMaNhomDangChon());
        }

        private void dgvNhom_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
        }

        private void dgvNhom_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (btnSua.Enabled) btnSua_Click(sender, EventArgs.Empty);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmThemSuaNhomGiaiPhap f = new FrmThemSuaNhomGiaiPhap(null))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                // Bỏ bộ lọc để nhóm vừa thêm chắc chắn hiện trong danh sách
                dangNap = true;
                txtTimKiem.Text = string.Empty;
                cboTrangThaiLoc.SelectedIndex = 0;
                dangNap = false;

                TaiDuLieu(f.MaNhomMoi);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            using (FrmThemSuaNhomGiaiPhap f = new FrmThemSuaNhomGiaiPhap(r))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                TaiDuLieu(f.MaNhomMoi);
            }
        }

        private void btnNgung_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            bool dangKinhDoanh = Chuoi(r, "TRANGTHAI") == NhomGiaiPhapBUS.DangKinhDoanh;
            int maNhom = Convert.ToInt32(r["MANHOM"]);
            string ten = Chuoi(r, "TENGIAIPHAP");

            string hoi;
            if (dangKinhDoanh)
            {
                hoi = "Ngừng kinh doanh nhóm “" + ten + "”?\n\nNhóm sẽ không còn dùng để lập báo giá mới. "
                      + "Báo giá và đơn hàng đã lập vẫn giữ nguyên.";
                int soDangBan = So(r, "SO_SP_DANG_BAN");
                if (soDangBan > 0)
                    hoi += "\n\n" + soDangBan + " sản phẩm đang bán thuộc nhóm cũng sẽ chuyển sang ngừng bán.";
            }
            else
            {
                hoi = "Kinh doanh lại nhóm “" + ten + "”?\n\nCác sản phẩm đã ngừng bán không tự bán lại; "
                      + "hãy bật bán lại từng sản phẩm ở trang Sản phẩm.";
            }
            if (MessageBox.Show(hoi, dangKinhDoanh ? "Xác nhận ngừng kinh doanh" : "Xác nhận kinh doanh lại",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ThucHien(() => bus.DoiTrangThai(maNhom, dangKinhDoanh), maNhom);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            int maNhom = Convert.ToInt32(r["MANHOM"]);
            string hoi = "Xóa nhóm giải pháp “" + Chuoi(r, "TENGIAIPHAP") + "”?\n\nThao tác này không thể hoàn tác.";
            if (MessageBox.Show(hoi, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
                return;

            ThucHien(() => bus.XoaNhom(maNhom), null);
        }

        /// <summary>Chạy một thao tác của BUS (trả về chuỗi lỗi hoặc null); thành công thì tải lại danh sách và giữ chọn nhóm giuMa.</summary>
        private void ThucHien(Func<string> thaoTac, int? giuMa)
        {
            SetBan(true);
            string loi;
            try
            {
                loi = thaoTac();
            }
            finally
            {
                SetBan(false);
            }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(giuMa);
        }

        private void SetBan(bool ban)
        {
            Cursor = ban ? Cursors.WaitCursor : Cursors.Default;
            btnSua.Enabled = !ban && btnSua.Enabled;
            btnNgung.Enabled = !ban && btnNgung.Enabled;
            btnXoa.Enabled = !ban && btnXoa.Enabled;
            if (!ban) CapNhatNut();
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════

        /// <summary>Trang chỉ dành cho Quản lý kinh doanh. Vai trò khác thì khóa toàn bộ trang; trả về false nếu không được phép.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaQuanLyKinhDoanh) return true;

            pnlNoiDung.Enabled = false;
            pnlLoc.Enabled = false;
            btnThem.Enabled = false;
            btnLamMoi.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh.";
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & LỌC DANH SÁCH
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu(int? giuMaNhom)
        {
            if (dangTai) return;
            dangTai = true;
            btnLamMoi.Enabled = false;

            int? giu = giuMaNhom;
            if (!giu.HasValue) giu = LayMaNhomDangChon();

            try
            {
                DataTable dt = await Task.Run(() => bus.LayDanhSach());
                if (IsDisposed) return;

                dsNhom = dt;
                ApDungBoLoc(giu);

                int soDangKd = 0;
                foreach (DataRow r in dsNhom.Rows)
                {
                    if (Chuoi(r, "TRANGTHAI") == NhomGiaiPhapBUS.DangKinhDoanh) soDangKd++;
                }
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = dsNhom.Rows.Count + " nhóm giải pháp (" + soDangKd + " đang kinh doanh)  ·  cập nhật lúc "
                                + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmQuanLyNhomGiaiPhap] " + ex);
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

        private void ApDungBoLoc(int? giuMaNhom)
        {
            if (dsNhom == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            int iTt = cboTrangThaiLoc.SelectedIndex;        // 0 hoặc -1 = tất cả, 1 = đang kinh doanh, 2 = ngừng
            string ttLoc = iTt == 1 ? NhomGiaiPhapBUS.DangKinhDoanh : (iTt == 2 ? NhomGiaiPhapBUS.Ngung : null);

            dangNap = true;
            dgvNhom.SuspendLayout();
            try
            {
                dgvNhom.Rows.Clear();
                int soHien = 0;
                int hangGiu = -1;

                foreach (DataRow r in dsNhom.Rows)
                {
                    if (ttLoc != null && Chuoi(r, "TRANGTHAI") != ttLoc) continue;
                    if (tuKhoa.Length > 0 && !KhopTuKhoa(r, tuKhoa)) continue;

                    bool ngung = Chuoi(r, "TRANGTHAI") == NhomGiaiPhapBUS.Ngung;
                    int i = dgvNhom.Rows.Add(
                        Chuoi(r, "MAGIAIPHAPNOIBO"),
                        Chuoi(r, "TENGIAIPHAP"),
                        So(r, "SO_SP").ToString(),
                        ngung ? "Ngừng kinh doanh" : "Đang kinh doanh");

                    DataGridViewRow hang = dgvNhom.Rows[i];
                    hang.Tag = r;
                    hang.Cells[1].ToolTipText = Chuoi(r, "TENGIAIPHAP");
                    hang.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    hang.Cells[3].Style.ForeColor = ngung ? Slate : EmeraldDam;
                    if (ngung) hang.Cells[1].Style.ForeColor = Slate;

                    if (giuMaNhom.HasValue && Convert.ToInt32(r["MANHOM"]) == giuMaNhom.Value) hangGiu = i;
                    soHien++;
                }

                dgvNhom.ClearSelection();
                if (dgvNhom.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvNhom.Rows[idx].Selected = true;
                    dgvNhom.CurrentCell = dgvNhom.Rows[idx].Cells[0];
                    if (hangGiu >= 0)
                    {
                        try { dgvNhom.FirstDisplayedScrollingRowIndex = Math.Max(0, idx - 3); }
                        catch (InvalidOperationException) { /* danh sách ngắn, không cần cuộn */ }
                    }
                }

                lblSoKetQua.Text = soHien + " / " + dsNhom.Rows.Count + " nhóm";
            }
            finally
            {
                dgvNhom.ResumeLayout();
                dangNap = false;
            }

            HienThiChiTiet();
        }

        private static bool KhopTuKhoa(DataRow r, string tuKhoa)
        {
            string[] cot = { "MAGIAIPHAPNOIBO", "TENGIAIPHAP", "MOTA" };
            foreach (string c in cot)
            {
                if (Bo(Chuoi(r, c)).Contains(tuKhoa)) return true;
            }
            return false;
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT NHÓM
        // ════════════════════════════════════════════════════════════
        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;

            if (!co)
            {
                lblChuaChon.Text = dsNhom != null && dsNhom.Rows.Count == 0
                    ? "Chưa có nhóm giải pháp nào. Bấm “Thêm nhóm” để tạo nhóm đầu tiên."
                    : TextChuaChon;
                return;
            }

            bool ngung = Chuoi(r, "TRANGTHAI") == NhomGiaiPhapBUS.Ngung;
            int soSp = So(r, "SO_SP");
            int soDangBan = So(r, "SO_SP_DANG_BAN");
            int soBaoGia = So(r, "SO_BAOGIA");

            lblTenNhom.Text = Chuoi(r, "TENGIAIPHAP");
            lblTrangThai.Text = ngung ? "Ngừng kinh doanh" : "Đang kinh doanh";
            lblTrangThai.ForeColor = ngung ? Slate : EmeraldDam;

            lblMa.Text = Chuoi(r, "MAGIAIPHAPNOIBO");
            lblSanPham.Text = soSp == 0 ? "Chưa có sản phẩm" : soDangBan + " đang bán / " + soSp + " sản phẩm";
            lblBaoGia.Text = soBaoGia == 0 ? "Chưa có trong báo giá nào" : "Có trong " + soBaoGia + " báo giá";
            lblNgayTao.Text = r["NGAYTAO"] == DBNull.Value ? "—" : Convert.ToDateTime(r["NGAYTAO"]).ToString("dd/MM/yyyy");
            txtMoTa.Text = Chuoi(r, "MOTA");

            if (soSp > 0)
                lblLuuY.Text = "Nhóm đã có sản phẩm nên không xóa được. Khi không còn kinh doanh, hãy chuyển sang ngừng kinh doanh.";
            else
                lblLuuY.Text = "Nhóm chưa có sản phẩm nào nên có thể xóa.";

            btnNgung.Text = ngung ? "Kinh doanh lại" : "Ngừng kinh doanh";
            btnNgung.ForeColor = ngung ? EmeraldDam : Amber;

            CapNhatNut();
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            btnSua.Enabled = co;
            btnNgung.Enabled = co;
            btnXoa.Enabled = co && So(r, "SO_SP") == 0;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvNhom.SelectedRows.Count == 0) return null;
            return dgvNhom.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaNhomDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MANHOM"]);
        }

        /// <summary>Giá trị số nguyên của một cột; 0 nếu NULL hoặc cột không có.</summary>
        private static int So(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return 0;
            object v = r[cot];
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        /// <summary>Giá trị văn bản của một cột; rỗng nếu NULL hoặc cột không có trong bảng.</summary>
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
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
