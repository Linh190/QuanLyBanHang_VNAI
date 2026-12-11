using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyNhomGiaiPhap (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: NHOMGIAIPHAP, SANPHAM, CHITIETBAOGIA, NHATKY.
    /// Quy tắc: mã nhóm không trùng; nhóm không còn kinh doanh chuyển sang NGUNG (không xóa);
    /// chỉ xóa được nhóm chưa có sản phẩm nào. Ngừng kinh doanh nhóm sẽ ngừng bán luôn các sản phẩm đang bán của nhóm.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class NhomGiaiPhapDAL
    {
        public const string DangKinhDoanh = "DANG_KINH_DOANH";
        public const string Ngung = "NGUNG";

        private const string KhongTimThay = "Không tìm thấy nhóm giải pháp (có thể đã bị xóa). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Toàn bộ nhóm giải pháp (đang kinh doanh lên trước, rồi theo mã).
        /// SO_SP = số sản phẩm của nhóm, SO_SP_DANG_BAN = số sản phẩm đang bán,
        /// SO_BAOGIA = số báo giá có chứa sản phẩm thuộc nhóm (nhóm đã phát sinh giao dịch).
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT n.MANHOM, n.MAGIAIPHAPNOIBO, n.TENGIAIPHAP, n.MOTA, n.TRANGTHAI, n.NGAYTAO, " +
                "       (SELECT COUNT(*) FROM SANPHAM s WHERE s.MANHOM = n.MANHOM) AS SO_SP, " +
                "       (SELECT COUNT(*) FROM SANPHAM s WHERE s.MANHOM = n.MANHOM AND s.TRANGTHAI = 'DANG_BAN') AS SO_SP_DANG_BAN, " +
                "       (SELECT COUNT(DISTINCT c.MABG) FROM CHITIETBAOGIA c " +
                "         JOIN SANPHAM s ON s.MASP = c.MASP WHERE s.MANHOM = n.MANHOM) AS SO_BAOGIA " +
                "FROM NHOMGIAIPHAP n " +
                "ORDER BY CASE WHEN n.TRANGTHAI = 'DANG_KINH_DOANH' THEN 0 ELSE 1 END, n.MAGIAIPHAPNOIBO");
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Thêm nhóm giải pháp; trả về MANHOM vừa tạo. Ném InvalidOperationException nếu trùng mã.</summary>
        public static int Them(NhomGiaiPhapInput n, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                KiemTraTrungMa(conn, tran, n.MaNoiBo, 0);

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NHOMGIAIPHAP (MAGIAIPHAPNOIBO, TENGIAIPHAP, MOTA, TRANGTHAI) " +
                    "OUTPUT INSERTED.MANHOM VALUES (@ma, @ten, @mt, @tt)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ma", n.MaNoiBo);
                    cmd.Parameters.AddWithValue("@ten", n.TenGiaiPhap);
                    cmd.Parameters.AddWithValue("@mt", string.IsNullOrEmpty(n.MoTa) ? (object)DBNull.Value : n.MoTa);
                    cmd.Parameters.AddWithValue("@tt", n.TrangThai);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "NHOMGIAIPHAP", maMoi,
                    null, Json(n.MaNoiBo, n.TenGiaiPhap, n.MoTa, n.TrangThai),
                    Cat("Thêm nhóm giải pháp " + n.MaNoiBo + " – " + n.TenGiaiPhap));
            });
            return maMoi;
        }

        /// <summary>
        /// Cập nhật mã, tên, mô tả, trạng thái của nhóm. Nếu trạng thái đổi sang NGUNG thì ngừng bán luôn
        /// các sản phẩm đang bán của nhóm (cùng giao dịch).
        /// </summary>
        public static void Sua(NhomGiaiPhapInput n, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string maCu, tenCu, moTaCu, ttCu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MAGIAIPHAPNOIBO, TENGIAIPHAP, MOTA, TRANGTHAI FROM NHOMGIAIPHAP WITH (UPDLOCK, ROWLOCK) " +
                    "WHERE MANHOM = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", n.MaNhom);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        maCu = rd.GetString(0);
                        tenCu = rd.GetString(1);
                        moTaCu = rd.IsDBNull(2) ? string.Empty : rd.GetString(2);
                        ttCu = rd.GetString(3);
                    }
                }

                KiemTraTrungMa(conn, tran, n.MaNoiBo, n.MaNhom);

                bool doiThongTin = maCu != n.MaNoiBo || tenCu != n.TenGiaiPhap || moTaCu != (n.MoTa ?? string.Empty);
                if (doiThongTin)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE NHOMGIAIPHAP SET MAGIAIPHAPNOIBO = @ma, TENGIAIPHAP = @ten, MOTA = @mt WHERE MANHOM = @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@ma", n.MaNoiBo);
                        cmd.Parameters.AddWithValue("@ten", n.TenGiaiPhap);
                        cmd.Parameters.AddWithValue("@mt", string.IsNullOrEmpty(n.MoTa) ? (object)DBNull.Value : n.MoTa);
                        cmd.Parameters.AddWithValue("@id", n.MaNhom);
                        cmd.ExecuteNonQuery();
                    }

                    QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "NHOMGIAIPHAP", n.MaNhom,
                        Json(maCu, tenCu, moTaCu, ttCu), Json(n.MaNoiBo, n.TenGiaiPhap, n.MoTa, ttCu),
                        Cat("Cập nhật nhóm giải pháp " + n.MaNoiBo));
                }

                if (n.TrangThai != ttCu)
                    DatTrangThai(conn, tran, n.MaNhom, n.MaNoiBo, n.TrangThai == Ngung, nguoiThucHien);
            });
        }

        /// <summary>
        /// Ngừng kinh doanh (ngung = true) hoặc kinh doanh lại (ngung = false) một nhóm.
        /// Ngừng kinh doanh kéo theo ngừng bán các sản phẩm đang bán của nhóm; kinh doanh lại không tự bán lại sản phẩm.
        /// </summary>
        public static void DoiTrangThai(int maNhom, bool ngung, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ma, tt;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MAGIAIPHAPNOIBO, TRANGTHAI FROM NHOMGIAIPHAP WITH (UPDLOCK, ROWLOCK) WHERE MANHOM = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNhom);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        ma = rd.GetString(0);
                        tt = rd.GetString(1);
                    }
                }

                string ttMoi = ngung ? Ngung : DangKinhDoanh;
                if (tt == ttMoi)
                    throw new InvalidOperationException(ngung
                        ? "Nhóm giải pháp đã ngừng kinh doanh rồi. Hãy làm mới danh sách."
                        : "Nhóm giải pháp đang kinh doanh rồi. Hãy làm mới danh sách.");

                DatTrangThai(conn, tran, maNhom, ma, ngung, nguoiThucHien);
            });
        }

        /// <summary>Xóa nhóm giải pháp chưa có sản phẩm nào. Nhóm đã có sản phẩm thì phải chuyển sang ngừng kinh doanh.</summary>
        public static void Xoa(int maNhom, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ma, ten;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MAGIAIPHAPNOIBO, TENGIAIPHAP FROM NHOMGIAIPHAP WITH (UPDLOCK, ROWLOCK) WHERE MANHOM = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNhom);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        ma = rd.GetString(0);
                        ten = rd.GetString(1);
                    }
                }

                int soSp;
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SANPHAM WHERE MANHOM = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNhom);
                    soSp = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (soSp > 0)
                    throw new InvalidOperationException("Nhóm còn " + soSp + " sản phẩm nên không xóa được. " +
                                                        "Hãy chuyển nhóm sang ngừng kinh doanh.");

                using (SqlCommand cmd = new SqlCommand("DELETE FROM NHOMGIAIPHAP WHERE MANHOM = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNhom);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "NHOMGIAIPHAP", maNhom,
                    Json(ma, ten, null, null), null, Cat("Xóa nhóm giải pháp " + ma + " – " + ten));
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════

        private static void KiemTraTrungMa(SqlConnection conn, SqlTransaction tran, string ma, int boQuaMaNhom)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM NHOMGIAIPHAP WHERE MAGIAIPHAPNOIBO = @ma AND MANHOM <> @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@id", boQuaMaNhom);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Mã nhóm giải pháp “" + ma + "” đã tồn tại. Hãy nhập mã khác.");
            }
        }

        /// <summary>Đặt trạng thái nhóm (trong giao dịch có sẵn): NGUNG kéo theo ngừng bán sản phẩm đang bán; ghi NHATKY.</summary>
        private static void DatTrangThai(SqlConnection conn, SqlTransaction tran, int maNhom, string ma, bool ngung, int? nguoiThucHien)
        {
            string ttMoi = ngung ? Ngung : DangKinhDoanh;
            string ttCu = ngung ? DangKinhDoanh : Ngung;

            using (SqlCommand cmd = new SqlCommand("UPDATE NHOMGIAIPHAP SET TRANGTHAI = @tt WHERE MANHOM = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@tt", ttMoi);
                cmd.Parameters.AddWithValue("@id", maNhom);
                cmd.ExecuteNonQuery();
            }

            int soNgungBan = 0;
            if (ngung)
            {
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE SANPHAM SET TRANGTHAI = 'NGUNG_BAN' WHERE MANHOM = @id AND TRANGTHAI = 'DANG_BAN'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maNhom);
                    soNgungBan = cmd.ExecuteNonQuery();
                }
            }

            string ghiChu = ngung
                ? "Ngừng kinh doanh nhóm giải pháp " + ma + (soNgungBan > 0 ? ", ngừng bán " + soNgungBan + " sản phẩm đang bán của nhóm" : string.Empty)
                : "Kinh doanh lại nhóm giải pháp " + ma;
            QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, ngung ? "NGUNG" : "KICH_HOAT", "NHOMGIAIPHAP", maNhom,
                "{\"TRANGTHAI\":\"" + ttCu + "\"}", "{\"TRANGTHAI\":\"" + ttMoi + "\"}", Cat(ghiChu));
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }

        /// <summary>JSON gọn cho cột giá trị cũ / mới của NHATKY; bỏ qua trường null.</summary>
        private static string Json(string ma, string ten, string moTa, string trangThai)
        {
            StringBuilder sb = new StringBuilder("{");
            Them(sb, "MAGIAIPHAPNOIBO", ma);
            Them(sb, "TENGIAIPHAP", ten);
            Them(sb, "MOTA", moTa);
            Them(sb, "TRANGTHAI", trangThai);
            return sb.Append("}").ToString();
        }

        private static void Them(StringBuilder sb, string khoa, string giaTri)
        {
            if (giaTri == null) return;
            if (sb.Length > 1) sb.Append(",");
            sb.Append("\"").Append(khoa).Append("\":\"")
              .Append(giaTri.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n"))
              .Append("\"");
        }
    }
}
