using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using _02_VuNgocLinh.BUS;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.KhachHang
{
    /// <summary>
    /// 1.1.9 frmTheoDoiDonHang: Khách hàng theo dõi tình trạng đơn hàng của đơn vị mình (UC100 / FR59),
    /// trang nhúng trong pnlWorkspace của FrmMain.
    ///
    /// Giao diện nằm trong frmTheoDoiDonHang.Designer.cs (mở file .cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe     : tiêu đề trang, dòng cập nhật, nút Làm mới
    ///   khungDanhSach : danh sách đơn hàng (dgvDonHang) kèm ô lọc tình trạng và tìm kiếm
    ///   khungChiTiet  : chi tiết đơn hàng đang chọn: thông tin chung, thanh tiến độ 5 bước (pnlTienDo),
    ///                   các dòng sản phẩm (dgvChiTiet), giá trị đơn hàng và các lần bàn giao / nghiệm thu (dgvNghiemThu)
    ///
    /// Trang chỉ XEM: không có thao tác ghi. Chỉ hiển thị đơn hàng của đơn vị gắn với tài khoản đăng nhập (TAIKHOAN.MAKH);
    /// ghi chú nội bộ của đơn hàng và đường dẫn tệp không được đưa ra cho khách.
    /// Dữ liệu tải ở luồng nền để không treo giao diện khi CSDL chậm.
    /// </summary>
    public partial class FrmTheoDoiDonHang : Form
    {
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);
        private static readonly Color IndigoDam = Color.FromArgb(67, 56, 202);
        private static readonly Color TealDam = Color.FromArgb(15, 118, 110);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");
        private const string ChuaCo = "—";

        /// <summary>Tình trạng ứng với từng mục của cboTrangThai (null = tất cả); cùng thứ tự với Items trong Designer.</summary>
        private static readonly string[] LocTinhTrang =
        {
            null,
            DonHangKhachHangBUS.Moi,
            DonHangKhachHangBUS.DaXacNhan,
            DonHangKhachHangBUS.DangTrienKhai,
            DonHangKhachHangBUS.HoanThanh,
            DonHangKhachHangBUS.Huy
        };

        private readonly DonHangKhachHangBUS bus = new DonHangKhachHangBUS();
        private bool dangTai;
        private bool dangNap;                       // true khi đang nạp lại lưới: bỏ qua SelectionChanged
        private bool coDonVi;                       // false nếu tài khoản chưa gắn đơn vị
        private List<DonHangKhachHangDTO> tatCa = new List<DonHangKhachHangDTO>();

        public FrmTheoDoiDonHang()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private void FrmTheoDoiDonHang_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            dangNap = true;
            cboTrangThai.SelectedIndex = 0;
            dangNap = false;

            HienChiTiet(null);
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            ApDungLoc();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            ApDungLoc();
        }

        private void dgvDonHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienChiTiet(DongDangChon());
        }

        // ════════════════════════════════════════════════════════════
        //  TẢI & HIỂN THỊ DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private async void TaiDuLieu()
        {
            if (dangTai) return;

            dangTai = true;
            btnLamMoi.Enabled = false;

            try
            {
                // null = tài khoản chưa gắn đơn vị; danh sách rỗng = đơn vị chưa có đơn hàng nào
                List<DonHangKhachHangDTO> ds = await Task.Run(() =>
                {
                    int? maKh = bus.TimMaKhachHang();
                    return maKh.HasValue ? bus.LayDanhSach(maKh.Value) : null;
                });
                if (IsDisposed) return;

                coDonVi = ds != null;
                tatCa = ds ?? new List<DonHangKhachHangDTO>();

                if (!coDonVi)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Tài khoản này chưa gắn với đơn vị khách hàng nào nên chưa có đơn hàng để hiển thị.";
                }
                else
                {
                    lblPhuDe.ForeColor = Slate;
                    lblPhuDe.Text = "Chỉ hiển thị đơn hàng của đơn vị bạn  ·  Cập nhật lúc " +
                                    DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
                }
                ApDungLoc();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmTheoDoiDonHang] " + ex);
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

        /// <summary>Nạp lại lưới danh sách theo bộ lọc, giữ đơn hàng đang chọn nếu còn trong kết quả.</summary>
        private void ApDungLoc()
        {
            DonHangKhachHangDTO truoc = DongDangChon();
            int? giu = truoc == null ? (int?)null : truoc.MaDH;

            string tinhTrang = LocTinhTrang[Math.Max(0, Math.Min(cboTrangThai.SelectedIndex, LocTinhTrang.Length - 1))];
            string tu = (txtTimKiem.Text ?? string.Empty).Trim().ToLower(ViVN);

            dangNap = true;
            dgvDonHang.SuspendLayout();
            dgvDonHang.Rows.Clear();

            int chon = -1;
            foreach (DonHangKhachHangDTO d in tatCa)
            {
                if (tinhTrang != null && d.TrangThai != tinhTrang) continue;
                if (tu.Length > 0 &&
                    d.SoDH.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0 &&
                    d.SoBG.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0 &&
                    d.TenCoHoi.ToLower(ViVN).IndexOf(tu, StringComparison.Ordinal) < 0)
                    continue;

                int i = dgvDonHang.Rows.Add(
                    d.SoDH,
                    d.NgayDatHang.ToString("dd/MM/yyyy"),
                    d.SoBG,
                    Tien(d.TongTien),
                    DonHangKhachHangBUS.TenTrangThai(d.TrangThai));
                dgvDonHang.Rows[i].Tag = d;
                dgvDonHang.Rows[i].Cells[4].Style.ForeColor = MauTinhTrang(d.TrangThai);
                if (d.TenCoHoi.Length > 0) dgvDonHang.Rows[i].Cells[0].ToolTipText = d.TenCoHoi;
                if (giu.HasValue && d.MaDH == giu.Value) chon = i;
            }

            int so = dgvDonHang.Rows.Count;
            dgvDonHang.ClearSelection();
            if (chon < 0 && so > 0) chon = 0;
            if (chon >= 0)
            {
                dgvDonHang.Rows[chon].Selected = true;
                dgvDonHang.CurrentCell = dgvDonHang.Rows[chon].Cells[0];
            }
            dgvDonHang.ResumeLayout();
            dangNap = false;

            dgvDonHang.Visible = so > 0;
            lblKhongDonHang.Visible = so == 0;
            if (!coDonVi) lblKhongDonHang.Text = "Chưa có đơn vị nào gắn với tài khoản này.";
            else if (tatCa.Count == 0) lblKhongDonHang.Text = "Đơn vị chưa có đơn hàng nào.";
            else lblKhongDonHang.Text = "Không có đơn hàng nào phù hợp với bộ lọc.";

            int dangXuLy = 0;
            foreach (DonHangKhachHangDTO d in tatCa)
            {
                if (d.TrangThai == DonHangKhachHangBUS.Moi ||
                    d.TrangThai == DonHangKhachHangBUS.DaXacNhan ||
                    d.TrangThai == DonHangKhachHangBUS.DangTrienKhai)
                    dangXuLy++;
            }
            lblTieuDeDanhSach.Text = "Đơn hàng" + (tatCa.Count > 0 ? "  (" + tatCa.Count + ")" : string.Empty) +
                                     (dangXuLy > 0 ? "  ·  " + dangXuLy + " đơn đang xử lý" : string.Empty);

            HienChiTiet(DongDangChon());
        }

        private void HienChiTiet(DonHangKhachHangDTO d)
        {
            dgvChiTiet.Rows.Clear();
            dgvNghiemThu.Rows.Clear();

            if (d == null)
            {
                lblTieuDeChiTiet.Text = "Chi tiết đơn hàng";
                Label[] cacGiaTri = { lblNgay, lblTinhTrang, lblBaoGia, lblHopDong, lblNv };
                foreach (Label l in cacGiaTri)
                {
                    l.Text = ChuaCo;
                    l.ForeColor = Ink;
                }
                pnlTienDo.Dat(null, false);
                lblMoTaTienDo.ForeColor = Slate;
                lblMoTaTienDo.Text = coDonVi && tatCa.Count > 0 ? "Chọn một đơn hàng trong danh sách để xem tiến độ và chi tiết." : string.Empty;
                lblTongPhu.Text = string.Empty;
                lblTongThanhToan.Text = string.Empty;
                dgvNghiemThu.Visible = false;
                lblKhongNghiemThu.Visible = false;
                return;
            }

            lblTieuDeChiTiet.Text = "Chi tiết đơn hàng " + d.SoDH;
            lblNgay.Text = d.NgayDatHang.ToString("dd/MM/yyyy");
            lblTinhTrang.Text = DonHangKhachHangBUS.TenTrangThai(d.TrangThai);
            lblTinhTrang.ForeColor = MauTinhTrang(d.TrangThai);
            lblBaoGia.Text = Hoac(d.SoBG);
            tip.SetToolTip(lblBaoGia, d.TenCoHoi);
            lblHopDong.Text = d.SoHopDong.Length == 0
                ? "Chưa có hợp đồng"
                : d.SoHopDong + "  ·  " + DonHangKhachHangBUS.TenTrangThaiHopDong(d.TrangThaiHopDong);
            lblHopDong.ForeColor = d.SoHopDong.Length == 0 ? Slate : Ink;
            lblNv.Text = TomTatNhanVien(d);

            // Thanh tiến độ và câu giải thích
            pnlTienDo.Dat(DonHangKhachHangBUS.TinhTienDo(d), d.TrangThai == DonHangKhachHangBUS.Huy);
            lblMoTaTienDo.ForeColor = MauMoTa(d);
            lblMoTaTienDo.Text = DonHangKhachHangBUS.MoTaTienDo(d);

            // Các dòng sản phẩm
            dgvChiTiet.SuspendLayout();
            foreach (ChiTietDonHangKhachHangDTO c in d.ChiTiet)
            {
                int i = dgvChiTiet.Rows.Add(
                    c.TenSP,
                    Hoac(c.TenGoi),
                    c.SoLuong.ToString("#,##0.##", ViVN) + (c.DonViTinh.Length > 0 ? " " + c.DonViTinh : string.Empty),
                    Tien(c.DonGia),
                    c.TyLeGiam > 0m ? c.TyLeGiam.ToString("0.##", ViVN) + "%" : ChuaCo,
                    c.ThueSuat.ToString("0.##", ViVN) + "%",
                    Tien(c.ThanhTien));
                if (c.MoTa.Length > 0) dgvChiTiet.Rows[i].Cells[0].ToolTipText = c.MoTa;
            }
            dgvChiTiet.ClearSelection();
            dgvChiTiet.ResumeLayout();

            lblTongPhu.Text = d.ChiTiet.Count + " dòng sản phẩm  ·  Lập từ báo giá " + Hoac(d.SoBG);
            lblTongThanhToan.Text = "Giá trị đơn hàng: " + Tien(d.TongTien);

            // Bàn giao, nghiệm thu
            dgvNghiemThu.SuspendLayout();
            foreach (NghiemThuKhachHangDTO n in d.NghiemThu)
            {
                bool chuaDat = n.KetQua == DonHangKhachHangBUS.NghiemThuChuaChapNhan;
                string ghiChu = chuaDat && n.LyDoChuaChapNhan.Length > 0
                    ? "Lý do: " + n.LyDoChuaChapNhan
                    : Hoac(n.NoiDung);

                int i = dgvNghiemThu.Rows.Add(
                    Ngay(n.NgayBanGiao),
                    Ngay(n.NgayNghiemThu),
                    DonHangKhachHangBUS.TenKetQuaNghiemThu(n.KetQua),
                    ghiChu);
                dgvNghiemThu.Rows[i].Cells[2].Style.ForeColor = chuaDat ? AmberDam : EmeraldDam;
                string tooltip = n.NoiDung.Length > 0 ? n.NoiDung : ghiChu;
                dgvNghiemThu.Rows[i].Cells[3].ToolTipText = tooltip;
            }
            dgvNghiemThu.ClearSelection();
            dgvNghiemThu.ResumeLayout();

            bool coNghiemThu = dgvNghiemThu.Rows.Count > 0;
            dgvNghiemThu.Visible = coNghiemThu;
            lblKhongNghiemThu.Visible = !coNghiemThu;
            lblKhongNghiemThu.Text = d.TrangThai == DonHangKhachHangBUS.Huy
                ? "Đơn hàng đã hủy nên không có biên bản bàn giao, nghiệm thu."
                : "Chưa có biên bản bàn giao, nghiệm thu. Nội dung sẽ hiển thị tại đây khi công ty ghi nhận.";
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private DonHangKhachHangDTO DongDangChon()
        {
            if (dgvDonHang.SelectedRows.Count == 0) return null;
            return dgvDonHang.SelectedRows[0].Tag as DonHangKhachHangDTO;
        }

        private static Color MauTinhTrang(string trangThai)
        {
            switch (trangThai)
            {
                case DonHangKhachHangBUS.Moi: return AmberDam;
                case DonHangKhachHangBUS.DaXacNhan: return IndigoDam;
                case DonHangKhachHangBUS.DangTrienKhai: return TealDam;
                case DonHangKhachHangBUS.HoanThanh: return EmeraldDam;
                default: return Slate;
            }
        }

        /// <summary>Màu dòng giải thích: cam khi nghiệm thu đang vướng mắc, còn lại theo tình trạng đơn hàng.</summary>
        private static Color MauMoTa(DonHangKhachHangDTO d)
        {
            if (d.TrangThai == DonHangKhachHangBUS.DangTrienKhai &&
                d.KetQuaNghiemThuGanNhat == DonHangKhachHangBUS.NghiemThuChuaChapNhan)
                return AmberDam;
            return d.TrangThai == DonHangKhachHangBUS.Huy ? Slate : MauTinhTrang(d.TrangThai);
        }

        private static string TomTatNhanVien(DonHangKhachHangDTO d)
        {
            if (string.IsNullOrWhiteSpace(d.TenNhanVien)) return ChuaCo;

            string s = d.TenNhanVien;
            if (!string.IsNullOrWhiteSpace(d.SdtNhanVien)) s += "  ·  " + d.SdtNhanVien;
            if (!string.IsNullOrWhiteSpace(d.EmailNhanVien)) s += "  ·  " + d.EmailNhanVien;
            return s;
        }

        private static string Ngay(DateTime? v)
        {
            return v.HasValue ? v.Value.ToString("dd/MM/yyyy") : ChuaCo;
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
        }

        private static string Hoac(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? ChuaCo : s;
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

    /// <summary>
    /// Thanh tiến độ 5 bước của đơn hàng (Đặt hàng, Xác nhận, Triển khai, Nghiệm thu, Hoàn thành), tự vẽ.
    /// Bước đã xong: vòng xanh có dấu tích; đang thực hiện: vòng chàm; vướng mắc: vòng cam có dấu "!"; chưa tới: vòng xám.
    /// Dùng ở frmTheoDoiDonHang; trạng thái do form đặt qua <see cref="Dat"/>.
    /// </summary>
    public sealed class TienDoPanel : Panel
    {
        private static readonly Color XanhLa = Color.FromArgb(4, 120, 87);
        private static readonly Color Cham = Color.FromArgb(79, 70, 229);
        private static readonly Color Cam = Color.FromArgb(217, 119, 6);
        private static readonly Color Xam = Color.FromArgb(203, 213, 225);
        private static readonly Color ChuXam = Color.FromArgb(100, 116, 139);
        private static readonly Color ChuDam = Color.FromArgb(15, 23, 42);

        private BuocTienDo[] buoc;
        private bool daHuy;

        public TienDoPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Đặt trạng thái 5 bước (null = không có tiến độ). daHuy = true để hiện dòng "đơn hàng đã hủy".</summary>
        public void Dat(BuocTienDo[] cacBuoc, bool huy)
        {
            buoc = cacBuoc;
            daHuy = huy;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            string[] ten = DonHangKhachHangBUS.TenCacBuoc;

            if (buoc == null || buoc.Length != ten.Length)
            {
                if (daHuy)
                {
                    using (Font f = new Font("Segoe UI", 10F))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    using (Brush b = new SolidBrush(ChuXam))
                    {
                        g.DrawString("Đơn hàng đã hủy nên không có tiến độ triển khai.", f, b,
                            new RectangleF(0, 0, Width, Height), sf);
                    }
                }
                return;
            }

            const int r = 11;
            const int cy = 26;
            int trai = 70;
            int phai = Math.Max(trai + 1, Width - 70);
            float buocRong = (phai - trai) / (float)(ten.Length - 1);

            // Đường nối giữa các vòng: xanh nếu bước trước đã xong
            for (int i = 0; i < ten.Length - 1; i++)
            {
                float x1 = trai + i * buocRong + r + 4;
                float x2 = trai + (i + 1) * buocRong - r - 4;
                using (Pen p = new Pen(buoc[i] == BuocTienDo.Xong ? XanhLa : Xam, 3F))
                {
                    g.DrawLine(p, x1, cy, x2, cy);
                }
            }

            using (Font fThuong = new Font("Segoe UI", 9F))
            using (Font fDam = new Font("Segoe UI Semibold", 9F))
            using (Font fDau = new Font("Segoe UI Semibold", 10F))
            using (StringFormat giua = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i < ten.Length; i++)
                {
                    float cx = trai + i * buocRong;
                    RectangleF vong = new RectangleF(cx - r, cy - r, 2 * r, 2 * r);
                    BuocTienDo st = buoc[i];

                    Color mau = st == BuocTienDo.Xong ? XanhLa
                              : st == BuocTienDo.DangLam ? Cham
                              : st == BuocTienDo.VuongMac ? Cam
                              : Xam;

                    if (st == BuocTienDo.Cho)
                    {
                        g.FillEllipse(Brushes.White, vong);
                        using (Pen p = new Pen(Xam, 2F)) g.DrawEllipse(p, vong);
                    }
                    else
                    {
                        using (Brush b = new SolidBrush(mau)) g.FillEllipse(b, vong);
                    }

                    if (st == BuocTienDo.Xong)
                    {
                        using (Pen p = new Pen(Color.White, 2.2F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                        {
                            g.DrawLines(p, new[]
                            {
                                new PointF(cx - 5F, cy + 0.5F),
                                new PointF(cx - 1.5F, cy + 4F),
                                new PointF(cx + 5F, cy - 4F)
                            });
                        }
                    }
                    else if (st == BuocTienDo.DangLam)
                    {
                        g.FillEllipse(Brushes.White, cx - 4, cy - 4, 8, 8);
                    }
                    else if (st == BuocTienDo.VuongMac)
                    {
                        g.DrawString("!", fDau, Brushes.White, new RectangleF(cx - r, cy - r, 2 * r, 2 * r), giua);
                    }

                    // Tên bước dưới vòng tròn
                    bool noiBat = st == BuocTienDo.DangLam || st == BuocTienDo.VuongMac;
                    using (Brush b = new SolidBrush(noiBat ? mau : st == BuocTienDo.Xong ? ChuDam : ChuXam))
                    {
                        g.DrawString(ten[i], noiBat ? fDam : fThuong, b,
                            new RectangleF(cx - 60, cy + r + 6, 120, 20), giua);
                    }
                }
            }
        }
    }
}
