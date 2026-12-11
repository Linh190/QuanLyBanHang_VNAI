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
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// frmBaoCaoThongKe: báo cáo thống kê hoạt động kinh doanh (FR50 – FR56). Sáu loại báo cáo:
    /// doanh thu · theo nhân viên kinh doanh · theo khách hàng · theo nhóm giải pháp / sản phẩm ·
    /// hợp đồng và công nợ · cơ hội kinh doanh. Quản lý kinh doanh xem được cả sáu; kế toán chỉ xem báo cáo hợp đồng và công nợ.
    ///
    /// Giao diện nằm trong frmBaoCaoThongKe.Designer.cs (mở frmBaoCaoThongKe.cs [Design] để kéo thả / chỉnh sửa):
    ///   pnlTieuDe  : tiêu đề, dòng điều kiện lọc, nút Xuất tệp / Xem báo cáo
    ///   pnlLoc     : loại báo cáo, khoảng thời gian, nhân viên, khách hàng, nhóm giải pháp, "xem theo" (báo cáo doanh thu: ngày / tuần / tháng / quý / năm; báo cáo cơ hội: cách gộp nhóm)
    ///   tlpThe     : 4 thẻ chỉ số (nội dung đổi theo từng báo cáo)
    ///   tlpNoiDung : khungBang (dgvBaoCao) | khungBieuDo (chartBaoCao)
    ///
    /// Dữ liệu tải ở luồng nền. Số liệu và cách tính xem BaoCaoThongKeDAL / BaoCaoThongKeBUS; xuất Excel / PDF: BaoCaoXuatTep.
    /// </summary>
    public partial class FrmBaoCaoThongKe : Form
    {
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color RoseDam = Color.FromArgb(190, 18, 60);
        private static readonly Color EmeraldDam = Color.FromArgb(4, 120, 87);
        private static readonly Color AmberDam = Color.FromArgb(180, 83, 9);

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private readonly BaoCaoThongKeBUS bus = new BaoCaoThongKeBUS();

        private Label[] lblTheNhan;
        private Label[] lblTheSo;
        private Label[] lblThePhu;

        private DanhMucBaoCao danhMuc;
        private KetQuaBaoCao ketQua;    // kết quả đang hiển thị (dùng để xuất tệp)
        private bool dangTai;           // đang lập báo cáo
        private bool dangNap;           // đang đổ dữ liệu vào các ô lọc: bỏ qua sự kiện đổi lựa chọn
        private int khoangCachDuoiLoc = -1;   // khoảng trống dưới cùng của pnlLoc khi chỉ có một hàng ô lọc

        /// <summary>Một mục của ô chọn; Ma = null nghĩa là "Tất cả".</summary>
        private sealed class MucChon
        {
            public readonly int? Ma;
            public readonly string Ten;
            public MucChon(int? ma, string ten) { Ma = ma; Ten = ten; }
            public override string ToString() { return Ten; }
        }

        public FrmBaoCaoThongKe()
        {
            InitializeComponent();

            lblTheNhan = new[] { lblTheNhan1, lblTheNhan2, lblTheNhan3, lblTheNhan4 };
            lblTheSo = new[] { lblTheSo1, lblTheSo2, lblTheSo3, lblTheSo4 };
            lblThePhu = new[] { lblThePhu1, lblThePhu2, lblThePhu3, lblThePhu4 };
        }

        // ════════════════════════════════════════════════════════════
        //  SỰ KIỆN CỦA CONTROL TRONG DESIGNER
        // ════════════════════════════════════════════════════════════
        private async void FrmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            DateTime homNay = DateTime.Today;
            dtpTuNgay.Value = new DateTime(homNay.Year, 1, 1);
            dtpDenNgay.Value = homNay;

            dangNap = true;
            cboGopNhom.SelectedIndex = 0;
            rdoThang.Checked = true;
            cboLoaiBaoCao.SelectedIndex = bus.LaKeToan && !bus.LaQuanLyKinhDoanh ? (int)LoaiBaoCao.HopDongCongNo : 0;
            dangNap = false;
            CapNhatKyTheoKhoang();

            if (!CauHinhTheoVaiTro()) return;

            XoaHienThi();
            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = "Đang tải danh mục…";

            try
            {
                danhMuc = await Task.Run(() => bus.LayDanhMuc());
                if (IsDisposed) return;
                NapDanhMuc();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmBaoCaoThongKe] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không tải được danh mục: " + Ngan(ex);
                }
                return;
            }

            CapNhatBoLocTheoLoai();
            TaiBaoCao();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiBaoCao();
        }

        private void cboLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || danhMuc == null) return;
            CapNhatBoLocTheoLoai();
            TaiBaoCao();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            XuatTep();
        }

        private void dgvBaoCao_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (ketQua == null || e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string cot = dgvBaoCao.Columns[e.ColumnIndex].Name;

            if (ketQua.Loai == LoaiBaoCao.HopDongCongNo)
            {
                if (cot == "CON_PHAI_THU" && Convert.ToDecimal(e.Value) > 0)
                {
                    e.CellStyle.ForeColor = RoseDam;
                }
                else if (cot == "NGAYHETHAN" || cot == "SO_NGAY_CON_LAI")
                {
                    DataRowView dr = dgvBaoCao.Rows[e.RowIndex].DataBoundItem as DataRowView;
                    if (dr != null && Convert.ToInt32(dr["SAP_HET_HAN"]) == 1) e.CellStyle.ForeColor = AmberDam;
                }
            }
            else if (ketQua.Loai == LoaiBaoCao.CoHoiKinhDoanh && cot == "TY_LE")
            {
                e.CellStyle.ForeColor = Convert.ToDecimal(e.Value) >= 50m ? EmeraldDam : RoseDam;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN VÀ Ô LỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>Quản lý kinh doanh xem cả sáu báo cáo; kế toán chỉ xem hợp đồng và công nợ; vai trò khác bị khóa trang.</summary>
        private bool CauHinhTheoVaiTro()
        {
            if (bus.LaQuanLyKinhDoanh) return true;

            if (bus.LaKeToan)
            {
                cboLoaiBaoCao.Enabled = false;      // chỉ có báo cáo hợp đồng và công nợ
                return true;
            }

            pnlLoc.Enabled = false;
            tlpNoiDung.Enabled = false;
            btnXem.Enabled = false;
            btnXuat.Enabled = false;
            lblPhuDe.ForeColor = RoseDam;
            lblPhuDe.Text = "Trang này chỉ dành cho Quản lý kinh doanh và Kế toán.";
            return false;
        }

        private void NapDanhMuc()
        {
            dangNap = true;
            try
            {
                NapCombo(cboNhanVien, "Tất cả nhân viên", danhMuc.NhanVien, "MANV", "HOTEN");
                NapCombo(cboKhachHang, "Tất cả khách hàng", danhMuc.KhachHang, "MAKH", "TENDONVI");
                NapCombo(cboNhomGiaiPhap, "Tất cả nhóm giải pháp", danhMuc.NhomGiaiPhap, "MANHOM", "TENGIAIPHAP");
            }
            finally
            {
                dangNap = false;
            }
        }

        private static void NapCombo(ComboBox cbo, string tatCa, DataTable dt, string cotMa, string cotTen)
        {
            cbo.BeginUpdate();
            cbo.Items.Clear();
            cbo.Items.Add(new MucChon(null, tatCa));
            foreach (DataRow r in dt.Rows)
                cbo.Items.Add(new MucChon(Convert.ToInt32(r[cotMa]), Convert.ToString(r[cotTen])));
            cbo.SelectedIndex = 0;
            cbo.EndUpdate();
        }

        /// <summary>Bật / tắt các ô lọc theo loại báo cáo đang chọn (ô không áp dụng được đặt về "Tất cả").</summary>
        private void CapNhatBoLocTheoLoai()
        {
            LoaiBaoCao loai = LoaiDangChon();

            bool khachHang = loai != LoaiBaoCao.NhanVienKinhDoanh;
            bool nhom = loai == LoaiBaoCao.NhomGiaiPhapSanPham || loai == LoaiBaoCao.CoHoiKinhDoanh;
            bool gop = loai == LoaiBaoCao.CoHoiKinhDoanh;
            bool ky = loai == LoaiBaoCao.DoanhThu;      // chỉ báo cáo doanh thu có lựa chọn xem theo ngày / tuần / tháng / quý / năm

            dangNap = true;
            DatTrangThaiLoc(cboKhachHang, lblNhanKhachHang, khachHang);
            DatTrangThaiLoc(cboNhomGiaiPhap, lblNhanNhomGiaiPhap, nhom);
            cboGopNhom.Visible = gop;
            lblNhanGopNhom.Visible = gop;
            flpKyBaoCao.Visible = ky;
            lblNhanKyBaoCao.Visible = ky;
            CapNhatChieuCaoLoc(ky);
            dangNap = false;

            switch (loai)
            {
                case LoaiBaoCao.HopDongCongNo:
                    lblNhanTuNgay.Text = "Ký từ ngày";
                    lblNhanDenNgay.Text = "Ký đến ngày";
                    break;
                case LoaiBaoCao.CoHoiKinhDoanh:
                    lblNhanTuNgay.Text = "Tạo từ ngày";
                    lblNhanDenNgay.Text = "Tạo đến ngày";
                    break;
                default:
                    lblNhanTuNgay.Text = "Từ ngày";
                    lblNhanDenNgay.Text = "Đến ngày";
                    break;
            }
        }

        private static void DatTrangThaiLoc(ComboBox cbo, Label nhan, bool apDung)
        {
            cbo.Enabled = apDung;
            nhan.ForeColor = apDung ? Slate : Color.FromArgb(203, 213, 225);
            if (!apDung && cbo.Items.Count > 0) cbo.SelectedIndex = 0;
        }

        private LoaiBaoCao LoaiDangChon()
        {
            int i = cboLoaiBaoCao.SelectedIndex;
            return i < 0 ? LoaiBaoCao.DoanhThu : (LoaiBaoCao)i;
        }

        private KyBaoCao LayKy()
        {
            if (rdoNgay.Checked) return KyBaoCao.Ngay;
            if (rdoTuan.Checked) return KyBaoCao.Tuan;
            if (rdoQuy.Checked) return KyBaoCao.Quy;
            if (rdoNam.Checked) return KyBaoCao.Nam;
            return KyBaoCao.Thang;
        }

        /// <summary>Hàng "Xem theo" (ngày / tuần / tháng / quý / năm) nằm ở hàng thứ hai của pnlLoc; chỉ mở rộng pnlLoc khi báo cáo doanh thu cần hàng này.</summary>
        private void CapNhatChieuCaoLoc(bool coHangKy)
        {
            if (khoangCachDuoiLoc < 0)
                khoangCachDuoiLoc = pnlLoc.Height - cboLoaiBaoCao.Bottom;

            int day = coHangKy ? flpKyBaoCao.Bottom : cboLoaiBaoCao.Bottom;
            pnlLoc.Height = day + khoangCachDuoiLoc;
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            CapNhatKyTheoKhoang();
        }

        /// <summary>
        /// Khóa cách xem không phù hợp với khoảng ngày đang chọn (cho ra quá nhiều kỳ thì biểu đồ không đọc được);
        /// nếu cách đang chọn bị khóa thì tự chuyển sang cách xem lớn hơn (ngày → tuần → tháng → quý → năm). Giới hạn nằm ở BaoCaoThongKeBUS.
        /// </summary>
        private void CapNhatKyTheoKhoang()
        {
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date;

            RadioButton[] thuTu = { rdoNgay, rdoTuan, rdoThang, rdoQuy, rdoNam };
            KyBaoCao[] ky = { KyBaoCao.Ngay, KyBaoCao.Tuan, KyBaoCao.Thang, KyBaoCao.Quy, KyBaoCao.Nam };

            for (int i = 0; i < thuTu.Length; i++)
                thuTu[i].Enabled = BaoCaoThongKeBUS.KyPhuHop(ky[i], tu, den);

            // Nếu cách đang chọn bị khóa thì chuyển sang cách xem lớn hơn gần nhất còn dùng được
            for (int i = 0; i < thuTu.Length; i++)
            {
                if (!thuTu[i].Checked || thuTu[i].Enabled) continue;
                for (int j = i + 1; j < thuTu.Length; j++)
                {
                    if (!thuTu[j].Enabled) continue;
                    thuTu[j].Checked = true;
                    break;
                }
                break;
            }
        }

        private BoLocBaoCao LayBoLoc()
        {
            MucChon nv = cboNhanVien.SelectedItem as MucChon;
            MucChon kh = cboKhachHang.SelectedItem as MucChon;
            MucChon nhom = cboNhomGiaiPhap.SelectedItem as MucChon;

            return new BoLocBaoCao
            {
                TuNgay = dtpTuNgay.Value.Date,
                DenNgay = dtpDenNgay.Value.Date,
                MaNV = nv == null ? null : nv.Ma,
                TenNV = nv == null ? null : nv.Ten,
                MaKH = kh == null ? null : kh.Ma,
                TenKH = kh == null ? null : kh.Ten,
                MaNhom = nhom == null ? null : nhom.Ma,
                TenNhom = nhom == null ? null : nhom.Ten,
                GopNhom = cboGopNhom.SelectedIndex < 0 ? GopNhomCoHoi.GiaiDoan : (GopNhomCoHoi)cboGopNhom.SelectedIndex,
                Ky = LayKy()
            };
        }

        // ════════════════════════════════════════════════════════════
        //  LẬP & HIỂN THỊ BÁO CÁO
        // ════════════════════════════════════════════════════════════
        private async void TaiBaoCao()
        {
            if (dangTai) return;

            LoaiBaoCao loai = LoaiDangChon();
            BoLocBaoCao boLoc = LayBoLoc();

            dangTai = true;
            btnXem.Enabled = false;
            btnXuat.Enabled = false;
            lblPhuDe.ForeColor = Slate;
            lblPhuDe.Text = "Đang lập báo cáo…";

            try
            {
                // kiểm tra điều kiện lọc ở luồng giao diện: lỗi nhập liệu được bắt tại đây, không bị ngắt khi chạy debug
                bus.KiemTraBoLoc(loai, boLoc);

                KetQuaBaoCao kq = await Task.Run(() => bus.TaoBaoCao(loai, boLoc));
                if (IsDisposed) return;

                ketQua = kq;
                HienThi(kq);
                lblPhuDe.ForeColor = Slate;
                lblPhuDe.Text = kq.DieuKienLoc + "  ·  lập lúc " + kq.ThoiDiemLap.ToString("HH:mm:ss dd/MM/yyyy");
            }
            catch (ArgumentException ex)
            {
                // điều kiện lọc sai hoặc không đủ quyền: giữ nguyên báo cáo đang xem, báo lỗi ở dòng phụ đề
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = ex.Message;
                    MessageBox.Show(this, ex.Message, "Báo cáo thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[frmBaoCaoThongKe] " + ex);
                if (!IsDisposed)
                {
                    lblPhuDe.ForeColor = RoseDam;
                    lblPhuDe.Text = "Không lập được báo cáo: " + Ngan(ex);
                }
            }
            finally
            {
                dangTai = false;
                if (!IsDisposed)
                {
                    btnXem.Enabled = true;
                    btnXuat.Enabled = ketQua != null;
                }
            }
        }

        private void XoaHienThi()
        {
            for (int i = 0; i < 4; i++)
            {
                lblTheNhan[i].Text = "—";
                lblTheSo[i].Text = "—";
                lblTheSo[i].ForeColor = Ink;
                lblThePhu[i].Text = string.Empty;
            }
            dgvBaoCao.DataSource = null;
            dgvBaoCao.Columns.Clear();
            dgvBaoCao.Visible = false;
            lblKhongDuLieu.Visible = true;
            BieuDoNgang.Nap(chartBaoCao, null);
            btnXuat.Enabled = false;
        }

        private void HienThi(KetQuaBaoCao kq)
        {
            // ── 4 thẻ chỉ số ──
            for (int i = 0; i < 4; i++)
            {
                if (i < kq.The.Count)
                {
                    TheChiSo the = kq.The[i];
                    lblTheNhan[i].Text = the.Nhan;
                    lblTheSo[i].Text = the.GiaTri;
                    lblTheSo[i].ForeColor = the.MucDo == 1 ? EmeraldDam : the.MucDo == 2 ? RoseDam : Ink;
                    lblThePhu[i].Text = the.GhiChu;
                }
                else
                {
                    lblTheNhan[i].Text = string.Empty;
                    lblTheSo[i].Text = string.Empty;
                    lblThePhu[i].Text = string.Empty;
                }
            }

            // ── bảng ──
            lblTieuDeBang.Text = kq.TieuDe + "  (" + kq.Bang.Rows.Count.ToString("N0", ViVN) + " dòng)";
            DungBang(kq);

            bool coDong = kq.Bang.Rows.Count > 0;
            dgvBaoCao.Visible = coDong;
            lblKhongDuLieu.Visible = !coDong;

            // ── biểu đồ ──
            lblTieuDeBieuDo.Text = kq.TieuDeBieuDo;
            List<VnaiBarItem> ds = new List<VnaiBarItem>();
            foreach (MucBieuDo m in kq.BieuDo)
            {
                int doDai = m.LaTien
                    ? Math.Max(1, (int)Math.Round(m.GiaTri / 1000000m))     // độ dài thanh theo triệu đồng
                    : (int)Math.Round(m.GiaTri);
                ds.Add(new VnaiBarItem
                {
                    Label = m.Nhan,
                    Value = doDai,
                    ValueText = m.LaTien ? BaoCaoThongKeBUS.RutGon(m.GiaTri) : null
                });
            }
            BieuDoNgang.Nap(chartBaoCao, ds);
        }

        /// <summary>Dựng lại các cột của lưới theo định nghĩa cột của báo cáo rồi gắn dữ liệu (nhờ đó bấm tiêu đề cột để sắp xếp đúng kiểu số / ngày).</summary>
        private void DungBang(KetQuaBaoCao kq)
        {
            dgvBaoCao.SuspendLayout();
            dgvBaoCao.DataSource = null;
            dgvBaoCao.Columns.Clear();
            dgvBaoCao.AutoGenerateColumns = false;

            foreach (CotBaoCao cot in kq.Cot)
            {
                DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn
                {
                    Name = cot.Ten,
                    DataPropertyName = cot.Ten,
                    HeaderText = cot.TieuDe,
                    FillWeight = cot.TrongSo,
                    MinimumWidth = cot.Kieu == KieuCot.Chu ? 110 : 78,
                    ReadOnly = true,
                    SortMode = DataGridViewColumnSortMode.Automatic
                };

                bool canPhai = cot.Kieu != KieuCot.Chu && cot.Kieu != KieuCot.Thang;
                c.DefaultCellStyle.FormatProvider = ViVN;
                c.DefaultCellStyle.NullValue = cot.Kieu == KieuCot.PhanTram ? "—" : string.Empty;
                if (canPhai)
                {
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    c.DefaultCellStyle.Padding = new Padding(0, 0, 8, 0);
                    c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    c.HeaderCell.Style.Padding = new Padding(0, 0, 8, 0);
                }

                switch (cot.Kieu)
                {
                    case KieuCot.Tien: c.DefaultCellStyle.Format = "N0"; break;
                    case KieuCot.So: c.DefaultCellStyle.Format = "#,##0.##"; break;
                    case KieuCot.Ngay: c.DefaultCellStyle.Format = "dd/MM/yyyy"; break;
                    case KieuCot.Thang: c.DefaultCellStyle.Format = "MM/yyyy"; break;
                    case KieuCot.PhanTram: c.DefaultCellStyle.Format = "0.0'%'"; break;
                }

                dgvBaoCao.Columns.Add(c);
            }

            dgvBaoCao.DataSource = kq.Bang;
            dgvBaoCao.ClearSelection();
            dgvBaoCao.ResumeLayout();
        }

        // ════════════════════════════════════════════════════════════
        //  XUẤT TỆP
        // ════════════════════════════════════════════════════════════
        private async void XuatTep()
        {
            if (ketQua == null || dangTai) return;

            KetQuaBaoCao kq = ketQua;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Xuất báo cáo";
                dlg.Filter = "Tệp Excel (*.xlsx)|*.xlsx|Tệp PDF (*.pdf)|*.pdf";
                dlg.FileName = "BaoCao_" + kq.Loai + "_" + kq.ThoiDiemLap.ToString("yyyyMMdd_HHmm");
                dlg.OverwritePrompt = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string duongDan = dlg.FileName;
                btnXuat.Enabled = false;
                try
                {
                    await Task.Run(() => BaoCaoXuatTep.Xuat(kq, duongDan));
                    if (IsDisposed) return;

                    if (MessageBox.Show(this, "Đã xuất báo cáo:\n" + duongDan + "\n\nMở tệp ngay?", "Xuất báo cáo",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true });
                    }
                }
                catch (IOException ex)
                {
                    Debug.WriteLine("[frmBaoCaoThongKe] " + ex);
                    MessageBox.Show(this, "Không ghi được tệp. Hãy đóng tệp nếu đang mở ở chương trình khác rồi thử lại.\n\n" + Ngan(ex),
                        "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[frmBaoCaoThongKe] " + ex);
                    MessageBox.Show(this, "Không xuất được báo cáo: " + Ngan(ex),
                        "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (!IsDisposed) btnXuat.Enabled = ketQua != null;
                }
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }

        private void lblCachTinh_Click(object sender, EventArgs e)
        {

        }
    }
}
