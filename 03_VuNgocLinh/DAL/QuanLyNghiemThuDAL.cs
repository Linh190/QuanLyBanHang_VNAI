using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyNghiemThu (Nhân viên kinh doanh, CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: NGHIEMTHU, DONHANG, CHITIETDONHANG, BAOGIA, COHOI, KHACHHANG, HOPDONG, NHANVIEN, SANPHAM, NHATKY.
    /// Chỉ làm việc với đơn hàng do chính nhân viên lập (DONHANG.MANV).
    /// Quy tắc (báo cáo mục 3.1.2.9, DR-18):
    ///   - Chỉ ghi nhận nghiệm thu cho đơn hàng ĐANG TRIỂN KHAI thuộc hợp đồng CÓ HIỆU LỰC (DA_KY / DANG_THUC_HIEN).
    ///   - Kết quả DAT: bắt buộc có ngày nghiệm thu (CK_NGHIEMTHU_DAT) và đơn hàng chuyển sang HOAN_THANH.
    ///   - Kết quả CHUA_CHAP_NHAN: bắt buộc có lý do (CK_NGHIEMTHU_LYDO); đơn hàng giữ nguyên DANG_TRIEN_KHAI.
    ///   - Mỗi lần ghi nhận là một bản ghi riêng, không sửa / xóa để giữ lịch sử; đơn đã nghiệm thu đạt thì không ghi nhận thêm.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class QuanLyNghiemThuDAL
    {
        public const string Dat = "DAT";
        public const string ChuaChapNhan = "CHUA_CHAP_NHAN";

        public const int DoDaiNoiDungToiDa = 1000;
        public const int DoDaiLyDoToiDa = 500;
        public const int DoDaiDuongDanToiDa = 500;

        private const string KhongTimThay = "Không tìm thấy đơn hàng (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string KhongPhaiCuaBan = "Bạn chỉ ghi nhận nghiệm thu cho đơn hàng do chính mình lập.";

        // Hợp đồng được coi là có hiệu lực để nghiệm thu.
        private const string HopDongHieuLuc = "('DA_KY','DANG_THUC_HIEN')";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Mọi biên bản nghiệm thu của đơn hàng do nhân viên maNV lập (mới nhất trước),
        /// kèm đơn hàng, hợp đồng, khách hàng và người ghi nhận.
        /// </summary>
        public static DataTable LayDanhSach(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT n.MANT, n.MADH, n.MANV, n.NGAYBANGIAO, n.NGAYNGHIEMTHU, n.NOIDUNG, n.KETQUA, " +
                "       n.LYDOCHUACHAPNHAN, n.DUONGDANTEP, n.NGAYTAO, " +
                "       d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI AS TT_DONHANG, d.MAHD, " +
                "       hd.SOHOPDONG, hd.TRANGTHAI AS TT_HOPDONG, " +
                "       ch.TENCOHOI, kh.MAKHNOIBO, kh.TENDONVI, nv.HOTEN AS TEN_NV " +
                "FROM NGHIEMTHU n " +
                "JOIN DONHANG d ON d.MADH = n.MADH " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "JOIN NHANVIEN nv ON nv.MANV = n.MANV " +
                "LEFT JOIN HOPDONG hd ON hd.MAHD = d.MAHD " +
                "WHERE d.MANV = @nv " +
                "ORDER BY n.NGAYTAO DESC, n.MANT DESC",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>
        /// Đơn hàng có thể ghi nhận nghiệm thu: do nhân viên lập, đang triển khai,
        /// thuộc hợp đồng có hiệu lực và chưa được nghiệm thu đạt.
        /// </summary>
        public static DataTable LayDonHangCanNghiemThu(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADH, d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.MAHD, hd.SOHOPDONG, " +
                "       kh.MAKHNOIBO, kh.TENDONVI, ch.TENCOHOI, " +
                "       (SELECT COUNT(*) FROM NGHIEMTHU n WHERE n.MADH = d.MADH) AS SO_LAN, " +
                "       (SELECT MAX(n.NGAYBANGIAO) FROM NGHIEMTHU n WHERE n.MADH = d.MADH) AS NGAYBANGIAO_CUOI " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "JOIN HOPDONG hd ON hd.MAHD = d.MAHD " +
                "WHERE d.MANV = @nv AND d.TRANGTHAI = 'DANG_TRIEN_KHAI' AND hd.TRANGTHAI IN " + HopDongHieuLuc + " " +
                "  AND NOT EXISTS (SELECT 1 FROM NGHIEMTHU n WHERE n.MADH = d.MADH AND n.KETQUA = 'DAT') " +
                "ORDER BY d.NGAYDATHANG, d.MADH",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Tên các sản phẩm trong đơn hàng (theo thứ tự dòng, không trùng) để gợi ý nội dung nghiệm thu.</summary>
        public static DataTable LayTenSanPham(int maDH, int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT sp.TENSP " +
                "FROM CHITIETDONHANG c " +
                "JOIN DONHANG d ON d.MADH = c.MADH " +
                "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
                "WHERE c.MADH = @id AND d.MANV = @nv " +
                "GROUP BY sp.TENSP " +
                "ORDER BY MIN(c.MACTDH)",
                new SqlParameter("@id", maDH), new SqlParameter("@nv", maNV));
        }

        /// <summary>Số đơn hàng, chủ đơn và số lần đã ghi nhận nghiệm thu (dùng để đặt tên tệp biên bản).</summary>
        public static DataTable LayThongTinDon(int maDH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.SODH, d.MANV, " +
                "       (SELECT COUNT(*) FROM NGHIEMTHU n WHERE n.MADH = d.MADH) AS SO_LAN " +
                "FROM DONHANG d WHERE d.MADH = @id",
                new SqlParameter("@id", maDH));
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Ghi nhận một lần bàn giao / nghiệm thu trong một giao dịch: khóa đơn hàng, kiểm tra điều kiện,
        /// thêm bản ghi NGHIEMTHU; nếu kết quả là DAT thì chuyển đơn hàng sang HOAN_THANH.
        /// Trả về MANT vừa tạo. Ném InvalidOperationException (thông báo hiển thị được) nếu không đủ điều kiện.
        /// </summary>
        public static int GhiNhan(int maDH, int maNV, DateTime ngayBanGiao, string ketQua, DateTime? ngayNghiemThu,
                                  string noiDung, string lyDo, string duongDanTep, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string soDh, ttDon, ttHopDong;
                int nvDon;
                bool coHopDong;

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT d.SODH, d.TRANGTHAI, d.MANV, d.MAHD, hd.TRANGTHAI " +
                    "FROM DONHANG d WITH (UPDLOCK, ROWLOCK) " +
                    "LEFT JOIN HOPDONG hd ON hd.MAHD = d.MAHD " +
                    "WHERE d.MADH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maDH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        soDh = rd.GetString(0);
                        ttDon = rd.GetString(1);
                        nvDon = rd.GetInt32(2);
                        coHopDong = !rd.IsDBNull(3);
                        ttHopDong = rd.IsDBNull(4) ? null : rd.GetString(4);
                    }
                }

                if (nvDon != maNV) throw new InvalidOperationException(KhongPhaiCuaBan);

                if (ttDon == "HOAN_THANH")
                    throw new InvalidOperationException("Đơn hàng " + soDh + " đã hoàn thành (đã nghiệm thu đạt). Hãy làm mới danh sách.");
                if (ttDon == "HUY")
                    throw new InvalidOperationException("Đơn hàng " + soDh + " đã hủy nên không ghi nhận nghiệm thu được.");
                if (ttDon != "DANG_TRIEN_KHAI")
                    throw new InvalidOperationException(
                        "Đơn hàng " + soDh + " chưa ở trạng thái đang triển khai. Hãy chuyển đơn hàng sang \"Đang triển khai\" ở trang Đơn hàng trước khi ghi nhận nghiệm thu.");

                if (!coHopDong || (ttHopDong != "DA_KY" && ttHopDong != "DANG_THUC_HIEN"))
                    throw new InvalidOperationException(
                        "Chỉ nghiệm thu được đơn hàng thuộc hợp đồng đang có hiệu lực. Hợp đồng của đơn hàng " + soDh + " chưa ký hoặc đã hết hiệu lực.");

                int soLan, soDat;
                DateTime? banGiaoCuoi;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*), SUM(CASE WHEN KETQUA = 'DAT' THEN 1 ELSE 0 END), MAX(NGAYBANGIAO) " +
                    "FROM NGHIEMTHU WITH (UPDLOCK, HOLDLOCK) WHERE MADH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maDH);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        rd.Read();
                        soLan = rd.GetInt32(0);
                        soDat = rd.IsDBNull(1) ? 0 : rd.GetInt32(1);
                        banGiaoCuoi = rd.IsDBNull(2) ? (DateTime?)null : rd.GetDateTime(2);
                    }
                }

                if (soDat > 0)
                    throw new InvalidOperationException("Đơn hàng " + soDh + " đã được nghiệm thu đạt. Hãy làm mới danh sách.");
                if (banGiaoCuoi.HasValue && ngayBanGiao.Date < banGiaoCuoi.Value.Date)
                    throw new InvalidOperationException(
                        "Ngày bàn giao không được trước ngày bàn giao của lần ghi nhận trước (" + banGiaoCuoi.Value.ToString("dd/MM/yyyy") + ").");

                bool dat = ketQua == Dat;

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NGHIEMTHU (MADH, MANV, NGAYBANGIAO, NGAYNGHIEMTHU, NOIDUNG, KETQUA, LYDOCHUACHAPNHAN, DUONGDANTEP) " +
                    "VALUES (@dh, @nv, @bg, @nt, @nd, @kq, @ld, @tep); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@dh", maDH);
                    cmd.Parameters.AddWithValue("@nv", maNV);
                    cmd.Parameters.AddWithValue("@bg", ngayBanGiao.Date);
                    cmd.Parameters.AddWithValue("@nt", dat && ngayNghiemThu.HasValue ? (object)ngayNghiemThu.Value.Date : DBNull.Value);
                    cmd.Parameters.AddWithValue("@nd", string.IsNullOrWhiteSpace(noiDung) ? (object)DBNull.Value : noiDung.Trim());
                    cmd.Parameters.AddWithValue("@kq", ketQua);
                    cmd.Parameters.AddWithValue("@ld", !dat && !string.IsNullOrWhiteSpace(lyDo) ? (object)lyDo.Trim() : DBNull.Value);
                    cmd.Parameters.AddWithValue("@tep", string.IsNullOrWhiteSpace(duongDanTep) ? (object)DBNull.Value : duongDanTep.Trim());
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "NGHIEMTHU", maMoi, null,
                    "{\"SODH\":\"" + soDh + "\",\"KETQUA\":\"" + ketQua + "\",\"LAN\":" + (soLan + 1) + "}",
                    Cat("Ghi nhận " + (dat ? "nghiệm thu đạt" : "chưa chấp nhận nghiệm thu") + " đơn hàng " + soDh + " (lần " + (soLan + 1) + ")"));

                if (dat)
                {
                    int n;
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE DONHANG SET TRANGTHAI = 'HOAN_THANH' WHERE MADH = @id AND TRANGTHAI = 'DANG_TRIEN_KHAI'", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maDH);
                        n = cmd.ExecuteNonQuery();
                    }
                    if (n == 0) throw new InvalidOperationException(KhongTimThay);

                    QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "DONHANG", maDH,
                        "{\"TRANGTHAI\":\"DANG_TRIEN_KHAI\"}", "{\"TRANGTHAI\":\"HOAN_THANH\"}",
                        Cat("Đơn hàng " + soDh + " hoàn thành sau nghiệm thu đạt; Kế toán thu khoản thanh toán theo đợt nghiệm thu và phát hành hóa đơn"));
                }
            });
            return maMoi;
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }
    }
}
