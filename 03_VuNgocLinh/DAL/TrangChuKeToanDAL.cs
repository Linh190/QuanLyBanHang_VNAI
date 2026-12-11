using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmTrangChuKeToan (CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: DONHANG, BAOGIA, COHOI, KHACHHANG, HOPDONG, HOADON, THANHTOAN, DIEUCHINH_CONGNO,
    /// NGHIEMTHU, THAMSO_HETHONG.
    ///
    /// Số liệu tính trên toàn công ty (bộ phận kế toán dùng chung), không lọc theo tài khoản đăng nhập:
    ///   - Đơn hàng chờ lập hợp đồng : DONHANG.TRANGTHAI = DA_XAC_NHAN và chưa có MAHD.
    ///   - Hóa đơn cần ghi nhận      : hợp đồng đã ký trở đi, mọi đơn hàng đã nghiệm thu (HOAN_THANH),
    ///                                 tổng hóa đơn HIEU_LUC còn nhỏ hơn giá trị hợp đồng.
    ///   - Thanh toán chờ xác nhận   : THANHTOAN.TRANGTHAI = CHO_XAC_NHAN.
    ///   - Hợp đồng sắp hết hạn      : DANG_THUC_HIEN, NGAYHETHAN trong SO_NGAY_CANH_BAO_HOP_DONG ngày tới
    ///                                 (cùng điều kiện với view VW_HOPDONG_SAP_HET_HAN).
    ///   - Công nợ                   : cùng công thức view VW_CONGNO_HOPDONG
    ///                                 (giá trị hợp đồng − thanh toán DA_XAC_NHAN − điều chỉnh công nợ,
    ///                                  với hợp đồng không ở trạng thái NHAP, CHO_DUYET, DA_DUYET, HUY).
    /// </summary>
    public static class TrangChuKeToanDAL
    {
        /// <summary>Số ngày cảnh báo hợp đồng sắp hết hạn: tham số hệ thống, mặc định 30 nếu chưa có hoặc không phải số.</summary>
        private const string SoNgayCanhBaoSql =
            "ISNULL(TRY_CAST((SELECT TOP 1 GIATRI FROM THAMSO_HETHONG " +
            "WHERE TENTHAMSO = 'SO_NGAY_CANH_BAO_HOP_DONG') AS INT), 30)";

        /// <summary>Điều kiện "hóa đơn cần ghi nhận" cho bảng HOPDONG đặt bí danh h.</summary>
        private const string DkHoaDonCanGhi =
            "h.TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN', 'HET_HAN') " +
            "AND EXISTS (SELECT 1 FROM DONHANG d WHERE d.MAHD = h.MAHD) " +
            "AND NOT EXISTS (SELECT 1 FROM DONHANG d WHERE d.MAHD = h.MAHD AND d.TRANGTHAI <> 'HOAN_THANH') " +
            "AND ISNULL((SELECT SUM(x.TONGGIATRI) FROM HOADON x " +
            "            WHERE x.MAHD = h.MAHD AND x.TRANGTHAI = 'HIEU_LUC'), 0) < h.GIATRI ";

        /// <summary>Một dòng gồm các chỉ số tổng hợp cho 6 thẻ đầu trang.</summary>
        public static DataTable LayChiSo()
        {
            return DataProvider.ExecuteQuery(
                "SELECT " +
                "  (SELECT COUNT(*) FROM DONHANG WHERE TRANGTHAI = 'DA_XAC_NHAN' AND MAHD IS NULL) AS DH_CHO_HD, " +
                "  (SELECT ISNULL(SUM(TONGTIEN), 0) FROM DONHANG " +
                "     WHERE TRANGTHAI = 'DA_XAC_NHAN' AND MAHD IS NULL)                            AS DH_CHO_HD_GT, " +
                "  (SELECT COUNT(*) FROM HOPDONG h WHERE " + DkHoaDonCanGhi + ")                    AS HOADON_CAN_GHI, " +
                "  (SELECT COUNT(*) FROM THANHTOAN WHERE TRANGTHAI = 'CHO_XAC_NHAN')               AS TT_CHO, " +
                "  (SELECT ISNULL(SUM(SOTIEN), 0) FROM THANHTOAN WHERE TRANGTHAI = 'CHO_XAC_NHAN') AS TT_CHO_GT, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE TRANGTHAI = 'DANG_THUC_HIEN')               AS HD_DANG_TH, " +
                "  (SELECT ISNULL(SUM(GIATRI), 0) FROM HOPDONG WHERE TRANGTHAI = 'DANG_THUC_HIEN') AS HD_DANG_TH_GT, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE TRANGTHAI = 'DANG_THUC_HIEN' " +
                "     AND NGAYHETHAN IS NOT NULL AND NGAYHETHAN <= DATEADD(DAY, m.N, m.D))         AS HD_SAP_HET, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE TRANGTHAI = 'DANG_THUC_HIEN' " +
                "     AND NGAYHETHAN IS NOT NULL AND NGAYHETHAN < m.D)                             AS HD_QUA_HAN, " +
                "  m.N AS SO_NGAY_CB " +
                "FROM (SELECT CAST(SYSDATETIME() AS DATE) AS D, " + SoNgayCanhBaoSql + " AS N) m");
        }

        /// <summary>
        /// Tổng hợp công nợ: một dòng gồm GIA_TRI, DA_XUAT, DA_THU, DIEU_CHINH, SO_HD, SO_HD_CON_NO.
        /// </summary>
        public static DataTable LayCongNo()
        {
            return DataProvider.ExecuteQuery(
                "SELECT ISNULL(SUM(h.GIATRI), 0)         AS GIA_TRI, " +
                "       ISNULL(SUM(hd.X), 0)             AS DA_XUAT, " +
                "       ISNULL(SUM(tt.X), 0)             AS DA_THU, " +
                "       ISNULL(SUM(dc.X), 0)             AS DIEU_CHINH, " +
                "       COUNT(*)                         AS SO_HD, " +
                "       ISNULL(SUM(CASE WHEN h.GIATRI - ISNULL(tt.X, 0) - ISNULL(dc.X, 0) > 0 " +
                "                       THEN 1 ELSE 0 END), 0) AS SO_HD_CON_NO " +
                "FROM HOPDONG h " +
                "OUTER APPLY (SELECT SUM(TONGGIATRI) AS X FROM HOADON " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC') hd " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM THANHTOAN " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'DA_XAC_NHAN') tt " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM DIEUCHINH_CONGNO WHERE MAHD = h.MAHD) dc " +
                "WHERE h.TRANGTHAI NOT IN ('NHAP', 'CHO_DUYET', 'DA_DUYET', 'HUY')");
        }

        /// <summary>Tất cả hợp đồng gom theo trạng thái (số lượng và tổng giá trị).</summary>
        public static DataTable LayHopDongTheoTrangThai()
        {
            return DataProvider.ExecuteQuery(
                "SELECT TRANGTHAI, COUNT(*) AS SO_HD, ISNULL(SUM(GIATRI), 0) AS GIA_TRI " +
                "FROM HOPDONG GROUP BY TRANGTHAI");
        }

        /// <summary>
        /// Việc kế toán cần làm, việc gấp trước (UT = 1), rồi đến việc cần để ý (UT = 2); cùng mức thì hạn sớm nhất trước:
        ///   gấp   : đơn hàng chờ lập hợp đồng · hợp đồng bị quản lý từ chối (đã trả về NHAP kèm ý kiến)
        ///           · thanh toán chờ xác nhận
        ///   để ý  : hợp đồng nháp chưa gửi duyệt · hợp đồng đã duyệt chờ ghi nhận ký kết
        ///           · hóa đơn cần ghi nhận · hợp đồng sắp hết hạn
        /// Cột HAN: ngày đặt hàng, ngày quản lý duyệt / từ chối, ngày tạo (hợp đồng nháp), ngày thanh toán,
        /// ngày nghiệm thu gần nhất (hóa đơn cần ghi nhận), ngày hết hạn. SOTIEN chỉ có ở đơn hàng và thanh toán.
        /// </summary>
        public static DataTable LayViecCanLam(int soNgayCanhBao, int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) LOAI, MOTA, DOITUONG, HAN, SOTIEN, UT FROM ( " +

                "  SELECT N'Đơn hàng chờ lập hợp đồng' AS LOAI, d.SODH AS MOTA, kh.TENDONVI AS DOITUONG, " +
                "         CAST(d.NGAYDATHANG AS DATETIME2(0)) AS HAN, d.TONGTIEN AS SOTIEN, 1 AS UT " +
                "  FROM DONHANG d " +
                "  JOIN BAOGIA b ON b.MABG = d.MABG " +
                "  JOIN COHOI c ON c.MACH = b.MACH " +
                "  JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "  WHERE d.TRANGTHAI = 'DA_XAC_NHAN' AND d.MAHD IS NULL " +

                "  UNION ALL " +
                "  SELECT N'Hợp đồng bị từ chối', h.SOHOPDONG, kh.TENDONVI, " +
                "         CAST(ISNULL(h.NGAYDUYET, h.NGAYTAO) AS DATETIME2(0)), NULL, 1 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE h.TRANGTHAI = 'NHAP' AND h.MANV_DUYET IS NOT NULL " +

                "  UNION ALL " +
                "  SELECT N'Thanh toán chờ xác nhận', h.SOHOPDONG, kh.TENDONVI, " +
                "         CAST(t.NGAYTHANHTOAN AS DATETIME2(0)), t.SOTIEN, 1 " +
                "  FROM THANHTOAN t " +
                "  JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE t.TRANGTHAI = 'CHO_XAC_NHAN' " +

                "  UNION ALL " +
                "  SELECT N'Hợp đồng nháp', h.SOHOPDONG, kh.TENDONVI, CAST(h.NGAYTAO AS DATETIME2(0)), NULL, 2 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE h.TRANGTHAI = 'NHAP' AND h.MANV_DUYET IS NULL " +

                "  UNION ALL " +
                "  SELECT N'Hợp đồng chờ ghi nhận ký', h.SOHOPDONG, kh.TENDONVI, " +
                "         CAST(ISNULL(h.NGAYDUYET, h.NGAYTAO) AS DATETIME2(0)), NULL, 2 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE h.TRANGTHAI = 'DA_DUYET' " +

                "  UNION ALL " +
                "  SELECT N'Hóa đơn cần ghi nhận', h.SOHOPDONG, kh.TENDONVI, " +
                "         CAST(ISNULL((SELECT MAX(n.NGAYNGHIEMTHU) FROM NGHIEMTHU n " +
                "                      JOIN DONHANG dn ON dn.MADH = n.MADH " +
                "                      WHERE dn.MAHD = h.MAHD AND n.KETQUA = 'DAT'), h.NGAYHIEULUC) AS DATETIME2(0)), " +
                "         NULL, 2 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE " + DkHoaDonCanGhi +

                "  UNION ALL " +
                "  SELECT N'Hợp đồng sắp hết hạn', h.SOHOPDONG, kh.TENDONVI, CAST(h.NGAYHETHAN AS DATETIME2(0)), NULL, 2 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE h.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                "    AND h.NGAYHETHAN <= DATEADD(DAY, @songay, CAST(SYSDATETIME() AS DATE)) " +
                ") t ORDER BY UT, HAN",
                new SqlParameter("@n", SqlDbType.Int) { Value = soDong },
                new SqlParameter("@songay", SqlDbType.Int) { Value = soNgayCanhBao });
        }

        /// <summary>
        /// Hợp đồng đang thực hiện sắp hết hạn trong <paramref name="soNgayCanhBao"/> ngày tới (hạn sớm nhất trước,
        /// gồm cả hợp đồng đã quá hạn). CON_LAI là số ngày còn lại, âm nếu đã quá hạn.
        /// </summary>
        public static DataTable LayHopDongSapHetHan(int soNgayCanhBao, int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) h.SOHOPDONG, kh.TENDONVI AS DOITUONG, h.NGAYHETHAN, " +
                "       DATEDIFF(DAY, CAST(SYSDATETIME() AS DATE), h.NGAYHETHAN) AS CON_LAI, h.GIATRI " +
                "FROM HOPDONG h " +
                "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "WHERE h.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                "  AND h.NGAYHETHAN <= DATEADD(DAY, @songay, CAST(SYSDATETIME() AS DATE)) " +
                "ORDER BY h.NGAYHETHAN, h.MAHD",
                new SqlParameter("@n", SqlDbType.Int) { Value = soDong },
                new SqlParameter("@songay", SqlDbType.Int) { Value = soNgayCanhBao });
        }
    }
}
