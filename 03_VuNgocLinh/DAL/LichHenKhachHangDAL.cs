using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác lịch hẹn và chăm sóc của một khách hàng (bảng HOATDONG, CSDL QuanLyBanHang_VNAI).
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch (dùng lại QuanLyKhachHangDAL.GhiNhatKy).
    /// </summary>
    public static class LichHenKhachHangDAL
    {
        private const string KhongTimThay = "Không tìm thấy lịch hẹn (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        /// <summary>
        /// Các lịch hẹn của khách hàng: lịch sắp tới (LEN_LICH) lên trước, gần nhất trước; còn lại mới nhất trước.
        /// </summary>
        public static DataTable LayDanhSach(int maKH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT h.MAHOATDONG, h.MANV, nv.HOTEN AS TEN_NV, h.MACH, c.TENCOHOI, h.LOAIHOATDONG, h.TIEUDE, h.NOIDUNG, " +
                "       h.THOIGIANDUKIEN, h.THOIGIANHOANTAT, h.TRANGTHAI, h.KETQUA, h.NGUOITHAMDU " +
                "FROM HOATDONG h " +
                "JOIN NHANVIEN nv ON nv.MANV = h.MANV " +
                "LEFT JOIN COHOI c ON c.MACH = h.MACH " +
                "WHERE h.MAKH = @k " +
                "ORDER BY CASE h.TRANGTHAI WHEN 'LEN_LICH' THEN 0 ELSE 1 END, " +
                "         CASE WHEN h.TRANGTHAI = 'LEN_LICH' THEN h.THOIGIANDUKIEN END ASC, " +
                "         h.THOIGIANDUKIEN DESC",
                new SqlParameter("@k", maKH));
        }

        /// <summary>Cơ hội của khách hàng để gắn vào lịch hẹn (cơ hội đang mở lên trước).</summary>
        public static DataTable LayCoHoi(int maKH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT MACH, TENCOHOI, TRANGTHAI FROM COHOI WHERE MAKH = @k " +
                "ORDER BY CASE TRANGTHAI WHEN 'DANG_MO' THEN 0 ELSE 1 END, NGAYTAO DESC",
                new SqlParameter("@k", maKH));
        }

        /// <summary>Trạng thái của lịch hẹn thuộc khách hàng; null nếu không tồn tại.</summary>
        public static string LayTrangThai(int maKH, int maHoatDong)
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT TRANGTHAI FROM HOATDONG WHERE MAHOATDONG = @id AND MAKH = @k",
                new SqlParameter("@id", maHoatDong),
                new SqlParameter("@k", maKH));
            return v == null ? null : Convert.ToString(v);
        }

        /// <summary>Thêm / sửa lịch hẹn; trả về MAHOATDONG.</summary>
        public static int Luu(LichHenInput lh, int? nguoiThucHien)
        {
            int ma = lh.MaHoatDong;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                if (lh.MaHoatDong == 0)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO HOATDONG (MANV, MAKH, MACH, LOAIHOATDONG, TIEUDE, NOIDUNG, THOIGIANDUKIEN, " +
                        "                      THOIGIANHOANTAT, TRANGTHAI, KETQUA, NGUOITHAMDU) " +
                        "OUTPUT inserted.MAHOATDONG " +
                        "VALUES (@nv, @kh, @ch, @loai, @td, @nd, @dk, @ht, @tt, @kq, @tg)", conn, tran))
                    {
                        GanThamSo(cmd, lh);
                        ma = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE HOATDONG SET MANV = @nv, MACH = @ch, LOAIHOATDONG = @loai, TIEUDE = @td, NOIDUNG = @nd, " +
                        "THOIGIANDUKIEN = @dk, THOIGIANHOANTAT = @ht, TRANGTHAI = @tt, KETQUA = @kq, NGUOITHAMDU = @tg " +
                        "WHERE MAHOATDONG = @id AND MAKH = @kh", conn, tran))
                    {
                        GanThamSo(cmd, lh);
                        cmd.Parameters.AddWithValue("@id", lh.MaHoatDong);
                        if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException(KhongTimThay);
                    }
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, lh.MaHoatDong == 0 ? "THEM" : "SUA",
                    "HOATDONG", ma, null, "TRANGTHAI=" + lh.TrangThai,
                    (lh.MaHoatDong == 0 ? "Thêm" : "Cập nhật") + " lịch hẹn \"" + lh.TieuDe + "\" của khách hàng #" + lh.MaKH);
            });
            return ma;
        }

        /// <summary>Xóa lịch hẹn chưa hoàn thành (lịch đã hoàn thành là lịch sử chăm sóc, không xóa).</summary>
        public static void Xoa(int maKH, int maHoatDong, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tieuDe;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TIEUDE FROM HOATDONG WHERE MAHOATDONG = @id AND MAKH = @k", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHoatDong);
                    cmd.Parameters.AddWithValue("@k", maKH);
                    object o = cmd.ExecuteScalar();
                    if (o == null) throw new InvalidOperationException(KhongTimThay);
                    tieuDe = Convert.ToString(o);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM HOATDONG WHERE MAHOATDONG = @id AND MAKH = @k AND TRANGTHAI <> 'HOAN_THANH'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHoatDong);
                    cmd.Parameters.AddWithValue("@k", maKH);
                    if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException(KhongTimThay);
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "HOATDONG", maHoatDong,
                    "TIEUDE=" + tieuDe, null, "Xóa lịch hẹn \"" + tieuDe + "\" của khách hàng #" + maKH);
            });
        }

        private static void GanThamSo(SqlCommand cmd, LichHenInput lh)
        {
            cmd.Parameters.AddWithValue("@nv", lh.MaNV);
            cmd.Parameters.AddWithValue("@kh", lh.MaKH);
            cmd.Parameters.AddWithValue("@ch", lh.MaCH.HasValue ? (object)lh.MaCH.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@loai", lh.Loai);
            cmd.Parameters.AddWithValue("@td", lh.TieuDe);
            cmd.Parameters.AddWithValue("@nd", QuanLyKhachHangDAL.Gt(lh.NoiDung));
            cmd.Parameters.AddWithValue("@dk", lh.ThoiGianDuKien);
            cmd.Parameters.AddWithValue("@ht", lh.ThoiGianHoanTat.HasValue ? (object)lh.ThoiGianHoanTat.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@tt", lh.TrangThai);
            cmd.Parameters.AddWithValue("@kq", QuanLyKhachHangDAL.Gt(lh.KetQua));
            cmd.Parameters.AddWithValue("@tg", QuanLyKhachHangDAL.Gt(lh.NguoiThamDu));
        }
    }
}
