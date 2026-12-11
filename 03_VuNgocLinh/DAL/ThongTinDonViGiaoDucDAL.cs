using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmThongTinDonViGiaoDuc (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: KHACHHANG, NHANVIEN, NGUOILIENHE, NHATKY.
    ///
    /// Mọi thao tác đều gắn với một đơn vị khách hàng (KHACHHANG.MAKH) do tầng BUS lấy từ tài khoản đăng nhập,
    /// không bao giờ nhận từ giao diện. Khách hàng chỉ sửa được: cấp học, mã số thuế, địa chỉ, tỉnh / thành phố,
    /// số điện thoại, email. Thao tác ghi nhật ký (NHATKY) trong cùng giao dịch với thay đổi dữ liệu.
    /// Người liên hệ dùng lại QuanLyKhachHangDAL (LayNguoiLienHe, LuuNguoiLienHe, XoaNguoiLienHe): các hàm đó đều
    /// lọc theo MAKH nên không đụng tới người liên hệ của đơn vị khác.
    /// </summary>
    public static class ThongTinDonViGiaoDucDAL
    {
        private const string KhongTimThay = "Không tìm thấy thông tin đơn vị. Hãy làm mới trang.";

        /// <summary>Một dòng thông tin đơn vị kèm nhân viên kinh doanh phụ trách (rỗng nếu không có đơn vị).</summary>
        public static DataTable LayDonVi(int maKh)
        {
            return DataProvider.ExecuteQuery(
                "SELECT k.MAKH, k.MAKHNOIBO, k.TENDONVI, k.LOAIDONVI, k.CAPHOC, k.MASOTHUE, k.DIACHI, k.TINHTHANH, " +
                "       k.SDT, k.EMAIL, k.TRANGTHAI, k.NGAYTAO, " +
                "       nv.HOTEN AS TEN_NV, nv.SDT AS SDT_NV, nv.EMAILCONGVIEC AS EMAIL_NV " +
                "FROM KHACHHANG k " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = k.MANV " +
                "WHERE k.MAKH = @kh",
                new SqlParameter("@kh", SqlDbType.Int) { Value = maKh });
        }

        /// <summary>Cập nhật các trường khách hàng được phép sửa; ghi NHATKY (giá trị cũ / mới) cùng giao dịch.</summary>
        public static void CapNhatDonVi(int maKh, CapNhatDonViInput d, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenDonVi;
                string cu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TENDONVI, CAPHOC, MASOTHUE, DIACHI, TINHTHANH, SDT, EMAIL FROM KHACHHANG WHERE MAKH = @id",
                    conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maKh);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        tenDonVi = rd.GetString(0);
                        cu = Tom(Chuoi(rd, 1), Chuoi(rd, 2), Chuoi(rd, 3), Chuoi(rd, 4), Chuoi(rd, 5), Chuoi(rd, 6));
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE KHACHHANG SET CAPHOC = @cap, MASOTHUE = @mst, DIACHI = @dc, TINHTHANH = @tinh, " +
                    "SDT = @sdt, EMAIL = @em WHERE MAKH = @id",
                    conn, tran))
                {
                    cmd.Parameters.AddWithValue("@cap", QuanLyKhachHangDAL.Gt(d.CapHoc));
                    cmd.Parameters.AddWithValue("@mst", QuanLyKhachHangDAL.Gt(d.MaSoThue));
                    cmd.Parameters.AddWithValue("@dc", QuanLyKhachHangDAL.Gt(d.DiaChi));
                    cmd.Parameters.AddWithValue("@tinh", QuanLyKhachHangDAL.Gt(d.TinhThanh));
                    cmd.Parameters.AddWithValue("@sdt", QuanLyKhachHangDAL.Gt(d.Sdt));
                    cmd.Parameters.AddWithValue("@em", QuanLyKhachHangDAL.Gt(d.Email));
                    cmd.Parameters.AddWithValue("@id", maKh);
                    if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException(KhongTimThay);
                }

                string moi = Tom(d.CapHoc, d.MaSoThue, d.DiaChi, d.TinhThanh, d.Sdt, d.Email);
                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "KHACHHANG", maKh, cu, moi,
                    "Khách hàng tự cập nhật thông tin đơn vị " + tenDonVi);
            });
        }

        private static string Chuoi(SqlDataReader rd, int i)
        {
            return rd.IsDBNull(i) ? string.Empty : rd.GetString(i);
        }

        private static string Tom(string cap, string mst, string dc, string tinh, string sdt, string email)
        {
            return "CAPHOC=" + cap + "; MASOTHUE=" + mst + "; DIACHI=" + dc + "; TINHTHANH=" + tinh +
                   "; SDT=" + sdt + "; EMAIL=" + email;
        }
    }
}
