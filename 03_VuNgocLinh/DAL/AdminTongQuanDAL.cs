using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmAdminTongQuan (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: TAIKHOAN, VAITRO, NHANVIEN, KHACHHANG, NHATKY.
    /// </summary>
    public static class AdminTongQuanDAL
    {
        /// <summary>Một dòng gồm các chỉ số tổng hợp.</summary>
        public static DataTable LayChiSo()
        {
            return DataProvider.ExecuteQuery(
                "SELECT " +
                "  (SELECT COUNT(*) FROM TAIKHOAN)                                            AS TONG_TK, " +
                "  (SELECT COUNT(*) FROM TAIKHOAN WHERE TRANGTHAI = 'HOAT_DONG')              AS TK_HOAT_DONG, " +
                "  (SELECT COUNT(*) FROM TAIKHOAN WHERE TRANGTHAI = 'KHOA')                   AS TK_KHOA, " +
                "  (SELECT COUNT(*) FROM TAIKHOAN WHERE TRANGTHAI = 'NGUNG')                  AS TK_NGUNG, " +
                "  (SELECT COUNT(*) FROM NHANVIEN WHERE TRANGTHAILAMVIEC = 'DANG_LAM')        AS NV_DANG_LAM, " +
                "  (SELECT COUNT(*) FROM NHATKY " +
                "    WHERE HANHDONG = 'DANG_NHAP_THAT_BAI' " +
                "      AND THOIGIAN >= DATEADD(HOUR, -24, SYSDATETIME()))                     AS DN_SAI_24H");
        }

        /// <summary>Số tài khoản (và số bị khóa) theo từng vai trò; vai trò chưa có tài khoản vẫn hiện với 0.</summary>
        public static DataTable LayTaiKhoanTheoVaiTro()
        {
            return DataProvider.ExecuteQuery(
                "SELECT vt.TENVAITRO, vt.KYHIEUVAITRO, " +
                "       COUNT(tk.MATK) AS SO_TK, " +
                "       SUM(CASE WHEN tk.TRANGTHAI = 'KHOA' THEN 1 ELSE 0 END) AS SO_KHOA " +
                "FROM VAITRO vt " +
                "LEFT JOIN TAIKHOAN tk ON tk.MAVAITRO = vt.MAVAITRO " +
                "GROUP BY vt.MAVAITRO, vt.TENVAITRO, vt.KYHIEUVAITRO " +
                "ORDER BY vt.MAVAITRO");
        }

        /// <summary>Các tài khoản đang ở trạng thái KHOA (sai mật khẩu quá số lần cho phép hoặc bị khóa thủ công).</summary>
        public static DataTable LayTaiKhoanBiKhoa()
        {
            return DataProvider.ExecuteQuery(
                "SELECT tk.TENDANGNHAP, vt.TENVAITRO, " +
                "       COALESCE(nv.HOTEN, kh.TENDONVI) AS CHU_TK, " +
                "       tk.SOLANSAILIENTIEP, tk.LANDANGNHAPCUOI " +
                "FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = tk.MANV " +
                "LEFT JOIN KHACHHANG kh ON kh.MAKH = tk.MAKH " +
                "WHERE tk.TRANGTHAI = 'KHOA' " +
                "ORDER BY tk.LANDANGNHAPCUOI DESC, tk.TENDANGNHAP");
        }

        /// <summary>N dòng nhật ký mới nhất. MATK có thể NULL (đăng nhập thất bại, không xác định được tài khoản).</summary>
        public static DataTable LayNhatKyGanDay(int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) nk.THOIGIAN, tk.TENDANGNHAP, nk.HANHDONG, nk.DOITUONGTACDONG, nk.GHICHU " +
                "FROM NHATKY nk " +
                "LEFT JOIN TAIKHOAN tk ON tk.MATK = nk.MATK " +
                "ORDER BY nk.THOIGIAN DESC, nk.MANK DESC",
                new SqlParameter("@n", soDong));
        }
    }
}
