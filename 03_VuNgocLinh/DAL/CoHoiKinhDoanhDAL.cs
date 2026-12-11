using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmCoHoiKinhDoanh (Nhân viên kinh doanh, chỉ xem và tìm).
    /// Bảng dùng: COHOI, COHOI_SANPHAM, SANPHAM, KHACHHANG, NHANVIEN, BAOGIA, HOATDONG.
    /// Chỉ lấy cơ hội do chính nhân viên phụ trách (COHOI.MANV_PHUTRACH).
    /// </summary>
    public static class CoHoiKinhDoanhDAL
    {
        /// <summary>Cơ hội do nhân viên maNV phụ trách (đang mở trước, hạn chốt gần nhất trước), kèm số báo giá, số hoạt động và sản phẩm quan tâm.</summary>
        public static DataTable LayDanhSach(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MACH, c.MAKH, kh.TENDONVI, c.MANV_PHUTRACH AS MANV, nv.HOTEN AS TEN_NV, " +
                "       c.MANV_TAO, nt.HOTEN AS TEN_NV_TAO, c.TENCOHOI, c.NHUCAU, c.GIATRIDUKIEN, c.NGAYDUKIENCHOT, " +
                "       c.GIAIDOAN, c.TYLETHANHCONG, c.NGUONCOHOI, c.TRANGTHAI, c.LYDOTHATBAI, c.GHICHU, c.NGAYTAO, " +
                "       (SELECT COUNT(*) FROM BAOGIA b WHERE b.MACH = c.MACH) AS SO_BAOGIA, " +
                "       (SELECT COUNT(*) FROM HOATDONG h WHERE h.MACH = c.MACH) AS SO_HOATDONG, " +
                "       STUFF((SELECT N', ' + sp.TENSP FROM COHOI_SANPHAM cs " +
                "              JOIN SANPHAM sp ON sp.MASP = cs.MASP WHERE cs.MACH = c.MACH ORDER BY sp.TENSP " +
                "              FOR XML PATH(N''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N'') AS SAN_PHAM " +
                "FROM COHOI c " +
                "JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "JOIN NHANVIEN nv ON nv.MANV = c.MANV_PHUTRACH " +
                "JOIN NHANVIEN nt ON nt.MANV = c.MANV_TAO " +
                "WHERE c.MANV_PHUTRACH = @nv " +
                "ORDER BY CASE c.TRANGTHAI WHEN 'DANG_MO' THEN 0 ELSE 1 END, " +
                "         CASE WHEN c.NGAYDUKIENCHOT IS NULL THEN 1 ELSE 0 END, c.NGAYDUKIENCHOT, c.NGAYTAO DESC",
                new SqlParameter("@nv", maNV));
        }
    }
}
