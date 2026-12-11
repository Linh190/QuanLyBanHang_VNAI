using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// Hộp thoại của frmQuanLyHoSoNhanVien, có hai chế độ:
    ///   Thêm : nhập hồ sơ nhân viên mới (mã nội bộ được gợi ý sẵn, luôn ở trạng thái "Đang làm việc").
    ///   Sửa  : cập nhật toàn bộ hồ sơ của một nhân viên có sẵn, kể cả trạng thái làm việc.
    /// Giao diện nằm trong FrmThemSuaHoSoNhanVien.Designer.cs. Nghiệp vụ ở QuanLyHoSoNhanVienBUS
    /// (trả về chuỗi lỗi, null = thành công).
    /// </summary>
    public partial class FrmThemSuaHoSoNhanVien : Form
    {
        private readonly QuanLyHoSoNhanVienBUS bus = new QuanLyHoSoNhanVienBUS();

        private readonly bool cheDoSua;
        private readonly int maNvSua;
        private readonly DataRow dongSua;   // dữ liệu hiện tại của nhân viên (chế độ sửa)

        /// <summary>MANV của nhân viên vừa thêm / sửa — dùng để chọn lại dòng đó trong danh sách.</summary>
        public int MaNhanVien { get; private set; }

        /// <summary>MANVNOIBO (đã chuẩn hóa) của nhân viên vừa thêm / sửa.</summary>
        public string MaNoiBo { get; private set; }

        /// <summary>Chế độ thêm nhân viên mới.</summary>
        public FrmThemSuaHoSoNhanVien()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Chế độ sửa hồ sơ. nhanVien là một dòng có các cột MANV, MANVNOIBO, HOTEN, NGAYSINH, GIOITINH,
        /// DIACHI, SDT, EMAILCONGVIEC, NGAYVAOLAM, CHUCVU, PHONGBAN, TRANGTHAILAMVIEC (xem QuanLyHoSoNhanVienBUS.LayMot).
        /// </summary>
        public FrmThemSuaHoSoNhanVien(DataRow nhanVien) : this()
        {
            if (nhanVien == null) throw new ArgumentNullException("nhanVien");
            cheDoSua = true;
            dongSua = nhanVien;
            maNvSua = Convert.ToInt32(nhanVien["MANV"]);
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaHoSoNhanVien_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            NapPhongBan();

            if (cheDoSua) ApDungCheDoSua();
            else ApDungCheDoThem();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            AnLoi();

            HoSoNhanVienDTO d = new HoSoNhanVienDTO
            {
                MaNoiBo = txtMa.Text,
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value.Date : null,
                GioiTinh = cboGioiTinh.SelectedIndex > 0 ? cboGioiTinh.SelectedItem as string : null,
                Sdt = txtSdt.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                ChucVu = txtChucVu.Text,
                PhongBan = cboPhongBan.Text,
                NgayVaoLam = dtpNgayVaoLam.Checked ? (DateTime?)dtpNgayVaoLam.Value.Date : null,
                TrangThai = cboTrangThai.SelectedIndex == 1 ? QuanLyHoSoNhanVienBUS.Ngung : QuanLyHoSoNhanVienBUS.DangLam
            };

            string loi;
            int maMoi = 0;
            btnLuu.Enabled = false;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                loi = cheDoSua ? bus.CapNhat(maNvSua, d) : bus.Them(d, out maMoi);
            }
            finally
            {
                Cursor.Current = cu;
                btnLuu.Enabled = true;
            }

            if (loi != null)
            {
                HienLoi(loi);
                return;
            }

            MaNhanVien = cheDoSua ? maNvSua : maMoi;
            MaNoiBo = d.MaNoiBo;    // BUS đã chuẩn hóa (cắt khoảng trắng, chữ hoa)
            DialogResult = DialogResult.OK;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        // ════════════════════════════════════════════════════════════
        //  CHẾ ĐỘ HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        private void ApDungCheDoThem()
        {
            Text = "Thêm nhân viên";
            lblTieuDe.Text = "Thêm hồ sơ nhân viên";
            lblPhuDe.Text = "Nhập thông tin nhân viên. Các mục có dấu * là bắt buộc.";
            btnLuu.Text = "Thêm nhân viên";

            try
            {
                txtMa.Text = bus.GoiYMa();
            }
            catch (Exception ex)
            {
                // Không lấy được mã gợi ý: để trống cho người dùng tự nhập
                Debug.WriteLine("[FrmThemSuaHoSoNhanVien] " + ex.Message);
            }

            dtpNgaySinh.Checked = false;
            dtpNgayVaoLam.Checked = false;
            cboGioiTinh.SelectedIndex = 0;

            // Nhân viên mới luôn "Đang làm việc"
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.Enabled = false;

            txtHoTen.Focus();
        }

        private void ApDungCheDoSua()
        {
            DataRow r = dongSua;

            Text = "Sửa hồ sơ nhân viên";
            lblTieuDe.Text = "Cập nhật hồ sơ nhân viên";
            lblPhuDe.Text = "Nhân viên: " + S(r["HOTEN"]) + " (" + S(r["MANVNOIBO"]) + "). Các mục có dấu * là bắt buộc.";
            btnLuu.Text = "Lưu thay đổi";

            txtMa.Text = S(r["MANVNOIBO"]);
            txtHoTen.Text = S(r["HOTEN"]);
            DatNgay(dtpNgaySinh, r["NGAYSINH"]);
            DatNgay(dtpNgayVaoLam, r["NGAYVAOLAM"]);

            int gt = cboGioiTinh.Items.IndexOf(S(r["GIOITINH"]));
            cboGioiTinh.SelectedIndex = gt < 0 ? 0 : gt;

            txtSdt.Text = S(r["SDT"]);
            txtEmail.Text = S(r["EMAILCONGVIEC"]);
            txtDiaChi.Text = S(r["DIACHI"]);
            txtChucVu.Text = S(r["CHUCVU"]);
            cboPhongBan.Text = S(r["PHONGBAN"]);

            cboTrangThai.SelectedIndex = S(r["TRANGTHAILAMVIEC"]) == QuanLyHoSoNhanVienBUS.Ngung ? 1 : 0;

            txtHoTen.Focus();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        /// <summary>Gợi ý các phòng ban đang có (vẫn cho nhập phòng ban mới).</summary>
        private void NapPhongBan()
        {
            try
            {
                cboPhongBan.Items.Clear();
                foreach (string p in bus.LayPhongBan())
                    cboPhongBan.Items.Add(p);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmThemSuaHoSoNhanVien] " + ex.Message);
            }
        }

        /// <summary>Đặt giá trị cho ô ngày có hộp kiểm: không có giá trị thì bỏ chọn.</summary>
        private static void DatNgay(DateTimePicker dtp, object v)
        {
            if (v == null || v == DBNull.Value)
            {
                dtp.Checked = false;
                return;
            }

            DateTime d = Convert.ToDateTime(v);
            if (d < dtp.MinDate) d = dtp.MinDate;
            if (d > dtp.MaxDate) d = dtp.MaxDate;
            dtp.Value = d;
            dtp.Checked = true;
        }

        private static string S(object o)
        {
            return o == null || o == DBNull.Value ? string.Empty : Convert.ToString(o);
        }

        private void HienLoi(string noiDung)
        {
            lblLoi.Text = noiDung;
            lblLoi.Visible = true;
        }

        private void AnLoi()
        {
            lblLoi.Visible = false;
        }
    }
}
