using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmTrangChuNhanVienKinhDoanh (CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: HOATDONG, COHOI, BAOGIA, DONHANG, LEAD, KHACHHANG, CHITIEU_KINHDOANH.
    ///
    /// Mọi truy vấn lọc theo nhân viên đang đăng nhập (@nv = NHANVIEN.MANV):
    ///   - Lịch hẹn  : HOATDONG.MANV, trạng thái LEN_LICH.
    ///   - Cơ hội    : COHOI.MANV_PHUTRACH, trạng thái DANG_MO.
    ///   - Báo giá   : BAOGIA.MANV (nhân viên lập báo giá).
    ///   - Lead      : LEAD.MANV (nhân viên được phân công).
    ///   - Doanh số  : tổng DONHANG.TONGTIEN (không tính đơn HUY) do nhân viên lập trong kỳ chỉ tiêu,
    ///                 so với CHITIEU_KINHDOANH.CHITIEUDOANHTHU của chính nhân viên đó (cùng cách tính với trang Tổng quan của quản lý).
    /// </summary>
    public static class TrangChuNhanVienKinhDoanhDAL
    {
        /// <summary>Số ngày báo giá đã gửi còn hạn mà trang nhắc "sắp hết hạn".</summary>
        private const int SoNgayBaoGiaSapHetHan = 7;

        private static SqlParameter Nv(int maNv)
        {
            return new SqlParameter("@nv", SqlDbType.Int) { Value = maNv };
        }

        /// <summary>Một dòng gồm các chỉ số tổng hợp của nhân viên.</summary>
        public static DataTable LayChiSo(int maNv)
        {
            return DataProvider.ExecuteQuery(
                "SELECT " +
                "  (SELECT COUNT(*) FROM HOATDONG WHERE MANV = @nv AND TRANGTHAI = 'LEN_LICH' " +
                "     AND CAST(THOIGIANDUKIEN AS DATE) = m.D)                                      AS LH_HOM_NAY, " +
                "  (SELECT COUNT(*) FROM HOATDONG WHERE MANV = @nv AND TRANGTHAI = 'LEN_LICH' " +
                "     AND CAST(THOIGIANDUKIEN AS DATE) < m.D)                                      AS LH_QUA_HAN, " +
                "  (SELECT COUNT(*) FROM COHOI WHERE MANV_PHUTRACH = @nv AND TRANGTHAI = 'DANG_MO') AS CH_DANG_MO, " +
                "  (SELECT ISNULL(SUM(GIATRIDUKIEN), 0) FROM COHOI " +
                "     WHERE MANV_PHUTRACH = @nv AND TRANGTHAI = 'DANG_MO')                         AS CH_GIA_TRI, " +
                "  (SELECT COUNT(*) FROM BAOGIA WHERE MANV = @nv AND TRANGTHAI = 'DA_DUYET')        AS BG_CHO_GUI, " +
                "  (SELECT COUNT(*) FROM BAOGIA b WHERE b.MANV = @nv AND b.TRANGTHAI = 'CHAP_NHAN' " +
                "     AND NOT EXISTS (SELECT 1 FROM DONHANG d WHERE d.MABG = b.MABG))              AS BG_CHO_TAO_DON, " +
                "  (SELECT COUNT(*) FROM LEAD WHERE MANV = @nv " +
                "     AND TRANGTHAI IN ('MOI_TIEP_NHAN', 'DANG_TU_VAN', 'TIEM_NANG'))              AS LEAD_DANG_XU_LY, " +
                "  (SELECT COUNT(*) FROM LEAD WHERE MANV = @nv AND TRANGTHAI = 'MOI_TIEP_NHAN')     AS LEAD_MOI " +
                "FROM (SELECT CAST(SYSDATETIME() AS DATE) AS D) m",
                Nv(maNv));
        }

        /// <summary>Chỉ tiêu của nhân viên trong kỳ chứa hôm nay, kèm doanh số thực hiện (kỳ bắt đầu sớm nhất trước).</summary>
        public static DataTable LayChiTieu(int maNv)
        {
            return DataProvider.ExecuteQuery(
                "SELECT ct.TUNGAY, ct.DENNGAY, ct.CHITIEUDOANHTHU AS CHI_TIEU, x.THUC_HIEN " +
                "FROM CHITIEU_KINHDOANH ct " +
                "CROSS APPLY (SELECT ISNULL(SUM(dh.TONGTIEN), 0) AS THUC_HIEN FROM DONHANG dh " +
                "             WHERE dh.MANV = ct.MANV AND dh.TRANGTHAI <> 'HUY' " +
                "               AND dh.NGAYDATHANG >= ct.TUNGAY AND dh.NGAYDATHANG <= ct.DENNGAY) x " +
                "WHERE ct.MANV = @nv AND CAST(SYSDATETIME() AS DATE) BETWEEN ct.TUNGAY AND ct.DENNGAY " +
                "ORDER BY ct.TUNGAY",
                Nv(maNv));
        }

        /// <summary>Cơ hội đang mở của nhân viên gom theo giai đoạn (số lượng và tổng giá trị dự kiến).</summary>
        public static DataTable LayCoHoiTheoGiaiDoan(int maNv)
        {
            return DataProvider.ExecuteQuery(
                "SELECT ISNULL(NULLIF(LTRIM(RTRIM(GIAIDOAN)), N''), N'(Chưa xác định)') AS GIAIDOAN, " +
                "       COUNT(*) AS SO_CH, ISNULL(SUM(GIATRIDUKIEN), 0) AS GIA_TRI " +
                "FROM COHOI WHERE MANV_PHUTRACH = @nv AND TRANGTHAI = 'DANG_MO' " +
                "GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(GIAIDOAN)), N''), N'(Chưa xác định)') " +
                "ORDER BY COUNT(*) DESC, GIAIDOAN",
                Nv(maNv));
        }

        /// <summary>
        /// Việc nhân viên cần làm, việc gấp trước (UT = 1), rồi đến việc cần để ý (UT = 2); cùng mức thì hạn sớm nhất trước:
        ///   gấp   : lịch hẹn quá hạn chưa cập nhật · báo giá đã duyệt chờ gửi khách · báo giá được chấp nhận chờ tạo đơn
        ///   để ý  : báo giá đã gửi sắp hết hạn · cơ hội quá ngày dự kiến chốt
        /// Cột HAN: thời gian diễn ra (lịch hẹn), ngày duyệt / ngày khách phản hồi (báo giá chờ xử lý), ngày hết hạn, ngày dự kiến chốt.
        /// </summary>
        public static DataTable LayViecCanLam(int maNv, int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) LOAI, MOTA, DOITUONG, HAN FROM ( " +

                "  SELECT N'Lịch hẹn quá hạn' AS LOAI, a.TIEUDE AS MOTA, ISNULL(kh.TENDONVI, ld.TENDONVI) AS DOITUONG, " +
                "         CAST(a.THOIGIANDUKIEN AS DATETIME2(0)) AS HAN, 1 AS UT " +
                "  FROM HOATDONG a " +
                "  LEFT JOIN KHACHHANG kh ON kh.MAKH = a.MAKH " +
                "  LEFT JOIN LEAD ld ON ld.MALEAD = a.MALEAD " +
                "  WHERE a.MANV = @nv AND a.TRANGTHAI = 'LEN_LICH' " +
                "    AND CAST(a.THOIGIANDUKIEN AS DATE) < CAST(SYSDATETIME() AS DATE) " +

                "  UNION ALL " +
                "  SELECT N'Báo giá chờ gửi khách', b.SOBG, kh.TENDONVI, " +
                "         CAST(ISNULL(b.NGAYDUYET, b.NGAYTAO) AS DATETIME2(0)), 1 " +
                "  FROM BAOGIA b " +
                "  JOIN COHOI c ON c.MACH = b.MACH " +
                "  JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "  WHERE b.MANV = @nv AND b.TRANGTHAI = 'DA_DUYET' " +

                "  UNION ALL " +
                "  SELECT N'Báo giá chờ tạo đơn', b.SOBG, kh.TENDONVI, " +
                "         CAST(ISNULL(b.THOIGIANPHANHOI, b.NGAYTAO) AS DATETIME2(0)), 1 " +
                "  FROM BAOGIA b " +
                "  JOIN COHOI c ON c.MACH = b.MACH " +
                "  JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "  WHERE b.MANV = @nv AND b.TRANGTHAI = 'CHAP_NHAN' " +
                "    AND NOT EXISTS (SELECT 1 FROM DONHANG d WHERE d.MABG = b.MABG) " +

                "  UNION ALL " +
                "  SELECT N'Báo giá sắp hết hạn', b.SOBG, kh.TENDONVI, CAST(b.NGAYHETHAN AS DATETIME2(0)), 2 " +
                "  FROM BAOGIA b " +
                "  JOIN COHOI c ON c.MACH = b.MACH " +
                "  JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "  WHERE b.MANV = @nv AND b.TRANGTHAI = 'DA_GUI' " +
                "    AND b.NGAYHETHAN BETWEEN CAST(SYSDATETIME() AS DATE) " +
                "                         AND DATEADD(DAY, " + SoNgayBaoGiaSapHetHan + ", CAST(SYSDATETIME() AS DATE)) " +

                "  UNION ALL " +
                "  SELECT N'Cơ hội quá hạn chốt', c.TENCOHOI, kh.TENDONVI, CAST(c.NGAYDUKIENCHOT AS DATETIME2(0)), 2 " +
                "  FROM COHOI c " +
                "  JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "  WHERE c.MANV_PHUTRACH = @nv AND c.TRANGTHAI = 'DANG_MO' " +
                "    AND c.NGAYDUKIENCHOT < CAST(SYSDATETIME() AS DATE) " +
                ") t ORDER BY UT, HAN",
                Nv(maNv), new SqlParameter("@n", SqlDbType.Int) { Value = soDong });
        }

        /// <summary>Lịch hẹn của nhân viên từ đầu ngày hôm nay đến hết 7 ngày tới (sớm nhất trước).</summary>
        public static DataTable LayLichHenSapToi(int maNv, int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) a.THOIGIANDUKIEN AS THOIGIAN, " +
                "       CASE a.LOAIHOATDONG WHEN 'GAP_MAT' THEN N'Gặp mặt' WHEN 'CUOC_GOI' THEN N'Cuộc gọi' " +
                "            WHEN 'DEMO' THEN N'Demo' WHEN 'TAP_HUAN' THEN N'Tập huấn' ELSE N'Khác' END AS LOAI, " +
                "       a.TIEUDE, ISNULL(kh.TENDONVI, ld.TENDONVI) AS DOITUONG " +
                "FROM HOATDONG a " +
                "LEFT JOIN KHACHHANG kh ON kh.MAKH = a.MAKH " +
                "LEFT JOIN LEAD ld ON ld.MALEAD = a.MALEAD " +
                "WHERE a.MANV = @nv AND a.TRANGTHAI = 'LEN_LICH' " +
                "  AND CAST(a.THOIGIANDUKIEN AS DATE) >= CAST(SYSDATETIME() AS DATE) " +
                "  AND CAST(a.THOIGIANDUKIEN AS DATE) <= DATEADD(DAY, 7, CAST(SYSDATETIME() AS DATE)) " +
                "ORDER BY a.THOIGIANDUKIEN",
                Nv(maNv), new SqlParameter("@n", SqlDbType.Int) { Value = soDong });
        }
    }
}
