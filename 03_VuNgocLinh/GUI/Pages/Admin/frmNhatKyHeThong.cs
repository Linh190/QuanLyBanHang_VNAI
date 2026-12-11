using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// 1.1.5 FrmNhatKyHeThong: Nhật ký hệ thống (trang nhúng trong pnlWorkspace của FrmMain, vai trò ADMIN).
    ///
    ///   Lọc        : txtTimKiem (ghi chú, đối tượng, tên đăng nhập, mã bản ghi), cboTaiKhoan, cboHanhDong,
    ///                cboDoiTuong, chkChiCanhBao, khoảng ngày (chkTuNgay/dtpTuNgay, chkDenNgay/dtpDenNgay,
    ///                nút Hôm nay / 7 ngày / 30 ngày), btnXoaLoc
    ///   Xem        : dgvNhatKy (phân trang trên máy chủ), khungChiTiet hiện dữ liệu cũ / mới của dòng đang chọn
    ///   Xuất tệp   : btnXuatCsv (các dòng khớp bộ lọc hiện tại)
    ///
    /// Chỉ XEM: không có thao tác sửa hay xóa nhật ký. Giao diện ở frmNhatKyHeThong.Designer.cs;
    /// nghiệp vụ ở NhatKyBUS; truy vấn ở NhatKyDAL. Dữ liệu tải ở luồng nền.
    /// </summary>
    public partial class FrmNhatKyHeThong : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);

        private readonly NhatKyBUS bus = new NhatKyBUS();
        private readonly bool laQuanTri =
            string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase);

        /// <summary>Mục trong ComboBox lọc: Id (tài khoản) hoặc Ma (hành động / đối tượng); cả hai null = "Tất cả".</summary>
        private sealed class Muc
        {
            public int? Id;
            public string Ma;
            public string Ten;
            public override string ToString() { return Ten; }
        }

        private bool dangTai;
        private bool canTaiLai;
        private bool dangNap;            // true: đang nạp lưới / bộ lọc, bỏ qua sự kiện thay đổi
        private int trang = 1;
        private int soDong = 50;
        private int tongDong;
        private long maNkChon;           // MANK đang chọn, giữ lại sau khi tải lại
        private long maNkDangXem;        // MANK đang tải chi tiết (bỏ kết quả cũ khi người dùng chọn dòng khác)

        public FrmNhatKyHeThong()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmNhatKyHeThong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboSoDong.SelectedIndex = 1;
            dtpTuNgay.Value = DateTime.Today.AddDays(-6);
            dtpDenNgay.Value = DateTime.Today;
            NapMucMacDinh(cboTaiKhoan, "Tất cả tài khoản");
            NapMucMacDinh(cboHanhDong, "Tất cả hành động");
            NapMucMacDinh(cboDoiTuong, "Tất cả đối tượng");
            dangNap = false;

            HienChiTiet();

            if (!laQuanTri)
            {
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = "Chỉ quản trị viên hệ thống mới được xem nhật ký.";
                khungLoc.Enabled = false;
                pnlPhanTrang.Enabled = false;
                btnLamMoi.Enabled = false;
                btnXuatCsv.Enabled = false;
                return;
            }

            NapDanhMuc();
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { NapDanhMuc(); }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (dangNap) return;
            trang = 1;
            TaiDuLieu();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            tmrLoc.Stop();
            tmrLoc.Start();
        }

        private void tmrLoc_Tick(object sender, EventArgs e)
        {
            tmrLoc.Stop();
            trang = 1;
            TaiDuLieu();
        }

        private void chkNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkTuNgay.Checked;
            dtpDenNgay.Enabled = chkDenNgay.Checked;
            BoLoc_Changed(sender, e);
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            bool dangLoc = (sender == dtpTuNgay && chkTuNgay.Checked) || (sender == dtpDenNgay && chkDenNgay.Checked);
            if (dangLoc) BoLoc_Changed(sender, e);
        }

        private void btnNhanhNgay_Click(object sender, EventArgs e)
        {
            int soNgay = sender == btnHomNay ? 1 : (sender == btn7Ngay ? 7 : 30);

            dangNap = true;
            dtpTuNgay.Value = DateTime.Today.AddDays(1 - soNgay);
            dtpDenNgay.Value = DateTime.Today;
            chkTuNgay.Checked = true;
            chkDenNgay.Checked = true;
            dtpTuNgay.Enabled = true;
            dtpDenNgay.Enabled = true;
            dangNap = false;

            trang = 1;
            TaiDuLieu();
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            dangNap = true;
            txtTimKiem.Clear();
            cboTaiKhoan.SelectedIndex = 0;
            cboHanhDong.SelectedIndex = 0;
            cboDoiTuong.SelectedIndex = 0;
            chkChiCanhBao.Checked = false;
            chkTuNgay.Checked = false;
            chkDenNgay.Checked = false;
            dtpTuNgay.Enabled = false;
            dtpDenNgay.Enabled = false;
            dangNap = false;

            trang = 1;
            TaiDuLieu();
        }

        private void btnTruoc_Click(object sender, EventArgs e)
        {
            if (trang <= 1) return;
            trang--;
            TaiDuLieu();
        }

        private void btnSau_Click(object sender, EventArgs e)
        {
            if (trang >= TongTrang()) return;
            trang++;
            TaiDuLieu();
        }

        private void cboSoDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            int v;
            if (!int.TryParse(Convert.ToString(cboSoDong.SelectedItem), out v) || v <= 0) return;
            soDong = v;
            trang = 1;
            TaiDuLieu();
        }

        private void dgvNhatKy_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet();
        }

        private async void btnXuatCsv_Click(object sender, EventArgs e)
        {
            if (!laQuanTri) return;

            string duongDan;
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất nhật ký hệ thống";
                sfd.Filter = "Tệp CSV (*.csv)|*.csv";
                sfd.FileName = "NhatKy_" + DateTime.Now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture) + ".csv";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                duongDan = sfd.FileName;
            }

            LocNhatKy loc = LayLoc();
            btnXuatCsv.Enabled = false;
            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = "Đang xuất nhật ký…";

            try
            {
                int n = await Task.Run(() => bus.XuatCsv(loc, duongDan));
                if (IsDisposed) return;

                lblPhuDe.ForeColor = EmeraldDam;
                lblPhuDe.Text = "Đã xuất " + n.ToString("N0") + " dòng ra " + Path.GetFileName(duongDan) + ".";
                if (n >= NhatKyBUS.SoDongXuatToiDa)
                {
                    MessageBox.Show(this,
                        "Chỉ xuất tối đa " + NhatKyBUS.SoDongXuatToiDa.ToString("N0") + " dòng mới nhất. Hãy thu hẹp bộ lọc (khoảng ngày, tài khoản…) nếu cần đủ dữ liệu.",
                        "Nhật ký hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmNhatKyHeThong] xuất: " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không xuất được: " + Ngan(ex);
                }
            }
            finally
            {
                if (!IsDisposed) btnXuatCsv.Enabled = laQuanTri;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private static void NapMucMacDinh(ComboBox cbo, string tenTatCa)
        {
            cbo.Items.Clear();
            cbo.Items.Add(new Muc { Ten = tenTatCa });
            cbo.SelectedIndex = 0;
        }

        /// <summary>Nạp danh sách tài khoản / hành động / đối tượng có trong nhật ký, giữ lựa chọn hiện tại, rồi tải dữ liệu.</summary>
        private async void NapDanhMuc()
        {
            if (!laQuanTri) return;

            try
            {
                DataTable tk = null, hd = null, dt = null;
                await Task.Run(() =>
                {
                    tk = bus.LayTaiKhoan();
                    hd = bus.LayHanhDong();
                    dt = bus.LayDoiTuong();
                });
                if (IsDisposed) return;

                int? maTk = (cboTaiKhoan.SelectedItem as Muc) != null ? ((Muc)cboTaiKhoan.SelectedItem).Id : null;
                string maHd = (cboHanhDong.SelectedItem as Muc) != null ? ((Muc)cboHanhDong.SelectedItem).Ma : null;
                string maDt = (cboDoiTuong.SelectedItem as Muc) != null ? ((Muc)cboDoiTuong.SelectedItem).Ma : null;

                dangNap = true;

                NapMucMacDinh(cboTaiKhoan, "Tất cả tài khoản");
                cboTaiKhoan.Items.Add(new Muc { Id = -1, Ten = "(Không xác định được tài khoản)" });
                foreach (DataRow r in tk.Rows)
                    cboTaiKhoan.Items.Add(new Muc { Id = Convert.ToInt32(r["MATK"]), Ten = Convert.ToString(r["TENDANGNHAP"]) });

                NapMucMacDinh(cboHanhDong, "Tất cả hành động");
                foreach (DataRow r in hd.Rows)
                {
                    string ma = Convert.ToString(r["HANHDONG"]);
                    cboHanhDong.Items.Add(new Muc { Ma = ma, Ten = NhatKyBUS.TenHanhDong(ma) });
                }

                NapMucMacDinh(cboDoiTuong, "Tất cả đối tượng");
                foreach (DataRow r in dt.Rows)
                {
                    string ma = Convert.ToString(r["DOITUONGTACDONG"]);
                    cboDoiTuong.Items.Add(new Muc { Ma = ma, Ten = NhatKyBUS.TenDoiTuong(ma) });
                }

                ChonLai(cboTaiKhoan, m => m.Id == maTk && maTk.HasValue);
                ChonLai(cboHanhDong, m => m.Ma != null && m.Ma == maHd);
                ChonLai(cboDoiTuong, m => m.Ma != null && m.Ma == maDt);

                dangNap = false;
            }
            catch (Exception ex)
            {
                dangNap = false;
                Debug.WriteLine("[frmNhatKyHeThong] danh mục: " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được danh mục bộ lọc: " + Ngan(ex);
                }
            }

            if (!IsDisposed) TaiDuLieu();
        }

        private static void ChonLai(ComboBox cbo, Func<Muc, bool> khop)
        {
            for (int i = 1; i < cbo.Items.Count; i++)
            {
                Muc m = cbo.Items[i] as Muc;
                if (m != null && khop(m)) { cbo.SelectedIndex = i; return; }
            }
        }

        private LocNhatKy LayLoc()
        {
            LocNhatKy loc = new LocNhatKy();
            if (chkTuNgay.Checked) loc.TuNgay = dtpTuNgay.Value.Date;
            if (chkDenNgay.Checked) loc.DenNgay = dtpDenNgay.Value.Date;

            Muc tk = cboTaiKhoan.SelectedItem as Muc;
            if (tk != null && tk.Id.HasValue) loc.MaTaiKhoan = tk.Id;

            Muc hd = cboHanhDong.SelectedItem as Muc;
            if (hd != null) loc.HanhDong = hd.Ma;

            Muc dt = cboDoiTuong.SelectedItem as Muc;
            if (dt != null) loc.DoiTuong = dt.Ma;

            loc.TuKhoa = txtTimKiem.Text;
            loc.ChiCanhBao = chkChiCanhBao.Checked;
            return loc;
        }

        private int TongTrang()
        {
            return Math.Max(1, (tongDong + soDong - 1) / soDong);
        }

        private async void TaiDuLieu()
        {
            if (!laQuanTri) return;
            if (dangTai) { canTaiLai = true; return; }

            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                do
                {
                    canTaiLai = false;

                    LocNhatKy loc = LayLoc();
                    if (loc.TuNgay.HasValue && loc.DenNgay.HasValue && loc.TuNgay.Value > loc.DenNgay.Value)
                    {
                        lblPhuDe.ForeColor = RoseDam;
                        lblPhuDe.Text = "Khoảng ngày không hợp lệ: \"Từ ngày\" lớn hơn \"Đến ngày\".";
                        return;
                    }

                    int tr = trang, sd = soDong;
                    DataTable dt = await Task.Run(() => bus.LayTrang(loc, tr, sd));
                    if (IsDisposed) return;

                    if (dt.Rows.Count == 0 && tr > 1)
                    {
                        // Trang yêu cầu vượt quá số trang hiện có (dữ liệu vừa đổi): nhảy về trang cuối
                        int tong = await Task.Run(() => bus.Dem(loc));
                        if (IsDisposed) return;
                        trang = tong == 0 ? 1 : (tong + sd - 1) / sd;
                        canTaiLai = true;
                        continue;
                    }

                    HienThi(dt);
                    lblPhuDe.ForeColor = Slate;
                    lblPhuDe.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy", CultureInfo.InvariantCulture)
                                    + "  ·  chỉ xem, không sửa hay xóa được";
                }
                while (canTaiLai && !IsDisposed);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmNhatKyHeThong] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được nhật ký: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed) btnLamMoi.Enabled = laQuanTri;
            }
        }

        private void HienThi(DataTable dt)
        {
            tongDong = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TONG"]) : 0;

            dangNap = true;
            dgvNhatKy.SuspendLayout();
            dgvNhatKy.Rows.Clear();

            int chonLai = -1;
            foreach (DataRow r in dt.Rows)
            {
                long mank = Convert.ToInt64(r["MANK"]);
                string hd = Convert.ToString(r["HANHDONG"]);
                string taiKhoan = r["TENDANGNHAP"] == DBNull.Value ? "(không xác định)" : Convert.ToString(r["TENDANGNHAP"]);
                string doiTuong = r["DOITUONGTACDONG"] == DBNull.Value ? string.Empty : NhatKyBUS.TenDoiTuong(Convert.ToString(r["DOITUONGTACDONG"]));
                string maBanGhi = r["MABANGHITACDONG"] == DBNull.Value ? string.Empty : Convert.ToString(r["MABANGHITACDONG"]);
                string ghiChu = r["GHICHU"] == DBNull.Value ? string.Empty : Convert.ToString(r["GHICHU"]);
                bool coDuLieu = Convert.ToInt32(r["CO_DU_LIEU"]) == 1;

                int i = dgvNhatKy.Rows.Add(
                    Convert.ToDateTime(r["THOIGIAN"]).ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                    taiKhoan,
                    NhatKyBUS.TenHanhDong(hd),
                    doiTuong,
                    maBanGhi,
                    ghiChu,
                    coDuLieu ? "Có" : string.Empty);

                DataGridViewRow dong = dgvNhatKy.Rows[i];
                dong.Tag = mank;
                dong.Cells[2].Style.ForeColor = MauHanhDong(hd);
                if (NhatKyBUS.LaCanhBao(hd)) dong.Cells[2].Style.Font = new Font("Segoe UI Semibold", 10F);
                if (ghiChu.Length > 0) dong.Cells[5].ToolTipText = ghiChu;
                if (mank == maNkChon) chonLai = i;
            }

            dgvNhatKy.ClearSelection();
            if (chonLai >= 0)
            {
                dgvNhatKy.Rows[chonLai].Selected = true;
                dgvNhatKy.CurrentCell = dgvNhatKy.Rows[chonLai].Cells[0];
            }
            dgvNhatKy.ResumeLayout();
            dangNap = false;

            bool coDong = dt.Rows.Count > 0;
            dgvNhatKy.Visible = coDong;
            lblKhongCo.Visible = !coDong;

            int tongTrang = TongTrang();
            lblTrang.Text = "Trang " + trang + " / " + tongTrang;
            btnTruoc.Enabled = trang > 1;
            btnSau.Enabled = trang < tongTrang;

            int dau = (trang - 1) * soDong + 1;
            lblTong.Text = tongDong.ToString("N0") + " bản ghi"
                         + (coDong ? "  ·  đang hiện " + dau.ToString("N0") + "–" + (dau + dt.Rows.Count - 1).ToString("N0") : string.Empty);

            HienChiTiet();
        }

        // ════════════════════════════════════════════════════════════
        //  CHI TIẾT MỘT BẢN GHI
        // ════════════════════════════════════════════════════════════
        private void DatHienChiTiet(bool coChon)
        {
            lblChuaChon.Visible = !coChon;
            foreach (Control c in new Control[] { lblTieuDeChiTiet, lblCTHanhDong, lblCTThoiGian, lblCTTaiKhoan,
                                                  lblCTDoiTuong, lblCTGhiChu, lblNhanCu, txtDuLieuCu, lblNhanMoi, txtDuLieuMoi })
                c.Visible = coChon;
        }

        private void HienChiTiet()
        {
            DataGridViewRow dong = dgvNhatKy.SelectedRows.Count > 0 ? dgvNhatKy.SelectedRows[0] : null;
            if (dong == null || !(dong.Tag is long))
            {
                maNkChon = 0;
                maNkDangXem = 0;
                DatHienChiTiet(false);
                return;
            }

            long mank = (long)dong.Tag;
            if (mank == maNkDangXem && mank == maNkChon) return;   // đã hiện rồi (tải lại cùng dòng)

            maNkChon = mank;
            DatHienChiTiet(true);

            lblCTHanhDong.Text = Convert.ToString(dong.Cells[2].Value);
            lblCTHanhDong.ForeColor = dong.Cells[2].Style.ForeColor.IsEmpty ? Ink : dong.Cells[2].Style.ForeColor;
            lblCTThoiGian.Text = "Thời gian:  " + Convert.ToString(dong.Cells[0].Value);
            lblCTTaiKhoan.Text = "Tài khoản:  " + Convert.ToString(dong.Cells[1].Value);

            string doiTuong = Convert.ToString(dong.Cells[3].Value);
            string maBanGhi = Convert.ToString(dong.Cells[4].Value);
            lblCTDoiTuong.Text = "Đối tượng:  " + (doiTuong.Length == 0 ? "—" : doiTuong + (maBanGhi.Length > 0 ? "  #" + maBanGhi : string.Empty));
            lblCTGhiChu.Text = Convert.ToString(dong.Cells[5].Value);

            txtDuLieuCu.Text = "Đang tải…";
            txtDuLieuMoi.Text = "Đang tải…";
            TaiChiTiet(mank);
        }

        private async void TaiChiTiet(long mank)
        {
            maNkDangXem = mank;
            try
            {
                DataTable dt = await Task.Run(() => bus.LayChiTiet(mank));
                if (IsDisposed || maNkDangXem != mank) return;   // người dùng đã chọn dòng khác

                if (dt.Rows.Count == 0)
                {
                    txtDuLieuCu.Text = txtDuLieuMoi.Text = "(bản ghi không còn tồn tại)";
                    return;
                }

                txtDuLieuCu.Text = DinhDangDuLieu(dt.Rows[0]["DULIEUCU"]);
                txtDuLieuMoi.Text = DinhDangDuLieu(dt.Rows[0]["DULIEUMOI"]);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmNhatKyHeThong] chi tiết: " + ex);
                if (!IsDisposed && maNkDangXem == mank)
                    txtDuLieuCu.Text = txtDuLieuMoi.Text = "Không tải được: " + Ngan(ex);
            }
        }

        private static string DinhDangDuLieu(object v)
        {
            if (v == null || v == DBNull.Value) return "(không có)";
            string s = NhatKyBUS.AnTruongNhayCam(Convert.ToString(v));
            return s.Replace("\r\n", "\n").Replace("\n", "\r\n");
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static Color MauHanhDong(string ma)
        {
            if (NhatKyBUS.LaCanhBao(ma)) return RoseDam;
            switch (ma)
            {
                case "DANG_NHAP":
                case "DUYET":
                    return EmeraldDam;
                default:
                    return Color.FromArgb(30, 41, 59);
            }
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
