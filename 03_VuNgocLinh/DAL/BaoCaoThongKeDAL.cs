using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmBaoCaoThongKe (CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    ///
    /// Quy ước số liệu (hiển thị lại trong KetQuaBaoCao.CachTinh):
    ///   - Báo giá      : báo giá đã gửi khách (DA_GUI, CHAP_NHAN, HET_HAN), theo NGAYBAOGIA, giá trị = TONGTHANHTOAN.
    ///   - Đơn hàng     : đơn không bị HUY, theo NGAYDATHANG, giá trị = TONGTIEN (cùng cách tính với trang Tổng quan).
    ///   - Hợp đồng     : hợp đồng đã ký (DA_KY, DANG_THUC_HIEN, HET_HAN, THANH_LY), theo NGAYKY, giá trị = GIATRI.
    ///   - Thực thu     : THANHTOAN.SOTIEN có TRANGTHAI = 'DA_XAC_NHAN', theo NGAYTHANHTOAN.
    ///   - Công nợ      : lấy từ view VW_CONGNO_HOPDONG = giá trị - đã thu (đã xác nhận) - điều chỉnh giảm,
    ///                    tính đến thời điểm xem báo cáo (không giới hạn theo khoảng thời gian lọc).
    ///   - Nhân viên    : HOPDONG.MANV / THANHTOAN.MANV là kế toán lập chứng từ, nên khi lọc tiền theo nhân viên kinh doanh
    ///                    thì gán qua nhân viên phụ trách khách hàng (KHACHHANG.MANV). Riêng báo cáo theo nhân viên:
    ///                    báo giá theo BAOGIA.MANV, đơn hàng theo DONHANG.MANV, cơ hội theo COHOI.MANV_PHUTRACH.
    /// </summary>
    public static class BaoCaoThongKeDAL
    {
        private const string BaoGiaDaGui = "('DA_GUI', 'CHAP_NHAN', 'HET_HAN')";
        private const string HopDongDaKy = "('DA_KY', 'DANG_THUC_HIEN', 'HET_HAN', 'THANH_LY')";
        private const string DonHangThanhCong = "('DA_XAC_NHAN', 'DANG_TRIEN_KHAI', 'HOAN_THANH')";
        private const string VaiTroNVKD = "'NHAN_VIEN_KINH_DOANH'";

        /// <summary>Lọc theo nhân viên phụ trách và khách hàng; bảng khách hàng phải có bí danh k.</summary>
        private const string LocNvKh = " AND (@nv IS NULL OR k.MANV = @nv) AND (@kh IS NULL OR k.MAKH = @kh)";

        /// <summary>Hạn cảnh báo hợp đồng sắp hết hạn: THAMSO SO_NGAY_CANH_BAO_HOP_DONG (mặc định 30 ngày nếu chưa có).</summary>
        private const string HanCanhBaoHopDong =
            "DATEADD(DAY, ISNULL(TRY_CAST((SELECT GIATRI FROM THAMSO_HETHONG " +
            "WHERE TENTHAMSO = 'SO_NGAY_CANH_BAO_HOP_DONG') AS INT), 30), CAST(SYSDATETIME() AS DATE))";

        private static SqlParameter[] ThamSo(BoLocBaoCao f)
        {
            return new[]
            {
                new SqlParameter("@tu", SqlDbType.Date) { Value = f.TuNgay.Date },
                new SqlParameter("@den", SqlDbType.Date) { Value = f.DenNgay.Date },
                new SqlParameter("@nv", SqlDbType.Int) { Value = (object)f.MaNV ?? DBNull.Value },
                new SqlParameter("@kh", SqlDbType.Int) { Value = (object)f.MaKH ?? DBNull.Value },
                new SqlParameter("@nhom", SqlDbType.Int) { Value = (object)f.MaNhom ?? DBNull.Value }
            };
        }

        /// <summary>Điều kiện cột ngày nằm trong kỳ p (đã cắt theo khoảng lọc: p.KY_TU .. p.KY_DEN, tính cả ngày cuối).</summary>
        private static string TrongKy(string cot)
        {
            return cot + " >= p.KY_TU AND " + cot + " < DATEADD(DAY, 1, p.KY_DEN)";
        }

        /// <summary>
        /// Dựng bảng các kỳ (CTE p) cho báo cáo doanh thu. Kỳ đầu và kỳ cuối được cắt đúng theo @tu / @den
        /// nên không còn cảnh "cả tháng" nhưng chỉ có số liệu một phần. kyHan: "NGAY", "TUAN" (thứ Hai - Chủ nhật), "THANG", "QUY" hoặc "NAM".
        /// </summary>
        private static string DinhNghiaKy(string kyHan)
        {
            if (kyHan == "NGAY")
                return "WITH p AS ( SELECT @tu AS KY_TU, @tu AS KY_DEN " +
                       "  UNION ALL " +
                       "  SELECT DATEADD(DAY, 1, KY_TU), DATEADD(DAY, 1, KY_DEN) FROM p WHERE KY_TU < @den) ";

            if (kyHan == "TUAN")
                return "WITH w AS ( SELECT DATEADD(DAY, -(DATEDIFF(DAY, '19000101', @tu) % 7), @tu) AS D " +
                       "  UNION ALL " +
                       "  SELECT DATEADD(DAY, 7, D) FROM w WHERE DATEADD(DAY, 7, D) <= @den), " +
                       "p AS ( SELECT CASE WHEN D < @tu THEN @tu ELSE D END AS KY_TU, " +
                       "  CASE WHEN DATEADD(DAY, 6, D) > @den THEN @den ELSE DATEADD(DAY, 6, D) END AS KY_DEN FROM w) ";

            if (kyHan == "QUY")
                return "WITH w AS ( SELECT DATEFROMPARTS(YEAR(@tu), ((MONTH(@tu) - 1) / 3) * 3 + 1, 1) AS D " +
                       "  UNION ALL " +
                       "  SELECT DATEADD(MONTH, 3, D) FROM w WHERE DATEADD(MONTH, 3, D) <= @den), " +
                       "p AS ( SELECT CASE WHEN D < @tu THEN @tu ELSE D END AS KY_TU, " +
                       "  CASE WHEN EOMONTH(DATEADD(MONTH, 2, D)) > @den THEN @den ELSE EOMONTH(DATEADD(MONTH, 2, D)) END AS KY_DEN FROM w) ";

            if (kyHan == "NAM")
                return "WITH w AS ( SELECT DATEFROMPARTS(YEAR(@tu), 1, 1) AS D " +
                       "  UNION ALL " +
                       "  SELECT DATEADD(YEAR, 1, D) FROM w WHERE DATEADD(YEAR, 1, D) <= @den), " +
                       "p AS ( SELECT CASE WHEN D < @tu THEN @tu ELSE D END AS KY_TU, " +
                       "  CASE WHEN DATEFROMPARTS(YEAR(D), 12, 31) > @den THEN @den ELSE DATEFROMPARTS(YEAR(D), 12, 31) END AS KY_DEN FROM w) ";

            return "WITH w AS ( SELECT DATEFROMPARTS(YEAR(@tu), MONTH(@tu), 1) AS D " +
                   "  UNION ALL " +
                   "  SELECT DATEADD(MONTH, 1, D) FROM w WHERE DATEADD(MONTH, 1, D) <= @den), " +
                   "p AS ( SELECT CASE WHEN D < @tu THEN @tu ELSE D END AS KY_TU, " +
                   "  CASE WHEN EOMONTH(D) > @den THEN @den ELSE EOMONTH(D) END AS KY_DEN FROM w) ";
        }

        /// <summary>Điều kiện cột ngày nằm trong khoảng lọc VÀ trong tháng m.D của dòng đang tính.</summary>
        private static string TrongThang(string cot)
        {
            return cot + " >= @tu AND " + cot + " <= @den AND " + cot + " >= m.D AND " + cot + " < DATEADD(MONTH, 1, m.D)";
        }

        // ════════════════════════════════════════════════════════════
        //  DANH MỤC CHO CÁC Ô LỌC
        // ════════════════════════════════════════════════════════════
        public static DataTable LayNhanVien()
        {
            return DataProvider.ExecuteQuery(
                "SELECT DISTINCT nv.MANV, nv.HOTEN FROM NHANVIEN nv " +
                "JOIN TAIKHOAN tk ON tk.MANV = nv.MANV " +
                "JOIN VAITRO v ON v.MAVAITRO = tk.MAVAITRO " +
                "WHERE v.KYHIEUVAITRO IN (" + VaiTroNVKD + ", 'QUAN_LY_KINH_DOANH') " +
                "ORDER BY nv.HOTEN");
        }

        public static DataTable LayKhachHang()
        {
            return DataProvider.ExecuteQuery("SELECT MAKH, TENDONVI FROM KHACHHANG ORDER BY TENDONVI");
        }

        public static DataTable LayNhomGiaiPhap()
        {
            return DataProvider.ExecuteQuery("SELECT MANHOM, TENGIAIPHAP FROM NHOMGIAIPHAP ORDER BY TENGIAIPHAP");
        }

        // ════════════════════════════════════════════════════════════
        //  1. BÁO CÁO DOANH THU (theo tháng)
        // ════════════════════════════════════════════════════════════
        public static DataTable DoanhThu(BoLocBaoCao f, string kyHan)
        {
            string sql = DinhNghiaKy(kyHan) +
                "SELECT p.KY_TU, p.KY_DEN, " +
                "  ISNULL((SELECT SUM(b.TONGTHANHTOAN) FROM BAOGIA b " +
                "          JOIN COHOI c ON c.MACH = b.MACH JOIN KHACHHANG k ON k.MAKH = c.MAKH " +
                "          WHERE b.TRANGTHAI IN " + BaoGiaDaGui + " AND " + TrongKy("b.NGAYBAOGIA") + LocNvKh + "), 0) AS GT_BAOGIA, " +
                "  ISNULL((SELECT SUM(d.TONGTIEN) FROM DONHANG d JOIN BAOGIA b ON b.MABG = d.MABG " +
                "          JOIN COHOI c ON c.MACH = b.MACH JOIN KHACHHANG k ON k.MAKH = c.MAKH " +
                "          WHERE d.TRANGTHAI <> 'HUY' AND " + TrongKy("d.NGAYDATHANG") + LocNvKh + "), 0) AS GT_DONHANG, " +
                "  ISNULL((SELECT SUM(h.GIATRI) FROM HOPDONG h JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "          WHERE h.TRANGTHAI IN " + HopDongDaKy + " AND " + TrongKy("h.NGAYKY") + LocNvKh + "), 0) AS GT_HOPDONG, " +
                "  ISNULL((SELECT SUM(t.SOTIEN) FROM THANHTOAN t JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "          JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "          WHERE t.TRANGTHAI = 'DA_XAC_NHAN' AND " + TrongKy("t.NGAYTHANHTOAN") + LocNvKh + "), 0) AS THUC_THU " +
                "FROM p ORDER BY p.KY_TU OPTION (MAXRECURSION 400)";
            return DataProvider.ExecuteQuery(sql, ThamSo(f));
        }

        // ════════════════════════════════════════════════════════════
        //  2. BÁO CÁO THEO NHÂN VIÊN KINH DOANH
        // ════════════════════════════════════════════════════════════
        public static DataTable NhanVienKinhDoanh(BoLocBaoCao f)
        {
            string sql =
                "SELECT nv.MANV, nv.MANVNOIBO, nv.HOTEN, " +
                "  (SELECT COUNT(*) FROM KHACHHANG k WHERE k.MANV = nv.MANV AND k.TRANGTHAI = 'HOAT_DONG') AS SO_KH, " +
                "  (SELECT COUNT(*) FROM HOATDONG a WHERE a.MANV = nv.MANV AND a.TRANGTHAI <> 'HUY' " +
                "     AND CAST(a.THOIGIANDUKIEN AS DATE) BETWEEN @tu AND @den) AS SO_HOATDONG, " +
                "  (SELECT COUNT(*) FROM COHOI c WHERE c.MANV_PHUTRACH = nv.MANV AND c.TRANGTHAI = 'DANG_MO') AS SO_CH_MO, " +
                "  (SELECT COUNT(*) FROM BAOGIA b WHERE b.MANV = nv.MANV AND b.NGAYBAOGIA BETWEEN @tu AND @den) AS SO_BAOGIA, " +
                "  x.SO_DON, x.GT_DON " +
                "FROM NHANVIEN nv " +
                "CROSS APPLY (SELECT COUNT(*) AS SO_DON, ISNULL(SUM(d.TONGTIEN), 0) AS GT_DON FROM DONHANG d " +
                "             WHERE d.MANV = nv.MANV AND d.TRANGTHAI IN " + DonHangThanhCong + " " +
                "               AND d.NGAYDATHANG BETWEEN @tu AND @den) x " +
                "WHERE nv.TRANGTHAILAMVIEC = 'DANG_LAM' " +
                "  AND EXISTS (SELECT 1 FROM TAIKHOAN tk JOIN VAITRO v ON v.MAVAITRO = tk.MAVAITRO " +
                "              WHERE tk.MANV = nv.MANV AND v.KYHIEUVAITRO = " + VaiTroNVKD + ") " +
                "  AND (@nv IS NULL OR nv.MANV = @nv) " +
                "ORDER BY x.GT_DON DESC, nv.HOTEN";
            return DataProvider.ExecuteQuery(sql, ThamSo(f));
        }

        // ════════════════════════════════════════════════════════════
        //  3. BÁO CÁO THEO KHÁCH HÀNG (chỉ khách có phát sinh trong kỳ)
        // ════════════════════════════════════════════════════════════
        public static DataTable KhachHang(BoLocBaoCao f)
        {
            string sql =
                "SELECT * FROM ( " +
                "  SELECT k.MAKH, k.TENDONVI, nv.HOTEN AS PHU_TRACH, " +
                "    (SELECT COUNT(*) FROM HOATDONG a WHERE a.MAKH = k.MAKH AND a.TRANGTHAI <> 'HUY' " +
                "       AND CAST(a.THOIGIANDUKIEN AS DATE) BETWEEN @tu AND @den) AS SO_HOATDONG, " +
                "    (SELECT COUNT(*) FROM BAOGIA b JOIN COHOI c ON c.MACH = b.MACH " +
                "       WHERE c.MAKH = k.MAKH AND b.NGAYBAOGIA BETWEEN @tu AND @den) AS SO_BAOGIA, " +
                "    d.SO_DON, d.GT_DON, h.SO_HD, h.GT_HD, t.DA_THU " +
                "  FROM KHACHHANG k " +
                "  LEFT JOIN NHANVIEN nv ON nv.MANV = k.MANV " +
                "  CROSS APPLY (SELECT COUNT(*) AS SO_DON, ISNULL(SUM(dh.TONGTIEN), 0) AS GT_DON FROM DONHANG dh " +
                "               JOIN BAOGIA b ON b.MABG = dh.MABG JOIN COHOI c ON c.MACH = b.MACH " +
                "               WHERE c.MAKH = k.MAKH AND dh.TRANGTHAI <> 'HUY' " +
                "                 AND dh.NGAYDATHANG BETWEEN @tu AND @den) d " +
                "  CROSS APPLY (SELECT COUNT(*) AS SO_HD, ISNULL(SUM(hd.GIATRI), 0) AS GT_HD FROM HOPDONG hd " +
                "               WHERE hd.MAKH = k.MAKH AND hd.TRANGTHAI IN " + HopDongDaKy + " " +
                "                 AND hd.NGAYKY BETWEEN @tu AND @den) h " +
                "  CROSS APPLY (SELECT ISNULL(SUM(tt.SOTIEN), 0) AS DA_THU FROM THANHTOAN tt " +
                "               JOIN HOPDONG hd ON hd.MAHD = tt.MAHD " +
                "               WHERE hd.MAKH = k.MAKH AND tt.TRANGTHAI = 'DA_XAC_NHAN' " +
                "                 AND tt.NGAYTHANHTOAN BETWEEN @tu AND @den) t " +
                "  WHERE 1 = 1" + LocNvKh + " " +
                ") x " +
                "WHERE x.SO_HOATDONG + x.SO_BAOGIA + x.SO_DON + x.SO_HD > 0 OR x.DA_THU > 0 " +
                "ORDER BY x.GT_DON DESC, x.GT_HD DESC, x.TENDONVI";
            return DataProvider.ExecuteQuery(sql, ThamSo(f));
        }

        // ════════════════════════════════════════════════════════════
        //  4. BÁO CÁO THEO NHÓM GIẢI PHÁP / SẢN PHẨM
        // ════════════════════════════════════════════════════════════
        public static DataTable NhomGiaiPhapSanPham(BoLocBaoCao f)
        {
            string sql =
                "SELECT * FROM ( " +
                "  SELECT g.MANHOM, g.TENGIAIPHAP AS NHOM, s.MASP, s.TENSP, " +
                "    ISNULL(bg.SL, 0) AS SL_BG, ISNULL(bg.GT, 0) AS GT_BG, " +
                "    ISNULL(dh.SL, 0) AS SL_DH, ISNULL(dh.GT, 0) AS GT_DH " +
                "  FROM SANPHAM s " +
                "  JOIN NHOMGIAIPHAP g ON g.MANHOM = s.MANHOM " +
                "  OUTER APPLY (SELECT SUM(c.SOLUONG) AS SL, SUM(c.THANHTIEN) AS GT FROM CHITIETBAOGIA c " +
                "               JOIN BAOGIA b ON b.MABG = c.MABG JOIN COHOI co ON co.MACH = b.MACH " +
                "               JOIN KHACHHANG k ON k.MAKH = co.MAKH " +
                "               WHERE c.MASP = s.MASP AND b.TRANGTHAI IN " + BaoGiaDaGui + " " +
                "                 AND b.NGAYBAOGIA BETWEEN @tu AND @den" + LocNvKh + ") bg " +
                "  OUTER APPLY (SELECT SUM(c.SOLUONG) AS SL, SUM(c.THANHTIEN) AS GT FROM CHITIETDONHANG c " +
                "               JOIN DONHANG d ON d.MADH = c.MADH JOIN BAOGIA b ON b.MABG = d.MABG " +
                "               JOIN COHOI co ON co.MACH = b.MACH JOIN KHACHHANG k ON k.MAKH = co.MAKH " +
                "               WHERE c.MASP = s.MASP AND d.TRANGTHAI <> 'HUY' " +
                "                 AND d.NGAYDATHANG BETWEEN @tu AND @den" + LocNvKh + ") dh " +
                "  WHERE (@nhom IS NULL OR s.MANHOM = @nhom) " +
                ") x " +
                "WHERE x.SL_BG > 0 OR x.SL_DH > 0 " +
                "ORDER BY x.GT_DH DESC, x.GT_BG DESC, x.TENSP";
            return DataProvider.ExecuteQuery(sql, ThamSo(f));
        }

        // ════════════════════════════════════════════════════════════
        //  5. BÁO CÁO HỢP ĐỒNG VÀ CÔNG NỢ (hợp đồng đã ký trong khoảng lọc)
        // ════════════════════════════════════════════════════════════
        public static DataTable HopDongCongNo(BoLocBaoCao f)
        {
            string sql =
                "SELECT h.MAHD, h.SOHOPDONG, k.TENDONVI, nv.HOTEN AS PHU_TRACH, h.NGAYKY, h.NGAYHETHAN, " +
                "  CASE v.TRANGTHAI WHEN 'DA_KY' THEN N'Đã ký' WHEN 'DANG_THUC_HIEN' THEN N'Đang thực hiện' " +
                "       WHEN 'HET_HAN' THEN N'Hết hạn' WHEN 'THANH_LY' THEN N'Đã thanh lý' ELSE v.TRANGTHAI END AS TRANG_THAI, " +
                "  v.GIATRI, v.DA_THU, v.DIEU_CHINH, v.CON_PHAI_THU, " +
                "  CASE WHEN v.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                "       THEN DATEDIFF(DAY, CAST(SYSDATETIME() AS DATE), h.NGAYHETHAN) END AS SO_NGAY_CON_LAI, " +
                "  CASE WHEN v.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                "        AND h.NGAYHETHAN <= " + HanCanhBaoHopDong + " THEN 1 ELSE 0 END AS SAP_HET_HAN " +
                "FROM VW_CONGNO_HOPDONG v " +
                "JOIN HOPDONG h ON h.MAHD = v.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = k.MANV " +
                "WHERE h.NGAYKY BETWEEN @tu AND @den" + LocNvKh + " " +
                "ORDER BY CASE WHEN v.CON_PHAI_THU > 0 THEN 0 ELSE 1 END, v.CON_PHAI_THU DESC, h.NGAYKY";
            return DataProvider.ExecuteQuery(sql, ThamSo(f));
        }

        // ════════════════════════════════════════════════════════════
        //  6. BÁO CÁO CƠ HỘI KINH DOANH (cơ hội tạo trong khoảng lọc)
        // ════════════════════════════════════════════════════════════
        public static DataTable CoHoiKinhDoanh(BoLocBaoCao f)
        {
            string nhom;
            switch (f.GopNhom)
            {
                case GopNhomCoHoi.NguonCoHoi:
                    nhom = "ISNULL(NULLIF(LTRIM(RTRIM(c.NGUONCOHOI)), N''), N'(Chưa xác định)')";
                    break;
                case GopNhomCoHoi.NhanVienPhuTrach:
                    nhom = "nv.HOTEN";
                    break;
                default:
                    nhom = "ISNULL(NULLIF(LTRIM(RTRIM(c.GIAIDOAN)), N''), N'(Chưa xác định)')";
                    break;
            }

            string sql =
                "SELECT " + nhom + " AS NHOM, COUNT(*) AS SO_CH, " +
                "  SUM(CASE WHEN c.TRANGTHAI = 'DANG_MO' THEN 1 ELSE 0 END) AS SO_DANG_MO, " +
                "  SUM(CASE WHEN c.TRANGTHAI = 'THANH_CONG' THEN 1 ELSE 0 END) AS SO_THANH_CONG, " +
                "  SUM(CASE WHEN c.TRANGTHAI = 'THAT_BAI' THEN 1 ELSE 0 END) AS SO_THAT_BAI, " +
                "  SUM(CASE WHEN c.TRANGTHAI = 'DA_DONG' THEN 1 ELSE 0 END) AS SO_DA_DONG, " +
                "  ISNULL(SUM(c.GIATRIDUKIEN), 0) AS GT_TONG, " +
                "  ISNULL(SUM(CASE WHEN c.TRANGTHAI = 'DANG_MO' THEN c.GIATRIDUKIEN END), 0) AS GT_DANG_MO, " +
                "  ISNULL(SUM(CASE WHEN c.TRANGTHAI = 'THANH_CONG' THEN c.GIATRIDUKIEN END), 0) AS GT_THANH_CONG, " +
                "  CASE WHEN SUM(CASE WHEN c.TRANGTHAI IN ('THANH_CONG', 'THAT_BAI') THEN 1 ELSE 0 END) = 0 THEN NULL " +
                "       ELSE 100.0 * SUM(CASE WHEN c.TRANGTHAI = 'THANH_CONG' THEN 1 ELSE 0 END) / " +
                "            SUM(CASE WHEN c.TRANGTHAI IN ('THANH_CONG', 'THAT_BAI') THEN 1 ELSE 0 END) END AS TY_LE " +
                "FROM COHOI c " +
                "JOIN NHANVIEN nv ON nv.MANV = c.MANV_PHUTRACH " +
                "WHERE CAST(c.NGAYTAO AS DATE) BETWEEN @tu AND @den " +
                "  AND (@nv IS NULL OR c.MANV_PHUTRACH = @nv) " +
                "  AND (@kh IS NULL OR c.MAKH = @kh) " +
                "  AND (@nhom IS NULL OR EXISTS (SELECT 1 FROM COHOI_SANPHAM cs JOIN SANPHAM s ON s.MASP = cs.MASP " +
                "                                WHERE cs.MACH = c.MACH AND s.MANHOM = @nhom)) " +
                "GROUP BY " + nhom + " " +
                "ORDER BY COUNT(*) DESC, " + nhom;
            return DataProvider.ExecuteQuery(sql, ThamSo(f));
        }
    }
}
