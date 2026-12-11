using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmTraCuuSanPham (CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Khách hàng và nhân viên kinh doanh chỉ thấy sản phẩm đang bán thuộc nhóm đang kinh doanh,
    /// cùng các gói giá đang áp dụng; sản phẩm ngừng bán và gói ngừng áp dụng không hiển thị.
    /// Các điều kiện tìm (tên / mã, nhóm, loại, khoảng giá) nằm trong mệnh đề WHERE của truy vấn, truyền bằng tham số.
    /// Giá của một sản phẩm là khoảng [giá thấp nhất, giá cao nhất] của các gói đang áp dụng
    /// (sản phẩm chưa có gói thì dùng đơn giá mặc định); sản phẩm khớp khi khoảng giá này giao với khoảng giá cần tìm.
    /// </summary>
    public static class TraCuuSanPhamDAL
    {
        private const string SanPhamDangBan = "s.TRANGTHAI = 'DANG_BAN' AND n.TRANGTHAI = 'DANG_KINH_DOANH'";

        /// <summary>Các nhóm giải pháp đang kinh doanh, dùng cho ô lọc.</summary>
        public static DataTable LayNhom()
        {
            return DataProvider.ExecuteQuery(
                "SELECT MANHOM, TENGIAIPHAP FROM NHOMGIAIPHAP WHERE TRANGTHAI = 'DANG_KINH_DOANH' ORDER BY MAGIAIPHAPNOIBO");
        }

        /// <summary>
        /// Tìm sản phẩm. tuKhoa đã gồm ký tự % hai đầu (và đã escape bằng \), null = không lọc theo từ khóa.
        /// timTheoMa = true thì từ khóa khớp cả mã sản phẩm (chỉ nhân viên). Tên và mã so khớp không phân biệt hoa, thường và dấu.
        /// </summary>
        public static DataTable TimSanPham(string tuKhoa, bool timTheoMa, int? maNhom, string loai, decimal? giaTu, decimal? giaDen)
        {
            string sql =
                "SELECT s.MASP, s.MASPNOIBO, s.TENSP, n.TENGIAIPHAP AS NHOM, s.LOAISP, " +
                "       CASE s.LOAISP WHEN 'GIAI_PHAP' THEN N'Phần mềm giải pháp' WHEN 'CREDIT_AI' THEN N'Gói Credit AI' " +
                "            WHEN 'DICH_VU' THEN N'Dịch vụ' ELSE s.LOAISP END AS LOAI_TEN, " +
                "       s.DONVITINH, s.MOTA, s.THUESUAT, " +
                "       ISNULL(x.GIA_THAP, s.DONGIAMACDINH) AS GIA_THAP, ISNULL(x.GIA_CAO, s.DONGIAMACDINH) AS GIA_CAO, " +
                "       ISNULL(x.SO_GOI, 0) AS SO_GOI " +
                "FROM SANPHAM s " +
                "JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "OUTER APPLY (SELECT MIN(g.DONGIA) AS GIA_THAP, MAX(g.DONGIA) AS GIA_CAO, COUNT(*) AS SO_GOI " +
                "             FROM GOIGIA g WHERE g.MASP = s.MASP AND g.TRANGTHAI = 'AP_DUNG') x " +
                "WHERE " + SanPhamDangBan + " " +
                "  AND (@nhom IS NULL OR s.MANHOM = @nhom) " +
                "  AND (@loai IS NULL OR s.LOAISP = @loai) " +
                "  AND (@giaTu IS NULL OR ISNULL(x.GIA_CAO, s.DONGIAMACDINH) >= @giaTu) " +
                "  AND (@giaDen IS NULL OR ISNULL(x.GIA_THAP, s.DONGIAMACDINH) <= @giaDen) " +
                "  AND (@kw IS NULL " +
                "       OR s.TENSP COLLATE Vietnamese_CI_AI LIKE @kw ESCAPE '\\' " +
                "       OR (@timMa = 1 AND s.MASPNOIBO COLLATE Vietnamese_CI_AI LIKE @kw ESCAPE '\\')) " +
                "ORDER BY n.MAGIAIPHAPNOIBO, s.MASPNOIBO";

            return DataProvider.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@kw", SqlDbType.NVarChar, 220) { Value = (object)tuKhoa ?? DBNull.Value },
                new SqlParameter("@timMa", SqlDbType.Bit) { Value = timTheoMa },
                new SqlParameter("@nhom", SqlDbType.Int) { Value = (object)maNhom ?? DBNull.Value },
                new SqlParameter("@loai", SqlDbType.NVarChar, 30) { Value = (object)loai ?? DBNull.Value },
                new SqlParameter("@giaTu", SqlDbType.Decimal) { Value = (object)giaTu ?? DBNull.Value },
                new SqlParameter("@giaDen", SqlDbType.Decimal) { Value = (object)giaDen ?? DBNull.Value }
            });
        }

        /// <summary>Các gói giá đang áp dụng của mọi sản phẩm đang bán (giao diện lọc theo MASP khi chọn một sản phẩm).</summary>
        public static DataTable LayGoiGia()
        {
            return DataProvider.ExecuteQuery(
                "SELECT g.MAGOIGIA, g.MASP, g.TENGOI, g.SOHOCSINHTOIDA, g.SOGIAOVIENTOIDA, g.THOIHANTHANG, g.SOCREDIT, " +
                "       g.DONGIA, g.HANMUCGIAMGIA " +
                "FROM GOIGIA g " +
                "JOIN SANPHAM s ON s.MASP = g.MASP " +
                "JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "WHERE g.TRANGTHAI = 'AP_DUNG' AND " + SanPhamDangBan + " " +
                "ORDER BY g.MASP, g.DONGIA, g.TENGOI");
        }
    }
}
