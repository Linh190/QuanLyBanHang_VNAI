using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLySanPham (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: SANPHAM, NHOMGIAIPHAP, GOIGIA, COHOI_SANPHAM, CHITIETBAOGIA, CHITIETDONHANG, NHATKY.
    /// Quy tắc (UC28, UC29): mã sản phẩm không trùng; đơn giá không âm; thuế suất 0–100%; mỗi sản phẩm thuộc một nhóm giải pháp.
    /// Sản phẩm đang bán phải thuộc nhóm đang kinh doanh. Sản phẩm không còn bán chuyển sang NGUNG_BAN (không xóa);
    /// chỉ xóa được sản phẩm chưa có gói giá, cơ hội, báo giá hay đơn hàng nào.
    /// Đổi đơn giá mặc định chỉ áp dụng cho báo giá lập sau (chi tiết báo giá / đơn hàng đã lập giữ giá tại thời điểm lập).
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class SanPhamDAL
    {
        public const string DangBan = "DANG_BAN";
        public const string NgungBan = "NGUNG_BAN";

        private const string KhongTimThay = "Không tìm thấy sản phẩm (có thể đã bị xóa). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Toàn bộ sản phẩm kèm thông tin nhóm (theo nhóm rồi theo mã sản phẩm).
        /// SO_GOI = số gói giá; SO_BAOGIA = số báo giá chứa sản phẩm; SO_DONG_DH = số dòng đơn hàng; SO_COHOI = số cơ hội quan tâm.
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT s.MASP, s.MANHOM, n.MAGIAIPHAPNOIBO AS MA_NHOM, n.TENGIAIPHAP AS TEN_NHOM, n.TRANGTHAI AS TT_NHOM, " +
                "       s.MASPNOIBO, s.TENSP, s.LOAISP, s.MOTA, s.DONVITINH, s.DONGIAMACDINH, s.THUESUAT, s.TRANGTHAI, s.NGAYTAO, " +
                "       (SELECT COUNT(*) FROM GOIGIA g WHERE g.MASP = s.MASP) AS SO_GOI, " +
                "       (SELECT COUNT(DISTINCT c.MABG) FROM CHITIETBAOGIA c WHERE c.MASP = s.MASP) AS SO_BAOGIA, " +
                "       (SELECT COUNT(*) FROM CHITIETDONHANG d WHERE d.MASP = s.MASP) AS SO_DONG_DH, " +
                "       (SELECT COUNT(*) FROM COHOI_SANPHAM x WHERE x.MASP = s.MASP) AS SO_COHOI " +
                "FROM SANPHAM s " +
                "JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "ORDER BY n.MAGIAIPHAPNOIBO, s.MASPNOIBO");
        }

        /// <summary>Các nhóm giải pháp để lọc / chọn (đang kinh doanh lên trước).</summary>
        public static DataTable LayNhom()
        {
            return DataProvider.ExecuteQuery(
                "SELECT MANHOM, MAGIAIPHAPNOIBO, TENGIAIPHAP, TRANGTHAI FROM NHOMGIAIPHAP " +
                "ORDER BY CASE WHEN TRANGTHAI = 'DANG_KINH_DOANH' THEN 0 ELSE 1 END, MAGIAIPHAPNOIBO");
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Thêm sản phẩm; trả về MASP vừa tạo. Ném InvalidOperationException nếu trùng mã hoặc nhóm không hợp lệ.</summary>
        public static int Them(SanPhamInput p, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                KiemTraNhom(conn, tran, p.MaNhom, p.TrangThai);
                KiemTraTrungMa(conn, tran, p.MaNoiBo, 0);

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO SANPHAM (MANHOM, MASPNOIBO, TENSP, LOAISP, MOTA, DONVITINH, DONGIAMACDINH, THUESUAT, TRANGTHAI) " +
                    "OUTPUT INSERTED.MASP VALUES (@nhom, @ma, @ten, @loai, @mt, @dvt, @gia, @thue, @tt)", conn, tran))
                {
                    GanThamSo(cmd, p);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "SANPHAM", maMoi,
                    null, Json(p), Cat("Thêm sản phẩm " + p.MaNoiBo + " – " + p.TenSp));
            });
            return maMoi;
        }

        /// <summary>Cập nhật toàn bộ thông tin sản phẩm (kể cả nhóm, loại, đơn giá mặc định, thuế suất, trạng thái).</summary>
        public static void Sua(SanPhamInput p, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SanPhamInput cu = DocHienTai(conn, tran, p.MaSp);
                if (cu == null) throw new InvalidOperationException(KhongTimThay);

                KiemTraNhom(conn, tran, p.MaNhom, p.TrangThai);
                KiemTraTrungMa(conn, tran, p.MaNoiBo, p.MaSp);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE SANPHAM SET MANHOM = @nhom, MASPNOIBO = @ma, TENSP = @ten, LOAISP = @loai, MOTA = @mt, " +
                    "       DONVITINH = @dvt, DONGIAMACDINH = @gia, THUESUAT = @thue, TRANGTHAI = @tt WHERE MASP = @id", conn, tran))
                {
                    GanThamSo(cmd, p);
                    cmd.Parameters.AddWithValue("@id", p.MaSp);
                    cmd.ExecuteNonQuery();
                }

                string cu_json = Json(cu);
                string moi_json = Json(p);
                if (cu_json == moi_json) return;      // không có thay đổi: không ghi nhật ký

                string ghiChu = "Cập nhật sản phẩm " + p.MaNoiBo;
                if (cu.DonGiaMacDinh != p.DonGiaMacDinh)
                    ghiChu += ", đơn giá mặc định " + cu.DonGiaMacDinh.ToString("N0", CultureInfo.InvariantCulture)
                              + " → " + p.DonGiaMacDinh.ToString("N0", CultureInfo.InvariantCulture);
                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "SANPHAM", p.MaSp, cu_json, moi_json, Cat(ghiChu));
            });
        }

        /// <summary>Ngừng bán (ngungBan = true) hoặc bán lại (false) một sản phẩm. Bán lại yêu cầu nhóm đang kinh doanh.</summary>
        public static void DoiTrangThai(int maSp, bool ngungBan, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SanPhamInput sp = DocHienTai(conn, tran, maSp);
                if (sp == null) throw new InvalidOperationException(KhongTimThay);

                string ttMoi = ngungBan ? NgungBan : DangBan;
                if (sp.TrangThai == ttMoi)
                    throw new InvalidOperationException(ngungBan
                        ? "Sản phẩm đã ngừng bán rồi. Hãy làm mới danh sách."
                        : "Sản phẩm đang bán rồi. Hãy làm mới danh sách.");

                if (!ngungBan) KiemTraNhom(conn, tran, sp.MaNhom, DangBan);

                using (SqlCommand cmd = new SqlCommand("UPDATE SANPHAM SET TRANGTHAI = @tt WHERE MASP = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@tt", ttMoi);
                    cmd.Parameters.AddWithValue("@id", maSp);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, ngungBan ? "NGUNG" : "KICH_HOAT", "SANPHAM", maSp,
                    "{\"TRANGTHAI\":\"" + sp.TrangThai + "\"}", "{\"TRANGTHAI\":\"" + ttMoi + "\"}",
                    Cat((ngungBan ? "Ngừng bán sản phẩm " : "Bán lại sản phẩm ") + sp.MaNoiBo));
            });
        }

        /// <summary>Xóa sản phẩm chưa có gói giá, cơ hội, báo giá hay đơn hàng nào. Ngược lại phải chuyển sang ngừng bán.</summary>
        public static void Xoa(int maSp, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SanPhamInput sp = DocHienTai(conn, tran, maSp);
                if (sp == null) throw new InvalidOperationException(KhongTimThay);

                int soThamChieu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT (SELECT COUNT(*) FROM GOIGIA WHERE MASP = @id) " +
                    "     + (SELECT COUNT(*) FROM COHOI_SANPHAM WHERE MASP = @id) " +
                    "     + (SELECT COUNT(*) FROM CHITIETBAOGIA WHERE MASP = @id) " +
                    "     + (SELECT COUNT(*) FROM CHITIETDONHANG WHERE MASP = @id)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maSp);
                    soThamChieu = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (soThamChieu > 0)
                    throw new InvalidOperationException(
                        "Sản phẩm đã có gói giá, cơ hội, báo giá hoặc đơn hàng liên quan nên không xóa được. " +
                        "Hãy chuyển sang ngừng bán.");

                using (SqlCommand cmd = new SqlCommand("DELETE FROM SANPHAM WHERE MASP = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maSp);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "SANPHAM", maSp,
                    Json(sp), null, Cat("Xóa sản phẩm " + sp.MaNoiBo + " – " + sp.TenSp));
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════

        /// <summary>Đọc sản phẩm hiện tại và khóa dòng (UPDLOCK); null nếu không tồn tại.</summary>
        private static SanPhamInput DocHienTai(SqlConnection conn, SqlTransaction tran, int maSp)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MANHOM, MASPNOIBO, TENSP, LOAISP, MOTA, DONVITINH, DONGIAMACDINH, THUESUAT, TRANGTHAI " +
                "FROM SANPHAM WITH (UPDLOCK, ROWLOCK) WHERE MASP = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maSp);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new SanPhamInput
                    {
                        MaSp = maSp,
                        MaNhom = rd.GetInt32(0),
                        MaNoiBo = rd.GetString(1),
                        TenSp = rd.GetString(2),
                        Loai = rd.GetString(3),
                        MoTa = rd.IsDBNull(4) ? string.Empty : rd.GetString(4),
                        DonViTinh = rd.IsDBNull(5) ? string.Empty : rd.GetString(5),
                        DonGiaMacDinh = rd.GetDecimal(6),
                        ThueSuat = rd.GetDecimal(7),
                        TrangThai = rd.GetString(8)
                    };
                }
            }
        }

        /// <summary>Nhóm phải tồn tại; sản phẩm ở trạng thái đang bán thì nhóm phải đang kinh doanh.</summary>
        private static void KiemTraNhom(SqlConnection conn, SqlTransaction tran, int maNhom, string trangThaiSp)
        {
            string ma, ten, tt;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MAGIAIPHAPNOIBO, TENGIAIPHAP, TRANGTHAI FROM NHOMGIAIPHAP WHERE MANHOM = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maNhom);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("Nhóm giải pháp đã chọn không còn tồn tại. Hãy chọn nhóm khác.");
                    ma = rd.GetString(0);
                    ten = rd.GetString(1);
                    tt = rd.GetString(2);
                }
            }
            if (trangThaiSp == DangBan && tt != "DANG_KINH_DOANH")
                throw new InvalidOperationException("Nhóm “" + ten + "” (" + ma + ") đã ngừng kinh doanh nên sản phẩm không thể ở trạng thái đang bán. " +
                                                    "Hãy kinh doanh lại nhóm hoặc chọn nhóm khác.");
        }

        private static void KiemTraTrungMa(SqlConnection conn, SqlTransaction tran, string ma, int boQuaMaSp)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM SANPHAM WHERE MASPNOIBO = @ma AND MASP <> @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@id", boQuaMaSp);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Mã sản phẩm “" + ma + "” đã tồn tại. Hãy nhập mã khác.");
            }
        }

        private static void GanThamSo(SqlCommand cmd, SanPhamInput p)
        {
            cmd.Parameters.AddWithValue("@nhom", p.MaNhom);
            cmd.Parameters.AddWithValue("@ma", p.MaNoiBo);
            cmd.Parameters.AddWithValue("@ten", p.TenSp);
            cmd.Parameters.AddWithValue("@loai", p.Loai);
            cmd.Parameters.AddWithValue("@mt", string.IsNullOrEmpty(p.MoTa) ? (object)DBNull.Value : p.MoTa);
            cmd.Parameters.AddWithValue("@dvt", string.IsNullOrEmpty(p.DonViTinh) ? (object)DBNull.Value : p.DonViTinh);
            cmd.Parameters.AddWithValue("@gia", p.DonGiaMacDinh);
            cmd.Parameters.AddWithValue("@thue", p.ThueSuat);
            cmd.Parameters.AddWithValue("@tt", p.TrangThai);
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }

        /// <summary>JSON gọn cho cột giá trị cũ / mới của NHATKY (so sánh chuỗi này để biết có thay đổi hay không).</summary>
        private static string Json(SanPhamInput p)
        {
            StringBuilder sb = new StringBuilder("{");
            ThemTruong(sb, "MANHOM", p.MaNhom.ToString(CultureInfo.InvariantCulture), false);
            ThemTruong(sb, "MASPNOIBO", p.MaNoiBo, true);
            ThemTruong(sb, "TENSP", p.TenSp, true);
            ThemTruong(sb, "LOAISP", p.Loai, true);
            ThemTruong(sb, "MOTA", p.MoTa ?? string.Empty, true);
            ThemTruong(sb, "DONVITINH", p.DonViTinh ?? string.Empty, true);
            ThemTruong(sb, "DONGIAMACDINH", p.DonGiaMacDinh.ToString("0.##", CultureInfo.InvariantCulture), false);
            ThemTruong(sb, "THUESUAT", p.ThueSuat.ToString("0.##", CultureInfo.InvariantCulture), false);
            ThemTruong(sb, "TRANGTHAI", p.TrangThai, true);
            return sb.Append("}").ToString();
        }

        private static void ThemTruong(StringBuilder sb, string khoa, string giaTri, bool laChuoi)
        {
            if (sb.Length > 1) sb.Append(",");
            sb.Append("\"").Append(khoa).Append("\":");
            if (!laChuoi) { sb.Append(giaTri); return; }
            sb.Append("\"")
              .Append((giaTri ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n"))
              .Append("\"");
        }
    }
}
