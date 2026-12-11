using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmTrangChuKhachHang (CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: KHACHHANG, TAIKHOAN, COHOI, BAOGIA, DONHANG, NGHIEMTHU, HOPDONG, HOADON, THANHTOAN,
    /// DIEUCHINH_CONGNO, THAMSO_HETHONG.
    ///
    /// Mọi truy vấn đều lọc theo một đơn vị khách hàng (KHACHHANG.MAKH), lấy từ tài khoản đăng nhập:
    ///   - Báo giá và đơn hàng của đơn vị: BAOGIA → COHOI.MAKH (đơn hàng đi qua BAOGIA.MABG).
    ///   - Hợp đồng, hóa đơn, thanh toán, công nợ: HOPDONG.MAKH.
    ///
    /// Khách hàng chỉ thấy phần ngoài của giao dịch:
    ///   - Báo giá chờ phản hồi : TRANGTHAI = DA_GUI, chưa có LOAIPHANHOI, còn hạn.
    ///   - Hợp đồng             : từ đã ký trở đi; không đưa hợp đồng NHAP, CHO_DUYET, DA_DUYET, HUY (việc nội bộ).
    ///   - Hợp đồng sắp hết hạn : DANG_THUC_HIEN, NGAYHETHAN trong SO_NGAY_CANH_BAO_HOP_DONG ngày tới
    ///                            (cùng điều kiện với trang chủ Kế toán).
    ///   - Công nợ              : cùng công thức view VW_CONGNO_HOPDONG
    ///                            (giá trị hợp đồng − thanh toán DA_XAC_NHAN − điều chỉnh công nợ).
    /// </summary>
    public static class TrangChuKhachHangDAL
    {
        /// <summary>Số ngày cảnh báo hợp đồng sắp hết hạn: tham số hệ thống, mặc định 30 nếu chưa có hoặc không phải số.</summary>
        private const string SoNgayCanhBaoSql =
            "ISNULL(TRY_CAST((SELECT TOP 1 GIATRI FROM THAMSO_HETHONG " +
            "WHERE TENTHAMSO = 'SO_NGAY_CANH_BAO_HOP_DONG') AS INT), 30)";

        /// <summary>Điều kiện "báo giá chờ phản hồi" cho bảng BAOGIA đặt bí danh b.</summary>
        private const string DkBaoGiaChoPhanHoi =
            "b.TRANGTHAI = 'DA_GUI' AND b.LOAIPHANHOI IS NULL " +
            "AND b.NGAYHETHAN >= CAST(SYSDATETIME() AS DATE) ";

        /// <summary>Hợp đồng được theo dõi thanh toán (bảng HOPDONG đặt bí danh h): như view VW_CONGNO_HOPDONG.</summary>
        private const string DkHopDongTheoDoi =
            "h.TRANGTHAI NOT IN ('NHAP', 'CHO_DUYET', 'DA_DUYET', 'HUY') ";

        /// <summary>
        /// Mã đơn vị khách hàng của tài khoản (TAIKHOAN.MAKH): tìm theo mã tài khoản hoặc tên đăng nhập.
        /// Trả về null nếu tài khoản không gắn với đơn vị nào (vd. tài khoản nhân viên).
        /// </summary>
        public static int? TimMaKhachHang(int? maTaiKhoan, string tenDangNhap)
        {
            bool coTen = !string.IsNullOrWhiteSpace(tenDangNhap);
            if (!maTaiKhoan.HasValue && !coTen) return null;

            object v = DataProvider.ExecuteScalar(
                "SELECT TOP 1 MAKH FROM TAIKHOAN " +
                "WHERE MAKH IS NOT NULL " +
                "  AND ((@matk IS NOT NULL AND MATK = @matk) OR (@u IS NOT NULL AND TENDANGNHAP = @u)) " +
                "ORDER BY CASE WHEN @matk IS NOT NULL AND MATK = @matk THEN 0 ELSE 1 END",
                new SqlParameter("@matk", SqlDbType.Int)
                {
                    Value = maTaiKhoan.HasValue ? (object)maTaiKhoan.Value : DBNull.Value
                },
                new SqlParameter("@u", SqlDbType.VarChar, 50)
                {
                    Value = coTen ? (object)tenDangNhap.Trim() : DBNull.Value
                });

            if (v == null || v == DBNull.Value) return null;
            return Convert.ToInt32(v);
        }

        /// <summary>Tên đơn vị (KHACHHANG.TENDONVI); null nếu không có đơn vị.</summary>
        public static string LayTenDonVi(int maKh)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT TENDONVI FROM KHACHHANG WHERE MAKH = @kh",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
            return v == null || v == DBNull.Value ? null : Convert.ToString(v);
        }

        /// <summary>Một dòng gồm các chỉ số tổng hợp cho 6 thẻ đầu trang (trừ công nợ, xem LayCongNo).</summary>
        public static DataTable LayChiSo(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT " +
                "  (SELECT COUNT(*) FROM BAOGIA b JOIN COHOI c ON c.MACH = b.MACH " +
                "     WHERE c.MAKH = @kh AND " + DkBaoGiaChoPhanHoi + ")                           AS BG_CHO, " +
                "  (SELECT MIN(b.NGAYHETHAN) FROM BAOGIA b JOIN COHOI c ON c.MACH = b.MACH " +
                "     WHERE c.MAKH = @kh AND " + DkBaoGiaChoPhanHoi + ")                           AS BG_CHO_HAN, " +
                "  (SELECT COUNT(*) FROM DONHANG d JOIN BAOGIA b ON b.MABG = d.MABG " +
                "     JOIN COHOI c ON c.MACH = b.MACH " +
                "     WHERE c.MAKH = @kh AND d.TRANGTHAI IN ('MOI', 'DA_XAC_NHAN', 'DANG_TRIEN_KHAI')) AS DH_DANG, " +
                "  (SELECT ISNULL(SUM(d.TONGTIEN), 0) FROM DONHANG d JOIN BAOGIA b ON b.MABG = d.MABG " +
                "     JOIN COHOI c ON c.MACH = b.MACH " +
                "     WHERE c.MAKH = @kh AND d.TRANGTHAI IN ('MOI', 'DA_XAC_NHAN', 'DANG_TRIEN_KHAI')) AS DH_DANG_GT, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE MAKH = @kh " +
                "     AND TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN'))                                AS HD_HIEU_LUC, " +
                "  (SELECT ISNULL(SUM(GIATRI), 0) FROM HOPDONG WHERE MAKH = @kh " +
                "     AND TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN'))                                AS HD_HIEU_LUC_GT, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE MAKH = @kh AND TRANGTHAI = 'DANG_THUC_HIEN' " +
                "     AND NGAYHETHAN IS NOT NULL AND NGAYHETHAN <= DATEADD(DAY, m.N, m.D))         AS HD_SAP_HET, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE MAKH = @kh AND TRANGTHAI = 'DANG_THUC_HIEN' " +
                "     AND NGAYHETHAN IS NOT NULL AND NGAYHETHAN < m.D)                             AS HD_QUA_HAN, " +
                "  (SELECT COUNT(*) FROM THANHTOAN t JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "     WHERE h.MAKH = @kh AND " + DkHopDongTheoDoi +
                "       AND t.TRANGTHAI = 'DA_XAC_NHAN')                                           AS TT_DA_XN, " +
                "  m.N AS SO_NGAY_CB " +
                "FROM (SELECT CAST(SYSDATETIME() AS DATE) AS D, " + SoNgayCanhBaoSql + " AS N) m",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>
        /// Tổng hợp thanh toán và công nợ của đơn vị: một dòng gồm GIA_TRI, DA_XUAT, DA_THU, CHO_XN, DIEU_CHINH,
        /// SO_HD, SO_HD_CON_NO.
        /// </summary>
        public static DataTable LayCongNo(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT ISNULL(SUM(h.GIATRI), 0)         AS GIA_TRI, " +
                "       ISNULL(SUM(hd.X), 0)             AS DA_XUAT, " +
                "       ISNULL(SUM(tt.X), 0)             AS DA_THU, " +
                "       ISNULL(SUM(ck.X), 0)             AS CHO_XN, " +
                "       ISNULL(SUM(dc.X), 0)             AS DIEU_CHINH, " +
                "       COUNT(*)                         AS SO_HD, " +
                "       ISNULL(SUM(CASE WHEN h.GIATRI - ISNULL(tt.X, 0) - ISNULL(dc.X, 0) > 0 " +
                "                       THEN 1 ELSE 0 END), 0) AS SO_HD_CON_NO " +
                "FROM HOPDONG h " +
                "OUTER APPLY (SELECT SUM(TONGGIATRI) AS X FROM HOADON " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC') hd " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM THANHTOAN " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'DA_XAC_NHAN') tt " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM THANHTOAN " +
                "             WHERE MAHD = h.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN') ck " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM DIEUCHINH_CONGNO WHERE MAHD = h.MAHD) dc " +
                "WHERE h.MAKH = @kh AND " + DkHopDongTheoDoi,
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>Hợp đồng đã ký trở đi của đơn vị gom theo trạng thái (số lượng và tổng giá trị).</summary>
        public static DataTable LayHopDongTheoTrangThai(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT TRANGTHAI, COUNT(*) AS SO_HD, ISNULL(SUM(GIATRI), 0) AS GIA_TRI " +
                "FROM HOPDONG " +
                "WHERE MAKH = @kh AND TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN', 'HET_HAN', 'THANH_LY') " +
                "GROUP BY TRANGTHAI",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>
        /// Việc đơn vị cần xử lý, việc gấp trước (UT = 1), rồi đến việc cần để ý (UT = 2); cùng mức thì hạn sớm nhất trước:
        ///   gấp  : báo giá chờ phản hồi (HAN = hạn của báo giá)
        ///          · hóa đơn đã xuất nhưng chưa thanh toán đủ (HAN = ngày hóa đơn gần nhất, SOTIEN = còn phải thanh toán)
        ///   để ý : hợp đồng sắp hết hạn (HAN = ngày hết hạn; gồm cả hợp đồng đã quá hạn)
        /// SOTIEN chỉ có ở báo giá (tổng thanh toán) và hóa đơn chờ thanh toán.
        /// </summary>
        public static DataTable LayViecCanXuLy(int maKh, int soNgayCanhBao, int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) LOAI, MOTA, HAN, SOTIEN, UT FROM ( " +

                "  SELECT N'Báo giá chờ phản hồi' AS LOAI, b.SOBG AS MOTA, " +
                "         CAST(b.NGAYHETHAN AS DATETIME2(0)) AS HAN, b.TONGTHANHTOAN AS SOTIEN, 1 AS UT " +
                "  FROM BAOGIA b " +
                "  JOIN COHOI c ON c.MACH = b.MACH " +
                "  WHERE c.MAKH = @kh AND " + DkBaoGiaChoPhanHoi +

                "  UNION ALL " +
                "  SELECT N'Hóa đơn chờ thanh toán', h.SOHOPDONG, " +
                "         CAST(hd.NGAY AS DATETIME2(0)), " +
                "         hd.X - ISNULL(tt.X, 0) - ISNULL(dc.X, 0), 1 " +
                "  FROM HOPDONG h " +
                "  OUTER APPLY (SELECT SUM(TONGGIATRI) AS X, MAX(NGAYLAP) AS NGAY FROM HOADON " +
                "               WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC') hd " +
                "  OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM THANHTOAN " +
                "               WHERE MAHD = h.MAHD AND TRANGTHAI = 'DA_XAC_NHAN') tt " +
                "  OUTER APPLY (SELECT SUM(SOTIEN) AS X FROM DIEUCHINH_CONGNO WHERE MAHD = h.MAHD) dc " +
                "  WHERE h.MAKH = @kh AND " + DkHopDongTheoDoi +
                "    AND ISNULL(hd.X, 0) - ISNULL(tt.X, 0) - ISNULL(dc.X, 0) > 0 " +

                "  UNION ALL " +
                "  SELECT N'Hợp đồng sắp hết hạn', h.SOHOPDONG, CAST(h.NGAYHETHAN AS DATETIME2(0)), NULL, 2 " +
                "  FROM HOPDONG h " +
                "  WHERE h.MAKH = @kh AND h.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                "    AND h.NGAYHETHAN <= DATEADD(DAY, @songay, CAST(SYSDATETIME() AS DATE)) " +
                ") t ORDER BY UT, HAN",
                new SqlParameter("@n", SqlDbType.Int) { Value = soDong },
                new SqlParameter("@songay", SqlDbType.Int) { Value = soNgayCanhBao },
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>
        /// Đơn hàng của đơn vị (trừ đơn đã hủy): đơn chưa hoàn thành trước, rồi theo ngày đặt mới nhất.
        /// NGHIEMTHU là KETQUA của biên bản nghiệm thu gần nhất (DAT | CHUA_CHAP_NHAN), NULL nếu chưa có biên bản.
        /// </summary>
        public static DataTable LayDonHang(int maKh, int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI, " +
                "       (SELECT TOP 1 n.KETQUA FROM NGHIEMTHU n WHERE n.MADH = d.MADH " +
                "        ORDER BY n.MANT DESC) AS NGHIEMTHU " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI c ON c.MACH = b.MACH " +
                "WHERE c.MAKH = @kh AND d.TRANGTHAI <> 'HUY' " +
                "ORDER BY CASE WHEN d.TRANGTHAI = 'HOAN_THANH' THEN 1 ELSE 0 END, d.NGAYDATHANG DESC, d.MADH DESC",
                new SqlParameter("@n", SqlDbType.Int) { Value = soDong },
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }
    }
}
