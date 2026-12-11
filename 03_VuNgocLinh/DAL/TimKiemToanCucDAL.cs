using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho ô tìm kiếm toàn cục. Mỗi hàm trả về một phân hệ với CÙNG tập cột:
    ///   MA (mã định danh), TIEUDE (dòng chính), PHU1, PHU2 (thông tin tóm tắt), SOTIEN, LOC (từ khóa lọc ở form đích).
    /// Mọi truy vấn dùng tham số (chống SQL injection), lấy TOP (@n) và so khớp KHÔNG phân biệt hoa thường, dấu tiếng Việt
    /// (kể cả đ/Đ). Phạm vi dữ liệu (theo nhân viên / khách hàng) lấy đúng điều kiện của các DAL quản lý tương ứng,
    /// để người dùng không tìm thấy nhiều hơn những gì họ xem được trong menu của mình.
    /// </summary>
    public static class TimKiemToanCucDAL
    {
        // ════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════

        /// <summary>Mẫu LIKE từ từ khóa: bỏ đ→d, thoát các ký tự đặc biệt (\ % _ [).</summary>
        private static string MauLike(string tuKhoa)
        {
            string s = (tuKhoa ?? string.Empty).Trim().Replace('đ', 'd').Replace('Đ', 'D');
            s = s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
            return "%" + s + "%";
        }

        /// <summary>Điều kiện: một trong các cột chứa @kw (không phân biệt hoa thường và dấu).</summary>
        private static string Khop(params string[] cot)
        {
            return "(" + string.Join(" OR ", cot.Select(c =>
                "REPLACE(REPLACE(CONVERT(NVARCHAR(400), " + c + "), N'đ', N'd'), N'Đ', N'D') " +
                "COLLATE Latin1_General_100_CI_AI LIKE @kw ESCAPE N'\\'")) + ")";
        }

        private static SqlParameter ThamSoInt(string ten, int? giaTri)
        {
            return new SqlParameter(ten, SqlDbType.Int) { Value = giaTri.HasValue ? (object)giaTri.Value : DBNull.Value };
        }

        private static DataTable Chay(string sql, string tuKhoa, int soDong, params SqlParameter[] them)
        {
            List<SqlParameter> ps = new List<SqlParameter>
            {
                new SqlParameter("@kw", SqlDbType.NVarChar, 420) { Value = MauLike(tuKhoa) },
                new SqlParameter("@n", SqlDbType.Int) { Value = soDong }
            };
            if (them != null) ps.AddRange(them);
            return DataProvider.ExecuteQuery(sql, ps.ToArray());
        }

        private const string Rong = "CAST(NULL AS NVARCHAR(50))";
        private const string RongTien = "CAST(NULL AS DECIMAL(18,2))";

        // ════════════════════════════════════════════════════
        //  KHÁCH HÀNG & BÁN HÀNG
        // ════════════════════════════════════════════════════

        /// <summary>Khách hàng (đơn vị giáo dục). maNv = null: xem tất cả (Quản lý kinh doanh).</summary>
        public static DataTable KhachHang(string tuKhoa, int soDong, int? maNv)
        {
            return Chay(
                "SELECT TOP (@n) kh.MAKHNOIBO AS MA, kh.TENDONVI AS TIEUDE, kh.TINHTHANH AS PHU1, kh.SDT AS PHU2, " +
                "       " + RongTien + " AS SOTIEN, kh.MAKHNOIBO AS LOC " +
                "FROM KHACHHANG kh " +
                "WHERE (@nv IS NULL OR kh.MANV = @nv) " +
                "  AND " + Khop("kh.MAKHNOIBO", "kh.TENDONVI", "kh.MASOTHUE", "kh.TINHTHANH", "kh.SDT", "kh.EMAIL") + " " +
                "ORDER BY kh.TENDONVI",
                tuKhoa, soDong, ThamSoInt("@nv", maNv));
        }

        public static DataTable Lead(string tuKhoa, int soDong, int? maNv)
        {
            return Chay(
                "SELECT TOP (@n) " + Rong + " AS MA, l.TENDONVI AS TIEUDE, l.HOTENNGUOILIENHE AS PHU1, l.SDT AS PHU2, " +
                "       " + RongTien + " AS SOTIEN, l.TENDONVI AS LOC " +
                "FROM LEAD l " +
                "WHERE (@nv IS NULL OR l.MANV = @nv) " +
                "  AND " + Khop("l.TENDONVI", "l.HOTENNGUOILIENHE", "l.SDT", "l.EMAIL") + " " +
                "ORDER BY l.NGAYTAO DESC, l.MALEAD DESC",
                tuKhoa, soDong, ThamSoInt("@nv", maNv));
        }

        /// <summary>Cơ hội kinh doanh. maNvPhuTrach = null: xem tất cả; có giá trị: chỉ cơ hội do nhân viên đó phụ trách.</summary>
        public static DataTable CoHoi(string tuKhoa, int soDong, int? maNvPhuTrach)
        {
            return Chay(
                "SELECT TOP (@n) " + Rong + " AS MA, c.TENCOHOI AS TIEUDE, kh.TENDONVI AS PHU1, " + Rong + " AS PHU2, " +
                "       c.GIATRIDUKIEN AS SOTIEN, c.TENCOHOI AS LOC " +
                "FROM COHOI c " +
                "JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "WHERE (@nv IS NULL OR c.MANV_PHUTRACH = @nv) " +
                "  AND " + Khop("c.TENCOHOI", "kh.TENDONVI", "kh.MAKHNOIBO") + " " +
                "ORDER BY c.NGAYTAO DESC",
                tuKhoa, soDong, ThamSoInt("@nv", maNvPhuTrach));
        }

        // ════════════════════════════════════════════════════
        //  BÁO GIÁ
        // ════════════════════════════════════════════════════

        private static DataTable BaoGiaCore(string dieuKien, string tuKhoa, int soDong, params SqlParameter[] them)
        {
            return Chay(
                "SELECT TOP (@n) b.SOBG AS MA, ch.TENCOHOI AS TIEUDE, kh.TENDONVI AS PHU1, " + Rong + " AS PHU2, " +
                "       b.TONGTHANHTOAN AS SOTIEN, b.SOBG AS LOC " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "WHERE " + dieuKien + " " +
                "  AND " + Khop("b.SOBG", "ch.TENCOHOI", "kh.TENDONVI", "kh.MAKHNOIBO") + " " +
                "ORDER BY b.NGAYTAO DESC, b.MABG DESC",
                tuKhoa, soDong, them);
        }

        /// <summary>Báo giá do nhân viên kinh doanh lập.</summary>
        public static DataTable BaoGiaCuaNhanVien(string tuKhoa, int soDong, int maNv)
        {
            return BaoGiaCore("b.MANV = @nv", tuKhoa, soDong, ThamSoInt("@nv", maNv));
        }

        /// <summary>Báo giá hiển thị ở màn hình duyệt của Quản lý kinh doanh (chờ duyệt hoặc đã được xử lý duyệt).</summary>
        public static DataTable BaoGiaCanDuyet(string tuKhoa, int soDong)
        {
            return BaoGiaCore("(b.TRANGTHAI = 'CHO_DUYET' OR b.MANV_DUYET IS NOT NULL)", tuKhoa, soDong);
        }

        /// <summary>Báo giá đã gửi cho đơn vị khách hàng (cùng điều kiện với màn hình báo giá của khách hàng).</summary>
        public static DataTable BaoGiaCuaKhachHang(string tuKhoa, int soDong, int maKh)
        {
            return BaoGiaCore(
                "ch.MAKH = @kh AND b.THOIGIANGUI IS NOT NULL AND b.TRANGTHAI IN ('DA_GUI', 'CHAP_NHAN', 'TU_CHOI', 'HET_HAN')",
                tuKhoa, soDong, ThamSoInt("@kh", maKh));
        }

        // ════════════════════════════════════════════════════
        //  ĐƠN HÀNG
        // ════════════════════════════════════════════════════

        private static DataTable DonHangCore(string dieuKien, string tuKhoa, int soDong, params SqlParameter[] them)
        {
            return Chay(
                "SELECT TOP (@n) d.SODH AS MA, ch.TENCOHOI AS TIEUDE, kh.TENDONVI AS PHU1, " + Rong + " AS PHU2, " +
                "       d.TONGTIEN AS SOTIEN, d.SODH AS LOC " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "WHERE " + dieuKien + " " +
                "  AND " + Khop("d.SODH", "b.SOBG", "ch.TENCOHOI", "kh.TENDONVI", "kh.MAKHNOIBO") + " " +
                "ORDER BY d.NGAYTAO DESC, d.MADH DESC",
                tuKhoa, soDong, them);
        }

        public static DataTable DonHangCuaNhanVien(string tuKhoa, int soDong, int maNv)
        {
            return DonHangCore("d.MANV = @nv", tuKhoa, soDong, ThamSoInt("@nv", maNv));
        }

        public static DataTable DonHangCuaKhachHang(string tuKhoa, int soDong, int maKh)
        {
            return DonHangCore("ch.MAKH = @kh", tuKhoa, soDong, ThamSoInt("@kh", maKh));
        }

        // ════════════════════════════════════════════════════
        //  NGHIỆM THU
        // ════════════════════════════════════════════════════

        private static DataTable NghiemThuCore(string dieuKien, string tuKhoa, int soDong, params SqlParameter[] them)
        {
            return Chay(
                "SELECT TOP (@n) d.SODH AS MA, kh.TENDONVI AS TIEUDE, ch.TENCOHOI AS PHU1, " +
                "       CONVERT(NVARCHAR(10), n.NGAYNGHIEMTHU, 103) AS PHU2, " +
                "       d.TONGTIEN AS SOTIEN, d.SODH AS LOC " +
                "FROM NGHIEMTHU n " +
                "JOIN DONHANG d ON d.MADH = n.MADH " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "LEFT JOIN HOPDONG hd ON hd.MAHD = d.MAHD " +
                "WHERE " + dieuKien + " " +
                "  AND " + Khop("d.SODH", "kh.TENDONVI", "kh.MAKHNOIBO", "hd.SOHOPDONG", "ch.TENCOHOI") + " " +
                "ORDER BY n.NGAYTAO DESC, n.MANT DESC",
                tuKhoa, soDong, them);
        }

        /// <summary>Biên bản nghiệm thu của các đơn hàng do nhân viên kinh doanh lập.</summary>
        public static DataTable NghiemThuCuaNhanVien(string tuKhoa, int soDong, int maNv)
        {
            return NghiemThuCore("d.MANV = @nv", tuKhoa, soDong, ThamSoInt("@nv", maNv));
        }

        /// <summary>Mọi biên bản nghiệm thu (Kế toán).</summary>
        public static DataTable NghiemThuTatCa(string tuKhoa, int soDong)
        {
            return NghiemThuCore("1 = 1", tuKhoa, soDong);
        }

        // ════════════════════════════════════════════════════
        //  HỢP ĐỒNG, HÓA ĐƠN
        // ════════════════════════════════════════════════════

        private static DataTable HopDongCore(string dieuKien, string tuKhoa, int soDong, params SqlParameter[] them)
        {
            return Chay(
                "SELECT TOP (@n) h.SOHOPDONG AS MA, h.TENHOPDONG AS TIEUDE, kh.TENDONVI AS PHU1, " + Rong + " AS PHU2, " +
                "       h.GIATRI AS SOTIEN, h.SOHOPDONG AS LOC " +
                "FROM HOPDONG h " +
                "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "WHERE " + dieuKien + " " +
                "  AND " + Khop("h.SOHOPDONG", "h.TENHOPDONG", "kh.TENDONVI", "kh.MAKHNOIBO") + " " +
                "ORDER BY h.NGAYTAO DESC, h.MAHD DESC",
                tuKhoa, soDong, them);
        }

        /// <summary>Mọi hợp đồng (Kế toán).</summary>
        public static DataTable HopDongTatCa(string tuKhoa, int soDong)
        {
            return HopDongCore("1 = 1", tuKhoa, soDong);
        }

        /// <summary>Hợp đồng hiển thị ở màn hình duyệt của Quản lý kinh doanh.</summary>
        public static DataTable HopDongCanDuyet(string tuKhoa, int soDong)
        {
            return HopDongCore("(h.TRANGTHAI = 'CHO_DUYET' OR h.MANV_DUYET IS NOT NULL)", tuKhoa, soDong);
        }

        /// <summary>Hợp đồng của đơn vị khách hàng, chỉ từ khi đã ký (cùng điều kiện với màn hình theo dõi hợp đồng).</summary>
        public static DataTable HopDongCuaKhachHang(string tuKhoa, int soDong, int maKh)
        {
            return HopDongCore(
                "h.MAKH = @kh AND h.TRANGTHAI NOT IN ('NHAP', 'CHO_DUYET', 'DA_DUYET', 'HUY')",
                tuKhoa, soDong, ThamSoInt("@kh", maKh));
        }

        /// <summary>Hóa đơn (Kế toán). Từ khóa điều hướng là số hợp đồng vì màn hình hóa đơn - thanh toán - công nợ lọc được theo cột này ở mọi tab.</summary>
        public static DataTable HoaDon(string tuKhoa, int soDong)
        {
            return Chay(
                "SELECT TOP (@n) hd.SOHOADON AS MA, k.TENDONVI AS TIEUDE, h.SOHOPDONG AS PHU1, " + Rong + " AS PHU2, " +
                "       hd.TONGGIATRI AS SOTIEN, h.SOHOPDONG AS LOC " +
                "FROM HOADON hd " +
                "JOIN HOPDONG h ON h.MAHD = hd.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "WHERE " + Khop("hd.SOHOADON", "hd.KYHIEU", "h.SOHOPDONG", "h.TENHOPDONG", "k.TENDONVI", "k.MAKHNOIBO") + " " +
                "ORDER BY hd.NGAYTAO DESC, hd.MAHOADON DESC",
                tuKhoa, soDong);
        }

        // ════════════════════════════════════════════════════
        //  DANH MỤC, NHÂN SỰ, TÀI KHOẢN
        // ════════════════════════════════════════════════════

        /// <summary>
        /// Sản phẩm đang bán thuộc nhóm đang kinh doanh, dành cho nhân viên kinh doanh và khách hàng (khớp với màn hình Tra cứu sản phẩm và gói giá).
        /// Nhân viên tìm được cả theo mã sản phẩm và thấy mã; khách hàng chỉ tìm theo tên, nhóm và không thấy mã nội bộ.
        /// Số tiền hiển thị là giá thấp nhất của các gói đang áp dụng (chưa có gói thì lấy đơn giá mặc định).
        /// </summary>
        public static DataTable SanPhamDangBan(string tuKhoa, int soDong, bool laNhanVien)
        {
            string[] cot = laNhanVien
                ? new[] { "s.MASPNOIBO", "s.TENSP", "n.TENGIAIPHAP" }
                : new[] { "s.TENSP", "n.TENGIAIPHAP" };

            return Chay(
                "SELECT TOP (@n) " + (laNhanVien ? "s.MASPNOIBO" : Rong) + " AS MA, s.TENSP AS TIEUDE, n.TENGIAIPHAP AS PHU1, " + Rong + " AS PHU2, " +
                "       ISNULL((SELECT MIN(g.DONGIA) FROM GOIGIA g WHERE g.MASP = s.MASP AND g.TRANGTHAI = 'AP_DUNG'), s.DONGIAMACDINH) AS SOTIEN, " +
                "       s.TENSP AS LOC " +
                "FROM SANPHAM s " +
                "JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "WHERE s.TRANGTHAI = 'DANG_BAN' AND n.TRANGTHAI = 'DANG_KINH_DOANH' " +
                "  AND " + Khop(cot) + " " +
                "ORDER BY s.TENSP",
                tuKhoa, soDong);
        }

        public static DataTable SanPham(string tuKhoa, int soDong)
        {
            return Chay(
                "SELECT TOP (@n) s.MASPNOIBO AS MA, s.TENSP AS TIEUDE, n.TENGIAIPHAP AS PHU1, " + Rong + " AS PHU2, " +
                "       s.DONGIAMACDINH AS SOTIEN, s.MASPNOIBO AS LOC " +
                "FROM SANPHAM s " +
                "JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "WHERE " + Khop("s.MASPNOIBO", "s.TENSP", "n.TENGIAIPHAP", "n.MAGIAIPHAPNOIBO") + " " +
                "ORDER BY s.TENSP",
                tuKhoa, soDong);
        }

        /// <summary>Nhân viên có tài khoản vai trò kinh doanh (danh sách của Quản lý kinh doanh).</summary>
        public static DataTable NhanVienKinhDoanh(string tuKhoa, int soDong)
        {
            return Chay(
                "SELECT TOP (@n) nv.MANVNOIBO AS MA, nv.HOTEN AS TIEUDE, nv.CHUCVU AS PHU1, nv.PHONGBAN AS PHU2, " +
                "       " + RongTien + " AS SOTIEN, nv.MANVNOIBO AS LOC " +
                "FROM NHANVIEN nv " +
                "WHERE EXISTS (SELECT 1 FROM TAIKHOAN tk JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "              WHERE tk.MANV = nv.MANV AND vt.KYHIEUVAITRO IN ('NVKD', 'NHAN_VIEN_KINH_DOANH')) " +
                "  AND " + Khop("nv.MANVNOIBO", "nv.HOTEN", "nv.SDT", "nv.EMAILCONGVIEC", "nv.CHUCVU", "nv.PHONGBAN") + " " +
                "ORDER BY nv.HOTEN",
                tuKhoa, soDong);
        }

        /// <summary>Hồ sơ nhân viên (Quản trị viên).</summary>
        public static DataTable HoSoNhanVien(string tuKhoa, int soDong)
        {
            return Chay(
                "SELECT TOP (@n) nv.MANVNOIBO AS MA, nv.HOTEN AS TIEUDE, nv.CHUCVU AS PHU1, nv.PHONGBAN AS PHU2, " +
                "       " + RongTien + " AS SOTIEN, nv.MANVNOIBO AS LOC " +
                "FROM NHANVIEN nv " +
                "LEFT JOIN TAIKHOAN tk ON tk.MANV = nv.MANV " +
                "WHERE " + Khop("nv.MANVNOIBO", "nv.HOTEN", "nv.SDT", "nv.EMAILCONGVIEC", "nv.CHUCVU", "nv.PHONGBAN", "tk.TENDANGNHAP") + " " +
                "ORDER BY nv.MANVNOIBO",
                tuKhoa, soDong);
        }

        /// <summary>Tài khoản đăng nhập (Quản trị viên).</summary>
        public static DataTable TaiKhoan(string tuKhoa, int soDong)
        {
            return Chay(
                "SELECT TOP (@n) tk.TENDANGNHAP AS MA, COALESCE(nv.HOTEN, kh.TENDONVI) AS TIEUDE, vt.TENVAITRO AS PHU1, " +
                "       tk.EMAIL AS PHU2, " + RongTien + " AS SOTIEN, tk.TENDANGNHAP AS LOC " +
                "FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = tk.MANV " +
                "LEFT JOIN KHACHHANG kh ON kh.MAKH = tk.MAKH " +
                "WHERE " + Khop("tk.TENDANGNHAP", "nv.HOTEN", "kh.TENDONVI", "tk.EMAIL", "vt.TENVAITRO") + " " +
                "ORDER BY tk.TENDANGNHAP",
                tuKhoa, soDong);
        }
    }
}
