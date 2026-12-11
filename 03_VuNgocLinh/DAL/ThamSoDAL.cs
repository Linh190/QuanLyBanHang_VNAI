using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>Một thay đổi của một tham số hệ thống.</summary>
    public sealed class ThamSoThayDoi
    {
        public string Ten;        // THAMSO_HETHONG.TENTHAMSO
        public string GiaTriMoi;
        /// <summary>Giá trị lúc form tải (null = tham số chưa có trong CSDL). Dùng để phát hiện người khác vừa sửa.</summary>
        public string GiaTriCu;
        public string MoTa;       // chỉ dùng khi phải tạo mới dòng tham số
    }

    /// <summary>
    /// Truy vấn / thao tác cho trang frmThamSoHeThong (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: THAMSO_HETHONG(TENTHAMSO, GIATRI, MOTA), NHATKY.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class ThamSoDAL
    {
        public static DataTable LayTatCa()
        {
            return DataProvider.ExecuteQuery(
                "SELECT TENTHAMSO, GIATRI, MOTA FROM THAMSO_HETHONG ORDER BY TENTHAMSO");
        }

        /// <summary>
        /// Lưu các thay đổi trong MỘT giao dịch (hoặc tất cả, hoặc không gì cả).
        /// Ném InvalidOperationException nếu giá trị hiện tại trong CSDL khác giá trị lúc form tải
        /// (người khác vừa thay đổi) để không ghi đè mất thay đổi của họ.
        /// </summary>
        public static void Luu(IList<ThamSoThayDoi> ds, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                foreach (ThamSoThayDoi d in ds)
                {
                    string hienTai = null;
                    bool co;

                    // UPDLOCK + HOLDLOCK: khóa dòng đang đọc để không ai chen vào giữa lúc kiểm tra và ghi
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT GIATRI FROM THAMSO_HETHONG WITH (UPDLOCK, HOLDLOCK) WHERE TENTHAMSO = @t", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@t", d.Ten);
                        object o = cmd.ExecuteScalar();
                        co = o != null;
                        if (co && o != DBNull.Value) hienTai = Convert.ToString(o);
                    }

                    if (!string.Equals(hienTai, d.GiaTriCu, StringComparison.Ordinal))
                        throw new InvalidOperationException(
                            "Tham số " + d.Ten + " vừa được thay đổi bởi người khác. Hãy làm mới rồi thử lại.");

                    if (co)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE THAMSO_HETHONG SET GIATRI = @v WHERE TENTHAMSO = @t", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@v", d.GiaTriMoi);
                            cmd.Parameters.AddWithValue("@t", d.Ten);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO THAMSO_HETHONG (TENTHAMSO, GIATRI, MOTA) VALUES (@t, @v, @m)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@t", d.Ten);
                            cmd.Parameters.AddWithValue("@v", d.GiaTriMoi);
                            cmd.Parameters.AddWithValue("@m", string.IsNullOrEmpty(d.MoTa) ? (object)DBNull.Value : d.MoTa);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    GhiNhatKy(conn, tran, nguoiThucHien, co ? "SUA" : "THEM", "THAMSO_HETHONG",
                        co ? d.Ten + "=" + hienTai : null,
                        d.Ten + "=" + d.GiaTriMoi,
                        (co ? "Đổi tham số hệ thống " : "Tạo tham số hệ thống ") + d.Ten);
                }
            });
        }

        private static void GhiNhatKy(SqlConnection conn, SqlTransaction tran, int? nguoiThucHien,
                                      string hanhDong, string doiTuong, string cu, string moi, string ghiChu)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, DULIEUCU, DULIEUMOI, GHICHU) " +
                "VALUES (@tk, @hd, @dt, @cu, @moi, @gc)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tk", nguoiThucHien.HasValue ? (object)nguoiThucHien.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@hd", hanhDong);
                cmd.Parameters.AddWithValue("@dt", doiTuong);
                cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cu) ? (object)DBNull.Value : cu);
                cmd.Parameters.AddWithValue("@moi", string.IsNullOrEmpty(moi) ? (object)DBNull.Value : moi);
                cmd.Parameters.AddWithValue("@gc", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
