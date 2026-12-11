using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyLead (CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: LEAD, NHANVIEN, KHACHHANG, NGUOILIENHE, HOATDONG, NHATKY.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class QuanLyLeadDAL
    {
        private const string KhongTimThay = "Không tìm thấy lead (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string DaChuyenDoi = "Lead này đã được chuyển thành khách hàng.";
        private const string KhongPhuHop =
            "Lead đang ở trạng thái Không phù hợp. Hãy đổi lại trạng thái (Đang tư vấn hoặc Tiềm năng) trước khi chuyển đổi.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Danh sách lead (lead đang xử lý lên trước, mới nhất trước); maNVPhamVi != null thì chỉ lấy lead do nhân viên đó phụ trách.
        /// Lead đã chuyển đổi kèm khách hàng được tạo ra từ lead (MAKH, MAKHNOIBO, TEN_KH).
        /// </summary>
        public static DataTable LayDanhSach(int? maNVPhamVi)
        {
            return DataProvider.ExecuteQuery(
                "SELECT l.MALEAD, l.MANV, nv.HOTEN AS TEN_NV, l.TENDONVI, l.LOAIDONVI, l.HOTENNGUOILIENHE, l.SDT, l.EMAIL, " +
                "       l.NGUONLEAD, l.TRANGTHAI, l.NGAYTAO, l.GHICHU, " +
                "       kh.MAKH, kh.MAKHNOIBO, kh.TENDONVI AS TEN_KH, " +
                "       (SELECT COUNT(*) FROM HOATDONG h WHERE h.MALEAD = l.MALEAD) AS SO_HOATDONG " +
                "FROM LEAD l " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = l.MANV " +
                "LEFT JOIN KHACHHANG kh ON kh.MALEAD = l.MALEAD " +
                "WHERE (@nv IS NULL OR l.MANV = @nv) " +
                "ORDER BY CASE l.TRANGTHAI WHEN 'DA_CHUYEN_DOI' THEN 2 WHEN 'KHONG_PHU_HOP' THEN 1 ELSE 0 END, " +
                "         l.NGAYTAO DESC, l.MALEAD DESC",
                ThamSoInt("@nv", maNVPhamVi));
        }

        /// <summary>Thông tin tối thiểu của một lead để kiểm tra quyền / trạng thái; null nếu không tồn tại.</summary>
        public static DataRow LayLead(int maLead)
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT MALEAD, MANV, TENDONVI, TRANGTHAI FROM LEAD WHERE MALEAD = @id",
                new SqlParameter("@id", maLead));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Thêm lead; trả về MALEAD mới.</summary>
        public static int Them(LeadInput l, int? nguoiThucHien)
        {
            int ma = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO LEAD (MANV, TENDONVI, LOAIDONVI, HOTENNGUOILIENHE, SDT, EMAIL, NGUONLEAD, TRANGTHAI, GHICHU) " +
                    "OUTPUT inserted.MALEAD " +
                    "VALUES (@nv, @ten, @loai, @ht, @sdt, @em, @nguon, @tt, @gc)", conn, tran))
                {
                    GanThamSo(cmd, l);
                    ma = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "LEAD", ma, null,
                    "TENDONVI=" + l.TenDonVi + ";TRANGTHAI=" + l.TrangThai, "Thêm lead " + l.TenDonVi);
            });
            return ma;
        }

        /// <summary>Sửa lead (lead đã chuyển đổi thành khách hàng thì không sửa được).</summary>
        public static void Sua(LeadInput l, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenCu, ttCu;
                using (SqlCommand cmd = new SqlCommand("SELECT TENDONVI, TRANGTHAI FROM LEAD WHERE MALEAD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", l.MaLead);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        tenCu = rd.GetString(0);
                        ttCu = rd.GetString(1);
                    }
                }
                if (ttCu == "DA_CHUYEN_DOI") throw new InvalidOperationException(DaChuyenDoi);

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE LEAD SET MANV = @nv, TENDONVI = @ten, LOAIDONVI = @loai, HOTENNGUOILIENHE = @ht, SDT = @sdt, " +
                    "EMAIL = @em, NGUONLEAD = @nguon, TRANGTHAI = @tt, GHICHU = @gc " +
                    "WHERE MALEAD = @id", conn, tran))
                {
                    GanThamSo(cmd, l);
                    cmd.Parameters.AddWithValue("@id", l.MaLead);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "LEAD", l.MaLead,
                    "TENDONVI=" + tenCu + ";TRANGTHAI=" + ttCu,
                    "TENDONVI=" + l.TenDonVi + ";TRANGTHAI=" + l.TrangThai,
                    "Cập nhật lead " + l.TenDonVi);
            });
        }

        /// <summary>
        /// Chuyển lead thành khách hàng trong một giao dịch: tạo KHACHHANG (gắn MALEAD), người liên hệ chính (nếu có),
        /// gắn khách hàng mới vào các hoạt động / lịch hẹn đã ghi cho lead, rồi đặt lead = DA_CHUYEN_DOI.
        /// Ném InvalidOperationException nếu lead không tồn tại, đã chuyển đổi hoặc đang ở trạng thái Không phù hợp.
        /// Trả về MAKH mới.
        /// </summary>
        public static int ChuyenDoi(int maLead, KhachHangInput kh, int? nguoiThucHien)
        {
            int maKH = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string tenLead, ttLead, ghiChuLead;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TENDONVI, TRANGTHAI, GHICHU FROM LEAD WITH (UPDLOCK, ROWLOCK) WHERE MALEAD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maLead);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        tenLead = rd.GetString(0);
                        ttLead = rd.GetString(1);
                        ghiChuLead = rd.IsDBNull(2) ? string.Empty : rd.GetString(2);
                    }
                }
                if (ttLead == "DA_CHUYEN_DOI") throw new InvalidOperationException(DaChuyenDoi);
                if (ttLead == "KHONG_PHU_HOP") throw new InvalidOperationException(KhongPhuHop);

                // 1) Khách hàng mới, gắn với lead (UX_KHACHHANG_MALEAD: mỗi lead chỉ chuyển được một lần)
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO KHACHHANG (MALEAD, MANV, MAKHNOIBO, TENDONVI, LOAIDONVI, CAPHOC, MASOTHUE, DIACHI, TINHTHANH, SDT, EMAIL, NGUONKHACHHANG) " +
                    "OUTPUT inserted.MAKH " +
                    "VALUES (@lead, @nv, @ma, @ten, @loai, @cap, @mst, @dc, @tinh, @sdt, @em, @nguon)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@lead", maLead);
                    cmd.Parameters.AddWithValue("@nv", kh.MaNV);
                    cmd.Parameters.AddWithValue("@ma", QuanLyKhachHangDAL.Gt(kh.MaKHNoiBo));
                    cmd.Parameters.AddWithValue("@ten", kh.TenDonVi);
                    cmd.Parameters.AddWithValue("@loai", kh.LoaiDonVi);
                    cmd.Parameters.AddWithValue("@cap", QuanLyKhachHangDAL.Gt(kh.CapHoc));
                    cmd.Parameters.AddWithValue("@mst", QuanLyKhachHangDAL.Gt(kh.MaSoThue));
                    cmd.Parameters.AddWithValue("@dc", QuanLyKhachHangDAL.Gt(kh.DiaChi));
                    cmd.Parameters.AddWithValue("@tinh", QuanLyKhachHangDAL.Gt(kh.TinhThanh));
                    cmd.Parameters.AddWithValue("@sdt", QuanLyKhachHangDAL.Gt(kh.Sdt));
                    cmd.Parameters.AddWithValue("@em", QuanLyKhachHangDAL.Gt(kh.Email));
                    cmd.Parameters.AddWithValue("@nguon", QuanLyKhachHangDAL.Gt(kh.NguonKhachHang));
                    maKH = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Không nhập mã nội bộ: tự sinh KH00001, KH00002... (bỏ qua nếu mã đó đã bị dùng) - giống ThemKhachHang
                if (string.IsNullOrWhiteSpace(kh.MaKHNoiBo))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE KHACHHANG SET MAKHNOIBO = 'KH' + RIGHT('00000' + CAST(MAKH AS VARCHAR(10)), 5) " +
                        "WHERE MAKH = @id AND NOT EXISTS (SELECT 1 FROM KHACHHANG " +
                        "    WHERE MAKHNOIBO = 'KH' + RIGHT('00000' + CAST(@id AS VARCHAR(10)), 5))", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maKH);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 2) Người liên hệ chính (lấy từ lead)
                if (!string.IsNullOrWhiteSpace(kh.LienHeHoTen))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO NGUOILIENHE (MAKH, HOTEN, CHUCVU, SDT, EMAIL, LALIENHECHINH) " +
                        "VALUES (@k, @ht, @cv, @sdt, @em, 1)", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@k", maKH);
                        cmd.Parameters.AddWithValue("@ht", kh.LienHeHoTen);
                        cmd.Parameters.AddWithValue("@cv", QuanLyKhachHangDAL.Gt(kh.LienHeChucVu));
                        cmd.Parameters.AddWithValue("@sdt", QuanLyKhachHangDAL.Gt(kh.LienHeSdt));
                        cmd.Parameters.AddWithValue("@em", QuanLyKhachHangDAL.Gt(kh.LienHeEmail));
                        cmd.ExecuteNonQuery();
                    }
                }

                // 3) Hoạt động / lịch hẹn đã ghi cho lead theo khách hàng mới để lịch sử chăm sóc không bị đứt
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOATDONG SET MAKH = @k WHERE MALEAD = @lead AND MAKH IS NULL", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@k", maKH);
                    cmd.Parameters.AddWithValue("@lead", maLead);
                    cmd.ExecuteNonQuery();
                }

                // 4) Lead: đã chuyển đổi (ghi vết vào ghi chú, cùng kiểu với dữ liệu hiện có)
                string maHienThi;
                using (SqlCommand cmd = new SqlCommand("SELECT MAKHNOIBO FROM KHACHHANG WHERE MAKH = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maKH);
                    object o = cmd.ExecuteScalar();
                    maHienThi = (o == null || o == DBNull.Value) ? "#" + maKH : Convert.ToString(o);
                }

                string dong = "Đã chuyển đổi thành khách hàng " + maHienThi + " ngày " + DateTime.Now.ToString("dd/MM/yyyy");
                string ghiChuMoi = ghiChuLead.Trim().Length == 0 ? dong : ghiChuLead.TrimEnd() + Environment.NewLine + dong;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE LEAD SET TRANGTHAI = 'DA_CHUYEN_DOI', GHICHU = @gc WHERE MALEAD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@gc", ghiChuMoi);
                    cmd.Parameters.AddWithValue("@id", maLead);
                    cmd.ExecuteNonQuery();
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "LEAD", maLead,
                    "TRANGTHAI=" + ttLead, "TRANGTHAI=DA_CHUYEN_DOI",
                    "Chuyển đổi lead " + tenLead + " thành khách hàng " + maHienThi);
                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "KHACHHANG", maKH, null,
                    "TENDONVI=" + kh.TenDonVi, "Thêm khách hàng " + kh.TenDonVi + " từ lead #" + maLead);
            });
            return maKH;
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private static void GanThamSo(SqlCommand cmd, LeadInput l)
        {
            cmd.Parameters.AddWithValue("@nv", l.MaNV.HasValue ? (object)l.MaNV.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ten", l.TenDonVi);
            cmd.Parameters.AddWithValue("@loai", l.LoaiDonVi);
            cmd.Parameters.AddWithValue("@ht", QuanLyKhachHangDAL.Gt(l.HoTenNguoiLienHe));
            cmd.Parameters.AddWithValue("@sdt", QuanLyKhachHangDAL.Gt(l.Sdt));
            cmd.Parameters.AddWithValue("@em", QuanLyKhachHangDAL.Gt(l.Email));
            cmd.Parameters.AddWithValue("@nguon", QuanLyKhachHangDAL.Gt(l.NguonLead));
            cmd.Parameters.AddWithValue("@tt", l.TrangThai);
            cmd.Parameters.AddWithValue("@gc", QuanLyKhachHangDAL.Gt(l.GhiChu));
        }

        private static SqlParameter ThamSoInt(string ten, int? v)
        {
            SqlParameter p = new SqlParameter(ten, SqlDbType.Int);
            p.Value = v.HasValue ? (object)v.Value : DBNull.Value;
            return p;
        }
    }
}
