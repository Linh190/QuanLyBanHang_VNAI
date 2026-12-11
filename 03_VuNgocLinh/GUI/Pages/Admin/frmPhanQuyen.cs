using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// 1.1.5 FrmPhanQuyen: Phân quyền (trang nhúng trong pnlWorkspace của FrmMain, vai trò ADMIN).
    ///
    /// Hai chế độ xem (chuyển bằng hai nút phía trên):
    ///   1) Theo tài khoản
    ///        Xem        : danh sách tài khoản (dgvTaiKhoan) + quyền hiệu lực của tài khoản đang chọn (dgvQuyen)
    ///        Gán vai trò: cboVaiTro + btnLuuVaiTro
    ///        Cấp / thu  : chọn một hoặc nhiều quyền rồi bấm btnCapThem / btnThuHoi / btnVeMacDinh
    ///   2) Ma trận quyền theo vai trò
    ///        Xem + sửa  : hàng = quyền, cột = vai trò; tích / bỏ tích rồi bấm btnLuuMaTran (một giao dịch)
    ///
    /// Quyền hiệu lực của tài khoản = (quyền của vai trò VÀ không bị thu hồi riêng) HOẶC (được cấp thêm riêng).
    /// Giao diện nằm trong frmPhanQuyen.Designer.cs; nghiệp vụ ở PhanQuyenBUS; truy vấn ở PhanQuyenDAL.
    /// Mọi thao tác ghi đều ghi NHATKY. Chỉ tài khoản ADMIN được thay đổi (BUS kiểm tra lại lần nữa).
    /// </summary>
    public partial class FrmPhanQuyen : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color Indigo = Color.FromArgb(99, 102, 241);
        private static readonly Color NenDoi = Color.FromArgb(254, 243, 199);     // ô đã sửa, chưa lưu
        private static readonly Color NenKhoa = Color.FromArgb(241, 245, 249);    // ô khóa / không áp dụng
        private static readonly Font FontDam = new Font("Segoe UI Semibold", 10F);

        // Thứ tự hiển thị các nhóm chức năng (tên lấy từ PhanQuyenBUS.NhomChucNang)
        private static readonly string[] ThuTuNhom =
        {
            "Tài khoản & phân quyền", "Hệ thống", "Khách hàng & bán hàng", "Danh mục sản phẩm",
            "Báo giá & đơn hàng", "Hợp đồng & tài chính", "Báo cáo", "Cổng khách hàng", "Khác"
        };

        private readonly PhanQuyenBUS bus = new PhanQuyenBUS();
        private readonly bool laQuanTri =
            string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase);

        // ── Mô hình dữ liệu gọn dùng cho giao diện ───────────────────
        private sealed class Quyen
        {
            public int Ma;
            public string Ky;
            public string Ten;
            public string Mota;
            public string Nhom;
        }

        private sealed class VaiTro
        {
            public int Ma;
            public string Ky;
            public string Ten;
            public int SoTk;
        }

        /// <summary>Mục trong ComboBox vai trò.</summary>
        private sealed class MucVaiTro
        {
            public readonly VaiTro Vt;
            public MucVaiTro(VaiTro vt) { Vt = vt; }
            public override string ToString() { return Vt.Ten; }
        }

        /// <summary>Một quyền nhìn từ góc của tài khoản đang chọn.</summary>
        private sealed class DongQuyen
        {
            public Quyen Q;
            public bool TheoVaiTro;     // vai trò của tài khoản có quyền này
            public bool? Rieng;         // null: không có quyền riêng; true: cấp thêm; false: thu hồi
            public bool HieuLuc;        // kết quả cuối cùng
        }

        // ── Dữ liệu đã tải ───────────────────────────────────────────
        private List<Quyen> dsQuyen = new List<Quyen>();
        private List<VaiTro> dsVaiTro = new List<VaiTro>();
        private DataTable bangTaiKhoan = new DataTable();
        private Dictionary<int, HashSet<int>> vtGoc = new Dictionary<int, HashSet<int>>();   // vai trò -> quyền (CSDL)
        private Dictionary<int, HashSet<int>> vtSua = new Dictionary<int, HashSet<int>>();   // đang chỉnh trong ma trận
        private readonly Dictionary<int, Dictionary<int, bool>> cacheRieng = new Dictionary<int, Dictionary<int, bool>>();
        private List<DongQuyen> dongQuyen = new List<DongQuyen>();                           // của tài khoản đang chọn

        // ── Trạng thái giao diện ─────────────────────────────────────
        private int maTkChon;                    // MATK đang chọn (0 = chưa chọn), giữ lại sau khi tải lại
        private HashSet<int> giuChonQuyen;       // MAQUYEN cần chọn lại sau khi cấp / thu hồi
        private string thongBaoSauTai;           // thông báo thành công hiển thị ở lblPhuDe sau khi tải lại
        private bool dangTai;
        private bool canTaiLai;
        private bool dangNap;                    // true: đang nạp lưới / bộ lọc, bỏ qua sự kiện thay đổi
        private bool datLaiMaTran = true;        // true: lần tải tới bỏ chỉnh sửa ma trận, lấy lại theo CSDL

        public FrmPhanQuyen()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmPhanQuyen_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboLoaiXem.SelectedIndex = 0;
            cboVaiTroLoc.SelectedIndex = 0;
            cboNhomVT.SelectedIndex = 0;
            dangNap = false;

            if (!laQuanTri) dgvMaTran.ReadOnly = true;

            ChuyenTab(0);
            HienChiTiet();
            CapNhatTrangThaiMaTran();
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (CoThayDoiMaTran() &&
                !XacNhan("Ma trận quyền theo vai trò đang có thay đổi chưa lưu.\nLàm mới sẽ bỏ các thay đổi đó. Tiếp tục?", "Làm mới"))
                return;

            datLaiMaTran = true;
            TaiDuLieu();
        }

        private void btnTabTaiKhoan_Click(object sender, EventArgs e) { ChuyenTab(0); }
        private void btnTabVaiTro_Click(object sender, EventArgs e) { ChuyenTab(1); }

        // ── Tab 1: bộ lọc và chọn tài khoản ──────────────────────────
        private void txtTimKiem_TextChanged(object sender, EventArgs e) { LocLaiTaiKhoan(); }
        private void cboVaiTroLoc_SelectedIndexChanged(object sender, EventArgs e) { LocLaiTaiKhoan(); }
        private void chkChiRieng_CheckedChanged(object sender, EventArgs e) { LocLaiTaiKhoan(); }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet();
        }

        // ── Tab 1: bộ lọc và chọn quyền ──────────────────────────────
        private void txtTimKiemQuyen_TextChanged(object sender, EventArgs e) { if (!dangNap) HienThiQuyen(); }
        private void cboLoaiXem_SelectedIndexChanged(object sender, EventArgs e) { if (!dangNap) HienThiQuyen(); }

        private void dgvQuyen_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            CapNhatNutQuyen();
        }

        // ── Tab 1: gán vai trò ───────────────────────────────────────
        private void btnLuuVaiTro_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon();
            MucVaiTro moi = cboVaiTro.SelectedItem as MucVaiTro;
            if (r == null || moi == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            if (moi.Vt.Ma == Convert.ToInt32(r["MAVAITRO"]))
            {
                MessageBox.Show("Vai trò được chọn trùng với vai trò hiện tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool coRieng = Convert.ToInt32(r["SO_CAP"]) + Convert.ToInt32(r["SO_THU"]) > 0;
            if (!XacNhan("Gán vai trò \"" + moi.Vt.Ten + "\" cho tài khoản \"" + ten + "\"?\n" +
                         "Tập quyền mặc định của tài khoản sẽ đổi theo vai trò mới." +
                         (coRieng ? "\nCác quyền riêng (cấp thêm / thu hồi) của tài khoản vẫn được giữ nguyên." : string.Empty),
                         "Gán vai trò"))
                return;

            int maVaiTro = moi.Vt.Ma;
            ThucHien(() => bus.GanVaiTro(matk, maVaiTro), "Đã gán vai trò " + moi.Vt.Ten + " cho " + ten + ".");
        }

        // ── Tab 1: cấp thêm / thu hồi / về mặc định ──────────────────
        private void btnCapThem_Click(object sender, EventArgs e) { ApDungQuyenRieng(ThaoTacQuyen.CapThem); }
        private void btnThuHoi_Click(object sender, EventArgs e) { ApDungQuyenRieng(ThaoTacQuyen.ThuHoi); }
        private void btnVeMacDinh_Click(object sender, EventArgs e) { ApDungQuyenRieng(ThaoTacQuyen.VeMacDinh); }

        // ── Tab 2: ma trận vai trò – quyền ───────────────────────────
        private void txtTimKiemVT_TextChanged(object sender, EventArgs e) { if (!dangNap) HienThiMaTran(); }
        private void cboNhomVT_SelectedIndexChanged(object sender, EventArgs e) { if (!dangNap) HienThiMaTran(); }

        private void dgvMaTran_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // Ô tích chỉ ghi giá trị khi rời ô: ép ghi ngay để CellValueChanged chạy lúc vừa bấm
            if (dgvMaTran.IsCurrentCellDirty)
                dgvMaTran.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvMaTran_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewColumn cot = dgvMaTran.Columns[e.ColumnIndex];
            if (!(cot.Tag is int)) return;

            Quyen q = dgvMaTran.Rows[e.RowIndex].Tag as Quyen;
            DataGridViewCheckBoxCell o = dgvMaTran[e.ColumnIndex, e.RowIndex] as DataGridViewCheckBoxCell;
            if (q == null || o == null) return;

            int maVt = (int)cot.Tag;
            bool co = o.Value is bool && (bool)o.Value;
            if (co) vtSua[maVt].Add(q.Ma); else vtSua[maVt].Remove(q.Ma);

            if (co != vtGoc[maVt].Contains(q.Ma)) o.Style.BackColor = NenDoi;
            else o.Style.BackColor = Color.Empty;

            CapNhatTrangThaiMaTran();
        }

        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            if (!CoThayDoiMaTran()) return;
            if (!XacNhan("Bỏ toàn bộ thay đổi chưa lưu trong ma trận quyền?", "Hoàn tác")) return;

            vtSua = Sao(vtGoc);
            HienThiMaTran();
            CapNhatTrangThaiMaTran();
        }

        private void btnLuuMaTran_Click(object sender, EventArgs e)
        {
            List<ThayDoiQuyenVaiTro> ds = TinhThayDoi();
            if (ds.Count == 0) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Lưu thay đổi quyền mặc định của " + ds.Count + " vai trò?");
            sb.AppendLine();
            foreach (ThayDoiQuyenVaiTro d in ds)
            {
                VaiTro v = dsVaiTro.FirstOrDefault(x => x.Ma == d.MaVaiTro);
                sb.AppendLine("•  " + (v != null ? v.Ten : "Vai trò #" + d.MaVaiTro) +
                              ": +" + d.Them.Count + " / -" + d.Bo.Count +
                              (v != null ? "   (áp dụng cho " + v.SoTk + " tài khoản)" : string.Empty));
            }
            sb.AppendLine();
            sb.Append("Thay đổi có hiệu lực ngay với mọi tài khoản mang các vai trò trên.");
            if (!XacNhan(sb.ToString(), "Lưu phân quyền theo vai trò")) return;

            int soThem, soBo;
            string loi;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try { loi = bus.LuuQuyenVaiTro(ds, out soThem, out soBo); }
            finally { Cursor.Current = cu; }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            datLaiMaTran = true;
            thongBaoSauTai = "Đã lưu quyền của " + ds.Count + " vai trò: cấp " + soThem + ", gỡ " + soBo + " quyền.";
            TaiDuLieu();
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu()
        {
            if (dangTai) { canTaiLai = true; return; }
            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                DataTable q = null, vt = null, vtq = null, tk = null;
                await Task.Run(() =>
                {
                    q = bus.LayDanhMucQuyen();
                    vt = bus.LayVaiTro();
                    vtq = bus.LayVaiTroQuyen();
                    tk = bus.LayTaiKhoan();
                });
                if (IsDisposed) return;

                NapDuLieu(q, vt, vtq, tk);

                bool coThongBao = thongBaoSauTai != null;
                lblPhuDe.ForeColor = coThongBao ? EmeraldDam : Slate;
                lblPhuDe.Text = coThongBao
                    ? thongBaoSauTai
                    : "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "  ·  " +
                      tk.Rows.Count + " tài khoản  ·  " + dsVaiTro.Count + " vai trò  ·  " + dsQuyen.Count + " quyền" +
                      (laQuanTri ? string.Empty : "  ·  Chế độ chỉ xem (cần vai trò Quản trị viên để thay đổi)");
                thongBaoSauTai = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmPhanQuyen] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được dữ liệu: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed)
                {
                    btnLamMoi.Enabled = true;
                    if (canTaiLai)
                    {
                        canTaiLai = false;
                        TaiDuLieu();
                    }
                }
            }
        }

        private void NapDuLieu(DataTable q, DataTable vt, DataTable vtq, DataTable tk)
        {
            // Danh mục quyền, sắp theo nhóm rồi theo ký hiệu
            dsQuyen = q.Rows.Cast<DataRow>().Select(r =>
            {
                string ky = Convert.ToString(r["KYHIEUQUYEN"]);
                return new Quyen
                {
                    Ma = Convert.ToInt32(r["MAQUYEN"]),
                    Ky = ky,
                    Ten = Convert.ToString(r["TENQUYEN"]),
                    Mota = r["MOTA"] == DBNull.Value ? string.Empty : Convert.ToString(r["MOTA"]),
                    Nhom = PhanQuyenBUS.NhomChucNang(ky)
                };
            }).OrderBy(x => ThuTu(x.Nhom)).ThenBy(x => x.Ky, StringComparer.Ordinal).ToList();

            dsVaiTro = vt.Rows.Cast<DataRow>().Select(r => new VaiTro
            {
                Ma = Convert.ToInt32(r["MAVAITRO"]),
                Ky = Convert.ToString(r["KYHIEUVAITRO"]),
                Ten = Convert.ToString(r["TENVAITRO"]),
                SoTk = Convert.ToInt32(r["SO_TK"])
            }).ToList();

            // Quyền mặc định của từng vai trò theo CSDL
            Dictionary<int, HashSet<int>> goc = new Dictionary<int, HashSet<int>>();
            foreach (VaiTro v in dsVaiTro) goc[v.Ma] = new HashSet<int>();
            foreach (DataRow r in vtq.Rows)
            {
                HashSet<int> hs;
                if (goc.TryGetValue(Convert.ToInt32(r["MAVAITRO"]), out hs))
                    hs.Add(Convert.ToInt32(r["MAQUYEN"]));
            }
            vtGoc = goc;

            // Giữ chỉnh sửa chưa lưu của ma trận khi chỉ tải lại vì thao tác ở tab tài khoản
            if (datLaiMaTran || vtSua.Count == 0)
            {
                vtSua = Sao(vtGoc);
                datLaiMaTran = false;
            }
            else
            {
                foreach (VaiTro v in dsVaiTro)
                {
                    if (!vtSua.ContainsKey(v.Ma)) vtSua[v.Ma] = new HashSet<int>(vtGoc[v.Ma]);
                }
            }

            bangTaiKhoan = tk;
            cacheRieng.Clear();

            NapLocVaiTro();
            NapLocNhom();
            DungCotMaTran();
            HienThiDanhSach();
            HienThiMaTran();
            CapNhatTrangThaiMaTran();
        }

        // ════════════════════════════════════════════════════════════
        //  TAB: THEO TÀI KHOẢN
        // ════════════════════════════════════════════════════════════
        private void LocLaiTaiKhoan()
        {
            if (dangNap || bangTaiKhoan == null) return;
            HienThiDanhSach();
        }

        /// <summary>Nạp danh sách vai trò vào bộ lọc, giữ lựa chọn hiện tại nếu còn.</summary>
        private void NapLocVaiTro()
        {
            string dangChon = cboVaiTroLoc.SelectedIndex > 0 ? cboVaiTroLoc.SelectedItem as string : null;

            dangNap = true;
            cboVaiTroLoc.Items.Clear();
            cboVaiTroLoc.Items.Add("Tất cả vai trò");
            foreach (VaiTro v in dsVaiTro) cboVaiTroLoc.Items.Add(v.Ten);

            int i = dangChon == null ? 0 : cboVaiTroLoc.Items.IndexOf(dangChon);
            cboVaiTroLoc.SelectedIndex = i < 0 ? 0 : i;
            dangNap = false;
        }

        /// <summary>Lọc (client) theo từ khóa, vai trò, có quyền riêng rồi đổ vào lưới; chọn lại dòng đang chọn.</summary>
        private void HienThiDanhSach()
        {
            string tuKhoa = Bo(txtTimKiem.Text.Trim());
            string vaiTro = cboVaiTroLoc.SelectedIndex > 0 ? cboVaiTroLoc.SelectedItem as string : null;
            bool chiRieng = chkChiRieng.Checked;

            dangNap = true;
            dgvTaiKhoan.SuspendLayout();
            dgvTaiKhoan.Rows.Clear();

            int hien = 0;
            int chonIndex = -1;
            foreach (DataRow r in bangTaiKhoan.Rows)
            {
                string ten = Convert.ToString(r["TENDANGNHAP"]);
                string chu = r["CHU_TK"] == DBNull.Value ? string.Empty : Convert.ToString(r["CHU_TK"]);
                string email = Convert.ToString(r["EMAIL"]);
                string tenVaiTro = Convert.ToString(r["TENVAITRO"]);
                string tt = Convert.ToString(r["TRANGTHAI"]);
                int soCap = Convert.ToInt32(r["SO_CAP"]);
                int soThu = Convert.ToInt32(r["SO_THU"]);

                if (vaiTro != null && tenVaiTro != vaiTro) continue;
                if (chiRieng && soCap + soThu == 0) continue;
                if (tuKhoa.Length > 0 && !Bo(ten + " " + chu + " " + email + " " + tenVaiTro).Contains(tuKhoa)) continue;

                string rieng = soCap + soThu == 0 ? "—" : "+" + soCap + " / -" + soThu;
                int i = dgvTaiKhoan.Rows.Add(ten, chu, tenVaiTro, rieng, TenTrangThai(tt));
                DataGridViewRow dong = dgvTaiKhoan.Rows[i];
                dong.Tag = r;
                dong.Cells[colTrangThai.Index].Style.ForeColor = MauTrangThai(tt);
                if (soCap + soThu > 0) dong.Cells[colQuyenRieng.Index].Style.ForeColor = AmberDam;
                if (email.Length > 0) dong.Cells[colTenDangNhap.Index].ToolTipText = email;

                if (Convert.ToInt32(r["MATK"]) == maTkChon) chonIndex = i;
                hien++;
            }

            dgvTaiKhoan.ClearSelection();
            if (chonIndex >= 0)
            {
                dgvTaiKhoan.Rows[chonIndex].Selected = true;
                dgvTaiKhoan.CurrentCell = dgvTaiKhoan.Rows[chonIndex].Cells[0];
            }
            dgvTaiKhoan.ResumeLayout();
            dangNap = false;

            lblTieuDeDanhSach.Text = "Danh sách tài khoản  ·  " + hien + " / " + bangTaiKhoan.Rows.Count;
            HienChiTiet();
        }

        private DataRow DongDangChon()
        {
            if (dgvTaiKhoan.SelectedRows.Count == 0) return null;
            return dgvTaiKhoan.SelectedRows[0].Tag as DataRow;
        }

        private static bool LaChinhMinh(DataRow r)
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id))
                return id == Convert.ToInt32(r["MATK"]);
            return string.Equals(Session.UserName, Convert.ToString(r["TENDANGNHAP"]), StringComparison.OrdinalIgnoreCase);
        }

        private void HienChiTiet()
        {
            DataRow r = DongDangChon();
            bool co = r != null;
            pnlChiTiet.Visible = co;
            lblChuaChon.Visible = !co;
            if (!co)
            {
                maTkChon = 0;
                dongQuyen = new List<DongQuyen>();
                return;
            }

            maTkChon = Convert.ToInt32(r["MATK"]);

            string ten = Convert.ToString(r["TENDANGNHAP"]);
            string chu = r["CHU_TK"] == DBNull.Value ? string.Empty : Convert.ToString(r["CHU_TK"]);
            string ky = Convert.ToString(r["KYHIEUVAITRO"]);
            bool laKhach = r["MAKH"] != DBNull.Value;
            bool laChinhMinh = LaChinhMinh(r);

            badgeAvatar.Text = VietTat(chu.Length > 0 ? chu : ten);
            badgeAvatar.Fill = MauVaiTro(ky);
            lblTenDangNhap.Text = ten + (laChinhMinh ? "  (bạn)" : string.Empty);
            lblChuTaiKhoan.Text = (chu.Length > 0 ? chu : "—") + "  ·  " + (laKhach ? "Khách hàng" : "Nhân viên") +
                                  "  ·  " + TenTrangThai(Convert.ToString(r["TRANGTHAI"]));

            NapVaiTroMoi(r, laChinhMinh, laKhach);
            DatGhiChu(ky, laKhach, laChinhMinh);

            try
            {
                TinhDongQuyen(r, laKhach);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmPhanQuyen] TinhDongQuyen: " + ex);
                dongQuyen = new List<DongQuyen>();
                lblPhuDe.ForeColor = RoseDam;
                lblPhuDe.Text = "Không tải được quyền của tài khoản: " + Ngan(ex);
            }

            HienThiQuyen();
        }

        /// <summary>Vai trò chọn được: nhân viên chỉ chọn vai trò nhân viên; khách hàng chỉ có vai trò Khách hàng.</summary>
        private void NapVaiTroMoi(DataRow r, bool laChinhMinh, bool laKhach)
        {
            int maHienTai = Convert.ToInt32(r["MAVAITRO"]);

            cboVaiTro.Items.Clear();
            MucVaiTro chon = null;
            foreach (VaiTro v in dsVaiTro)
            {
                if (laKhach != (v.Ky == "KHACHHANG")) continue;
                MucVaiTro m = new MucVaiTro(v);
                cboVaiTro.Items.Add(m);
                if (v.Ma == maHienTai) chon = m;
            }

            if (chon != null) cboVaiTro.SelectedItem = chon;
            else if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;

            bool choSua = laQuanTri && !laChinhMinh && !laKhach;
            cboVaiTro.Enabled = choSua;
            btnLuuVaiTro.Enabled = choSua;
        }

        private void DatGhiChu(string kyVaiTro, bool laKhach, bool laChinhMinh)
        {
            string s = string.Empty;
            if (!laQuanTri)
                s = "Bạn đang ở chế độ chỉ xem: chỉ Quản trị viên hệ thống mới được thay đổi phân quyền.";
            else if (laChinhMinh)
                s = "Đây là tài khoản của bạn: không đổi được vai trò, và không thu hồi được quyền " +
                    PhanQuyenBUS.QuyenPhanQuyen + ", " + PhanQuyenBUS.QuyenTaiKhoan + ".";
            else if (laKhach)
                s = "Tài khoản khách hàng: vai trò cố định, chỉ cấp / thu hồi các quyền của cổng khách hàng (tra cứu đơn vị, phản hồi báo giá, theo dõi đơn hàng).";
            else if (kyVaiTro == "ADMIN")
                s = "Tài khoản quản trị viên: không thu hồi được quyền " +
                    PhanQuyenBUS.QuyenPhanQuyen + ", " + PhanQuyenBUS.QuyenTaiKhoan + ".";

            lblGhiChu.Text = s;
        }

        private Dictionary<int, bool> QuyenRieng(int matk)
        {
            Dictionary<int, bool> kq;
            if (cacheRieng.TryGetValue(matk, out kq)) return kq;

            kq = new Dictionary<int, bool>();
            foreach (DataRow r in bus.LayQuyenRieng(matk).Rows)
                kq[Convert.ToInt32(r["MAQUYEN"])] = Convert.ToBoolean(r["CHOPHEP"]);
            cacheRieng[matk] = kq;
            return kq;
        }

        /// <summary>
        /// Tính quyền hiệu lực của tài khoản từ dữ liệu CSDL (vtGoc, không phải phần đang sửa trong ma trận):
        /// (theo vai trò VÀ không bị thu hồi riêng) HOẶC (được cấp thêm riêng).
        /// </summary>
        private void TinhDongQuyen(DataRow r, bool laKhach)
        {
            int maVt = Convert.ToInt32(r["MAVAITRO"]);
            HashSet<int> theoVt;
            if (!vtGoc.TryGetValue(maVt, out theoVt)) theoVt = new HashSet<int>();
            Dictionary<int, bool> rieng = QuyenRieng(maTkChon);

            List<DongQuyen> ds = new List<DongQuyen>();
            foreach (Quyen q in dsQuyen)
            {
                // Quyền cổng khách hàng (KH_) chỉ liên quan tài khoản khách hàng và ngược lại
                if (laKhach != PhanQuyenBUS.LaQuyenCongKhachHang(q.Ky)) continue;

                DongQuyen d = new DongQuyen { Q = q, TheoVaiTro = theoVt.Contains(q.Ma) };
                bool v;
                if (rieng.TryGetValue(q.Ma, out v)) d.Rieng = v;
                d.HieuLuc = (d.TheoVaiTro && d.Rieng != false) || d.Rieng == true;
                ds.Add(d);
            }
            dongQuyen = ds;
        }

        private void HienThiQuyen()
        {
            string tuKhoa = Bo(txtTimKiemQuyen.Text.Trim());
            int loai = cboLoaiXem.SelectedIndex;
            HashSet<int> giu = giuChonQuyen;
            giuChonQuyen = null;

            dangNap = true;
            dgvQuyen.SuspendLayout();
            dgvQuyen.Rows.Clear();

            foreach (DongQuyen d in dongQuyen)
            {
                if (loai == 1 && !d.HieuLuc) continue;
                if (loai == 2 && d.HieuLuc) continue;
                if (loai == 3 && d.Rieng == null) continue;
                if (tuKhoa.Length > 0 && !Bo(d.Q.Ky + " " + d.Q.Ten + " " + d.Q.Nhom).Contains(tuKhoa)) continue;

                int i = dgvQuyen.Rows.Add(d.Q.Nhom, d.Q.Ky, d.Q.Ten,
                    d.TheoVaiTro ? "Có" : "—", TenRieng(d.Rieng), d.HieuLuc ? "Có" : "Không");
                DataGridViewRow dong = dgvQuyen.Rows[i];
                dong.Tag = d;
                if (d.Q.Mota.Length > 0) dong.Cells[colQKyHieu.Index].ToolTipText = d.Q.Mota;

                if (d.Rieng == true) dong.Cells[colQRieng.Index].Style.ForeColor = EmeraldDam;
                else if (d.Rieng == false) dong.Cells[colQRieng.Index].Style.ForeColor = RoseDam;
                dong.Cells[colQHieuLuc.Index].Style.ForeColor = d.HieuLuc ? EmeraldDam : Slate;
                if (!d.HieuLuc) dong.Cells[colQTen.Index].Style.ForeColor = Slate;
            }

            dgvQuyen.ClearSelection();
            if (giu != null)
            {
                foreach (DataGridViewRow dong in dgvQuyen.Rows)
                {
                    DongQuyen d = dong.Tag as DongQuyen;
                    if (d != null && giu.Contains(d.Q.Ma)) dong.Selected = true;
                }
            }
            dgvQuyen.ResumeLayout();
            dangNap = false;

            // Tóm tắt theo toàn bộ quyền của tài khoản (không phụ thuộc bộ lọc đang xem)
            int tong = dongQuyen.Count;
            int hieuLuc = dongQuyen.Count(x => x.HieuLuc);
            int theoVaiTro = dongQuyen.Count(x => x.TheoVaiTro);
            int capThem = dongQuyen.Count(x => x.Rieng == true && !x.TheoVaiTro);
            int thuHoi = dongQuyen.Count(x => x.Rieng == false && x.TheoVaiTro);
            lblTomTat.Text = "Hiệu lực " + hieuLuc + " / " + tong + " quyền   ·   theo vai trò " + theoVaiTro +
                             "   ·   cấp thêm " + capThem + "   ·   thu hồi " + thuHoi;

            CapNhatNutQuyen();
        }

        private void CapNhatNutQuyen()
        {
            List<DongQuyen> chon = DongQuyenDangChon();
            int n = chon.Count;
            bool coTk = DongDangChon() != null;
            bool choSua = laQuanTri && coTk && n > 0;

            // Chỉ bật khi có ít nhất một quyền đã chọn thật sự đổi trạng thái được
            btnCapThem.Enabled = choSua && chon.Any(x => !x.HieuLuc);
            btnThuHoi.Enabled = choSua && chon.Any(x => x.HieuLuc);
            btnVeMacDinh.Enabled = choSua && chon.Any(x => x.Rieng != null);

            btnCapThem.Text = n > 0 ? "Cấp thêm (" + n + ")" : "Cấp thêm";
            btnThuHoi.Text = n > 0 ? "Thu hồi (" + n + ")" : "Thu hồi";
            btnVeMacDinh.Text = n > 0 ? "Về mặc định (" + n + ")" : "Về mặc định";
        }

        private List<DongQuyen> DongQuyenDangChon()
        {
            return dgvQuyen.SelectedRows.Cast<DataGridViewRow>()
                .Select(x => x.Tag as DongQuyen)
                .Where(x => x != null)
                .ToList();
        }

        private void ApDungQuyenRieng(ThaoTacQuyen thaoTac)
        {
            DataRow r = DongDangChon();
            if (r == null) return;

            int matk = Convert.ToInt32(r["MATK"]);
            string ten = Convert.ToString(r["TENDANGNHAP"]);

            // Chỉ lấy các quyền thật sự đổi trạng thái theo từng thao tác
            IEnumerable<DongQuyen> loc = DongQuyenDangChon();
            string hanhDong;
            switch (thaoTac)
            {
                case ThaoTacQuyen.CapThem:
                    loc = loc.Where(x => !x.HieuLuc);
                    hanhDong = "Cấp thêm";
                    break;
                case ThaoTacQuyen.ThuHoi:
                    loc = loc.Where(x => x.HieuLuc);
                    hanhDong = "Thu hồi";
                    break;
                default:
                    loc = loc.Where(x => x.Rieng != null);
                    hanhDong = "Đưa về mặc định";
                    break;
            }

            List<DongQuyen> ds = loc.ToList();
            if (ds.Count == 0)
            {
                MessageBox.Show("Các quyền đã chọn đã ở đúng trạng thái yêu cầu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string noiDung;
            switch (thaoTac)
            {
                case ThaoTacQuyen.CapThem:
                    noiDung = "Cấp thêm " + ds.Count + " quyền cho tài khoản \"" + ten + "\"?\n\n" + DanhSachNgan(ds);
                    break;
                case ThaoTacQuyen.ThuHoi:
                    noiDung = "Thu hồi " + ds.Count + " quyền của tài khoản \"" + ten + "\"?\n\n" + DanhSachNgan(ds) +
                              "\n\nTài khoản sẽ mất các quyền này ngay, kể cả khi vai trò có quyền đó.";
                    break;
                default:
                    noiDung = "Đưa " + ds.Count + " quyền của tài khoản \"" + ten + "\" về mặc định theo vai trò?\n\n" +
                              DanhSachNgan(ds) + "\n\nCác quyền cấp thêm / thu hồi riêng đối với những quyền này sẽ bị xóa.";
                    break;
            }
            if (!XacNhan(noiDung, hanhDong)) return;

            List<int> ma = ds.Select(x => x.Q.Ma).ToList();
            string ketQua;
            string loi;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try { loi = bus.DatQuyenRieng(matk, ma, thaoTac, out ketQua); }
            finally { Cursor.Current = cu; }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            giuChonQuyen = new HashSet<int>(ma);
            thongBaoSauTai = ten + ": " + ketQua;
            TaiDuLieu();
        }

        /// <summary>
        /// Chạy một thao tác ghi của BUS (trả về chuỗi lỗi, null = thành công).
        /// Thành công: tải lại danh sách và hiện thông báo ở lblPhuDe.
        /// </summary>
        private void ThucHien(Func<string> hanhDong, string thongBao)
        {
            string loi;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try { loi = hanhDong(); }
            finally { Cursor.Current = cu; }

            if (loi != null)
            {
                MessageBox.Show(loi, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            thongBaoSauTai = thongBao;
            TaiDuLieu();
        }

        private static string DanhSachNgan(List<DongQuyen> ds)
        {
            const int toiDa = 6;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < ds.Count && i < toiDa; i++)
                sb.AppendLine("•  " + ds[i].Q.Ky);
            if (ds.Count > toiDa) sb.Append("…và " + (ds.Count - toiDa) + " quyền khác");
            return sb.ToString().TrimEnd();
        }

        // ════════════════════════════════════════════════════════════
        //  TAB: MA TRẬN QUYỀN THEO VAI TRÒ
        // ════════════════════════════════════════════════════════════
        private void NapLocNhom()
        {
            string dangChon = cboNhomVT.SelectedIndex > 0 ? cboNhomVT.SelectedItem as string : null;

            dangNap = true;
            cboNhomVT.Items.Clear();
            cboNhomVT.Items.Add("Tất cả nhóm chức năng");
            foreach (string nhom in dsQuyen.Select(x => x.Nhom).Distinct())
                cboNhomVT.Items.Add(nhom);

            int i = dangChon == null ? 0 : cboNhomVT.Items.IndexOf(dangChon);
            cboNhomVT.SelectedIndex = i < 0 ? 0 : i;
            dangNap = false;
        }

        /// <summary>Mỗi vai trò là một cột ô tích (Tag = MAVAITRO); dựng lại mỗi lần tải dữ liệu.</summary>
        private void DungCotMaTran()
        {
            dangNap = true;
            dgvMaTran.Rows.Clear();
            for (int i = dgvMaTran.Columns.Count - 1; i >= 0; i--)
            {
                if (dgvMaTran.Columns[i].Tag is int) dgvMaTran.Columns.RemoveAt(i);
            }

            foreach (VaiTro v in dsVaiTro)
            {
                DataGridViewCheckBoxColumn c = new DataGridViewCheckBoxColumn();
                c.Name = "colVT" + v.Ma;
                c.HeaderText = v.Ten + "\n" + v.SoTk + " tài khoản";
                c.Tag = v.Ma;
                c.FillWeight = 14F;
                c.MinimumWidth = 90;
                c.ThreeState = false;
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.DefaultCellStyle.Padding = Padding.Empty;
                dgvMaTran.Columns.Add(c);
            }
            dangNap = false;
        }

        private void HienThiMaTran()
        {
            if (dsQuyen == null) return;

            string tuKhoa = Bo(txtTimKiemVT.Text.Trim());
            string nhomLoc = cboNhomVT.SelectedIndex > 0 ? cboNhomVT.SelectedItem as string : null;

            dangNap = true;
            dgvMaTran.SuspendLayout();
            dgvMaTran.Rows.Clear();

            string nhomTruoc = null;
            foreach (Quyen q in dsQuyen)
            {
                if (nhomLoc != null && q.Nhom != nhomLoc) continue;
                if (tuKhoa.Length > 0 && !Bo(q.Ky + " " + q.Ten + " " + q.Nhom).Contains(tuKhoa)) continue;

                int i = dgvMaTran.Rows.Add();
                DataGridViewRow dong = dgvMaTran.Rows[i];
                dong.Tag = q;

                // Tên nhóm chỉ hiện ở dòng đầu của mỗi nhóm cho dễ đọc
                bool dauNhom = q.Nhom != nhomTruoc;
                nhomTruoc = q.Nhom;
                dong.Cells[colMNhom.Index].Value = dauNhom ? q.Nhom : string.Empty;
                if (dauNhom) dong.Cells[colMNhom.Index].Style.Font = FontDam;
                dong.Cells[colMKy.Index].Value = q.Ky;
                dong.Cells[colMTen.Index].Value = q.Ten;
                if (q.Mota.Length > 0) dong.Cells[colMTen.Index].ToolTipText = q.Mota;

                foreach (DataGridViewColumn cot in dgvMaTran.Columns)
                {
                    if (!(cot.Tag is int)) continue;

                    int maVt = (int)cot.Tag;
                    VaiTro v = dsVaiTro.FirstOrDefault(x => x.Ma == maVt);
                    if (v == null) continue;

                    // Quyền cổng khách hàng chỉ dành cho vai trò Khách hàng và ngược lại
                    bool hopLe = (v.Ky == "KHACHHANG") == PhanQuyenBUS.LaQuyenCongKhachHang(q.Ky);
                    if (!hopLe)
                    {
                        DataGridViewTextBoxCell khong = new DataGridViewTextBoxCell();
                        khong.Value = "—";
                        khong.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        khong.Style.ForeColor = Color.FromArgb(148, 163, 184);
                        khong.Style.BackColor = NenKhoa;
                        dong.Cells[cot.Index] = khong;
                        continue;
                    }

                    bool co = vtSua[maVt].Contains(q.Ma);
                    DataGridViewCheckBoxCell o = dong.Cells[cot.Index] as DataGridViewCheckBoxCell;
                    if (o == null) continue;
                    o.Value = co;

                    // Quyền lõi của Quản trị viên: không cho gỡ (BUS cũng chặn)
                    bool khoa = v.Ky == "ADMIN" && PhanQuyenBUS.LaQuyenLoi(q.Ky) && co;
                    if (khoa)
                    {
                        o.ReadOnly = true;
                        o.Style.BackColor = NenKhoa;
                    }
                    else if (co != vtGoc[maVt].Contains(q.Ma))
                    {
                        o.Style.BackColor = NenDoi;
                    }
                }
            }

            dgvMaTran.ClearSelection();
            dgvMaTran.ResumeLayout();
            dangNap = false;
        }

        /// <summary>So sánh vtSua với vtGoc: danh sách quyền cần thêm / bỏ của từng vai trò có thay đổi.</summary>
        private List<ThayDoiQuyenVaiTro> TinhThayDoi()
        {
            List<ThayDoiQuyenVaiTro> ds = new List<ThayDoiQuyenVaiTro>();
            foreach (VaiTro v in dsVaiTro)
            {
                HashSet<int> goc, sua;
                if (!vtGoc.TryGetValue(v.Ma, out goc) || !vtSua.TryGetValue(v.Ma, out sua)) continue;

                ThayDoiQuyenVaiTro d = new ThayDoiQuyenVaiTro { MaVaiTro = v.Ma };
                d.Them.AddRange(sua.Where(x => !goc.Contains(x)));
                d.Bo.AddRange(goc.Where(x => !sua.Contains(x)));
                if (d.Them.Count + d.Bo.Count > 0) ds.Add(d);
            }
            return ds;
        }

        private bool CoThayDoiMaTran()
        {
            return TinhThayDoi().Count > 0;
        }

        private void CapNhatTrangThaiMaTran()
        {
            List<ThayDoiQuyenVaiTro> ds = TinhThayDoi();
            int them = ds.Sum(x => x.Them.Count);
            int bo = ds.Sum(x => x.Bo.Count);
            bool co = ds.Count > 0;

            if (!laQuanTri)
            {
                lblThayDoi.ForeColor = Slate;
                lblThayDoi.Text = "Chế độ chỉ xem";
            }
            else if (co)
            {
                lblThayDoi.ForeColor = AmberDam;
                lblThayDoi.Text = "Chưa lưu: +" + them + " quyền được cấp  ·  -" + bo + " quyền bị gỡ  ·  " + ds.Count + " vai trò";
            }
            else
            {
                lblThayDoi.ForeColor = Slate;
                lblThayDoi.Text = "Chưa có thay đổi";
            }

            btnLuuMaTran.Enabled = laQuanTri && co;
            btnHoanTac.Enabled = laQuanTri && co;
            btnTabVaiTro.Text = "Ma trận quyền theo vai trò" + (co ? "  ●" : string.Empty);
        }

        // ════════════════════════════════════════════════════════════
        //  CHUYỂN TAB
        // ════════════════════════════════════════════════════════════
        private void ChuyenTab(int tab)
        {
            pnlTaiKhoan.Visible = tab == 0;
            pnlVaiTro.Visible = tab == 1;
            DatKieuTab(btnTabTaiKhoan, tab == 0);
            DatKieuTab(btnTabVaiTro, tab == 1);
        }

        private static void DatKieuTab(Button b, bool dangChon)
        {
            b.BackColor = dangChon ? Indigo : Color.White;
            b.ForeColor = dangChon ? Color.White : Ink;
            b.FlatAppearance.BorderSize = dangChon ? 0 : 1;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static bool XacNhan(string noiDung, string tieuDe)
        {
            return MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static int ThuTu(string nhom)
        {
            int i = Array.IndexOf(ThuTuNhom, nhom);
            return i < 0 ? ThuTuNhom.Length : i;
        }

        private static Dictionary<int, HashSet<int>> Sao(Dictionary<int, HashSet<int>> nguon)
        {
            Dictionary<int, HashSet<int>> kq = new Dictionary<int, HashSet<int>>();
            foreach (KeyValuePair<int, HashSet<int>> kv in nguon)
                kq[kv.Key] = new HashSet<int>(kv.Value);
            return kq;
        }

        private static string TenRieng(bool? rieng)
        {
            if (rieng == null) return "—";
            return rieng.Value ? "Cấp thêm" : "Thu hồi";
        }

        private static string TenTrangThai(string ma)
        {
            switch (ma)
            {
                case QuanLyTaiKhoanBUS.HoatDong: return "Hoạt động";
                case QuanLyTaiKhoanBUS.Khoa: return "Bị khóa";
                case QuanLyTaiKhoanBUS.Ngung: return "Ngừng sử dụng";
                default: return ma;
            }
        }

        private static Color MauTrangThai(string ma)
        {
            switch (ma)
            {
                case QuanLyTaiKhoanBUS.HoatDong: return EmeraldDam;
                case QuanLyTaiKhoanBUS.Khoa: return RoseDam;
                default: return Slate;
            }
        }

        private static Color MauVaiTro(string ky)
        {
            switch (ky)
            {
                case "ADMIN": return Color.FromArgb(99, 102, 241);
                case "QLKD": return Color.FromArgb(139, 92, 246);
                case "NVKD": return Color.FromArgb(16, 185, 129);
                case "KETOAN": return Color.FromArgb(245, 158, 11);
                default: return Color.FromArgb(14, 165, 233);
            }
        }

        /// <summary>Chữ viết tắt cho avatar: chữ cái đầu của từ đầu và từ cuối.</summary>
        private static string VietTat(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "?";
            string[] p = ten.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string s = p.Length == 1
                ? (p[0].Length > 1 ? p[0].Substring(0, 2) : p[0])
                : p[0].Substring(0, 1) + p[p.Length - 1].Substring(0, 1);
            return s.ToUpperInvariant();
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
