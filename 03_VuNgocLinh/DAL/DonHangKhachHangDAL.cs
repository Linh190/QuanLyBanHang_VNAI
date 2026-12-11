using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmTheoDoiDonHang (Khách hàng, CSDL QuanLyBanHang_VNAI). Chỉ ĐỌC.
    /// Bảng dùng: DONHANG, CHITIETDONHANG, BAOGIA, COHOI, HOPDONG, NGHIEMTHU, SANPHAM, GOIGIA, NHANVIEN.
    ///
    /// Khách hàng chỉ thấy đơn hàng của CHÍNH đơn vị mình (DONHANG → BAOGIA → COHOI.MAKH); mã đơn vị do BUS lấy
    /// từ tài khoản đăng nhập. Không đưa ra ghi chú nội bộ của đơn hàng (DONHANG.GHICHU, nơi ghi cả lý do hủy nội bộ),
    /// đường dẫn tệp biên bản, và hợp đồng còn là việc nội bộ (NHAP, CHO_DUYET, DA_DUYET, HUY).
    /// </summary>
    public static class DonHangKhachHangDAL
    {
        /// <summary>Hợp đồng chỉ hiển thị cho khách từ khi đã ký (cùng điều kiện với trang chủ Khách hàng).</summary>
        private const string DkHopDongHienThi =
            "hd.TRANGTHAI NOT IN ('NHAP', 'CHO_DUYET', 'DA_DUYET', 'HUY')";

        /// <summary>
        /// Đơn hàng của đơn vị maKh: đơn còn đang xử lý trước, rồi theo ngày đặt mới nhất.
        /// Gồm cả đơn đã hoàn thành và đã hủy để khách tra cứu lại.
        /// </summary>
        public static DataTable LayDonHang(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADH, d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI, " +
                "       b.SOBG, ch.TENCOHOI, " +
                "       CASE WHEN " + DkHopDongHienThi + " THEN hd.SOHOPDONG END   AS SOHOPDONG, " +
                "       CASE WHEN " + DkHopDongHienThi + " THEN hd.TRANGTHAI END   AS TT_HOPDONG, " +
                "       nv.HOTEN AS TEN_NV, nv.SDT AS SDT_NV, nv.EMAILCONGVIEC AS EMAIL_NV " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "LEFT JOIN HOPDONG hd ON hd.MAHD = d.MAHD AND hd.MAKH = ch.MAKH " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = d.MANV " +
                "WHERE ch.MAKH = @kh " +
                "ORDER BY CASE WHEN d.TRANGTHAI IN ('HOAN_THANH', 'HUY') THEN 1 ELSE 0 END, " +
                "         d.NGAYDATHANG DESC, d.MADH DESC",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>Các dòng sản phẩm của mọi đơn hàng của đơn vị (một lần cho cả danh sách).</summary>
        public static DataTable LayChiTiet(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MADH, c.MACTDH, sp.TENSP, sp.DONVITINH, gg.TENGOI, c.MOTATAITHOIDIEM, " +
                "       c.SOLUONG, c.DONGIA, c.TYLEGIAM, c.THUESUAT, c.THANHTIEN " +
                "FROM CHITIETDONHANG c " +
                "JOIN DONHANG d ON d.MADH = c.MADH " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
                "LEFT JOIN GOIGIA gg ON gg.MAGOIGIA = c.MAGOIGIA AND gg.MASP = c.MASP " +
                "WHERE ch.MAKH = @kh " +
                "ORDER BY c.MADH, c.MACTDH",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>Các lần bàn giao, nghiệm thu của mọi đơn hàng của đơn vị, cũ trước mới sau (biên bản mới nhất ở cuối).</summary>
        public static DataTable LayNghiemThu(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT n.MADH, n.MANT, n.NGAYBANGIAO, n.NGAYNGHIEMTHU, n.NOIDUNG, n.KETQUA, n.LYDOCHUACHAPNHAN " +
                "FROM NGHIEMTHU n " +
                "JOIN DONHANG d ON d.MADH = n.MADH " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "WHERE ch.MAKH = @kh " +
                "ORDER BY n.MADH, n.MANT",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }
    }
}
