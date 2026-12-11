using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmBaoGiaKhachHang (Khách hàng, CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: BAOGIA, CHITIETBAOGIA, COHOI, SANPHAM, GOIGIA, NHANVIEN, NHATKY.
    ///
    /// Khách hàng chỉ thấy báo giá ĐÃ GỬI cho chính đơn vị mình (BAOGIA → COHOI.MAKH):
    ///   - TRANGTHAI thuộc DA_GUI, CHAP_NHAN, TU_CHOI, HET_HAN và đã có THOIGIANGUI.
    ///   - Báo giá nháp, chờ duyệt, đã duyệt chưa gửi là việc nội bộ nên không đưa ra.
    ///
    /// Phản hồi của khách là kênh hỗ trợ (FR58): chỉ ghi LOAIPHANHOI, PHANHOIKHACHHANG, THOIGIANPHANHOI,
    /// KHÔNG đổi BAOGIA.TRANGTHAI. Nhân viên kinh doanh xác nhận lại với nhà trường rồi ghi nhận chính thức
    /// (BaoGiaDAL.GhiPhanHoi). Mỗi báo giá nhận một phản hồi và chỉ khi còn hiệu lực.
    /// </summary>
    public static class BaoGiaKhachHangDAL
    {
        private const string KhongTimThay =
            "Không tìm thấy báo giá của đơn vị bạn (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Báo giá đã gửi cho đơn vị maKh (mới nhất trước). HOM_NAY là ngày của máy chủ CSDL để tính số ngày còn hạn.
        /// </summary>
        public static DataTable LayBaoGia(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT b.MABG, b.SOBG, ch.TENCOHOI, b.NGAYBAOGIA, b.NGAYHETHAN, " +
                "       b.TONGTIENTRUOCGIAM, b.TIENGIAM, b.TIENTHUE, b.TONGTHANHTOAN, b.TRANGTHAI, " +
                "       b.THOIGIANGUI, b.LOAIPHANHOI, b.PHANHOIKHACHHANG, b.THOIGIANPHANHOI, " +
                "       nv.HOTEN AS TEN_NV, nv.SDT AS SDT_NV, nv.EMAILCONGVIEC AS EMAIL_NV, " +
                "       CAST(SYSDATETIME() AS DATE) AS HOM_NAY " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = b.MANV " +
                "WHERE ch.MAKH = @kh " +
                "  AND b.THOIGIANGUI IS NOT NULL " +
                "  AND b.TRANGTHAI IN ('DA_GUI', 'CHAP_NHAN', 'TU_CHOI', 'HET_HAN') " +
                "ORDER BY b.NGAYBAOGIA DESC, b.MABG DESC",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>Các dòng sản phẩm của mọi báo giá đã gửi cho đơn vị (một lần cho cả danh sách).</summary>
        public static DataTable LayChiTiet(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MABG, c.MACTBG, sp.TENSP, sp.DONVITINH, gg.TENGOI, c.MOTATAITHOIDIEM, " +
                "       c.SOLUONG, c.DONGIA, c.TYLEGIAM, c.THUESUAT, c.THANHTIEN " +
                "FROM CHITIETBAOGIA c " +
                "JOIN BAOGIA b ON b.MABG = c.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
                "LEFT JOIN GOIGIA gg ON gg.MAGOIGIA = c.MAGOIGIA AND gg.MASP = c.MASP " +
                "WHERE ch.MAKH = @kh " +
                "  AND b.THOIGIANGUI IS NOT NULL " +
                "  AND b.TRANGTHAI IN ('DA_GUI', 'CHAP_NHAN', 'TU_CHOI', 'HET_HAN') " +
                "ORDER BY c.MABG, c.MACTBG",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Ghi phản hồi của đơn vị maKh cho báo giá maBG. Mã đơn vị do BUS lấy từ tài khoản đăng nhập
        /// nên khách hàng không thể phản hồi báo giá của đơn vị khác.
        /// Ném InvalidOperationException (thông báo hiển thị được) nếu báo giá không thuộc đơn vị, không còn ở trạng thái
        /// đã gửi, đã có phản hồi hoặc đã quá hạn. Ghi NHATKY trong cùng giao dịch.
        /// </summary>
        public static void GhiPhanHoi(int maKh, int maBG, string loai, string noiDung, int? nguoiThucHien)
        {
            if (loai != BaoGiaDAL.PhanHoiChapNhan && loai != BaoGiaDAL.PhanHoiTuChoi && loai != BaoGiaDAL.PhanHoiDieuChinh)
                throw new InvalidOperationException("Loại phản hồi không hợp lệ.");

            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string soBg;
                string trangThai;
                bool daPhanHoi;
                bool quaHan;

                // Khóa dòng báo giá để hai lần bấm gửi cùng lúc không ghi đè nhau
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT b.SOBG, b.TRANGTHAI, b.LOAIPHANHOI, " +
                    "       CASE WHEN b.NGAYHETHAN < CAST(SYSDATETIME() AS DATE) THEN 1 ELSE 0 END " +
                    "FROM BAOGIA b WITH (UPDLOCK, ROWLOCK) " +
                    "JOIN COHOI ch ON ch.MACH = b.MACH " +
                    "WHERE b.MABG = @id AND ch.MAKH = @kh AND b.THOIGIANGUI IS NOT NULL", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maBG);
                    cmd.Parameters.AddWithValue("@kh", maKh);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        soBg = rd.GetString(0);
                        trangThai = rd.GetString(1);
                        daPhanHoi = !rd.IsDBNull(2);
                        quaHan = rd.GetInt32(3) == 1;
                    }
                }

                if (trangThai != BaoGiaDAL.DaGui)
                    throw new InvalidOperationException(
                        "Báo giá này đã có kết quả hoặc đã hết hiệu lực nên không nhận thêm phản hồi. Hãy làm mới danh sách.");
                if (daPhanHoi)
                    throw new InvalidOperationException(
                        "Bạn đã gửi phản hồi cho báo giá này. Nếu cần thay đổi, vui lòng liên hệ trực tiếp nhân viên phụ trách.");
                if (quaHan)
                    throw new InvalidOperationException(
                        "Báo giá đã quá ngày hết hạn nên không nhận phản hồi. Vui lòng liên hệ nhân viên phụ trách để được lập báo giá mới.");

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOGIA SET LOAIPHANHOI = @lp, PHANHOIKHACHHANG = @nd, THOIGIANPHANHOI = SYSDATETIME() " +
                    "WHERE MABG = @id AND TRANGTHAI = 'DA_GUI' AND LOAIPHANHOI IS NULL", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@lp", loai);
                    cmd.Parameters.AddWithValue("@nd",
                        string.IsNullOrWhiteSpace(noiDung) ? (object)DBNull.Value : noiDung.Trim());
                    cmd.Parameters.AddWithValue("@id", maBG);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "PHAN_HOI", "BAOGIA", maBG,
                    "{\"LOAIPHANHOI\":null}", "{\"LOAIPHANHOI\":\"" + loai + "\"}",
                    Cat("Khách hàng phản hồi (" + loai + ") cho báo giá " + soBg));
            });
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }
    }
}
