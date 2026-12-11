using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmDuyetBaoGia (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: BAOGIA, CHITIETBAOGIA, GOIGIA, SANPHAM, COHOI, KHACHHANG, NHANVIEN, NHATKY.
    /// Quy trình: Nhân viên kinh doanh lập (NHAP) → gửi duyệt (CHO_DUYET) → Quản lý kinh doanh duyệt (DA_DUYET)
    /// hoặc từ chối (trả về NHAP kèm lý do để nhân viên chỉnh sửa và gửi lại).
    /// Báo giá có dòng giảm giá vượt hạn mức của gói giá (GOIGIA.HANMUCGIAMGIA) chỉ được duyệt khi ghi lý do chấp thuận.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class DuyetBaoGiaDAL
    {
        public const string Nhap = "NHAP";
        public const string ChoDuyet = "CHO_DUYET";
        public const string DaDuyet = "DA_DUYET";

        private const string KhongTimThay = "Không tìm thấy báo giá (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string KhongConChoDuyet =
            "Báo giá không còn ở trạng thái chờ duyệt (có thể đã được xử lý). Hãy làm mới danh sách.";

        // Báo giá hiển thị trong trang: đang chờ duyệt hoặc đã có quyết định duyệt / từ chối
        private const string DieuKienHienThi = "(b.TRANGTHAI = 'CHO_DUYET' OR b.MANV_DUYET IS NOT NULL)";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Báo giá đang chờ duyệt và các báo giá đã có quyết định duyệt / từ chối
        /// (báo giá chờ duyệt lên trước, sau đó mới nhất trước).
        /// SO_DONG_VUOT = số dòng giảm giá vượt hạn mức gói giá (cùng quy tắc với VW_BAOGIA_VUOT_HAN_MUC_GIAM).
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT b.MABG, b.MACH, ch.TENCOHOI, ch.MAKH, kh.MAKHNOIBO, kh.TENDONVI AS TEN_KH, kh.TRANGTHAI AS TT_KH, " +
                "       b.SOBG, b.NGAYBAOGIA, b.NGAYHETHAN, b.TONGTIENTRUOCGIAM, b.TIENGIAM, b.TIENTHUE, b.TONGTHANHTOAN, " +
                "       b.TRANGTHAI, b.NGAYDUYET, b.LYDODUYET, b.THOIGIANGUI, b.GHICHU, b.NGAYTAO, " +
                "       b.MANV, nv.HOTEN AS TEN_NV_LAP, b.MANV_DUYET, nd.HOTEN AS TEN_NV_DUYET, " +
                "       (SELECT MAX(c.TYLEGIAM) FROM CHITIETBAOGIA c WHERE c.MABG = b.MABG) AS GIAM_TOI_DA, " +
                "       (SELECT COUNT(*) FROM CHITIETBAOGIA c " +
                "         JOIN GOIGIA g ON g.MAGOIGIA = c.MAGOIGIA AND g.MASP = c.MASP " +
                "         WHERE c.MABG = b.MABG AND c.TYLEGIAM > g.HANMUCGIAMGIA) AS SO_DONG_VUOT " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = b.MANV " +
                "LEFT JOIN NHANVIEN nd ON nd.MANV = b.MANV_DUYET " +
                "WHERE " + DieuKienHienThi + " " +
                "ORDER BY CASE WHEN b.TRANGTHAI = 'CHO_DUYET' THEN 0 ELSE 1 END, b.NGAYTAO DESC, b.MABG DESC");
        }

        /// <summary>
        /// Các dòng sản phẩm của những báo giá trong danh sách (một lần cho cả danh sách).
        /// HANMUCGIAMGIA = hạn mức giảm của gói giá, NULL nếu dòng không gắn gói giá.
        /// </summary>
        public static DataTable LayChiTiet()
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MABG, c.MACTBG, sp.MASPNOIBO, sp.TENSP, gg.TENGOI, sp.DONVITINH, " +
                "       c.SOLUONG, c.DONGIA, c.TYLEGIAM, c.THUESUAT, c.THANHTIEN, gg.HANMUCGIAMGIA " +
                "FROM CHITIETBAOGIA c " +
                "JOIN BAOGIA b ON b.MABG = c.MABG " +
                "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
                "LEFT JOIN GOIGIA gg ON gg.MAGOIGIA = c.MAGOIGIA AND gg.MASP = c.MASP " +
                "WHERE " + DieuKienHienThi + " " +
                "ORDER BY c.MABG, c.MACTBG");
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Duyệt (duyet = true: DA_DUYET) hoặc từ chối (duyet = false: trả về NHAP) một báo giá đang CHO_DUYET.
        /// Ném InvalidOperationException (thông báo hiển thị được) nếu báo giá không tồn tại, không còn chờ duyệt,
        /// do chính người duyệt lập, hoặc (khi duyệt) khách hàng đã ngừng giao dịch, báo giá đã hết hạn,
        /// hay có dòng giảm vượt hạn mức mà chưa ghi lý do chấp thuận.
        /// </summary>
        public static void XuLy(int maBG, int maNvDuyet, bool duyet, string yKien, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string soBg, ttBg, ttKh;
                int maNvLap;
                DateTime ngayHetHan;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT b.SOBG, b.TRANGTHAI, b.MANV, b.NGAYHETHAN, kh.TRANGTHAI " +
                    "FROM BAOGIA b WITH (UPDLOCK, ROWLOCK) " +
                    "JOIN COHOI ch ON ch.MACH = b.MACH " +
                    "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                    "WHERE b.MABG = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maBG);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        soBg = rd.GetString(0);
                        ttBg = rd.GetString(1);
                        maNvLap = rd.GetInt32(2);
                        ngayHetHan = rd.GetDateTime(3);
                        ttKh = rd.GetString(4);
                    }
                }

                if (ttBg != ChoDuyet) throw new InvalidOperationException(KhongConChoDuyet);
                if (maNvLap == maNvDuyet)
                    throw new InvalidOperationException("Bạn không thể duyệt hoặc từ chối báo giá do chính mình lập.");

                if (duyet)
                {
                    if (ttKh == "NGUNG_GIAO_DICH")
                        throw new InvalidOperationException(
                            "Khách hàng của báo giá này đã ngừng giao dịch nên không thể duyệt. " +
                            "Hãy kích hoạt lại khách hàng hoặc từ chối báo giá.");
                    if (ngayHetHan.Date < DateTime.Today)
                        throw new InvalidOperationException(
                            "Báo giá đã quá ngày hết hạn (" + ngayHetHan.ToString("dd/MM/yyyy") + ") nên không thể duyệt. " +
                            "Hãy từ chối để nhân viên lập báo giá mới.");

                    int soDongVuot;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM CHITIETBAOGIA c " +
                        "JOIN GOIGIA g ON g.MAGOIGIA = c.MAGOIGIA AND g.MASP = c.MASP " +
                        "WHERE c.MABG = @id AND c.TYLEGIAM > g.HANMUCGIAMGIA", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maBG);
                        soDongVuot = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (soDongVuot > 0 && string.IsNullOrWhiteSpace(yKien))
                        throw new InvalidOperationException(
                            "Báo giá có " + soDongVuot + " dòng giảm giá vượt hạn mức của gói giá. " +
                            "Hãy ghi lý do chấp thuận vào ô ý kiến trước khi duyệt.");
                }

                string ttMoi = duyet ? DaDuyet : Nhap;
                int soDong;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOGIA SET TRANGTHAI = @tt, MANV_DUYET = @nv, NGAYDUYET = SYSDATETIME(), LYDODUYET = @yk " +
                    "WHERE MABG = @id AND TRANGTHAI = 'CHO_DUYET'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@tt", ttMoi);
                    cmd.Parameters.AddWithValue("@nv", maNvDuyet);
                    cmd.Parameters.AddWithValue("@yk", string.IsNullOrWhiteSpace(yKien) ? (object)DBNull.Value : yKien.Trim());
                    cmd.Parameters.AddWithValue("@id", maBG);
                    soDong = cmd.ExecuteNonQuery();
                }
                if (soDong == 0) throw new InvalidOperationException(KhongConChoDuyet);

                string ghiChu = duyet
                    ? "Quản lý kinh doanh duyệt báo giá " + soBg
                    : "Quản lý kinh doanh từ chối báo giá " + soBg + ", trả về nhân viên kinh doanh chỉnh sửa";
                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, duyet ? "DUYET" : "TU_CHOI", "BAOGIA", maBG,
                    "{\"TRANGTHAI\":\"" + ChoDuyet + "\"}", "{\"TRANGTHAI\":\"" + ttMoi + "\"}",
                    ghiChu.Length <= 500 ? ghiChu : ghiChu.Substring(0, 499) + "…");
            });
        }
    }
}
