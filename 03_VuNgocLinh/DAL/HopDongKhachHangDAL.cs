using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmTheoDoiHopDong (Khách hàng, CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: HOPDONG, HOADON, THANHTOAN, DIEUCHINH_CONGNO, NHANVIEN, THAMSO_HETHONG.
    ///
    /// Khách hàng chỉ thấy hợp đồng của CHÍNH đơn vị mình (HOPDONG.MAKH); mã đơn vị do BUS lấy từ tài khoản đăng nhập.
    /// Không đưa ra: ghi chú nội bộ (HOPDONG.GHICHU), ý kiến duyệt, lý do hủy, đường dẫn tệp hợp đồng / biên bản
    /// thanh lý, hợp đồng còn là việc nội bộ (NHAP, CHO_DUYET, DA_DUYET, HUY), hóa đơn đã bị thay thế và
    /// khoản thanh toán đã hủy.
    /// Công nợ tính cùng công thức view VW_CONGNO_HOPDONG:
    ///   giá trị hợp đồng − thanh toán DA_XAC_NHAN − điều chỉnh công nợ.
    /// </summary>
    public static class HopDongKhachHangDAL
    {
        /// <summary>Hợp đồng chỉ hiển thị cho khách từ khi đã ký (bảng HOPDONG đặt bí danh h).</summary>
        private const string DkHopDongHienThi =
            "h.TRANGTHAI NOT IN ('NHAP', 'CHO_DUYET', 'DA_DUYET', 'HUY') ";

        /// <summary>
        /// Số ngày cảnh báo hợp đồng sắp hết hạn: tham số hệ thống SO_NGAY_CANH_BAO_HOP_DONG;
        /// dùng giá trị mặc định nếu chưa có, không phải số hoặc âm.
        /// </summary>
        public static int LaySoNgayCanhBao(int macDinh)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT TOP 1 TRY_CAST(GIATRI AS INT) FROM THAMSO_HETHONG " +
                "WHERE TENTHAMSO = 'SO_NGAY_CANH_BAO_HOP_DONG'");
            if (v == null || v == DBNull.Value) return macDinh;

            int n = Convert.ToInt32(v);
            return n < 0 ? macDinh : n;
        }

        /// <summary>
        /// Hợp đồng của đơn vị maKh kèm số liệu thanh toán: hợp đồng đang thực hiện trước, rồi theo ngày hiệu lực mới nhất.
        /// Gồm cả hợp đồng đã hết hạn và đã thanh lý để khách tra cứu lại.
        /// </summary>
        public static DataTable LayHopDong(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT h.MAHD, h.SOHOPDONG, h.TENHOPDONG, h.LOAIHOPDONG, g.SOHOPDONG AS SOHOPDONG_GOC, " +
                "       h.GIATRI, h.NGAYKY, h.NGAYHIEULUC, h.NGAYHETHAN, h.NGAYTHANHLY, " +
                "       h.DIEUKHOANTHANHTOAN, h.TRANGTHAI, " +
                "       nv.HOTEN AS TEN_NV, nv.SDT AS SDT_NV, nv.EMAILCONGVIEC AS EMAIL_NV, " +
                "       ISNULL(hd.X, 0) AS DA_XUAT, ISNULL(tt.X, 0) AS DA_THU, " +
                "       ISNULL(ck.X, 0) AS CHO_XN, ISNULL(dc.X, 0) AS DIEU_CHINH " +
                "FROM HOPDONG h " +
                "LEFT JOIN HOPDONG g ON g.MAHD = h.MAHD_GOC " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = h.MANV " +
                "OUTER APPLY (SELECT SUM(TONGGIATRI) AS X FROM HOADON " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC') hd " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM THANHTOAN " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'DA_XAC_NHAN') tt " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM THANHTOAN " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN') ck " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM DIEUCHINH_CONGNO WHERE MAHD = h.MAHD) dc " +
                "WHERE h.MAKH = @kh AND " + DkHopDongHienThi +
                "ORDER BY CASE WHEN h.TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN') THEN 0 ELSE 1 END, " +
                "         h.NGAYHIEULUC DESC, h.MAHD DESC",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>Hóa đơn đang hiệu lực của mọi hợp đồng của đơn vị (một lần cho cả danh sách), cũ trước mới sau.</summary>
        public static DataTable LayHoaDon(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MAHD, d.MAHOADON, d.SOHOADON, d.KYHIEU, d.NGAYLAP, " +
                "       d.GIATRITRUOCTHUE, d.TIENTHUE, d.TONGGIATRI " +
                "FROM HOADON d " +
                "JOIN HOPDONG h ON h.MAHD = d.MAHD " +
                "WHERE h.MAKH = @kh AND " + DkHopDongHienThi + " AND d.TRANGTHAI = 'HIEU_LUC' " +
                "ORDER BY d.MAHD, d.NGAYLAP, d.MAHOADON",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>
        /// Các khoản thanh toán đã xác nhận hoặc đang chờ xác nhận của mọi hợp đồng của đơn vị, cũ trước mới sau.
        /// Khoản đã hủy không đưa ra (kèm lý do hủy nội bộ).
        /// </summary>
        public static DataTable LayThanhToan(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT t.MAHD, t.MATT, t.NGAYTHANHTOAN, t.SOTIEN, t.PHUONGTHUC, t.MAGIAODICH, " +
                "       t.NOIDUNG, t.TRANGTHAI, d.SOHOADON " +
                "FROM THANHTOAN t " +
                "JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "LEFT JOIN HOADON d ON d.MAHOADON = t.MAHOADON " +
                "WHERE h.MAKH = @kh AND " + DkHopDongHienThi +
                "  AND t.TRANGTHAI IN ('DA_XAC_NHAN', 'CHO_XAC_NHAN') " +
                "ORDER BY t.MAHD, t.NGAYTHANHTOAN, t.MATT",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }
    }
}
