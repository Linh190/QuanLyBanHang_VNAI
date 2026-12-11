using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Tìm kiếm toàn cục: gom kết quả theo từng phân hệ nghiệp vụ mà vai trò đang đăng nhập được phép xem.
    /// Phạm vi dữ liệu giống các màn hình quản lý:
    ///   ADMIN      : tài khoản, hồ sơ nhân viên
    ///   QLKD       : khách hàng, lead, cơ hội, báo giá cần duyệt, hợp đồng cần duyệt, sản phẩm, nhân viên kinh doanh
    ///   NVKD       : lead / khách hàng / cơ hội / sản phẩm đang bán / báo giá / đơn hàng / nghiệm thu (trừ sản phẩm: thuộc phạm vi của chính nhân viên đó)
    ///   KETOAN     : hợp đồng, hóa đơn, nghiệm thu
    ///   KHACHHANG  : sản phẩm đang bán, báo giá, đơn hàng, hợp đồng của chính đơn vị mình (trừ sản phẩm: danh mục chung)
    /// KeyForm của từng nhóm là Key của mục menu tương ứng trong FrmMain.BuildMenu của đúng vai trò đó.
    /// </summary>
    public class TimKiemToanCucBUS
    {
        /// <summary>Số kết quả hiển thị tối đa cho mỗi nhóm.</summary>
        public const int SoDongMoiNhom = 5;

        /// <summary>Số ký tự tối thiểu của từ khóa để bắt đầu tìm.</summary>
        public const int DoDaiToiThieu = 2;

        private const int DoDaiToiDa = 100;

        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        // Biểu tượng nhóm (cùng bộ emoji với menu của FrmMain)
        private const string IcoKhachHang = "\U0001F3E2";
        private const string IcoLead = "\U0001F3AF";
        private const string IcoCoHoi = "\U0001F91D";
        private const string IcoBaoGia = "\U0001F4DD";
        private const string IcoDonHang = "\U0001F6D2";
        private const string IcoNghiemThu = "\u2705";
        private const string IcoHopDong = "\U0001F4CB";
        private const string IcoHoaDon = "\U0001F4B0";
        private const string IcoSanPham = "\U0001F4E6";
        private const string IcoNhanVien = "\U0001F465";
        private const string IcoTaiKhoan = "\U0001F464";

        /// <summary>Một phân hệ cần truy vấn.</summary>
        private sealed class Nhom
        {
            public string Ten;
            public string Icon;
            public string KeyForm;
            public Func<string, int, DataTable> TruyVan;   // (từ khóa, số dòng tối đa) -> bảng kết quả
        }

        private static Nhom N(string ten, string icon, string keyForm, Func<string, int, DataTable> truyVan)
        {
            return new Nhom { Ten = ten, Icon = icon, KeyForm = keyForm, TruyVan = truyVan };
        }

        /// <summary>
        /// Tìm theo từ khóa. kyHieuVaiTro: ADMIN | QLKD | NVKD | KETOAN | KHACHHANG (giá trị khác được xem như KHACHHANG,
        /// giống cách FrmMain dựng menu). Chỉ trả về những nhóm có kết quả. loi: thông báo của nhóm lỗi đầu tiên (nếu có).
        /// </summary>
        public List<NhomKetQuaTimKiemDTO> TimKiem(string tuKhoa, string kyHieuVaiTro, out string loi)
        {
            loi = null;
            List<NhomKetQuaTimKiemDTO> kq = new List<NhomKetQuaTimKiemDTO>();

            string tk = (tuKhoa ?? string.Empty).Trim();
            if (tk.Length < DoDaiToiThieu) return kq;
            if (tk.Length > DoDaiToiDa) tk = tk.Substring(0, DoDaiToiDa);

            List<Nhom> dsNhom;
            try
            {
                dsNhom = DanhSachNhom(kyHieuVaiTro);
            }
            catch (Exception ex)
            {
                loi = ex.Message;
                return kq;
            }

            foreach (Nhom n in dsNhom)
            {
                try
                {
                    // Lấy dư 1 dòng để biết nhóm còn kết quả khác hay không
                    DataTable dt = n.TruyVan(tk, SoDongMoiNhom + 1);
                    if (dt == null || dt.Rows.Count == 0) continue;

                    NhomKetQuaTimKiemDTO g = new NhomKetQuaTimKiemDTO
                    {
                        Ten = n.Ten,
                        Icon = n.Icon,
                        KeyForm = n.KeyForm,
                        CoThem = dt.Rows.Count > SoDongMoiNhom
                    };

                    int soHien = Math.Min(dt.Rows.Count, SoDongMoiNhom);
                    for (int i = 0; i < soHien; i++)
                        g.KetQua.Add(ChuyenDong(dt.Rows[i]));

                    kq.Add(g);
                }
                catch (Exception ex)
                {
                    // Một phân hệ lỗi (vd. thiếu bảng) không làm mất kết quả của các phân hệ còn lại
                    Debug.WriteLine("[TimKiemToanCuc] " + n.Ten + ": " + ex.Message);
                    if (loi == null) loi = n.Ten + ": " + ex.Message;
                }
            }

            return kq;
        }

        // ════════════════════════════════════════════════════
        //  NHÓM TÌM KIẾM THEO VAI TRÒ
        // ════════════════════════════════════════════════════
        private static List<Nhom> DanhSachNhom(string kyHieuVaiTro)
        {
            string ky = (kyHieuVaiTro ?? string.Empty).Trim().ToUpperInvariant();

            switch (ky)
            {
                case "ADMIN":
                    return new List<Nhom>
                    {
                        N("Tài khoản", IcoTaiKhoan, "frmQuanLyTaiKhoan", (k, n) => TimKiemToanCucDAL.TaiKhoan(k, n)),
                        N("Hồ sơ nhân viên", IcoNhanVien, "frmQuanLyHoSoNhanVien", (k, n) => TimKiemToanCucDAL.HoSoNhanVien(k, n))
                    };

                case "QLKD":
                    return new List<Nhom>
                    {
                        N("Khách hàng", IcoKhachHang, "frmQuanLyKhachHang", (k, n) => TimKiemToanCucDAL.KhachHang(k, n, null)),
                        N("Lead", IcoLead, "frmQuanLyLead", (k, n) => TimKiemToanCucDAL.Lead(k, n, null)),
                        N("Cơ hội kinh doanh", IcoCoHoi, "frmQuanLyCoHoi", (k, n) => TimKiemToanCucDAL.CoHoi(k, n, null)),
                        N("Báo giá", IcoBaoGia, "frmDuyetBaoGia", (k, n) => TimKiemToanCucDAL.BaoGiaCanDuyet(k, n)),
                        N("Hợp đồng", IcoHopDong, "frmDuyetHopDong", (k, n) => TimKiemToanCucDAL.HopDongCanDuyet(k, n)),
                        N("Sản phẩm", IcoSanPham, "frmQuanLySanPham", (k, n) => TimKiemToanCucDAL.SanPham(k, n)),
                        N("Nhân viên kinh doanh", IcoNhanVien, "frmQuanLyNhanVienKinhDoanh", (k, n) => TimKiemToanCucDAL.NhanVienKinhDoanh(k, n))
                    };

                case "NVKD":
                    {
                        int maNv = MaNhanVienDangNhap();
                        return new List<Nhom>
                        {
                            N("Khách hàng", IcoKhachHang, "frmQuanLyKhachHang", (k, n) => TimKiemToanCucDAL.KhachHang(k, n, maNv)),
                            N("Lead", IcoLead, "frmQuanLyLead", (k, n) => TimKiemToanCucDAL.Lead(k, n, maNv)),
                            N("Cơ hội kinh doanh", IcoCoHoi, "frmCoHoiKinhDoanh", (k, n) => TimKiemToanCucDAL.CoHoi(k, n, maNv)),
                            N("Sản phẩm", IcoSanPham, "frmTraCuuSanPham", (k, n) => TimKiemToanCucDAL.SanPhamDangBan(k, n, true)),
                            N("Báo giá", IcoBaoGia, "frmQuanLyBaoGia", (k, n) => TimKiemToanCucDAL.BaoGiaCuaNhanVien(k, n, maNv)),
                            N("Đơn hàng", IcoDonHang, "frmQuanLyDonHang", (k, n) => TimKiemToanCucDAL.DonHangCuaNhanVien(k, n, maNv)),
                            N("Nghiệm thu", IcoNghiemThu, "frmQuanLyNghiemThu", (k, n) => TimKiemToanCucDAL.NghiemThuCuaNhanVien(k, n, maNv))
                        };
                    }

                case "KETOAN":
                    return new List<Nhom>
                    {
                        N("Hợp đồng", IcoHopDong, "frmQuanLyHopDongBan", (k, n) => TimKiemToanCucDAL.HopDongTatCa(k, n)),
                        N("Hóa đơn", IcoHoaDon, "frmQuanLyHoaDonThanhToanCongNo", (k, n) => TimKiemToanCucDAL.HoaDon(k, n)),
                        N("Nghiệm thu", IcoNghiemThu, "frmQuanLyNghiemThu", (k, n) => TimKiemToanCucDAL.NghiemThuTatCa(k, n))
                    };

                default:   // KHACHHANG và mọi ký hiệu không nhận diện (FrmMain cũng dùng menu Khách hàng cho các trường hợp này)
                    {
                        int maKh = MaKhachHangDangNhap();
                        return new List<Nhom>
                        {
                            N("Sản phẩm", IcoSanPham, "frmTraCuuSanPham", (k, n) => TimKiemToanCucDAL.SanPhamDangBan(k, n, false)),
                            N("Báo giá", IcoBaoGia, "frmBaoGiaKhachHang", (k, n) => TimKiemToanCucDAL.BaoGiaCuaKhachHang(k, n, maKh)),
                            N("Đơn hàng", IcoDonHang, "frmTheoDoiDonHang", (k, n) => TimKiemToanCucDAL.DonHangCuaKhachHang(k, n, maKh)),
                            N("Hợp đồng", IcoHopDong, "frmTheoDoiHopDong", (k, n) => TimKiemToanCucDAL.HopDongCuaKhachHang(k, n, maKh))
                        };
                    }
            }
        }

        private static int MaNhanVienDangNhap()
        {
            int id;
            if (int.TryParse(Session.MaNhanVien, out id)) return id;
            throw new InvalidOperationException("Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.");
        }

        private static int MaKhachHangDangNhap()
        {
            int id;
            if (int.TryParse(Session.MaKhachHang, out id)) return id;
            throw new InvalidOperationException("Không xác định được đơn vị khách hàng của tài khoản đang đăng nhập.");
        }

        // ════════════════════════════════════════════════════
        //  CHUYỂN DÒNG DỮ LIỆU -> DTO
        // ════════════════════════════════════════════════════
        private static KetQuaTimKiemDTO ChuyenDong(DataRow r)
        {
            string ma = Chuoi(r, "MA");
            string tieuDe = Chuoi(r, "TIEUDE");
            if (tieuDe.Length == 0) tieuDe = ma;

            StringBuilder sb = new StringBuilder();
            Noi(sb, Chuoi(r, "PHU1"));
            Noi(sb, Chuoi(r, "PHU2"));

            if (r.Table.Columns.Contains("SOTIEN") && r["SOTIEN"] != DBNull.Value)
            {
                decimal tien;
                if (decimal.TryParse(Convert.ToString(r["SOTIEN"], CultureInfo.InvariantCulture),
                        NumberStyles.Any, CultureInfo.InvariantCulture, out tien) && tien != 0m)
                    Noi(sb, tien.ToString("N0", Vi) + " đ");
            }

            string loc = Chuoi(r, "LOC");
            if (loc.Length == 0) loc = tieuDe;

            return new KetQuaTimKiemDTO { Ma = ma, TieuDe = tieuDe, MoTa = sb.ToString(), TuKhoaLoc = loc };
        }

        private static void Noi(StringBuilder sb, string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return;
            if (sb.Length > 0) sb.Append("  ·  ");
            sb.Append(s.Trim());
        }

        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return string.Empty;
            return Convert.ToString(r[cot], CultureInfo.InvariantCulture).Trim();
        }
    }
}
