using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyGoiGia (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: GOIGIA, SANPHAM, NHOMGIAIPHAP, CHITIETBAOGIA, CHITIETDONHANG, NHATKY.
    /// Quy tắc (UC30): tên gói không trùng trong cùng sản phẩm; đơn giá không âm; hạn mức giảm giá 0–100%; số học sinh, giáo viên, thời hạn lớn hơn 0 nếu có.
    /// Số học sinh / giáo viên tối đa chỉ dùng cho sản phẩm phần mềm giải pháp (GIAI_PHAP); số Credit bắt buộc và chỉ dùng cho
    /// sản phẩm gói Credit AI (CREDIT_AI). Gói đang áp dụng phải thuộc sản phẩm đang bán.
    /// Gói giá không còn dùng chuyển sang NGUNG (không xóa); chỉ xóa được gói chưa có trong báo giá hay đơn hàng nào.
    /// Đổi đơn giá chỉ áp dụng cho báo giá lập sau (chi tiết báo giá / đơn hàng đã lập giữ giá tại thời điểm lập).
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class GoiGiaDAL
    {
        public const string ApDung = "AP_DUNG";
        public const string Ngung = "NGUNG";

        private const string KhongTimThay = "Không tìm thấy gói giá (có thể đã bị xóa). Hãy làm mới danh sách.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Toàn bộ gói giá kèm thông tin sản phẩm và nhóm (theo nhóm, sản phẩm rồi đơn giá).
        /// SO_BAOGIA = số báo giá có dùng gói; SO_DONG_DH = số dòng đơn hàng có dùng gói.
        /// </summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(
                "SELECT g.MAGOIGIA, g.MASP, g.TENGOI, g.SOHOCSINHTOIDA, g.SOGIAOVIENTOIDA, g.THOIHANTHANG, g.SOCREDIT, " +
                "       g.DONGIA, g.HANMUCGIAMGIA, g.TRANGTHAI, " +
                "       s.MASPNOIBO, s.TENSP, s.LOAISP, s.TRANGTHAI AS TT_SP, n.TENGIAIPHAP AS TEN_NHOM, " +
                "       (SELECT COUNT(DISTINCT c.MABG) FROM CHITIETBAOGIA c WHERE c.MAGOIGIA = g.MAGOIGIA) AS SO_BAOGIA, " +
                "       (SELECT COUNT(*) FROM CHITIETDONHANG d WHERE d.MAGOIGIA = g.MAGOIGIA) AS SO_DONG_DH " +
                "FROM GOIGIA g " +
                "JOIN SANPHAM s ON s.MASP = g.MASP " +
                "JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "ORDER BY n.MAGIAIPHAPNOIBO, s.MASPNOIBO, g.DONGIA, g.TENGOI");
        }

        /// <summary>Các sản phẩm để lọc / chọn (đang bán lên trước).</summary>
        public static DataTable LaySanPham()
        {
            return DataProvider.ExecuteQuery(
                "SELECT s.MASP, s.MASPNOIBO, s.TENSP, s.LOAISP, s.TRANGTHAI, n.TENGIAIPHAP AS TEN_NHOM " +
                "FROM SANPHAM s JOIN NHOMGIAIPHAP n ON n.MANHOM = s.MANHOM " +
                "ORDER BY CASE WHEN s.TRANGTHAI = 'DANG_BAN' THEN 0 ELSE 1 END, n.MAGIAIPHAPNOIBO, s.MASPNOIBO");
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Thêm gói giá; trả về MAGOIGIA vừa tạo. Ném InvalidOperationException nếu dữ liệu không hợp lệ với sản phẩm.</summary>
        public static int Them(GoiGiaInput p, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SanPhamInfo sp = DocSanPham(conn, tran, p.MaSp);
                KiemTraVoiSanPham(sp, p);
                KiemTraTrungTen(conn, tran, p.MaSp, p.TenGoi, 0);

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO GOIGIA (MASP, TENGOI, SOHOCSINHTOIDA, SOGIAOVIENTOIDA, THOIHANTHANG, SOCREDIT, DONGIA, HANMUCGIAMGIA, TRANGTHAI) " +
                    "OUTPUT INSERTED.MAGOIGIA VALUES (@sp, @ten, @hs, @gv, @th, @cr, @gia, @hm, @tt)", conn, tran))
                {
                    GanThamSo(cmd, p);
                    cmd.Parameters.AddWithValue("@sp", p.MaSp);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "GOIGIA", maMoi,
                    null, Json(p), Cat("Thêm gói giá " + p.TenGoi + " (sản phẩm " + sp.Ma + ")"));
            });
            return maMoi;
        }

        /// <summary>Cập nhật gói giá (sản phẩm của gói giữ nguyên). p.MaGoi xác định gói cần sửa.</summary>
        public static void Sua(GoiGiaInput p, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                GoiGiaInput cu = DocHienTai(conn, tran, p.MaGoi);
                if (cu == null) throw new InvalidOperationException(KhongTimThay);

                p.MaSp = cu.MaSp;
                SanPhamInfo sp = DocSanPham(conn, tran, cu.MaSp);
                KiemTraVoiSanPham(sp, p);
                KiemTraTrungTen(conn, tran, p.MaSp, p.TenGoi, p.MaGoi);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE GOIGIA SET TENGOI = @ten, SOHOCSINHTOIDA = @hs, SOGIAOVIENTOIDA = @gv, THOIHANTHANG = @th, " +
                    "       SOCREDIT = @cr, DONGIA = @gia, HANMUCGIAMGIA = @hm, TRANGTHAI = @tt WHERE MAGOIGIA = @id", conn, tran))
                {
                    GanThamSo(cmd, p);
                    cmd.Parameters.AddWithValue("@id", p.MaGoi);
                    cmd.ExecuteNonQuery();
                }

                string cuJson = Json(cu);
                string moiJson = Json(p);
                if (cuJson == moiJson) return;      // không có thay đổi: không ghi nhật ký

                string ghiChu = "Cập nhật gói giá " + p.TenGoi;
                if (cu.DonGia != p.DonGia)
                    ghiChu += ", đơn giá " + cu.DonGia.ToString("N0", CultureInfo.InvariantCulture)
                              + " → " + p.DonGia.ToString("N0", CultureInfo.InvariantCulture);
                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "GOIGIA", p.MaGoi, cuJson, moiJson, Cat(ghiChu));
            });
        }

        /// <summary>Ngừng áp dụng (ngung = true) hoặc áp dụng lại (false) một gói giá. Áp dụng lại yêu cầu sản phẩm đang bán.</summary>
        public static void DoiTrangThai(int maGoi, bool ngung, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                GoiGiaInput g = DocHienTai(conn, tran, maGoi);
                if (g == null) throw new InvalidOperationException(KhongTimThay);

                string ttMoi = ngung ? Ngung : ApDung;
                if (g.TrangThai == ttMoi)
                    throw new InvalidOperationException(ngung
                        ? "Gói giá đã ngừng áp dụng rồi. Hãy làm mới danh sách."
                        : "Gói giá đang áp dụng rồi. Hãy làm mới danh sách.");

                if (!ngung)
                {
                    SanPhamInfo sp = DocSanPham(conn, tran, g.MaSp);
                    KiemTraSanPhamDangBan(sp);
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE GOIGIA SET TRANGTHAI = @tt WHERE MAGOIGIA = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@tt", ttMoi);
                    cmd.Parameters.AddWithValue("@id", maGoi);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, ngung ? "NGUNG" : "KICH_HOAT", "GOIGIA", maGoi,
                    "{\"TRANGTHAI\":\"" + g.TrangThai + "\"}", "{\"TRANGTHAI\":\"" + ttMoi + "\"}",
                    Cat((ngung ? "Ngừng áp dụng gói giá " : "Áp dụng lại gói giá ") + g.TenGoi));
            });
        }

        /// <summary>Xóa gói giá chưa có trong báo giá hay đơn hàng nào. Ngược lại phải chuyển sang ngừng áp dụng.</summary>
        public static void Xoa(int maGoi, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                GoiGiaInput g = DocHienTai(conn, tran, maGoi);
                if (g == null) throw new InvalidOperationException(KhongTimThay);

                int soThamChieu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT (SELECT COUNT(*) FROM CHITIETBAOGIA WHERE MAGOIGIA = @id) " +
                    "     + (SELECT COUNT(*) FROM CHITIETDONHANG WHERE MAGOIGIA = @id)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maGoi);
                    soThamChieu = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (soThamChieu > 0)
                    throw new InvalidOperationException(
                        "Gói giá đã có trong báo giá hoặc đơn hàng nên không xóa được. Hãy chuyển sang ngừng áp dụng.");

                using (SqlCommand cmd = new SqlCommand("DELETE FROM GOIGIA WHERE MAGOIGIA = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maGoi);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "XOA", "GOIGIA", maGoi,
                    Json(g), null, Cat("Xóa gói giá " + g.TenGoi));
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════

        private sealed class SanPhamInfo
        {
            public string Ma;
            public string Ten;
            public string Loai;
            public string TrangThai;
        }

        /// <summary>Đọc gói giá hiện tại và khóa dòng (UPDLOCK); null nếu không tồn tại.</summary>
        private static GoiGiaInput DocHienTai(SqlConnection conn, SqlTransaction tran, int maGoi)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MASP, TENGOI, SOHOCSINHTOIDA, SOGIAOVIENTOIDA, THOIHANTHANG, SOCREDIT, DONGIA, HANMUCGIAMGIA, TRANGTHAI " +
                "FROM GOIGIA WITH (UPDLOCK, ROWLOCK) WHERE MAGOIGIA = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maGoi);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new GoiGiaInput
                    {
                        MaGoi = maGoi,
                        MaSp = rd.GetInt32(0),
                        TenGoi = rd.GetString(1),
                        SoHocSinhToiDa = rd.IsDBNull(2) ? (int?)null : rd.GetInt32(2),
                        SoGiaoVienToiDa = rd.IsDBNull(3) ? (int?)null : rd.GetInt32(3),
                        ThoiHanThang = rd.IsDBNull(4) ? (int?)null : rd.GetInt32(4),
                        SoCredit = rd.IsDBNull(5) ? (int?)null : rd.GetInt32(5),
                        DonGia = rd.GetDecimal(6),
                        HanMucGiamGia = rd.GetDecimal(7),
                        TrangThai = rd.GetString(8)
                    };
                }
            }
        }

        private static SanPhamInfo DocSanPham(SqlConnection conn, SqlTransaction tran, int maSp)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MASPNOIBO, TENSP, LOAISP, TRANGTHAI FROM SANPHAM WHERE MASP = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maSp);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("Sản phẩm đã chọn không còn tồn tại. Hãy chọn sản phẩm khác.");
                    return new SanPhamInfo
                    {
                        Ma = rd.GetString(0),
                        Ten = rd.GetString(1),
                        Loai = rd.GetString(2),
                        TrangThai = rd.GetString(3)
                    };
                }
            }
        }

        /// <summary>Quy tắc theo loại sản phẩm và trạng thái: học sinh / giáo viên chỉ cho GIAI_PHAP, Credit chỉ cho CREDIT_AI.</summary>
        private static void KiemTraVoiSanPham(SanPhamInfo sp, GoiGiaInput p)
        {
            if (p.TrangThai == ApDung) KiemTraSanPhamDangBan(sp);

            if (sp.Loai != "GIAI_PHAP" && (p.SoHocSinhToiDa.HasValue || p.SoGiaoVienToiDa.HasValue))
                throw new InvalidOperationException("Số học sinh, số giáo viên tối đa chỉ dùng cho sản phẩm phần mềm giải pháp. Hãy để trống hai ô này.");

            if (sp.Loai == "CREDIT_AI")
            {
                if (!p.SoCredit.HasValue || p.SoCredit.Value <= 0)
                    throw new InvalidOperationException("Gói Credit AI cần nhập số Credit của gói (lớn hơn 0).");
            }
            else if (p.SoCredit.HasValue)
            {
                throw new InvalidOperationException("Số Credit chỉ dùng cho sản phẩm gói Credit AI. Hãy để trống ô này.");
            }
        }

        private static void KiemTraSanPhamDangBan(SanPhamInfo sp)
        {
            if (sp.TrangThai != "DANG_BAN")
                throw new InvalidOperationException("Sản phẩm “" + sp.Ten + "” (" + sp.Ma + ") đã ngừng bán nên gói giá không thể ở trạng thái đang áp dụng. " +
                                                    "Hãy bán lại sản phẩm hoặc chọn trạng thái ngừng áp dụng.");
        }

        private static void KiemTraTrungTen(SqlConnection conn, SqlTransaction tran, int maSp, string ten, int boQuaMaGoi)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM GOIGIA WHERE MASP = @sp AND TENGOI = @ten AND MAGOIGIA <> @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@sp", maSp);
                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@id", boQuaMaGoi);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Sản phẩm này đã có gói giá tên “" + ten + "”. Hãy nhập tên khác.");
            }
        }

        private static object DbInt(int? v)
        {
            return v.HasValue ? (object)v.Value : DBNull.Value;
        }

        private static void GanThamSo(SqlCommand cmd, GoiGiaInput p)
        {
            cmd.Parameters.AddWithValue("@ten", p.TenGoi);
            cmd.Parameters.AddWithValue("@hs", DbInt(p.SoHocSinhToiDa));
            cmd.Parameters.AddWithValue("@gv", DbInt(p.SoGiaoVienToiDa));
            cmd.Parameters.AddWithValue("@th", DbInt(p.ThoiHanThang));
            cmd.Parameters.AddWithValue("@cr", DbInt(p.SoCredit));
            cmd.Parameters.AddWithValue("@gia", p.DonGia);
            cmd.Parameters.AddWithValue("@hm", p.HanMucGiamGia);
            cmd.Parameters.AddWithValue("@tt", p.TrangThai);
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }

        /// <summary>JSON gọn cho cột giá trị cũ / mới của NHATKY (so sánh chuỗi này để biết có thay đổi hay không).</summary>
        private static string Json(GoiGiaInput p)
        {
            StringBuilder sb = new StringBuilder("{");
            ThemTruong(sb, "MASP", p.MaSp.ToString(CultureInfo.InvariantCulture), false);
            ThemTruong(sb, "TENGOI", p.TenGoi, true);
            ThemTruong(sb, "SOHOCSINHTOIDA", SoHoacNull(p.SoHocSinhToiDa), false);
            ThemTruong(sb, "SOGIAOVIENTOIDA", SoHoacNull(p.SoGiaoVienToiDa), false);
            ThemTruong(sb, "THOIHANTHANG", SoHoacNull(p.ThoiHanThang), false);
            ThemTruong(sb, "SOCREDIT", SoHoacNull(p.SoCredit), false);
            ThemTruong(sb, "DONGIA", p.DonGia.ToString("0.##", CultureInfo.InvariantCulture), false);
            ThemTruong(sb, "HANMUCGIAMGIA", p.HanMucGiamGia.ToString("0.##", CultureInfo.InvariantCulture), false);
            ThemTruong(sb, "TRANGTHAI", p.TrangThai, true);
            return sb.Append("}").ToString();
        }

        private static string SoHoacNull(int? v)
        {
            return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "null";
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
