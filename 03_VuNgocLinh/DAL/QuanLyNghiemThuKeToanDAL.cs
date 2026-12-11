using System;
using System.Data;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn cho trang frmQuanLyNghiemThu của Kế toán (UC79, UC83), CSDL QuanLyBanHang_VNAI.
    /// Kế toán chỉ XEM biên bản nghiệm thu của mọi đơn hàng (không ghi nhận, không sửa, không xóa; việc ghi nhận thuộc Nhân viên kinh doanh,
    /// xem QuanLyNghiemThuDAL) và đối chiếu công nợ hợp đồng để thu khoản thanh toán theo đợt nghiệm thu.
    /// Bảng / view dùng: NGHIEMTHU, DONHANG, BAOGIA, COHOI, KHACHHANG, HOPDONG, NHANVIEN, THANHTOAN, VW_CONGNO_HOPDONG.
    /// </summary>
    public static class QuanLyNghiemThuKeToanDAL
    {
        /// <summary>
        /// Mọi biên bản nghiệm thu (mới nhất trước), kèm đơn hàng, hợp đồng, khách hàng, người ghi nhận và công nợ hiện tại của hợp đồng.
        /// CO_CONG_NO = 1 khi hợp đồng còn số liệu trong VW_CONGNO_HOPDONG (hợp đồng đã ký trở đi, chưa hủy); ngược lại các cột công nợ là 0.
        /// CON_PHAI_THU = giá trị hợp đồng − đã thu (đã xác nhận) − điều chỉnh giảm; CHO_XAC_NHAN là các khoản thanh toán chưa được xác nhận.
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT n.MANT, n.MADH, n.MANV, n.NGAYBANGIAO, n.NGAYNGHIEMTHU, n.NOIDUNG, n.KETQUA, " +
                "       n.LYDOCHUACHAPNHAN, n.DUONGDANTEP, n.NGAYTAO, " +
                "       d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI AS TT_DONHANG, d.MAHD, " +
                "       hd.SOHOPDONG, hd.TRANGTHAI AS TT_HOPDONG, hd.GIATRI AS GIATRI_HD, " +
                "       ch.TENCOHOI, kh.MAKHNOIBO, kh.TENDONVI, nv.HOTEN AS TEN_NV, " +
                "       CASE WHEN cn.MAHD IS NULL THEN 0 ELSE 1 END AS CO_CONG_NO, " +
                "       ISNULL(cn.DA_THU, 0) AS DA_THU, ISNULL(cn.DIEU_CHINH, 0) AS DIEU_CHINH, " +
                "       ISNULL(cn.CON_PHAI_THU, 0) AS CON_PHAI_THU, ISNULL(cho.TIEN, 0) AS CHO_XAC_NHAN " +
                "FROM NGHIEMTHU n " +
                "JOIN DONHANG d ON d.MADH = n.MADH " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "JOIN NHANVIEN nv ON nv.MANV = n.MANV " +
                "LEFT JOIN HOPDONG hd ON hd.MAHD = d.MAHD " +
                "LEFT JOIN VW_CONGNO_HOPDONG cn ON cn.MAHD = d.MAHD " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS TIEN FROM THANHTOAN WHERE MAHD = d.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN') cho " +
                "ORDER BY n.NGAYTAO DESC, n.MANT DESC");
        }
    }
}
