using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại phân công khách hàng hoặc cơ hội đang mở cho một nhân viên kinh doanh
    /// (mở từ frmQuanLyNhanVienKinhDoanh):
    ///   new FrmPhanCongNhanVien(maNV, tenNV, true)   → chọn khách hàng (có thể chuyển kèm cơ hội đang mở)
    ///   new FrmPhanCongNhanVien(maNV, tenNV, false)  → chọn cơ hội đang mở
    ///
    /// Giao diện nằm trong FrmPhanCongNhanVien.Designer.cs (mở FrmPhanCongNhanVien.cs [Design] để kéo thả / chỉnh sửa).
    /// Bốn cột colCot1..colCot4 dùng chung cho cả hai chế độ, tiêu đề cột được đặt lại khi mở (xem DatCot).
    /// Dòng đã thuộc nhân viên này hiển thị mờ và không tích chọn được.
    /// </summary>
    public partial class FrmPhanCongNhanVien : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private static readonly Color Xam = Color.FromArgb(148, 163, 184);

        private readonly QuanLyNhanVienKinhDoanhBUS bus = new QuanLyNhanVienKinhDoanhBUS();
        private readonly int maNV;
        private readonly string tenNV;
        private readonly bool cheDoKhachHang;
        private readonly HashSet<int> daChon = new HashSet<int>();

        private DataTable dsGoc;
        private bool dangNap;
        private bool dangXuLy;

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmPhanCongNhanVien() : this(0, string.Empty, true)
        {
        }

        public FrmPhanCongNhanVien(int maNV, string tenNV, bool cheDoKhachHang)
        {
            this.maNV = maNV;
            this.tenNV = tenNV;
            this.cheDoKhachHang = cheDoKhachHang;
            InitializeComponent();

            txtTimKiem.HandleCreated += delegate
            {
                SendMessage(txtTimKiem.Handle, EM_SETCUEBANNER, (IntPtr)1, "Tìm theo tên, khách hàng, nhân viên…");
            };
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmPhanCongNhanVien_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            string doiTuong = cheDoKhachHang ? "khách hàng" : "cơ hội đang mở";
            lblTieuDe.Text = cheDoKhachHang ? "Phân công khách hàng" : "Phân công cơ hội";
            Text = lblTieuDe.Text;
            lblPhuDe.Text = "Tích chọn " + doiTuong + " để giao cho: " + tenNV;
            chkKemCoHoi.Visible = cheDoKhachHang;

            DatCot();
            cboLoc.SelectedIndex = 1;       // mặc định chỉ hiện mục chưa thuộc nhân viên này
            TaiDuLieu();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ApDungLoc();
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungLoc();
        }

        private void dgvDanhSach_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // Ô tích chọn chỉ báo đổi giá trị khi rời ô; ép ghi ngay để đếm "Đã chọn" tức thì
            if (dgvDanhSach.IsCurrentCellDirty)
                dgvDanhSach.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvDanhSach_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex != colChon.Index) return;

            DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
            int id = Convert.ToInt32(row.Tag);
            object v = row.Cells[colChon.Index].Value;
            bool chon = v is bool && (bool)v;

            if (chon) daChon.Add(id);
            else daChon.Remove(id);
            CapNhatSoChon();
        }

        /// <summary>Bấm vào chữ của dòng cũng đổi trạng thái tích chọn (không chỉ bấm đúng ô vuông).</summary>
        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == colChon.Index) return;

            DataGridViewCell o = dgvDanhSach.Rows[e.RowIndex].Cells[colChon.Index];
            if (o.ReadOnly) return;
            object v = o.Value;
            o.Value = !(v is bool && (bool)v);
        }

        private void btnChonHienThi_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvDanhSach.Rows)
            {
                DataGridViewCell o = row.Cells[colChon.Index];
                if (!o.ReadOnly) o.Value = true;
            }
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvDanhSach.Rows)
                row.Cells[colChon.Index].Value = false;
            daChon.Clear();
            CapNhatSoChon();
        }

        private async void btnPhanCong_Click(object sender, EventArgs e)
        {
            if (dangXuLy) return;
            lblLoi.Text = string.Empty;

            if (daChon.Count == 0)
            {
                lblLoi.Text = "Hãy tích chọn ít nhất một " + (cheDoKhachHang ? "khách hàng." : "cơ hội.");
                return;
            }

            bool kem = cheDoKhachHang && chkKemCoHoi.Checked;
            string cau = "Giao " + daChon.Count + (cheDoKhachHang ? " khách hàng" : " cơ hội") + " cho " + tenNV
                         + (kem ? ", kèm các cơ hội đang mở của những khách hàng này" : string.Empty) + "?";
            if (MessageBox.Show(cau, "Xác nhận phân công", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            List<int> ds = new List<int>(daChon);
            KetQuaPhanCong kq = null;
            string loi;

            dangXuLy = true;
            DatBan(true);
            try
            {
                loi = await Task.Run(() =>
                {
                    KetQuaPhanCong k;
                    string l = cheDoKhachHang
                        ? bus.PhanCongKhachHang(maNV, ds, kem, out k)
                        : bus.PhanCongCoHoi(maNV, ds, out k);
                    kq = k;
                    return l;
                });
            }
            catch (Exception ex)
            {
                loi = Ngan(ex);
            }

            if (IsDisposed) return;
            dangXuLy = false;
            DatBan(false);

            if (loi != null)
            {
                lblLoi.Text = loi;
                return;
            }

            string kqText;
            if (cheDoKhachHang)
            {
                kqText = kq.SoKhachHang == 0 && kq.SoCoHoi == 0
                    ? "Không có thay đổi: các mục đã chọn đều đã thuộc " + tenNV + "."
                    : "Đã chuyển " + kq.SoKhachHang + " khách hàng" + (kem ? " và " + kq.SoCoHoi + " cơ hội đang mở" : string.Empty)
                      + " cho " + tenNV + ".";
            }
            else
            {
                kqText = kq.SoCoHoi == 0
                    ? "Không có thay đổi: các cơ hội đã chọn đã đóng hoặc đã thuộc " + tenNV + "."
                    : "Đã chuyển " + kq.SoCoHoi + " cơ hội cho " + tenNV + ".";
            }
            MessageBox.Show(kqText, "Phân công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private void DatCot()
        {
            if (cheDoKhachHang)
            {
                colCot1.HeaderText = "Tên đơn vị";
                colCot2.HeaderText = "Mã · Tỉnh / TP";
                colCot3.HeaderText = "Đang do";
                colCot4.HeaderText = "Cơ hội mở";
            }
            else
            {
                colCot1.HeaderText = "Cơ hội";
                colCot2.HeaderText = "Khách hàng";
                colCot3.HeaderText = "Đang do";
                colCot4.HeaderText = "Giá trị dự kiến";
            }
        }

        private async void TaiDuLieu()
        {
            try
            {
                DataTable ds = await Task.Run(() => cheDoKhachHang ? bus.LayKhachHangDeChon() : bus.LayCoHoiDeChon());
                if (IsDisposed) return;

                dsGoc = ds;
                ApDungLoc();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) lblLoi.Text = "Không tải được dữ liệu: " + Ngan(ex);
            }
        }

        private void ApDungLoc()
        {
            if (dangNap || dsGoc == null) return;

            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            bool chiChuaThuoc = cboLoc.SelectedIndex == 1;
            string cotId = cheDoKhachHang ? "MAKH" : "MACH";

            dangNap = true;
            try
            {
                dgvDanhSach.SuspendLayout();
                dgvDanhSach.Rows.Clear();

                foreach (DataRow r in dsGoc.Rows)
                {
                    int id = Convert.ToInt32(r[cotId]);
                    bool daThuoc = Convert.ToInt32(r["MANV"]) == maNV;
                    if (chiChuaThuoc && daThuoc) continue;

                    string c1, c2, c3, c4;
                    c3 = Convert.ToString(r["TEN_NV"]);
                    if (cheDoKhachHang)
                    {
                        c1 = Convert.ToString(r["TENDONVI"]);
                        string ma = r["MAKHNOIBO"] == DBNull.Value ? "—" : Convert.ToString(r["MAKHNOIBO"]);
                        string tinh = r["TINHTHANH"] == DBNull.Value ? string.Empty : Convert.ToString(r["TINHTHANH"]);
                        c2 = tinh.Length > 0 ? ma + " · " + tinh : ma;
                        c4 = Convert.ToInt32(r["SO_CH_MO"]).ToString("N0");
                    }
                    else
                    {
                        c1 = Convert.ToString(r["TENCOHOI"]);
                        c2 = Convert.ToString(r["TENDONVI"]);
                        c4 = RutGon(Convert.ToDecimal(r["GIATRIDUKIEN"]));
                    }

                    if (tuKhoa.Length > 0 && !Bo(c1 + " " + c2 + " " + c3).Contains(tuKhoa)) continue;

                    int i = dgvDanhSach.Rows.Add(daChon.Contains(id), c1, c2, c3, c4);
                    DataGridViewRow row = dgvDanhSach.Rows[i];
                    row.Tag = id;
                    if (daThuoc)
                    {
                        row.Cells[colChon.Index].ReadOnly = true;
                        row.DefaultCellStyle.ForeColor = Xam;
                        row.Cells[colCot3.Index].Value = c3 + " (đã thuộc nhân viên này)";
                    }
                }

                dgvDanhSach.ClearSelection();
                dgvDanhSach.ResumeLayout();
            }
            finally
            {
                dangNap = false;
            }
            CapNhatSoChon();
        }

        private void CapNhatSoChon()
        {
            lblDaChon.Text = "Đã chọn " + daChon.Count;
        }

        private void DatBan(bool ban)
        {
            btnPhanCong.Enabled = !ban;
            btnDong.Enabled = !ban;
            dgvDanhSach.Enabled = !ban;
            Cursor = ban ? Cursors.WaitCursor : Cursors.Default;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        /// <summary>Tiền dạng gọn: 1,25 tỷ · 12,5 tr · 850.000 đ.</summary>
        private static string RutGon(decimal v)
        {
            decimal a = Math.Abs(v);
            if (a >= 1000000000m) return (v / 1000000000m).ToString("0.##") + " tỷ";
            if (a >= 1000000m) return (v / 1000000m).ToString("0.#") + " tr";
            return v.ToString("N0") + " đ";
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
    }
}
