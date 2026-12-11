using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại "Lịch hẹn &amp; chăm sóc" của một khách hàng (mở từ frmQuanLyKhachHang).
    /// Hiển thị các lịch hẹn của khách hàng (bảng HOATDONG) và cho Thêm / Sửa / Hoàn thành / Hủy lịch / Xóa.
    ///   new FrmLichHenChamSoc(maKH, tenDonVi, maNVPhuTrachKhachHang)
    /// Việc thêm / sửa thực hiện trong FrmThemSuaLichHen; phân quyền và kiểm tra dữ liệu do LichHenKhachHangBUS quyết định.
    ///
    /// Giao diện nằm trong FrmLichHenChamSoc.Designer.cs (mở FrmLichHenChamSoc.cs [Design] để kéo thả / chỉnh sửa).
    /// </summary>
    public partial class FrmLichHenChamSoc : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);

        private const string TextChuaChon = "Chọn một lịch hẹn trong danh sách để xem chi tiết.";

        private readonly LichHenKhachHangBUS bus = new LichHenKhachHangBUS();
        private readonly int maKH;
        private readonly string tenDonVi;
        private readonly int maNVMacDinh;
        private bool dangNap;       // đang đổ dữ liệu vào lưới: bỏ qua sự kiện chọn dòng

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmLichHenChamSoc() : this(0, string.Empty, 0)
        {
        }

        public FrmLichHenChamSoc(int maKH, string tenDonVi, int maNVMacDinh)
        {
            this.maKH = maKH;
            this.tenDonVi = tenDonVi ?? string.Empty;
            this.maNVMacDinh = maNVMacDinh;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmLichHenChamSoc_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            lblPhuDe.Text = "Khách hàng: " + tenDonVi;
            TaiDuLieu(null);
        }

        private void dgvLichHen_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
            CapNhatNut();
        }

        private void dgvLichHen_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnSua_Click(sender, EventArgs.Empty);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            MoHopThoai(null, null);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            MoHopThoai(r, null);
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            MoHopThoai(r, LichHenKhachHangBUS.HoanThanh);
        }

        private void btnHuyLich_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;
            MoHopThoai(r, LichHenKhachHangBUS.Huy);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = LayDongDangChon();
            if (r == null) return;

            string tieuDe = Chuoi(r, "TIEUDE");
            if (MessageBox.Show("Xóa lịch hẹn “" + tieuDe + "”?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi = bus.Xoa(maKH, Convert.ToInt32(r["MAHOATDONG"]));
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieu(null);
        }

        // ════════════════════════════════════════════════════════════
        //  THÊM / SỬA / HOÀN THÀNH / HỦY (dùng chung FrmThemSuaLichHen)
        // ════════════════════════════════════════════════════════════
        private void MoHopThoai(DataRow dong, string trangThaiMacDinh)
        {
            int? giu = dong == null ? LayMaDangChon() : Convert.ToInt32(dong["MAHOATDONG"]);
            using (FrmThemSuaLichHen f = new FrmThemSuaLichHen(maKH, tenDonVi, maNVMacDinh, dong, trangThaiMacDinh))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDuLieu(giu);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        private void TaiDuLieu(int? giuMa)
        {
            DataTable dt;
            Cursor = Cursors.WaitCursor;
            try
            {
                dt = bus.LayDanhSach(maKH);
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được lịch hẹn: " + Ngan(ex);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            lblLoi.Text = string.Empty;

            int sapToi = 0;
            dangNap = true;
            dgvLichHen.SuspendLayout();
            try
            {
                dgvLichHen.Rows.Clear();
                int hangGiu = -1;

                foreach (DataRow r in dt.Rows)
                {
                    string tt = Chuoi(r, "TRANGTHAI");
                    bool lenLich = tt == LichHenKhachHangBUS.LenLich;
                    DateTime? dk = r["THOIGIANDUKIEN"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["THOIGIANDUKIEN"]);
                    bool quaHan = lenLich && dk.HasValue && dk.Value < DateTime.Now;
                    if (lenLich) sapToi++;

                    int i = dgvLichHen.Rows.Add(
                        dk.HasValue ? dk.Value.ToString("dd/MM/yyyy HH:mm") : "—",
                        LichHenTen.Loai(Chuoi(r, "LOAIHOATDONG")),
                        Chuoi(r, "TIEUDE"),
                        Chuoi(r, "TEN_NV"),
                        quaHan ? "Quá hạn" : LichHenTen.TrangThai(tt));

                    DataGridViewRow hang = dgvLichHen.Rows[i];
                    hang.Tag = r;
                    hang.Cells[2].ToolTipText = Chuoi(r, "TIEUDE");
                    hang.Cells[4].Style.ForeColor = quaHan ? RoseDam
                        : (lenLich ? Indigo : (tt == LichHenKhachHangBUS.HoanThanh ? EmeraldDam : Slate));

                    if (giuMa.HasValue && Convert.ToInt32(r["MAHOATDONG"]) == giuMa.Value) hangGiu = i;
                }

                dgvLichHen.ClearSelection();
                if (dgvLichHen.Rows.Count > 0)
                {
                    int idx = hangGiu >= 0 ? hangGiu : 0;
                    dgvLichHen.Rows[idx].Selected = true;
                    dgvLichHen.CurrentCell = dgvLichHen.Rows[idx].Cells[0];
                }
            }
            finally
            {
                dgvLichHen.ResumeLayout();
                dangNap = false;
            }

            lblDem.Text = dt.Rows.Count + " lịch hẹn  ·  " + sapToi + " chưa thực hiện";
            HienThiChiTiet();
            CapNhatNut();
        }

        private void HienThiChiTiet()
        {
            DataRow r = LayDongDangChon();
            if (r == null)
            {
                txtChiTiet.Text = dgvLichHen.Rows.Count == 0
                    ? "Chưa có lịch hẹn nào. Bấm “Thêm lịch hẹn” để tạo mới."
                    : TextChuaChon;
                return;
            }

            StringBuilder sb = new StringBuilder();
            DongChiTiet(sb, "Nội dung", Chuoi(r, "NOIDUNG"));
            DongChiTiet(sb, "Người tham dự", Chuoi(r, "NGUOITHAMDU"));
            DongChiTiet(sb, "Cơ hội liên quan", Chuoi(r, "TENCOHOI"));
            if (r["THOIGIANHOANTAT"] != DBNull.Value)
                DongChiTiet(sb, "Hoàn tất lúc", Convert.ToDateTime(r["THOIGIANHOANTAT"]).ToString("dd/MM/yyyy HH:mm"));
            DongChiTiet(sb, Chuoi(r, "TRANGTHAI") == LichHenKhachHangBUS.Huy ? "Lý do hủy" : "Kết quả", Chuoi(r, "KETQUA"));
            txtChiTiet.Text = sb.ToString().TrimEnd();
        }

        private static void DongChiTiet(StringBuilder sb, string nhan, string giaTri)
        {
            sb.Append(nhan).Append(": ").Append(string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri.Trim())
              .Append(Environment.NewLine);
        }

        private void CapNhatNut()
        {
            DataRow r = LayDongDangChon();
            bool co = r != null;
            string tt = co ? Chuoi(r, "TRANGTHAI") : string.Empty;

            btnSua.Enabled = co;
            btnHoanThanh.Enabled = co && tt == LichHenKhachHangBUS.LenLich;
            btnHuyLich.Enabled = co && tt == LichHenKhachHangBUS.LenLich;
            btnXoa.Enabled = co && tt != LichHenKhachHangBUS.HoanThanh;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DataRow LayDongDangChon()
        {
            if (dgvLichHen.SelectedRows.Count == 0) return null;
            return dgvLichHen.SelectedRows[0].Tag as DataRow;
        }

        private int? LayMaDangChon()
        {
            DataRow r = LayDongDangChon();
            if (r == null) return null;
            return Convert.ToInt32(r["MAHOATDONG"]);
        }

        private static string Chuoi(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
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
