using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmQuanLyKinhDoanhTongQuan (CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: THANHTOAN, COHOI, BAOGIA, HOPDONG, LEAD, KHACHHANG, DONHANG, CHITIEU_KINHDOANH, NHANVIEN, THAMSO_HETHONG.
    ///
    /// Quy ước số liệu:
    ///   - Doanh thu      = tổng THANHTOAN.SOTIEN có TRANGTHAI = 'DA_XAC_NHAN', theo NGAYTHANHTOAN.
    ///   - Doanh số kỳ    = tổng DONHANG.TONGTIEN (không tính đơn HUY) do nhân viên lập trong kỳ chỉ tiêu,
    ///                      so với CHITIEU_KINHDOANH.CHITIEUDOANHTHU của chính nhân viên đó.
    /// </summary>
    public static class QuanLyKinhDoanhTongQuanDAL
    {
        /// <summary>Hạn cảnh báo hợp đồng sắp hết hạn: THAMSO SO_NGAY_CANH_BAO_HOP_DONG (mặc định 30 ngày nếu chưa có).</summary>
        private const string HanCanhBaoHopDong =
            "DATEADD(DAY, ISNULL(TRY_CAST((SELECT GIATRI FROM THAMSO_HETHONG " +
            "WHERE TENTHAMSO = 'SO_NGAY_CANH_BAO_HOP_DONG') AS INT), 30), CAST(SYSDATETIME() AS DATE))";

        /// <summary>Một dòng gồm các chỉ số tổng hợp.</summary>
        public static DataTable LayChiSo()
        {
            return DataProvider.ExecuteQuery(
                "SELECT " +
                "  (SELECT ISNULL(SUM(SOTIEN), 0) FROM THANHTOAN WHERE TRANGTHAI = 'DA_XAC_NHAN' " +
                "     AND NGAYTHANHTOAN >= m.D AND NGAYTHANHTOAN < DATEADD(MONTH, 1, m.D))        AS DT_THANG_NAY, " +
                "  (SELECT ISNULL(SUM(SOTIEN), 0) FROM THANHTOAN WHERE TRANGTHAI = 'DA_XAC_NHAN' " +
                "     AND NGAYTHANHTOAN >= DATEADD(MONTH, -1, m.D) AND NGAYTHANHTOAN < m.D)       AS DT_THANG_TRUOC, " +
                "  (SELECT COUNT(*) FROM COHOI WHERE TRANGTHAI = 'DANG_MO')                        AS CH_DANG_MO, " +
                "  (SELECT ISNULL(SUM(GIATRIDUKIEN), 0) FROM COHOI WHERE TRANGTHAI = 'DANG_MO')    AS CH_GIA_TRI, " +
                "  (SELECT COUNT(*) FROM BAOGIA WHERE TRANGTHAI = 'CHO_DUYET')                     AS BG_CHO_DUYET, " +
                "  (SELECT COUNT(*) FROM HOPDONG WHERE TRANGTHAI = 'CHO_DUYET')                    AS HD_CHO_DUYET, " +
                "  (SELECT COUNT(*) FROM LEAD WHERE MANV IS NULL " +
                "     AND TRANGTHAI NOT IN ('DA_CHUYEN_DOI', 'KHONG_PHU_HOP'))                     AS LEAD_CHUA_PC " +
                "FROM (SELECT DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1) AS D) m");
        }

        /// <summary>Doanh thu 6 tháng gần nhất (kể cả tháng chưa có thanh toán nào, khi đó bằng 0), tháng cũ nhất trước.</summary>
        public static DataTable LayDoanhThu6Thang()
        {
            return DataProvider.ExecuteQuery(
                "SELECT m.D AS THANG, " +
                "       (SELECT ISNULL(SUM(t.SOTIEN), 0) FROM THANHTOAN t " +
                "         WHERE t.TRANGTHAI = 'DA_XAC_NHAN' " +
                "           AND t.NGAYTHANHTOAN >= m.D AND t.NGAYTHANHTOAN < DATEADD(MONTH, 1, m.D)) AS DOANH_THU " +
                "FROM (SELECT DATEADD(MONTH, -n.k, DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1)) AS D " +
                "      FROM (VALUES (0), (1), (2), (3), (4), (5)) n(k)) m " +
                "ORDER BY m.D");
        }

        /// <summary>Cơ hội đang mở gom theo giai đoạn (số lượng và tổng giá trị dự kiến).</summary>
        public static DataTable LayCoHoiTheoGiaiDoan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT ISNULL(NULLIF(LTRIM(RTRIM(GIAIDOAN)), N''), N'(Chưa xác định)') AS GIAIDOAN, " +
                "       COUNT(*) AS SO_CH, ISNULL(SUM(GIATRIDUKIEN), 0) AS GIA_TRI " +
                "FROM COHOI WHERE TRANGTHAI = 'DANG_MO' " +
                "GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(GIAIDOAN)), N''), N'(Chưa xác định)') " +
                "ORDER BY COUNT(*) DESC, GIAIDOAN");
        }

        /// <summary>
        /// Việc quản lý kinh doanh cần xử lý: báo giá và hợp đồng chờ duyệt (chờ lâu nhất trước),
        /// sau đó là hợp đồng đang thực hiện sắp hết hạn (hết hạn sớm nhất trước).
        /// Cột NGAY: ngày tạo (chờ duyệt) hoặc ngày hết hạn (sắp hết hạn).
        /// </summary>
        public static DataTable LayCanXuLy(int soDong)
        {
            if (soDong < 1) soDong = 1;
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@n) LOAI, SO, KHACHHANG, GIATRI, NGAY FROM ( " +
                "  SELECT N'Báo giá chờ duyệt' AS LOAI, b.SOBG AS SO, kh.TENDONVI AS KHACHHANG, " +
                "         b.TONGTHANHTOAN AS GIATRI, CAST(b.NGAYTAO AS DATE) AS NGAY, 1 AS UT " +
                "  FROM BAOGIA b " +
                "  JOIN COHOI c ON c.MACH = b.MACH " +
                "  JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "  WHERE b.TRANGTHAI = 'CHO_DUYET' " +
                "  UNION ALL " +
                "  SELECT N'Hợp đồng chờ duyệt', h.SOHOPDONG, kh.TENDONVI, h.GIATRI, CAST(h.NGAYTAO AS DATE), 1 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE h.TRANGTHAI = 'CHO_DUYET' " +
                "  UNION ALL " +
                "  SELECT N'Hợp đồng sắp hết hạn', h.SOHOPDONG, kh.TENDONVI, h.GIATRI, h.NGAYHETHAN, 2 " +
                "  FROM HOPDONG h " +
                "  JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "  WHERE h.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                "    AND h.NGAYHETHAN <= " + HanCanhBaoHopDong + " " +
                ") t ORDER BY UT, NGAY",
                new SqlParameter("@n", soDong));
        }

        /// <summary>Chỉ tiêu của từng nhân viên trong kỳ chứa hôm nay, kèm doanh số thực hiện (đạt cao nhất trước).</summary>
        public static DataTable LayChiTieuNhanVien()
        {
            return DataProvider.ExecuteQuery(
                "SELECT nv.MANVNOIBO, nv.HOTEN, ct.TUNGAY, ct.DENNGAY, " +
                "       ct.CHITIEUDOANHTHU AS CHI_TIEU, x.THUC_HIEN " +
                "FROM CHITIEU_KINHDOANH ct " +
                "JOIN NHANVIEN nv ON nv.MANV = ct.MANV " +
                "CROSS APPLY (SELECT ISNULL(SUM(dh.TONGTIEN), 0) AS THUC_HIEN FROM DONHANG dh " +
                "             WHERE dh.MANV = ct.MANV AND dh.TRANGTHAI <> 'HUY' " +
                "               AND dh.NGAYDATHANG >= ct.TUNGAY AND dh.NGAYDATHANG <= ct.DENNGAY) x " +
                "WHERE CAST(SYSDATETIME() AS DATE) BETWEEN ct.TUNGAY AND ct.DENNGAY " +
                "ORDER BY CASE WHEN ct.CHITIEUDOANHTHU = 0 THEN 0 ELSE x.THUC_HIEN / ct.CHITIEUDOANHTHU END DESC, nv.HOTEN");
        }
    }
}
