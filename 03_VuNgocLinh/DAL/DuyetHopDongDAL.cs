using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmDuyetHopDong (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: HOPDONG, KHACHHANG, NHANVIEN, DONHANG, BAOGIA, NHATKY.
    /// Quy trình: Kế toán soạn (NHAP) → gửi duyệt (CHO_DUYET) → Quản lý kinh doanh duyệt (DA_DUYET)
    /// hoặc từ chối (trả về NHAP kèm ý kiến để kế toán sửa và gửi lại).
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class DuyetHopDongDAL
    {
        public const string Nhap = "NHAP";
        public const string ChoDuyet = "CHO_DUYET";
        public const string DaDuyet = "DA_DUYET";

        private const string KhongTimThay = "Không tìm thấy hợp đồng (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string KhongConChoDuyet =
            "Hợp đồng không còn ở trạng thái chờ duyệt (có thể đã được xử lý). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Hợp đồng đang chờ duyệt và các hợp đồng đã có quyết định duyệt / từ chối
        /// (hợp đồng chờ duyệt lên trước, sau đó mới nhất trước).
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT h.MAHD, h.MAKH, kh.MAKHNOIBO, kh.TENDONVI AS TEN_KH, kh.TRANGTHAI AS TT_KH, " +
                "       h.LOAIHOPDONG, h.SOHOPDONG, h.TENHOPDONG, h.GIATRI, h.NGAYKY, h.NGAYHIEULUC, h.NGAYHETHAN, " +
                "       h.DIEUKHOANTHANHTOAN, h.CANCUKYKET, h.GHICHU, h.TRANGTHAI, h.NGAYDUYET, h.YKIENDUYET, " +
                "       h.DUONGDANTEP, h.NGAYTAO, " +
                "       h.MANV, nv.HOTEN AS TEN_NV_SOAN, h.MANV_DUYET, nd.HOTEN AS TEN_NV_DUYET, " +
                "       g.SOHOPDONG AS SO_HD_GOC, " +
                "       (SELECT TOP 1 b.SOBG FROM DONHANG d JOIN BAOGIA b ON b.MABG = d.MABG WHERE d.MAHD = h.MAHD) AS SOBG " +
                "FROM HOPDONG h " +
                "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = h.MANV " +
                "LEFT JOIN NHANVIEN nd ON nd.MANV = h.MANV_DUYET " +
                "LEFT JOIN HOPDONG g ON g.MAHD = h.MAHD_GOC " +
                "WHERE h.TRANGTHAI = 'CHO_DUYET' OR h.MANV_DUYET IS NOT NULL " +
                "ORDER BY CASE WHEN h.TRANGTHAI = 'CHO_DUYET' THEN 0 ELSE 1 END, h.NGAYTAO DESC, h.MAHD DESC");
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Duyệt (duyet = true: DA_DUYET) hoặc từ chối (duyet = false: trả về NHAP) một hợp đồng đang CHO_DUYET.
        /// Ném InvalidOperationException (thông báo hiển thị được) nếu hợp đồng không tồn tại, không còn chờ duyệt,
        /// do chính người duyệt soạn, hoặc (khi duyệt) khách hàng đã ngừng giao dịch.
        /// </summary>
        public static void XuLy(int maHD, int maNvDuyet, bool duyet, string yKien, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string soHd, ttHd, ttKh;
                int maNvSoan;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.SOHOPDONG, h.TRANGTHAI, h.MANV, kh.TRANGTHAI " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) " +
                    "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                    "WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        soHd = rd.GetString(0);
                        ttHd = rd.GetString(1);
                        maNvSoan = rd.GetInt32(2);
                        ttKh = rd.GetString(3);
                    }
                }

                if (ttHd != ChoDuyet) throw new InvalidOperationException(KhongConChoDuyet);
                if (maNvSoan == maNvDuyet)
                    throw new InvalidOperationException("Bạn không thể duyệt hoặc từ chối hợp đồng do chính mình soạn.");
                if (duyet && ttKh == "NGUNG_GIAO_DICH")
                    throw new InvalidOperationException(
                        "Khách hàng của hợp đồng này đã ngừng giao dịch nên không thể duyệt. " +
                        "Hãy kích hoạt lại khách hàng hoặc từ chối hợp đồng.");

                string ttMoi = duyet ? DaDuyet : Nhap;
                int soDong;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOPDONG SET TRANGTHAI = @tt, MANV_DUYET = @nv, NGAYDUYET = SYSDATETIME(), YKIENDUYET = @yk " +
                    "WHERE MAHD = @id AND TRANGTHAI = 'CHO_DUYET'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@tt", ttMoi);
                    cmd.Parameters.AddWithValue("@nv", maNvDuyet);
                    cmd.Parameters.AddWithValue("@yk", string.IsNullOrWhiteSpace(yKien) ? (object)DBNull.Value : yKien.Trim());
                    cmd.Parameters.AddWithValue("@id", maHD);
                    soDong = cmd.ExecuteNonQuery();
                }
                if (soDong == 0) throw new InvalidOperationException(KhongConChoDuyet);

                string ghiChu = duyet
                    ? "Quản lý kinh doanh duyệt hợp đồng " + soHd
                    : "Quản lý kinh doanh từ chối hợp đồng " + soHd + ", trả về kế toán soạn lại";
                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, duyet ? "DUYET" : "TU_CHOI", "HOPDONG", maHD,
                    "{\"TRANGTHAI\":\"" + ChoDuyet + "\"}", "{\"TRANGTHAI\":\"" + ttMoi + "\"}",
                    ghiChu.Length <= 500 ? ghiChu : ghiChu.Substring(0, 499) + "…");
            });
        }
    }
}
