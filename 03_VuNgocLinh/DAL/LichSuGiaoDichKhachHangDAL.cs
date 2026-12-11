using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmLichSuGiaoDich (Khách hàng, CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: HOPDONG, HOADON, THANHTOAN, DIEUCHINH_CONGNO.
    ///
    /// Khách hàng chỉ thấy giao dịch của hợp đồng thuộc CHÍNH đơn vị mình (HOPDONG.MAKH); mã đơn vị do BUS lấy từ
    /// tài khoản đăng nhập. Cùng phạm vi với frmTheoDoiHopDong: chỉ hợp đồng từ khi đã ký, hóa đơn đang hiệu lực,
    /// khoản thanh toán đã xác nhận hoặc chờ xác nhận. Không đưa ra: lý do điều chỉnh công nợ (DIEUCHINH_CONGNO.LYDO),
    /// lý do hủy, ghi chú nội bộ, đường dẫn tệp hóa đơn.
    /// </summary>
    public static class LichSuGiaoDichKhachHangDAL
    {
        /// <summary>Hợp đồng chỉ hiển thị cho khách từ khi đã ký (bảng HOPDONG đặt bí danh h).</summary>
        private const string DkHopDongHienThi =
            "h.TRANGTHAI NOT IN ('NHAP', 'CHO_DUYET', 'DA_DUYET', 'HUY') ";

        /// <summary>
        /// Toàn bộ giao dịch của đơn vị maKh (một lần, lọc theo loại và thời gian ở phía form):
        /// mới nhất trước; cùng ngày thì ghi nhận sau xếp trước.
        /// </summary>
        public static DataTable LayGiaoDich(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT g.LOAI, g.NGAY, g.NGAYTAO, g.MAHD, g.SOHOPDONG, g.SOHOADON, g.KYHIEU, g.SOTIEN, " +
                "       g.TRANGTHAI, g.PHUONGTHUC, g.MAGIAODICH, g.NOIDUNG " +
                "FROM ( " +

                // Hóa đơn đang hiệu lực
                "  SELECT 'HOA_DON' AS LOAI, d.NGAYLAP AS NGAY, d.NGAYTAO AS NGAYTAO, h.MAHD AS MAHD, " +
                "         h.SOHOPDONG AS SOHOPDONG, d.SOHOADON AS SOHOADON, d.KYHIEU AS KYHIEU, " +
                "         d.TONGGIATRI AS SOTIEN, d.TRANGTHAI AS TRANGTHAI, " +
                "         CAST(NULL AS varchar(30)) AS PHUONGTHUC, CAST(NULL AS varchar(50)) AS MAGIAODICH, " +
                "         CAST(NULL AS nvarchar(1000)) AS NOIDUNG " +
                "  FROM HOADON d " +
                "  JOIN HOPDONG h ON h.MAHD = d.MAHD " +
                "  WHERE h.MAKH = @kh AND " + DkHopDongHienThi + " AND d.TRANGTHAI = 'HIEU_LUC' " +

                "  UNION ALL " +

                // Thanh toán đã xác nhận hoặc chờ xác nhận (khoản đã hủy không đưa ra)
                "  SELECT 'THANH_TOAN', t.NGAYTHANHTOAN, t.NGAYTAO, h.MAHD, h.SOHOPDONG, " +
                "         hd.SOHOADON, hd.KYHIEU, t.SOTIEN, t.TRANGTHAI, t.PHUONGTHUC, t.MAGIAODICH, t.NOIDUNG " +
                "  FROM THANHTOAN t " +
                "  JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "  LEFT JOIN HOADON hd ON hd.MAHOADON = t.MAHOADON " +
                "  WHERE h.MAKH = @kh AND " + DkHopDongHienThi +
                "    AND t.TRANGTHAI IN ('DA_XAC_NHAN', 'CHO_XAC_NHAN') " +

                "  UNION ALL " +

                // Điều chỉnh giảm công nợ (chỉ số tiền, không kèm lý do nội bộ)
                "  SELECT 'DIEU_CHINH', CAST(c.NGAYTAO AS date), c.NGAYTAO, h.MAHD, h.SOHOPDONG, " +
                "         CAST(NULL AS varchar(20)), CAST(NULL AS varchar(20)), c.SOTIEN, CAST(NULL AS varchar(20)), " +
                "         CAST(NULL AS varchar(30)), CAST(NULL AS varchar(50)), CAST(NULL AS nvarchar(1000)) " +
                "  FROM DIEUCHINH_CONGNO c " +
                "  JOIN HOPDONG h ON h.MAHD = c.MAHD " +
                "  WHERE h.MAKH = @kh AND " + DkHopDongHienThi +

                ") g " +
                "ORDER BY g.NGAY DESC, g.NGAYTAO DESC, g.MAHD DESC",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }
    }
}
