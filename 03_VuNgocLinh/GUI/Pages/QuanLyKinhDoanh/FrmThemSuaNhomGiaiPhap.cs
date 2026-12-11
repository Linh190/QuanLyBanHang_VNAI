using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa nhóm giải pháp của frmQuanLyNhomGiaiPhap.
    ///   Thêm mới : new FrmThemSuaNhomGiaiPhap(null)
    ///   Sửa      : new FrmThemSuaNhomGiaiPhap(dong)  → dong là DataRow của danh sách nhóm (NhomGiaiPhapBUS.LayDanhSach).
    /// Chuyển nhóm sang "Ngừng kinh doanh" sẽ ngừng bán luôn các sản phẩm đang bán của nhóm (có hỏi xác nhận).
    ///
    /// Giao diện nằm trong FrmThemSuaNhomGiaiPhap.Designer.cs (mở FrmThemSuaNhomGiaiPhap.cs [Design] để kéo thả / chỉnh sửa).
    /// Sau khi lưu thành công, DialogResult = OK và MaNhomMoi là MANHOM vừa thêm / vừa sửa.
    /// </summary>
    public partial class FrmThemSuaNhomGiaiPhap : Form
    {
        private readonly NhomGiaiPhapBUS bus = new NhomGiaiPhapBUS();
        private readonly DataRow dongSua;      // null = thêm mới

        public int MaNhomMoi { get; private set; }

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaNhomGiaiPhap() : this(null)
        {
        }

        public FrmThemSuaNhomGiaiPhap(DataRow dongSua)
        {
            this.dongSua = dongSua;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaNhomGiaiPhap_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (dongSua == null)
            {
                cboTrangThai.SelectedIndex = 0;
                txtMa.Focus();
                return;
            }

            // ── Chế độ sửa ──
            Text = "Sửa nhóm giải pháp";
            lblTieuDe.Text = "Sửa nhóm giải pháp";
            lblPhuDe.Text = "Cập nhật thông tin nhóm. Ô có dấu * là bắt buộc.";
            txtMa.Text = Chuoi("MAGIAIPHAPNOIBO");
            txtTen.Text = Chuoi("TENGIAIPHAP");
            txtMoTa.Text = Chuoi("MOTA");
            cboTrangThai.SelectedIndex = Chuoi("TRANGTHAI") == NhomGiaiPhapBUS.Ngung ? 1 : 0;
            txtTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            string trangThai = cboTrangThai.SelectedIndex == 0 ? NhomGiaiPhapBUS.DangKinhDoanh
                             : (cboTrangThai.SelectedIndex == 1 ? NhomGiaiPhapBUS.Ngung : string.Empty);

            // Chuyển nhóm đang kinh doanh sang ngừng: báo trước việc ngừng bán các sản phẩm đang bán của nhóm
            if (dongSua != null && Chuoi("TRANGTHAI") == NhomGiaiPhapBUS.DangKinhDoanh && trangThai == NhomGiaiPhapBUS.Ngung)
            {
                int soDangBan = dongSua.Table.Columns.Contains("SO_SP_DANG_BAN") && dongSua["SO_SP_DANG_BAN"] != DBNull.Value
                    ? Convert.ToInt32(dongSua["SO_SP_DANG_BAN"]) : 0;
                if (soDangBan > 0 && MessageBox.Show(
                        "Nhóm đang có " + soDangBan + " sản phẩm đang bán. Khi ngừng kinh doanh nhóm, các sản phẩm này cũng chuyển sang ngừng bán.\n\nTiếp tục lưu?",
                        "Xác nhận ngừng kinh doanh", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            NhomGiaiPhapInput nhom = new NhomGiaiPhapInput
            {
                MaNhom = dongSua == null ? 0 : Convert.ToInt32(dongSua["MANHOM"]),
                MaNoiBo = txtMa.Text,
                TenGiaiPhap = txtTen.Text,
                MoTa = txtMoTa.Text,
                TrangThai = trangThai
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                if (dongSua == null)
                {
                    int maMoi;
                    loi = bus.ThemNhom(nhom, out maMoi);
                    if (loi == null) MaNhomMoi = maMoi;
                }
                else
                {
                    loi = bus.SuaNhom(nhom);
                    if (loi == null) MaNhomMoi = nhom.MaNhom;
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
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private string Chuoi(string cot)
        {
            if (dongSua == null || !dongSua.Table.Columns.Contains(cot)) return string.Empty;
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }
    }
}
