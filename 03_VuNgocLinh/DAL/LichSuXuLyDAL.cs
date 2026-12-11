using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmLichSuXuLy (Nhân viên kinh doanh, CSDL QuanLyBanHang_VNAI) - chỉ ĐỌC, không ghi dữ liệu.
    /// Bảng dùng: KHACHHANG, HOATDONG, COHOI, BAOGIA, DONHANG, NGHIEMTHU, NHANVIEN.
    /// Phạm vi: các khách hàng do chính nhân viên phụ trách (KHACHHANG.MANV).
    /// Dòng thời gian của một khách hàng gồm 4 loại sự kiện (FR21, UC46):
    ///   HOAT_DONG : lần làm việc / chăm sóc (gặp mặt, cuộc gọi, demo, tập huấn); gồm cả hoạt động từ giai đoạn lead
    ///               (HOATDONG.MALEAD trùng KHACHHANG.MALEAD) và hoạt động gắn với cơ hội của khách hàng (HOATDONG.MACH).
    ///   BAO_GIA   : báo giá của các cơ hội thuộc khách hàng, kể cả báo giá do nhân viên khác lập.
    ///   DON_HANG  : đơn hàng tạo từ các báo giá đó.
    ///   NGHIEM_THU: các lần bàn giao, nghiệm thu của đơn hàng.
    /// </summary>
    public static class LichSuXuLyDAL
    {
        public const string HoatDong = "HOAT_DONG";
        public const string BaoGia = "BAO_GIA";
        public const string DonHang = "DON_HANG";
        public const string NghiemThu = "NGHIEM_THU";

        /// <summary>
        /// Mọi sự kiện của các khách hàng do nhân viên maNV phụ trách, mới nhất trước.
        /// Cột: LOAI, MA, MAKH, MAKHNOIBO, TENDONVI, THOIDIEM, TIEUDE, PHANLOAI, NOIDUNG, KETQUA, TRANGTHAI,
        ///      GIATRI (NULL nếu không có), THAMGIA, TEN_NV (người xử lý).
        /// </summary>
        public static DataTable LayLichSu(int maNV)
        {
            const string khachHang =
                "kh.MAKH, kh.MAKHNOIBO, kh.TENDONVI, ";

            string sql =
                // ── Hoạt động ───────────────────────────────────────
                "SELECT '" + HoatDong + "' AS LOAI, h.MAHOATDONG AS MA, " + khachHang +
                "       CAST(COALESCE(h.THOIGIANHOANTAT, h.THOIGIANDUKIEN) AS datetime2(0)) AS THOIDIEM, " +
                "       CAST(h.TIEUDE AS nvarchar(300)) AS TIEUDE, " +
                "       CAST(h.LOAIHOATDONG AS nvarchar(50)) AS PHANLOAI, " +
                "       CAST(h.NOIDUNG AS nvarchar(1000)) AS NOIDUNG, " +
                "       CAST(h.KETQUA AS nvarchar(1000)) AS KETQUA, " +
                "       CAST(h.TRANGTHAI AS varchar(20)) AS TRANGTHAI, " +
                "       CAST(NULL AS decimal(18,2)) AS GIATRI, " +
                "       CAST(h.NGUOITHAMDU AS nvarchar(300)) AS THAMGIA, " +
                "       nv.HOTEN AS TEN_NV " +
                "FROM HOATDONG h " +
                "JOIN KHACHHANG kh ON kh.MANV = @nv AND (" +
                "       kh.MAKH = h.MAKH " +
                "    OR (h.MALEAD IS NOT NULL AND kh.MALEAD = h.MALEAD) " +
                "    OR kh.MAKH = (SELECT c.MAKH FROM COHOI c WHERE c.MACH = h.MACH)) " +
                "JOIN NHANVIEN nv ON nv.MANV = h.MANV " +

                "UNION ALL " +

                // ── Báo giá ─────────────────────────────────────────
                "SELECT '" + BaoGia + "', b.MABG, " + khachHang +
                "       CAST(b.NGAYTAO AS datetime2(0)), " +
                "       CAST(N'Báo giá ' + b.SOBG AS nvarchar(300)), " +
                "       CAST(NULL AS nvarchar(50)), " +
                "       CAST(N'Cơ hội: ' + ch.TENCOHOI + N'  ·  hiệu lực đến ' + CONVERT(nvarchar(10), b.NGAYHETHAN, 103) AS nvarchar(1000)), " +
                "       CAST(COALESCE(b.PHANHOIKHACHHANG, b.LYDODUYET) AS nvarchar(1000)), " +
                "       CAST(b.TRANGTHAI AS varchar(20)), " +
                "       CAST(b.TONGTHANHTOAN AS decimal(18,2)), " +
                "       CAST(NULL AS nvarchar(300)), " +
                "       nv.HOTEN " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH AND kh.MANV = @nv " +
                "JOIN NHANVIEN nv ON nv.MANV = b.MANV " +

                "UNION ALL " +

                // ── Đơn hàng ────────────────────────────────────────
                "SELECT '" + DonHang + "', d.MADH, " + khachHang +
                "       CAST(d.NGAYTAO AS datetime2(0)), " +
                "       CAST(N'Đơn hàng ' + d.SODH AS nvarchar(300)), " +
                "       CAST(NULL AS nvarchar(50)), " +
                "       CAST(N'Tạo từ báo giá ' + b.SOBG + N'  ·  cơ hội: ' + ch.TENCOHOI AS nvarchar(1000)), " +
                "       CAST(d.GHICHU AS nvarchar(1000)), " +
                "       CAST(d.TRANGTHAI AS varchar(20)), " +
                "       CAST(d.TONGTIEN AS decimal(18,2)), " +
                "       CAST(NULL AS nvarchar(300)), " +
                "       nv.HOTEN " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH AND kh.MANV = @nv " +
                "JOIN NHANVIEN nv ON nv.MANV = d.MANV " +

                "UNION ALL " +

                // ── Nghiệm thu ──────────────────────────────────────
                "SELECT '" + NghiemThu + "', n.MANT, " + khachHang +
                "       CAST(n.NGAYTAO AS datetime2(0)), " +
                "       CAST(N'Nghiệm thu đơn hàng ' + d.SODH AS nvarchar(300)), " +
                "       CAST(NULL AS nvarchar(50)), " +
                "       CAST(n.NOIDUNG AS nvarchar(1000)), " +
                "       CAST(CASE WHEN n.KETQUA = 'DAT' " +
                "                 THEN N'Nghiệm thu đạt' + ISNULL(N' ngày ' + CONVERT(nvarchar(10), n.NGAYNGHIEMTHU, 103), N'') " +
                "                 ELSE n.LYDOCHUACHAPNHAN END AS nvarchar(1000)), " +
                "       CAST(n.KETQUA AS varchar(20)), " +
                "       CAST(NULL AS decimal(18,2)), " +
                "       CAST(NULL AS nvarchar(300)), " +
                "       nv.HOTEN " +
                "FROM NGHIEMTHU n " +
                "JOIN DONHANG d ON d.MADH = n.MADH " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH AND kh.MANV = @nv " +
                "JOIN NHANVIEN nv ON nv.MANV = n.MANV";

            return DataProvider.ExecuteQuery(
                "SELECT * FROM (" + sql + ") x ORDER BY x.THOIDIEM DESC, x.LOAI, x.MA DESC",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Các khách hàng do nhân viên maNV phụ trách (kể cả khách hàng chưa có sự kiện nào) để chọn lọc.</summary>
        public static DataTable LayKhachHang(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT MAKH, MAKHNOIBO, TENDONVI, TRANGTHAI FROM KHACHHANG WHERE MANV = @nv ORDER BY TENDONVI, MAKH",
                new SqlParameter("@nv", maNV));
        }
    }
}
