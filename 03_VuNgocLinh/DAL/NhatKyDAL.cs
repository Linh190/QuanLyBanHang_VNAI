using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>Điều kiện lọc nhật ký (null / rỗng = không lọc theo tiêu chí đó).</summary>
    public sealed class LocNhatKy
    {
        public DateTime? TuNgay;            // tính từ 00:00 của ngày này
        public DateTime? DenNgay;           // gồm cả ngày này (so sánh < DenNgay + 1 ngày)
        public int? MaTaiKhoan;             // MATK; -1 = chỉ các dòng không xác định được tài khoản
        public string HanhDong;
        public string DoiTuong;
        public string TuKhoa;
        public bool ChiCanhBao;
    }

    /// <summary>
    /// Truy vấn cho trang frmNhatKyHeThong (QT 1.1.2.15, 1.1.2.16). Bảng dùng: NHATKY, TAIKHOAN.
    /// Chỉ ĐỌC: nhật ký không được sửa hay xóa từ giao diện.
    /// </summary>
    public static class NhatKyDAL
    {
        /// <summary>Các hành động coi là đáng chú ý (cùng danh sách dùng cho bộ lọc "Chỉ cảnh báo").</summary>
        public static readonly string[] HanhDongCanhBao =
            { "DANG_NHAP_THAT_BAI", "KHOA_TAI_KHOAN", "XOA", "TU_CHOI", "THU_HOI_QUYEN" };

        private static string XayDungWhere(LocNhatKy loc, List<SqlParameter> ps)
        {
            List<string> dk = new List<string>();

            if (loc.TuNgay.HasValue)
            {
                dk.Add("nk.THOIGIAN >= @tu");
                ps.Add(new SqlParameter("@tu", SqlDbType.DateTime2) { Value = loc.TuNgay.Value.Date });
            }
            if (loc.DenNgay.HasValue)
            {
                dk.Add("nk.THOIGIAN < @den");
                ps.Add(new SqlParameter("@den", SqlDbType.DateTime2) { Value = loc.DenNgay.Value.Date.AddDays(1) });
            }
            if (loc.MaTaiKhoan.HasValue)
            {
                if (loc.MaTaiKhoan.Value < 0) dk.Add("nk.MATK IS NULL");
                else
                {
                    dk.Add("nk.MATK = @matk");
                    ps.Add(new SqlParameter("@matk", loc.MaTaiKhoan.Value));
                }
            }
            if (!string.IsNullOrEmpty(loc.HanhDong))
            {
                dk.Add("nk.HANHDONG = @hd");
                ps.Add(new SqlParameter("@hd", SqlDbType.VarChar, 30) { Value = loc.HanhDong });
            }
            if (!string.IsNullOrEmpty(loc.DoiTuong))
            {
                dk.Add("nk.DOITUONGTACDONG = @dt");
                ps.Add(new SqlParameter("@dt", SqlDbType.VarChar, 100) { Value = loc.DoiTuong });
            }
            if (!string.IsNullOrWhiteSpace(loc.TuKhoa))
            {
                dk.Add("(nk.GHICHU LIKE @kw ESCAPE '\\' OR nk.DOITUONGTACDONG LIKE @kw ESCAPE '\\' " +
                       "OR tk.TENDANGNHAP LIKE @kw ESCAPE '\\' OR CAST(nk.MABANGHITACDONG AS NVARCHAR(30)) LIKE @kw ESCAPE '\\')");
                ps.Add(new SqlParameter("@kw", SqlDbType.NVarChar, 300) { Value = "%" + ThoatLike(loc.TuKhoa.Trim()) + "%" });
            }
            if (loc.ChiCanhBao)
            {
                List<string> tenPs = new List<string>();
                for (int i = 0; i < HanhDongCanhBao.Length; i++)
                {
                    tenPs.Add("@cb" + i);
                    ps.Add(new SqlParameter("@cb" + i, SqlDbType.VarChar, 30) { Value = HanhDongCanhBao[i] });
                }
                dk.Add("nk.HANHDONG IN (" + string.Join(", ", tenPs) + ")");
            }

            return dk.Count == 0 ? string.Empty : " WHERE " + string.Join(" AND ", dk);
        }

        private static string ThoatLike(string s)
        {
            return s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
        }

        private const string Tu =
            " FROM NHATKY nk LEFT JOIN TAIKHOAN tk ON tk.MATK = nk.MATK";

        /// <summary>Một trang nhật ký (mới nhất trước). Cột TONG = tổng số dòng khớp bộ lọc.</summary>
        public static DataTable LayTrang(LocNhatKy loc, int trang, int soDong)
        {
            if (trang < 1) trang = 1;
            if (soDong < 1) soDong = 50;

            List<SqlParameter> ps = new List<SqlParameter>();
            string where = XayDungWhere(loc, ps);
            ps.Add(new SqlParameter("@off", (trang - 1) * soDong));
            ps.Add(new SqlParameter("@n", soDong));

            return DataProvider.ExecuteQuery(
                "SELECT nk.MANK, nk.THOIGIAN, nk.MATK, tk.TENDANGNHAP, nk.HANHDONG, nk.DOITUONGTACDONG, " +
                "       nk.MABANGHITACDONG, nk.GHICHU, " +
                "       CASE WHEN nk.DULIEUCU IS NULL AND nk.DULIEUMOI IS NULL THEN 0 ELSE 1 END AS CO_DU_LIEU, " +
                "       COUNT(*) OVER() AS TONG " +
                Tu + where +
                " ORDER BY nk.THOIGIAN DESC, nk.MANK DESC OFFSET @off ROWS FETCH NEXT @n ROWS ONLY",
                ps.ToArray());
        }

        /// <summary>Tổng số dòng khớp bộ lọc (dùng khi trang yêu cầu vượt quá số trang, nên cần đếm riêng).</summary>
        public static int Dem(LocNhatKy loc)
        {
            List<SqlParameter> ps = new List<SqlParameter>();
            string where = XayDungWhere(loc, ps);
            object v = DataProvider.ExecuteScalar("SELECT COUNT(*) " + Tu + where, ps.ToArray());
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        /// <summary>Toàn bộ dòng khớp bộ lọc để xuất tệp (giới hạn tối đa).</summary>
        public static DataTable LayDeXuat(LocNhatKy loc, int toiDa)
        {
            List<SqlParameter> ps = new List<SqlParameter>();
            string where = XayDungWhere(loc, ps);
            ps.Add(new SqlParameter("@max", toiDa));
            return DataProvider.ExecuteQuery(
                "SELECT TOP (@max) nk.MANK, nk.THOIGIAN, tk.TENDANGNHAP, nk.HANHDONG, nk.DOITUONGTACDONG, " +
                "       nk.MABANGHITACDONG, nk.GHICHU, nk.DULIEUCU, nk.DULIEUMOI " +
                Tu + where + " ORDER BY nk.THOIGIAN DESC, nk.MANK DESC",
                ps.ToArray());
        }

        /// <summary>Dữ liệu cũ / mới (NVARCHAR(MAX)) của một dòng, tải khi người dùng chọn dòng.</summary>
        public static DataTable LayChiTiet(long mank)
        {
            return DataProvider.ExecuteQuery(
                "SELECT nk.MANK, nk.THOIGIAN, tk.TENDANGNHAP, nk.HANHDONG, nk.DOITUONGTACDONG, " +
                "       nk.MABANGHITACDONG, nk.GHICHU, nk.DULIEUCU, nk.DULIEUMOI " +
                Tu + " WHERE nk.MANK = @id",
                new SqlParameter("@id", mank));
        }

        public static DataTable LayTaiKhoan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT tk.MATK, tk.TENDANGNHAP FROM TAIKHOAN tk " +
                "WHERE EXISTS (SELECT 1 FROM NHATKY nk WHERE nk.MATK = tk.MATK) " +
                "ORDER BY tk.TENDANGNHAP");
        }

        public static DataTable LayHanhDong()
        {
            return DataProvider.ExecuteQuery("SELECT DISTINCT HANHDONG FROM NHATKY ORDER BY HANHDONG");
        }

        public static DataTable LayDoiTuong()
        {
            return DataProvider.ExecuteQuery(
                "SELECT DISTINCT DOITUONGTACDONG FROM NHATKY WHERE DOITUONGTACDONG IS NOT NULL ORDER BY DOITUONGTACDONG");
        }
    }
}
