using System;
using System.Data;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Hộp thoại Thêm / Sửa / Hoàn thành một lịch hẹn chăm sóc khách hàng (bảng HOATDONG).
    ///   Thêm mới   : new FrmThemSuaLichHen(maKH, tenDonVi, maNVMacDinh, null, null)
    ///   Sửa        : new FrmThemSuaLichHen(maKH, tenDonVi, maNVMacDinh, dong, null)
    ///   Hoàn thành : new FrmThemSuaLichHen(maKH, tenDonVi, maNVMacDinh, dong, "HOAN_THANH")  (mở sẵn ô kết quả)
    /// dong là DataRow từ LichHenKhachHangBUS.LayDanhSach. Lưu thành công thì DialogResult = OK.
    ///
    /// Giao diện nằm trong FrmThemSuaLichHen.Designer.cs (mở FrmThemSuaLichHen.cs [Design] để kéo thả / chỉnh sửa).
    /// </summary>
    public partial class FrmThemSuaLichHen : Form
    {
        private readonly LichHenKhachHangBUS bus = new LichHenKhachHangBUS();
        private readonly int maKH;
        private readonly string tenDonVi;
        private readonly int maNVMacDinh;
        private readonly DataRow dongSua;               // null = thêm mới
        private readonly string trangThaiMacDinh;       // null = theo dữ liệu / mặc định "Đã lên lịch"

        /// <summary>Bắt buộc có hàm tạo không tham số để Designer mở được form.</summary>
        public FrmThemSuaLichHen() : this(0, string.Empty, 0, null, null)
        {
        }

        public FrmThemSuaLichHen(int maKH, string tenDonVi, int maNVMacDinh, DataRow dongSua, string trangThaiMacDinh)
        {
            this.maKH = maKH;
            this.tenDonVi = tenDonVi ?? string.Empty;
            this.maNVMacDinh = maNVMacDinh;
            this.dongSua = dongSua;
            this.trangThaiMacDinh = trangThaiMacDinh;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaLichHen_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            lblPhuDe.Text = "Khách hàng: " + tenDonVi;
            NapNhanVien();
            NapCoHoi();

            cboLoai.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;

            // Mặc định: giờ chẵn kế tiếp
            DateTime bay = DateTime.Now.AddHours(1);
            dtpDuKien.Value = new DateTime(bay.Year, bay.Month, bay.Day, bay.Hour, 0, 0);
            dtpHoanTat.Value = CatGiay(DateTime.Now);

            if (dongSua != null)
            {
                Text = "Cập nhật lịch hẹn";
                lblTieuDe.Text = "Cập nhật lịch hẹn";
                NapDuLieuSua();
            }

            if (trangThaiMacDinh != null)
            {
                int vt = Array.IndexOf(LichHenTen.MaTrangThai, trangThaiMacDinh);
                if (vt >= 0) cboTrangThai.SelectedIndex = vt;
                if (trangThaiMacDinh == LichHenKhachHangBUS.HoanThanh)
                {
                    Text = "Hoàn thành lịch hẹn";
                    lblTieuDe.Text = "Hoàn thành lịch hẹn";
                    dtpHoanTat.Value = CatGiay(DateTime.Now);
                }
            }

            CapNhatTheoTrangThai();

            if (dongSua == null) txtTieuDe.Focus();
            else if (trangThaiMacDinh == LichHenKhachHangBUS.HoanThanh) txtKetQua.Focus();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatTheoTrangThai();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = string.Empty;

            MucChonKH nv = cboNhanVien.SelectedItem as MucChonKH;
            MucChonKH ch = cboCoHoi.SelectedItem as MucChonKH;
            int iLoai = cboLoai.SelectedIndex;
            int iTt = cboTrangThai.SelectedIndex;

            LichHenInput lh = new LichHenInput
            {
                MaHoatDong = dongSua == null ? 0 : Convert.ToInt32(dongSua["MAHOATDONG"]),
                MaKH = maKH,
                MaNV = nv == null ? 0 : nv.Ma,
                MaCH = ch == null ? (int?)null : ch.Ma,
                Loai = iLoai < 0 ? string.Empty : LichHenTen.MaLoai[iLoai],
                TieuDe = txtTieuDe.Text,
                NoiDung = txtNoiDung.Text,
                ThoiGianDuKien = CatGiay(dtpDuKien.Value),
                ThoiGianHoanTat = dtpHoanTat.Enabled ? (DateTime?)CatGiay(dtpHoanTat.Value) : null,
                TrangThai = iTt < 0 ? string.Empty : LichHenTen.MaTrangThai[iTt],
                KetQua = txtKetQua.Text,
                NguoiThamDu = txtNguoiThamDu.Text
            };

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            try
            {
                int ma;
                loi = bus.Luu(lh, out ma);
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

            // Sửa: người đang phụ trách lịch. Thêm mới: nhân viên kinh doanh là chính mình; Quản lý kinh doanh mặc định
            // là nhân viên phụ trách khách hàng.
            int ma;
            string tenDuPhong;
            if (dongSua != null)
            {
                ma = Convert.ToInt32(dongSua["MANV"]);
                tenDuPhong = Chuoi("TEN_NV");
            }
            else if (bus.LaNhanVienKinhDoanh)
            {
                int? mine = bus.MaNhanVienPhamVi;
                ma = mine.HasValue ? mine.Value : 0;
                tenDuPhong = "Tôi (" + Session.UserName + ")";
            }
            else
            {
                ma = maNVMacDinh;
                tenDuPhong = "Nhân viên phụ trách khách hàng";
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

            // Nhân viên kinh doanh chỉ được ghi lịch cho chính mình
            cboNhanVien.Enabled = !bus.LaNhanVienKinhDoanh;
        }

        private void NapCoHoi()
        {
            cboCoHoi.Items.Clear();
            cboCoHoi.Items.Add("(Không gắn cơ hội)");
            try
            {
                foreach (DataRow r in bus.LayCoHoi(maKH).Rows)
                {
                    string ten = Convert.ToString(r["TENCOHOI"]);
                    if (Convert.ToString(r["TRANGTHAI"]) != "DANG_MO") ten += "  (đã đóng)";
                    cboCoHoi.Items.Add(new MucChonKH(Convert.ToInt32(r["MACH"]), ten));
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không tải được danh sách cơ hội: " + Ngan(ex);
            }
            cboCoHoi.SelectedIndex = 0;
        }

        private void NapDuLieuSua()
        {
            int iLoai = Array.IndexOf(LichHenTen.MaLoai, Chuoi("LOAIHOATDONG"));
            if (iLoai >= 0) cboLoai.SelectedIndex = iLoai;

            int iTt = Array.IndexOf(LichHenTen.MaTrangThai, Chuoi("TRANGTHAI"));
            if (iTt >= 0) cboTrangThai.SelectedIndex = iTt;

            txtTieuDe.Text = Chuoi("TIEUDE");
            txtNoiDung.Text = Chuoi("NOIDUNG");
            txtNguoiThamDu.Text = Chuoi("NGUOITHAMDU");
            txtKetQua.Text = Chuoi("KETQUA");

            if (dongSua["THOIGIANDUKIEN"] != DBNull.Value)
                dtpDuKien.Value = Convert.ToDateTime(dongSua["THOIGIANDUKIEN"]);
            if (dongSua["THOIGIANHOANTAT"] != DBNull.Value)
                dtpHoanTat.Value = Convert.ToDateTime(dongSua["THOIGIANHOANTAT"]);

            if (dongSua["MACH"] != DBNull.Value)
            {
                int ma = Convert.ToInt32(dongSua["MACH"]);
                for (int i = 1; i < cboCoHoi.Items.Count; i++)
                {
                    if (((MucChonKH)cboCoHoi.Items[i]).Ma == ma) { cboCoHoi.SelectedIndex = i; break; }
                }
            }
        }

        /// <summary>Giờ hoàn tất chỉ dùng khi "Hoàn thành"; ô kết quả dùng khi "Hoàn thành" hoặc "Đã hủy" (ghi lý do).</summary>
        private void CapNhatTheoTrangThai()
        {
            int i = cboTrangThai.SelectedIndex;
            string tt = i < 0 ? string.Empty : LichHenTen.MaTrangThai[i];
            bool hoanThanh = tt == LichHenKhachHangBUS.HoanThanh;
            bool huy = tt == LichHenKhachHangBUS.Huy;

            dtpHoanTat.Enabled = hoanThanh;
            lblHoanTat.Enabled = hoanThanh;
            txtKetQua.Enabled = hoanThanh || huy;
            lblKetQua.Enabled = hoanThanh || huy;
            lblKetQua.Text = huy ? "Lý do hủy (không bắt buộc)"
                           : (hoanThanh ? "Kết quả thực hiện *" : "Kết quả thực hiện (nhập khi hoàn thành)");
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private string Chuoi(string cot)
        {
            object v = dongSua[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
        }

        /// <summary>Bỏ giây (ô chọn ngày giờ chỉ hiển thị đến phút).</summary>
        private static DateTime CatGiay(DateTime d)
        {
            return new DateTime(d.Year, d.Month, d.Day, d.Hour, d.Minute, 0);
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

    /// <summary>Mã ↔ tên hiển thị của loại hoạt động và trạng thái lịch hẹn (cùng thứ tự với ComboBox trong Designer).</summary>
    internal static class LichHenTen
    {
        public static readonly string[] MaLoai = { "GAP_MAT", "CUOC_GOI", "DEMO", "TAP_HUAN", "KHAC" };
        public static readonly string[] TenLoai = { "Gặp mặt", "Cuộc gọi", "Demo sản phẩm", "Tập huấn", "Khác" };
        public static readonly string[] MaTrangThai = { "LEN_LICH", "HOAN_THANH", "HUY" };
        public static readonly string[] TenTrangThai = { "Đã lên lịch", "Hoàn thành", "Đã hủy" };

        public static string Loai(string ma)
        {
            int i = Array.IndexOf(MaLoai, ma);
            return i < 0 ? ma : TenLoai[i];
        }

        public static string TrangThai(string ma)
        {
            int i = Array.IndexOf(MaTrangThai, ma);
            return i < 0 ? ma : TenTrangThai[i];
        }
    }
}
