using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy cập dữ liệu trang frmQuanLyThanhLyHopDong (Kế toán, UC79, UC81 → UC83): cập nhật thanh lý hợp đồng kèm biên bản,
    /// hủy hợp đồng kèm lý do và xem lại biên bản nghiệm thu, thanh lý của hợp đồng.
    /// Trạng thái hợp đồng lưu ở HOPDONG.TRANGTHAI; thanh lý dùng NGAYTHANHLY, DUONGDANTHANHLY; hủy dùng LYDOHUY (CK_HOPDONG_TL, CK_HOPDONG_HUY).
    /// Mọi thao tác ghi chạy trong một giao dịch, khóa dòng hợp đồng khi kiểm tra và ghi nhật ký hệ thống (NHATKY).
    /// Lỗi nghiệp vụ ném InvalidOperationException với thông báo tiếng Việt để lớp BUS trả về cho form.
    /// </summary>
    public static class QuanLyThanhLyHopDongDAL
    {
        public const string Nhap = "NHAP";
        public const string ChoDuyet = "CHO_DUYET";
        public const string DaDuyet = "DA_DUYET";
        public const string DaKy = "DA_KY";
        public const string DangThucHien = "DANG_THUC_HIEN";
        public const string HetHan = "HET_HAN";
        public const string ThanhLy = "THANH_LY";
        public const string Huy = "HUY";

        public const int DoDaiLyDoToiDa = 500;
        public const int DoDaiDuongDanToiDa = 500;

        private const string KhongTimThay = "Không tìm thấy hợp đồng (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        // ═════════════════════════════════════════════════════
        //  ĐỌC
        // ═════════════════════════════════════════════════════

        /// <summary>
        /// Toàn bộ hợp đồng kèm công nợ, số đơn hàng (và số đơn đã hoàn thành), số hóa đơn đang hiệu lực, hợp đồng gia hạn / phụ lục chưa hủy.
        /// CON_PHAI_THU = giá trị − đã thu − điều chỉnh giảm (có thể âm nếu dữ liệu cũ thu vượt).
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT h.MAHD, h.SOHOPDONG, h.TENHOPDONG, h.MAKH, k.MAKHNOIBO, k.TENDONVI AS TEN_KH, h.LOAIHOPDONG, h.TRANGTHAI, " +
                "       h.GIATRI, h.NGAYKY, h.NGAYHIEULUC, h.NGAYHETHAN, h.NGAYTHANHLY, h.LYDOHUY, " +
                "       h.DUONGDANTEP, h.DUONGDANTHANHLY, h.NGAYTAO, " +
                "       ISNULL(v.DA_XUAT_HOA_DON, 0) AS DA_XUAT_HOA_DON, ISNULL(v.DA_THU, 0) AS DA_THU, " +
                "       ISNULL(v.DIEU_CHINH, 0) AS DIEU_CHINH, ISNULL(v.CON_PHAI_THU, 0) AS CON_PHAI_THU, " +
                "       ISNULL(cho.TIEN, 0) AS CHO_XAC_NHAN, " +
                "       ISNULL(dh.SO_DH, 0) AS SO_DON_HANG, ISNULL(dh.SO_HOAN_THANH, 0) AS SO_DON_HOAN_THANH, " +
                "       ISNULL(hdn.SO_HD, 0) AS SO_HOA_DON_HIEU_LUC, " +
                "       ISNULL(con.SO_CON, 0) AS SO_HD_CON " +
                "FROM HOPDONG h " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "LEFT JOIN VW_CONGNO_HOPDONG v ON v.MAHD = h.MAHD " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS TIEN FROM THANHTOAN WHERE MAHD = h.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN') cho " +
                "OUTER APPLY (SELECT COUNT(*) AS SO_DH, " +
                "                    SUM(CASE WHEN TRANGTHAI = 'HOAN_THANH' THEN 1 ELSE 0 END) AS SO_HOAN_THANH " +
                "             FROM DONHANG WHERE MAHD = h.MAHD) dh " +
                "OUTER APPLY (SELECT COUNT(*) AS SO_HD FROM HOADON WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC') hdn " +
                "OUTER APPLY (SELECT COUNT(*) AS SO_CON FROM HOPDONG c WHERE c.MAHD_GOC = h.MAHD AND c.TRANGTHAI <> 'HUY') con " +
                "ORDER BY h.NGAYTAO DESC, h.MAHD DESC");
        }

        /// <summary>Biên bản nghiệm thu của các đơn hàng thuộc hợp đồng (UC83), mới nhất trước.</summary>
        public static DataTable LayBienBanNghiemThu(int maHD)
        {
            return DataProvider.ExecuteQuery(
                "SELECT n.MANT, d.MADH, d.SODH, n.NGAYBANGIAO, n.NGAYNGHIEMTHU, n.KETQUA, n.LYDOCHUACHAPNHAN, " +
                "       n.DUONGDANTEP, n.NGAYTAO, nv.HOTEN AS TEN_NV " +
                "FROM NGHIEMTHU n " +
                "JOIN DONHANG d ON d.MADH = n.MADH " +
                "JOIN NHANVIEN nv ON nv.MANV = n.MANV " +
                "WHERE d.MAHD = @m " +
                "ORDER BY n.NGAYTAO DESC, n.MANT DESC",
                new SqlParameter("@m", maHD));
        }

        /// <summary>Đơn hàng thuộc hợp đồng (để hiển thị đơn nào đã hoàn thành, đơn nào còn triển khai).</summary>
        public static DataTable LayDonHang(int maHD)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADH, d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI " +
                "FROM DONHANG d WHERE d.MAHD = @m ORDER BY d.NGAYDATHANG, d.MADH",
                new SqlParameter("@m", maHD));
        }

        // ═════════════════════════════════════════════════════
        //  THANH LÝ
        // ═════════════════════════════════════════════════════

        /// <summary>
        /// Chuyển hợp đồng đang thực hiện / đã hết hạn sang Đã thanh lý kèm ngày thanh lý và tệp biên bản (UC81).
        /// Ngày thanh lý không ở tương lai và không trước ngày ký. Hợp đồng còn công nợ chưa xử lý (còn phải thu khác 0 hoặc còn khoản chờ xác nhận)
        /// chỉ được thanh lý khi người dùng đã xác nhận (chapNhanConNo).
        /// </summary>
        public static void ThanhLyHopDong(int maHD, DateTime ngayThanhLy, string duongDanBienBan, bool chapNhanConNo, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string so, tt;
                DateTime? ngayKy;
                decimal giaTri, daThu, dieuChinh, cho;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.SOHOPDONG, h.TRANGTHAI, h.NGAYKY, h.GIATRI, ISNULL(v.DA_THU, 0), ISNULL(v.DIEU_CHINH, 0), " +
                    "       ISNULL((SELECT SUM(SOTIEN) FROM THANHTOAN WHERE MAHD = h.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN'), 0) " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) " +
                    "LEFT JOIN VW_CONGNO_HOPDONG v ON v.MAHD = h.MAHD " +
                    "WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        so = rd.GetString(0);
                        tt = rd.GetString(1);
                        ngayKy = rd.IsDBNull(2) ? (DateTime?)null : rd.GetDateTime(2);
                        giaTri = rd.GetDecimal(3);
                        daThu = rd.GetDecimal(4);
                        dieuChinh = rd.GetDecimal(5);
                        cho = rd.GetDecimal(6);
                    }
                }

                if (tt == ThanhLy) throw new InvalidOperationException("Hợp đồng " + so + " đã được thanh lý trước đó.");
                if (tt == Huy) throw new InvalidOperationException("Hợp đồng " + so + " đã bị hủy nên không thể thanh lý.");
                if (tt != DangThucHien && tt != HetHan)
                    throw new InvalidOperationException("Chỉ thanh lý hợp đồng đang thực hiện hoặc đã hết hạn. Hợp đồng " + so + " đang ở trạng thái " + TenTrangThai(tt) + ".");

                if (ngayThanhLy.Date > DateTime.Today)
                    throw new InvalidOperationException("Ngày thanh lý không được ở tương lai.");
                if (ngayKy.HasValue && ngayThanhLy.Date < ngayKy.Value.Date)
                    throw new InvalidOperationException("Ngày thanh lý không được trước ngày ký hợp đồng (" + ngayKy.Value.ToString("dd/MM/yyyy") + ").");

                decimal conPhaiThu = giaTri - daThu - dieuChinh;
                bool conNo = conPhaiThu != 0m || cho > 0m;
                if (conNo && !chapNhanConNo)
                    throw new InvalidOperationException("Hợp đồng " + so + " còn công nợ chưa xử lý (còn phải thu " + conPhaiThu.ToString("N0", CultureInfo.CurrentCulture) + " đ"
                        + (cho > 0m ? ", có " + cho.ToString("N0", CultureInfo.CurrentCulture) + " đ đang chờ xác nhận" : string.Empty)
                        + "). Hãy xử lý công nợ hoặc xác nhận thanh lý khi còn công nợ.");

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOPDONG SET TRANGTHAI = 'THANH_LY', NGAYTHANHLY = @ngay, DUONGDANTHANHLY = @tep " +
                    "WHERE MAHD = @id AND TRANGTHAI = @cu", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ngay", ngayThanhLy.Date);
                    cmd.Parameters.AddWithValue("@tep", duongDanBienBan);
                    cmd.Parameters.AddWithValue("@id", maHD);
                    cmd.Parameters.AddWithValue("@cu", tt);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOPDONG", maHD,
                    "{\"TRANGTHAI\":\"" + tt + "\"}",
                    "{\"TRANGTHAI\":\"" + ThanhLy + "\",\"NGAYTHANHLY\":\"" + ngayThanhLy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "\"}",
                    Cat("Kế toán thanh lý hợp đồng " + so + " ngày " + ngayThanhLy.ToString("dd/MM/yyyy")
                        + (conNo ? " (còn công nợ " + conPhaiThu.ToString("N0", CultureInfo.CurrentCulture) + " đ)" : string.Empty)));
            });
        }

        // ═════════════════════════════════════════════════════
        //  HỦY
        // ═════════════════════════════════════════════════════

        /// <summary>
        /// Hủy hợp đồng kèm lý do (UC82). Chỉ hủy hợp đồng chưa thanh lý / hết hạn; không hủy khi đã có thanh toán chưa bị hủy,
        /// hóa đơn đang hiệu lực hoặc hợp đồng gia hạn / phụ lục chưa hủy (xử lý các khoản đó trước). Các đơn hàng gắn với hợp đồng được gỡ liên kết
        /// để có thể lập hợp đồng khác. Trả về số đơn hàng đã gỡ liên kết.
        /// </summary>
        public static int HuyHopDong(int maHD, string lyDo, int? nguoiThucHien)
        {
            int soDonGo = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string so, tt;
                int soThanhToan, soHoaDon, soCon;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.SOHOPDONG, h.TRANGTHAI, " +
                    "       (SELECT COUNT(*) FROM THANHTOAN WHERE MAHD = h.MAHD AND TRANGTHAI <> 'HUY'), " +
                    "       (SELECT COUNT(*) FROM HOADON WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC'), " +
                    "       (SELECT COUNT(*) FROM HOPDONG c WHERE c.MAHD_GOC = h.MAHD AND c.TRANGTHAI <> 'HUY') " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        so = rd.GetString(0);
                        tt = rd.GetString(1);
                        soThanhToan = rd.GetInt32(2);
                        soHoaDon = rd.GetInt32(3);
                        soCon = rd.GetInt32(4);
                    }
                }

                if (tt == Huy) throw new InvalidOperationException("Hợp đồng " + so + " đã bị hủy trước đó.");
                if (tt == ThanhLy) throw new InvalidOperationException("Hợp đồng " + so + " đã thanh lý nên không thể hủy.");
                if (tt == HetHan) throw new InvalidOperationException("Hợp đồng " + so + " đã hết hạn nên không thể hủy; hãy thanh lý hợp đồng.");
                if (tt != Nhap && tt != ChoDuyet && tt != DaDuyet && tt != DaKy && tt != DangThucHien)
                    throw new InvalidOperationException("Không hủy được hợp đồng ở trạng thái " + TenTrangThai(tt) + ".");

                if (soThanhToan > 0)
                    throw new InvalidOperationException("Hợp đồng " + so + " đã có " + soThanhToan + " khoản thanh toán chưa hủy. Hãy hủy các khoản thanh toán trước khi hủy hợp đồng.");
                if (soHoaDon > 0)
                    throw new InvalidOperationException("Hợp đồng " + so + " còn " + soHoaDon + " hóa đơn đang hiệu lực. Hãy hủy hóa đơn trước khi hủy hợp đồng.");
                if (soCon > 0)
                    throw new InvalidOperationException("Hợp đồng " + so + " đã có hợp đồng gia hạn hoặc phụ lục chưa hủy. Hãy hủy hợp đồng đó trước.");

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOPDONG SET TRANGTHAI = 'HUY', LYDOHUY = @ly WHERE MAHD = @id AND TRANGTHAI = @cu", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ly", lyDo);
                    cmd.Parameters.AddWithValue("@id", maHD);
                    cmd.Parameters.AddWithValue("@cu", tt);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                using (SqlCommand cmd = new SqlCommand("UPDATE DONHANG SET MAHD = NULL WHERE MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    soDonGo = cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOPDONG", maHD,
                    "{\"TRANGTHAI\":\"" + tt + "\"}",
                    "{\"TRANGTHAI\":\"" + Huy + "\"}",
                    Cat("Kế toán hủy hợp đồng " + so + ": " + lyDo + (soDonGo > 0 ? " (gỡ liên kết " + soDonGo + " đơn hàng)" : string.Empty)));
            });
            return soDonGo;
        }

        // ═════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ═════════════════════════════════════════════════════
        private static string TenTrangThai(string tt)
        {
            switch (tt)
            {
                case Nhap: return "Nháp";
                case ChoDuyet: return "Chờ duyệt";
                case DaDuyet: return "Đã duyệt";
                case DaKy: return "Đã ký";
                case DangThucHien: return "Đang thực hiện";
                case HetHan: return "Hết hạn";
                case ThanhLy: return "Đã thanh lý";
                case Huy: return "Đã hủy";
                default: return tt;
            }
        }

        /// <summary>Cắt ghi chú nhật ký cho vừa cột GHICHU NVARCHAR(500).</summary>
        private static string Cat(string s)
        {
            if (s == null) return null;
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }
    }
}
