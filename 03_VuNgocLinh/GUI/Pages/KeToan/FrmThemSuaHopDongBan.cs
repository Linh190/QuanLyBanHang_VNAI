using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KeToan
{
    /// <summary>Chế độ mở hộp thoại soạn hợp đồng bán.</summary>
    public enum CheDoHopDong
    {
        /// <summary>Soạn hợp đồng mới từ các đơn hàng đã xác nhận (UC73).</summary>
        Tao,
        /// <summary>Cập nhật hợp đồng đang ở trạng thái Nháp (UC74).</summary>
        Sua,
        /// <summary>Lập hợp đồng gia hạn từ hợp đồng đang thực hiện hoặc đã hết hạn (UC77).</summary>
        GiaHan
    }

    /// <summary>
    /// Hộp thoại soạn, cập nhật hoặc gia hạn hợp đồng bán, mở từ frmQuanLyHopDongBan (Kế toán).
    ///   Tạo      : chọn khách hàng, chọn một hoặc nhiều đơn hàng đã xác nhận chưa thuộc hợp đồng nào,
    ///              nhập số hợp đồng, tên, giá trị, thời hạn, điều khoản thanh toán, căn cứ ký kết và ghi chú.
    ///              Hệ thống hiển thị tổng giá trị các đơn hàng đã chọn để đối chiếu với giá trị hợp đồng.
    ///   Sửa      : khách hàng giữ nguyên; hợp đồng MOI được đổi danh sách đơn hàng.
    ///   Gia hạn  : cùng khách hàng với hợp đồng gốc, không gắn đơn hàng, ngày hiệu lực sau ngày hết hạn của hợp đồng gốc.
    /// Hợp đồng luôn được lưu ở trạng thái Nháp. Kiểm tra dữ liệu và lưu do HopDongBanBUS đảm nhiệm.
    /// Giao diện nằm trong FrmThemSuaHopDongBan.Designer.cs.
    /// </summary>
    public partial class FrmThemSuaHopDongBan : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color Amber = Color.FromArgb(180, 83, 9);
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private readonly HopDongBanBUS bus = new HopDongBanBUS();
        private readonly CheDoHopDong cheDo;
        private readonly DataRow hd;          // hợp đồng đang sửa (Sua) hoặc hợp đồng gốc (GiaHan); null khi Tao
        private readonly int maKhChon;        // khách hàng chọn sẵn khi Tao; 0 = không chọn sẵn

        private bool dangNap;                 // đang đổ dữ liệu vào control: bỏ qua sự kiện thay đổi
        private bool tenDaSua;                // người dùng đã tự sửa tên hợp đồng: không ghi đè bằng gợi ý nữa
        private bool giaTriDaSua;             // người dùng đã tự nhập giá trị: không tự cộng theo đơn hàng nữa
        private bool coDonHang;               // hợp đồng này gắn đơn hàng (MOI) hay không (GIA_HAN)
        private bool khoa;                    // không đủ điều kiện để soạn: giữ form khóa
        private int maKH;
        private decimal tongDon;

        /// <summary>MAHD của hợp đồng vừa lưu (0 nếu chưa lưu); frmQuanLyHopDongBan dùng để chọn lại dòng.</summary>
        public int MaHDDaLuu { get; private set; }

        private sealed class MucKhachHang
        {
            public int MaKH;
            public string Chu;
            public override string ToString() { return Chu; }
        }

        /// <param name="cheDo">Tạo / Sửa / Gia hạn.</param>
        /// <param name="hd">Dòng hợp đồng (cột như HopDongBanDAL.LayDanhSach): hợp đồng đang sửa hoặc hợp đồng gốc khi gia hạn; null khi tạo.</param>
        /// <param name="maKhChon">Khách hàng chọn sẵn khi tạo mới; 0 = không chọn sẵn.</param>
        public FrmThemSuaHopDongBan(CheDoHopDong cheDo, DataRow hd, int maKhChon)
        {
            this.cheDo = cheDo;
            this.hd = hd;
            this.maKhChon = maKhChon;
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmThemSuaHopDongBan_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            dtpNgayHieuLuc.Value = DateTime.Today;
            dtpNgayHetHan.Value = DateTime.Today.AddYears(1);
            dangNap = false;

            if (!bus.LaKeToan)
            {
                KhoaForm("Trang này chỉ dành cho Kế toán.");
                return;
            }

            try
            {
                switch (cheDo)
                {
                    case CheDoHopDong.Sua: NapSua(); break;
                    case CheDoHopDong.GiaHan: NapGiaHan(); break;
                    default: NapTao(); break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmThemSuaHopDongBan] " + ex);
                KhoaForm("Không tải được dữ liệu: " + Ngan(ex));
            }
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;

            MucKhachHang m = cboKhachHang.SelectedItem as MucKhachHang;
            maKH = m == null ? 0 : m.MaKH;

            try
            {
                NapDonHang();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmThemSuaHopDongBan] " + ex);
                HienLoi("Không tải được danh sách đơn hàng: " + Ngan(ex));
            }

            GoiYTen();
        }

        private void dgvDonHang_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDonHang.IsCurrentCellDirty) dgvDonHang.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvDonHang_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex != colChon.Index) return;
            lblLoi.Text = string.Empty;
            CapNhatTong();
        }

        private void Nhap_Changed(object sender, EventArgs e)
        {
            if (dangNap) return;
            lblLoi.Text = string.Empty;

            // Ngày hết hạn không được trước ngày hiệu lực.
            if (sender == dtpNgayHieuLuc && !chkKhongThoiHan.Checked && dtpNgayHetHan.Value.Date < dtpNgayHieuLuc.Value.Date)
            {
                dangNap = true;
                dtpNgayHetHan.Value = dtpNgayHieuLuc.Value.Date;
                dangNap = false;
            }
        }

        private void txtTenHopDong_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            tenDaSua = true;
            lblLoi.Text = string.Empty;
        }

        private void txtGiaTri_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            giaTriDaSua = true;
            lblLoi.Text = string.Empty;
        }

        private void txtGiaTri_Leave(object sender, EventArgs e)
        {
            decimal v;
            if (!ParseTien(txtGiaTri.Text, out v)) return;

            dangNap = true;
            txtGiaTri.Text = DinhDangTien(v);
            dangNap = false;
        }

        private void btnDungTong_Click(object sender, EventArgs e)
        {
            if (!coDonHang || tongDon <= 0) return;
            giaTriDaSua = false;
            DatGiaTri(tongDon);
        }

        private void chkKhongThoiHan_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayHetHan.Enabled = !chkKhongThoiHan.Checked && !khoa;
            lblNhanHetHan.ForeColor = chkKhongThoiHan.Checked ? Slate : Color.FromArgb(51, 65, 85);
            if (!dangNap) lblLoi.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            decimal giaTri;
            if (!ParseTien(txtGiaTri.Text, out giaTri))
            {
                HienLoi("Giá trị hợp đồng không hợp lệ. Hãy nhập số tiền, ví dụ 120.000.000.");
                txtGiaTri.Focus();
                return;
            }

            HopDongBanInput x = new HopDongBanInput();
            x.MaHD = cheDo == CheDoHopDong.Sua ? Convert.ToInt32(hd["MAHD"]) : 0;
            x.MaKH = maKH;
            x.MaHdGoc = cheDo == CheDoHopDong.GiaHan ? Convert.ToInt32(hd["MAHD"]) : 0;
            x.SoHopDong = txtSoHopDong.Text;
            x.TenHopDong = txtTenHopDong.Text;
            x.GiaTri = giaTri;
            x.NgayHieuLuc = dtpNgayHieuLuc.Value.Date;
            x.NgayHetHan = chkKhongThoiHan.Checked ? (DateTime?)null : dtpNgayHetHan.Value.Date;
            x.DieuKhoanThanhToan = txtDieuKhoan.Text;
            x.CanCuKyKet = txtCanCu.Text;
            x.GhiChu = txtGhiChu.Text;
            x.MaDonHang = coDonHang ? DonHangDaChon() : new List<int>();

            // Đối chiếu giá trị hợp đồng với tổng các đơn hàng đã chọn (chỉ cảnh báo, không chặn).
            if (coDonHang && x.MaDonHang.Count > 0 && giaTri != tongDon)
            {
                string hoi = "Giá trị hợp đồng (" + DinhDangTien(giaTri) + " đ) khác tổng giá trị các đơn hàng đã chọn ("
                             + DinhDangTien(tongDon) + " đ).\n\nBạn vẫn muốn lưu hợp đồng với giá trị này?";
                if (MessageBox.Show(hoi, "Đối chiếu giá trị", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            btnLuu.Enabled = false;
            Cursor = Cursors.WaitCursor;
            string loi;
            int maMoi = 0;
            try
            {
                switch (cheDo)
                {
                    case CheDoHopDong.Sua:
                        loi = bus.CapNhat(x);
                        maMoi = x.MaHD;
                        break;
                    case CheDoHopDong.GiaHan:
                        loi = bus.TaoGiaHan(x, out maMoi);
                        break;
                    default:
                        loi = bus.Tao(x, out maMoi);
                        break;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLuu.Enabled = !khoa;
            }

            if (loi != null)
            {
                HienLoi(loi);
                return;
            }

            MaHDDaLuu = maMoi;
            DialogResult = DialogResult.OK;
            Close();
        }

        // ════════════════════════════════════════════════════════════
        //  NẠP DỮ LIỆU THEO CHẾ ĐỘ
        // ════════════════════════════════════════════════════════════
        private void NapTao()
        {
            lblTieuDe.Text = "Soạn hợp đồng mới";
            Text = "Soạn hợp đồng mới";
            coDonHang = true;

            DataTable kh = bus.LayKhachHangCoDonCho();
            if (kh.Rows.Count == 0)
            {
                KhoaForm("Hiện không có đơn hàng đã xác nhận nào đang chờ lập hợp đồng.");
                return;
            }

            dangNap = true;
            try
            {
                cboKhachHang.Items.Clear();
                int chon = 0;
                foreach (DataRow r in kh.Rows)
                {
                    MucKhachHang m = new MucKhachHang();
                    m.MaKH = Convert.ToInt32(r["MAKH"]);
                    string maNoiBo = Chuoi(r, "MAKHNOIBO");
                    m.Chu = Chuoi(r, "TENDONVI") + (maNoiBo.Length > 0 ? " (" + maNoiBo + ")" : string.Empty)
                            + "  ·  " + Convert.ToInt32(r["SO_DON"]) + " đơn chờ";
                    int i = cboKhachHang.Items.Add(m);
                    if (m.MaKH == maKhChon) chon = i;
                }
                cboKhachHang.SelectedIndex = chon;
                maKH = ((MucKhachHang)cboKhachHang.SelectedItem).MaKH;

                txtSoHopDong.Text = LaySoGoiY();
            }
            finally
            {
                dangNap = false;
            }

            NapDonHang();
            GoiYTen();
        }

        private void NapSua()
        {
            if (hd == null) { KhoaForm("Không xác định được hợp đồng cần cập nhật."); return; }

            string so = Chuoi(hd, "SOHOPDONG");
            lblTieuDe.Text = "Cập nhật hợp đồng " + so;
            Text = "Cập nhật hợp đồng";
            lblNhanKhachHang.Text = "Khách hàng (không đổi được khi sửa)";
            coDonHang = Chuoi(hd, "LOAIHOPDONG") == HopDongBanBUS.LoaiMoi;
            maKH = Convert.ToInt32(hd["MAKH"]);

            if (Chuoi(hd, "TRANGTHAI") != HopDongBanBUS.Nhap)
            {
                KhoaForm("Chỉ sửa được hợp đồng ở trạng thái Nháp. Hãy làm mới danh sách.");
                return;
            }

            dangNap = true;
            try
            {
                CoDinhKhachHang();

                txtSoHopDong.Text = so;
                txtTenHopDong.Text = Chuoi(hd, "TENHOPDONG");
                txtGiaTri.Text = DinhDangTien(Convert.ToDecimal(hd["GIATRI"]));
                SetNgay(dtpNgayHieuLuc, hd["NGAYHIEULUC"]);
                if (hd["NGAYHETHAN"] == DBNull.Value)
                    chkKhongThoiHan.Checked = true;
                else
                    SetNgay(dtpNgayHetHan, hd["NGAYHETHAN"]);
                txtDieuKhoan.Text = Chuoi(hd, "DIEUKHOANTHANHTOAN");
                txtCanCu.Text = Chuoi(hd, "CANCUKYKET");
                txtGhiChu.Text = Chuoi(hd, "GHICHU");
            }
            finally
            {
                dangNap = false;
            }
            tenDaSua = true;
            giaTriDaSua = true;       // giữ giá trị đã lưu; muốn lấy theo đơn hàng thì bấm "= Tổng đơn"
            chkKhongThoiHan_CheckedChanged(null, EventArgs.Empty);

            // Nếu Quản lý kinh doanh đã từ chối: nhắc lý do để kế toán sửa đúng chỗ.
            string yKien = Chuoi(hd, "YKIENDUYET");
            if (hd["MANV_DUYET"] != DBNull.Value && yKien.Length > 0)
            {
                lblLoi.ForeColor = Amber;
                lblLoi.Text = "Quản lý kinh doanh đã từ chối hợp đồng này. Lý do: " + yKien;
            }

            if (coDonHang) NapDonHang();
            else AnDonHang();
        }

        private void NapGiaHan()
        {
            if (hd == null) { KhoaForm("Không xác định được hợp đồng gốc cần gia hạn."); return; }

            string soGoc = Chuoi(hd, "SOHOPDONG");
            lblTieuDe.Text = "Gia hạn hợp đồng " + soGoc;
            Text = "Lập hợp đồng gia hạn";
            lblNhanKhachHang.Text = "Khách hàng (cùng khách hàng với hợp đồng gốc)";
            coDonHang = false;
            maKH = Convert.ToInt32(hd["MAKH"]);

            string tt = Chuoi(hd, "TRANGTHAI");
            if (tt != HopDongBanBUS.DangThucHien && tt != HopDongBanBUS.HetHan)
            {
                KhoaForm("Chỉ gia hạn được hợp đồng đang thực hiện hoặc đã hết hạn.");
                return;
            }
            if (hd["NGAYHETHAN"] == DBNull.Value)
            {
                KhoaForm("Hợp đồng " + soGoc + " không có ngày hết hạn nên không cần gia hạn.");
                return;
            }

            DateTime hetHanGoc = Convert.ToDateTime(hd["NGAYHETHAN"]).Date;
            DateTime hieuLuc = hetHanGoc.AddDays(1);

            dangNap = true;
            try
            {
                CoDinhKhachHang();

                txtSoHopDong.Text = LaySoGoiY();
                txtTenHopDong.Text = "Gia hạn " + Chuoi(hd, "TENHOPDONG");
                txtGiaTri.Text = DinhDangTien(Convert.ToDecimal(hd["GIATRI"]));
                SetNgay(dtpNgayHieuLuc, hieuLuc);
                SetNgay(dtpNgayHetHan, hieuLuc.AddYears(1).AddDays(-1));
                txtDieuKhoan.Text = Chuoi(hd, "DIEUKHOANTHANHTOAN");
            }
            finally
            {
                dangNap = false;
            }
            tenDaSua = true;
            giaTriDaSua = true;
            AnDonHang();

            lblLoi.ForeColor = Slate;
            lblLoi.Text = "Hợp đồng gốc hết hạn ngày " + hetHanGoc.ToString("dd/MM/yyyy")
                          + ". Ngày hiệu lực của hợp đồng gia hạn phải sau ngày này; giá trị và thời hạn nhập theo thỏa thuận mới.";
        }

        /// <summary>Hiện đúng một khách hàng của hợp đồng đang xử lý và không cho đổi.</summary>
        private void CoDinhKhachHang()
        {
            string maNoiBo = Chuoi(hd, "MAKHNOIBO");
            MucKhachHang m = new MucKhachHang();
            m.MaKH = maKH;
            m.Chu = Chuoi(hd, "TEN_KH") + (maNoiBo.Length > 0 ? " (" + maNoiBo + ")" : string.Empty);

            cboKhachHang.Items.Clear();
            cboKhachHang.Items.Add(m);
            cboKhachHang.SelectedIndex = 0;
            cboKhachHang.Enabled = false;
        }

        /// <summary>Hợp đồng gia hạn không gắn đơn hàng: bỏ phần chọn đơn hàng và thu nhỏ hộp thoại.</summary>
        private void AnDonHang()
        {
            if (!pnlDonHang.Visible) return;

            // Chỉ giữ ô khách hàng; phần đơn hàng và nút "= Tổng đơn" không dùng đến.
            lblNhanDonHang.Visible = false;
            dgvDonHang.Visible = false;
            lblTongDon.Visible = false;
            btnDungTong.Visible = false;
            int giam = pnlDonHang.Height - 66;
            pnlDonHang.Height = 66;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - giam);
        }

        // ════════════════════════════════════════════════════════════
        //  ĐƠN HÀNG
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Đổ các đơn hàng chọn được của khách hàng đang chọn vào lưới: đã xác nhận và chưa thuộc hợp đồng nào,
        /// cộng đơn hàng đang thuộc chính hợp đồng này khi sửa (được đánh dấu chọn sẵn).
        /// </summary>
        private void NapDonHang()
        {
            int maHD = cheDo == CheDoHopDong.Sua && hd != null ? Convert.ToInt32(hd["MAHD"]) : 0;
            DataTable dh = maKH > 0 ? bus.LayDonHangCoTheChon(maKH, maHD) : new DataTable();

            dangNap = true;
            try
            {
                dgvDonHang.Rows.Clear();
                foreach (DataRow r in dh.Rows)
                {
                    bool chon = r["DA_CHON"] != DBNull.Value && Convert.ToInt32(r["DA_CHON"]) == 1;
                    int i = dgvDonHang.Rows.Add(
                        chon,
                        Chuoi(r, "SODH"),
                        r["NGAYDATHANG"] == DBNull.Value ? string.Empty : Convert.ToDateTime(r["NGAYDATHANG"]).ToString("dd/MM/yyyy"),
                        Chuoi(r, "SOBG"),
                        Chuoi(r, "TENCOHOI"),
                        DinhDangTien(Dec(r, "TONGTIEN")));
                    dgvDonHang.Rows[i].Tag = r;
                    dgvDonHang.Rows[i].Cells[colTien.Index].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDonHang.Rows[i].Cells[colCoHoi.Index].ToolTipText = Chuoi(r, "TENCOHOI");
                }
                dgvDonHang.ClearSelection();
            }
            finally
            {
                dangNap = false;
            }

            if (dh.Rows.Count == 0)
            {
                lblNhanDonHang.Text = "Khách hàng này không còn đơn hàng đã xác nhận nào chưa thuộc hợp đồng.";
            }
            else
            {
                lblNhanDonHang.Text = "Đơn hàng đã xác nhận, chưa thuộc hợp đồng nào (chọn một hoặc nhiều)";
            }

            CapNhatTong();
        }

        private List<int> DonHangDaChon()
        {
            List<int> ds = new List<int>();
            foreach (DataGridViewRow hang in dgvDonHang.Rows)
            {
                if (!LaChon(hang)) continue;
                DataRow r = hang.Tag as DataRow;
                if (r != null) ds.Add(Convert.ToInt32(r["MADH"]));
            }
            return ds;
        }

        private static bool LaChon(DataGridViewRow hang)
        {
            object v = hang.Cells[0].Value;
            return v is bool && (bool)v;
        }

        /// <summary>Cộng tổng giá trị các đơn hàng đã chọn; chưa tự nhập giá trị thì lấy luôn tổng này làm giá trị hợp đồng.</summary>
        private void CapNhatTong()
        {
            int soDon = 0;
            decimal tong = 0m;
            foreach (DataGridViewRow hang in dgvDonHang.Rows)
            {
                if (!LaChon(hang)) continue;
                DataRow r = hang.Tag as DataRow;
                if (r == null) continue;
                soDon++;
                tong += Dec(r, "TONGTIEN");
            }
            tongDon = tong;

            if (soDon == 0)
            {
                lblTongDon.ForeColor = Slate;
                lblTongDon.Text = "Chưa chọn đơn hàng nào.";
            }
            else
            {
                lblTongDon.ForeColor = Indigo;
                lblTongDon.Text = "Đã chọn " + soDon + " đơn hàng  ·  Tổng giá trị: " + DinhDangTien(tong) + " đ";
            }

            btnDungTong.Enabled = coDonHang && soDon > 0 && !khoa;

            if (coDonHang && !giaTriDaSua)
                DatGiaTri(soDon > 0 ? tong : 0m);
        }

        private void DatGiaTri(decimal v)
        {
            bool cu = dangNap;
            dangNap = true;
            txtGiaTri.Text = v > 0 ? DinhDangTien(v) : string.Empty;
            dangNap = cu;
        }

        // ════════════════════════════════════════════════════════════
        //  GỢI Ý & TIỆN ÍCH GIAO DIỆN
        // ════════════════════════════════════════════════════════════
        private string LaySoGoiY()
        {
            try { return bus.GoiYSoHopDong(); }
            catch (Exception ex)
            {
                Debug.WriteLine("[FrmThemSuaHopDongBan] Gợi ý số hợp đồng: " + ex.Message);
                return string.Empty;
            }
        }

        /// <summary>Gợi ý tên hợp đồng theo khách hàng đang chọn khi người dùng chưa tự nhập tên.</summary>
        private void GoiYTen()
        {
            if (cheDo != CheDoHopDong.Tao || tenDaSua) return;

            MucKhachHang m = cboKhachHang.SelectedItem as MucKhachHang;
            if (m == null) return;

            string ten = m.Chu;
            int i = ten.IndexOf(" (", StringComparison.Ordinal);
            if (i < 0) i = ten.IndexOf("  ·  ", StringComparison.Ordinal);
            if (i > 0) ten = ten.Substring(0, i);

            dangNap = true;
            txtTenHopDong.Text = "Hợp đồng bán " + ten;
            dangNap = false;
        }

        /// <summary>Không đủ điều kiện hoặc không đủ quyền: khóa các ô nhập và báo lý do.</summary>
        private void KhoaForm(string thongBao)
        {
            khoa = true;
            cboKhachHang.Enabled = false;
            dgvDonHang.Enabled = false;
            btnDungTong.Enabled = false;
            txtSoHopDong.Enabled = false;
            txtTenHopDong.Enabled = false;
            txtGiaTri.Enabled = false;
            dtpNgayHieuLuc.Enabled = false;
            dtpNgayHetHan.Enabled = false;
            chkKhongThoiHan.Enabled = false;
            txtDieuKhoan.Enabled = false;
            txtCanCu.Enabled = false;
            txtGhiChu.Enabled = false;
            btnLuu.Enabled = false;
            HienLoi(thongBao);
        }

        private void HienLoi(string s)
        {
            lblLoi.ForeColor = RoseDam;
            lblLoi.Text = s;
        }

        private static void SetNgay(DateTimePicker dtp, object v)
        {
            if (v == null || v == DBNull.Value) return;
            DateTime d = Convert.ToDateTime(v).Date;
            if (d < dtp.MinDate) d = dtp.MinDate;
            if (d > dtp.MaxDate) d = dtp.MaxDate;
            dtp.Value = d;
        }

        // ════════════════════════════════════════════════════════════
        //  SỐ TIỀN & CHUỖI
        // ════════════════════════════════════════════════════════════
        private static string DinhDangTien(decimal v)
        {
            return v == Math.Truncate(v) ? v.ToString("N0", ViVN) : v.ToString("N2", ViVN);
        }

        /// <summary>Đọc số tiền người dùng gõ (chấp nhận dấu . ngăn cách nghìn, dấu , thập phân, chữ "đ"). Trả về false nếu rỗng, sai hoặc không dương.</summary>
        private static bool ParseTien(string s, out decimal v)
        {
            v = 0m;
            if (string.IsNullOrWhiteSpace(s)) return false;

            s = s.Trim().Replace("đ", string.Empty).Replace("Đ", string.Empty).Replace(" ", string.Empty);
            if (!decimal.TryParse(s, NumberStyles.Number, ViVN, out v)) return false;
            v = Math.Round(v, 2);
            return v > 0m;
        }

        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static decimal Dec(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return 0m;
            return Convert.ToDecimal(r[cot]);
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
