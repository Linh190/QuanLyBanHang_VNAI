using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    public enum LoginStatus
    {
        Success,
        WrongCredentials,   // sai tên đăng nhập hoặc mật khẩu
        Locked,             // TRANGTHAI = KHOA (gồm cả trường hợp vừa bị khóa do sai quá số lần)
        Disabled,           // TRANGTHAI = NGUNG
        WrongPortal         // đúng mật khẩu nhưng chọn sai tab (Admin hệ thống <-> Tài khoản VNAI)
    }

    public class LoginResult
    {
        public LoginStatus Status { get; set; }
        public TaiKhoanDTO Account { get; set; }

        /// <summary>Số lần được thử lại trước khi bị khóa (chỉ có ý nghĩa khi WrongCredentials và tài khoản tồn tại).</summary>
        public int? RemainingAttempts { get; set; }
    }

    public static class TaiKhoanDAL
    {
        // ════════════════════════════════════════════════════════════════
        // CSDL mới: QuanLyBanHang_VNAI
        //   TAIKHOAN(MATK INT, MAVAITRO, MANV, MAKH, TENDANGNHAP, EMAIL, MATKHAUMAHOA,
        //            LANDANGNHAPCUOI, TRANGTHAI 'HOAT_DONG'|'KHOA'|'NGUNG', SOLANSAILIENTIEP)
        //   VAITRO(MAVAITRO, KYHIEUVAITRO 'ADMIN'|'QLKD'|'NVKD'|'KETOAN'|'KHACHHANG', TENVAITRO)
        //   Mật khẩu lưu dạng PBKDF2$100000$salt$hash (xem PasswordHasher).
        // ════════════════════════════════════════════════════════════════

        private const int MAX_SAI_MAC_DINH = 5;

        public static LoginResult TryLogin(string tenDangNhap, string matKhau, bool? chiAdmin = null)
        {
            var rs = new LoginResult { Status = LoginStatus.WrongCredentials };
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                return rs;

            string user = tenDangNhap.Trim();

            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT tk.MATK, tk.TENDANGNHAP, tk.EMAIL, tk.MATKHAUMAHOA, tk.TRANGTHAI, " +
                "       tk.MANV, tk.MAKH, vt.KYHIEUVAITRO, vt.TENVAITRO " +
                "FROM TAIKHOAN tk " +
                "JOIN VAITRO vt ON vt.MAVAITRO = tk.MAVAITRO " +
                "WHERE tk.TENDANGNHAP = @u",
                new SqlParameter("@u", user));

            if (dt.Rows.Count == 0)
            {
                GhiNhatKy(null, "DANG_NHAP_THAT_BAI", "Tên đăng nhập không tồn tại");
                return rs;
            }

            DataRow r = dt.Rows[0];
            int matk = Convert.ToInt32(r["MATK"]);
            string trangThai = Convert.ToString(r["TRANGTHAI"]);
            string stored = Convert.ToString(r["MATKHAUMAHOA"]);

            // 1) Kiểm tra mật khẩu trước, để người ngoài không dò được trạng thái tài khoản
            // Chấp nhận thêm định dạng SHA-256 cũ (sẽ được nâng cấp lên PBKDF2 sau khi đăng nhập thành công)
            bool canNangCap = false;
            bool dungMatKhau = PasswordHasher.Verify(matKhau, stored);
            if (!dungMatKhau && PasswordHasher.VerifyLegacySha256(matKhau, stored))
            {
                dungMatKhau = true;
                canNangCap = true;
            }

            if (!dungMatKhau)
            {
                if (trangThai == "HOAT_DONG")
                {
                    int max = LayMaxSaiMatKhau();
                    DataTable up = DataProvider.ExecuteQuery(
                        "UPDATE TAIKHOAN " +
                        "SET SOLANSAILIENTIEP = SOLANSAILIENTIEP + 1, " +
                        "    TRANGTHAI = CASE WHEN SOLANSAILIENTIEP + 1 >= @max THEN 'KHOA' ELSE TRANGTHAI END " +
                        "OUTPUT inserted.SOLANSAILIENTIEP, inserted.TRANGTHAI " +
                        "WHERE MATK = @id",
                        new SqlParameter("@max", max),
                        new SqlParameter("@id", matk));

                    if (up.Rows.Count > 0)
                    {
                        int sai = Convert.ToInt32(up.Rows[0]["SOLANSAILIENTIEP"]);
                        if (Convert.ToString(up.Rows[0]["TRANGTHAI"]) == "KHOA")
                        {
                            rs.Status = LoginStatus.Locked;
                            GhiNhatKy(matk, "KHOA_TAI_KHOAN", "Khóa do sai mật khẩu quá " + max + " lần");
                            return rs;
                        }
                        rs.RemainingAttempts = Math.Max(0, max - sai);
                    }
                }

                GhiNhatKy(matk, "DANG_NHAP_THAT_BAI", "Sai mật khẩu");
                return rs;
            }

            // 2) Mật khẩu đúng -> kiểm tra trạng thái
            if (trangThai == "KHOA") { rs.Status = LoginStatus.Locked; return rs; }
            if (trangThai != "HOAT_DONG") { rs.Status = LoginStatus.Disabled; return rs; }

            // 3) Đăng nhập đúng cổng? (chiAdmin = true: chỉ ADMIN; false: mọi vai trò trừ ADMIN; null: không kiểm tra)
            // Chuẩn hóa ký hiệu vai trò: CSDL có thể dùng mã khác (QUAN_LY_KINH_DOANH, GIAMDOC...) hoặc ghi hoa/thường lẫn lộn
            string kyHieu = ChuanHoaKyHieuVaiTro(Convert.ToString(r["KYHIEUVAITRO"]), Convert.ToString(r["TENVAITRO"]));
            if (chiAdmin.HasValue &&
                string.Equals(kyHieu, "ADMIN", StringComparison.OrdinalIgnoreCase) != chiAdmin.Value)
            {
                rs.Status = LoginStatus.WrongPortal;
                return rs;
            }

            DataProvider.ExecuteNonQuery(
                "UPDATE TAIKHOAN SET SOLANSAILIENTIEP = 0, LANDANGNHAPCUOI = SYSDATETIME() WHERE MATK = @id",
                new SqlParameter("@id", matk));
            GhiNhatKy(matk, "DANG_NHAP", "Đăng nhập thành công");

            // Mật khẩu còn ở dạng SHA-256 cũ: băm lại bằng PBKDF2 (salt riêng) rồi ghi đè.
            // Điều kiện MATKHAUMAHOA = giá trị cũ để không ghi đè nếu mật khẩu vừa bị đổi ở nơi khác.
            if (canNangCap)
            {
                try
                {
                    string moi = PasswordHasher.Hash(matKhau);
                    int n = DataProvider.ExecuteNonQuery(
                        "UPDATE TAIKHOAN SET MATKHAUMAHOA = @moi WHERE MATK = @id AND MATKHAUMAHOA = @cu",
                        new SqlParameter("@moi", moi),
                        new SqlParameter("@id", matk),
                        new SqlParameter("@cu", stored));
                    if (n > 0)
                    {
                        stored = moi;
                        GhiNhatKy(matk, "NANG_CAP_MAT_KHAU", "Chuyển mật khẩu từ SHA-256 sang PBKDF2");
                    }
                }
                catch (Exception ex)
                {
                    // không để lỗi nâng cấp chặn việc đăng nhập
                    System.Diagnostics.Debug.WriteLine("[Login] nang cap mat khau: " + ex.Message);
                }
            }

            rs.Status = LoginStatus.Success;
            rs.Account = new TaiKhoanDTO
            {
                MaTaiKhoan = matk.ToString(),
                TenDangNhap = Convert.ToString(r["TENDANGNHAP"]),
                Email = Convert.ToString(r["EMAIL"]),
                MatKhauHash = stored,
                KyHieuVaiTro = kyHieu,
                TenVaiTro = Convert.ToString(r["TENVAITRO"]),
                LoaiTaiKhoan = QuyDoiVaiTro(kyHieu),
                TrangThai = trangThai,
                MaKhachHang = r["MAKH"] == DBNull.Value ? null : Convert.ToString(r["MAKH"]),
                MaNhanVien = r["MANV"] == DBNull.Value ? null : Convert.ToString(r["MANV"])
            };
            return rs;
        }

        /// <summary>Giữ chữ ký cũ cho code đang gọi (vd. FrmDoimatkhau): trả về tài khoản hoặc null.</summary>
        public static TaiKhoanDTO Login(string tenDangNhap, string matKhauPlain)
        {
            LoginResult rs = TryLogin(tenDangNhap, matKhauPlain);
            return rs.Status == LoginStatus.Success ? rs.Account : null;
        }

        /// <summary>
        /// Quy đổi KYHIEUVAITRO (CSDL mới) sang tên vai trò kiểu cũ mà FrmMain.PhanQuyen() đang nhận diện,
        /// để việc chọn tab giao diện sau khi đăng nhập vẫn hoạt động.
        /// </summary>
        private static string QuyDoiVaiTro(string kyHieu)
        {
            switch ((kyHieu ?? string.Empty).ToUpperInvariant())
            {
                case "ADMIN": return "Nhân viên quản lý hệ thống";
                case "QLKD": return "Chủ doanh nghiệp";
                case "NVKD": return "Nhân viên bán hàng";
                case "KETOAN": return "Nhân viên văn phòng";
                case "KHACHHANG": return "Khách hàng";
                default: return kyHieu ?? string.Empty;
            }
        }

        /// <summary>
        /// Đưa KYHIEUVAITRO (và TENVAITRO) về 1 trong 5 ký hiệu chuẩn mà giao diện và phân quyền dùng:
        /// ADMIN | QLKD | NVKD | KETOAN | KHACHHANG. Không nhận diện được thì trả về nguyên giá trị gốc
        /// (FrmMain sẽ báo rõ giá trị này thay vì tự hiểu là khách hàng một cách lặng lẽ).
        /// </summary>
        public static string ChuanHoaKyHieuVaiTro(string kyHieu, string tenVaiTro)
        {
            string k = BoDau(kyHieu).Replace("_", string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
            string t = BoDau(tenVaiTro);

            if (k == "admin" || k == "quantri" || k == "quantrivien" || k == "sysadmin" ||
                t.Contains("admin") || t.Contains("quan tri"))
                return "ADMIN";

            if (k == "qlkd" || k.Contains("quanlykinhdoanh") || k.Contains("giamdoc") ||
                t.Contains("quan ly kinh doanh") || t.Contains("giam doc"))
                return "QLKD";

            if (k == "nvkd" || k.Contains("nhanvienkinhdoanh") || t.Contains("nhan vien kinh doanh"))
                return "NVKD";

            if (k == "ketoan" || k == "kt" || t.Contains("ke toan"))
                return "KETOAN";

            if (k == "khachhang" || k == "kh" || t.Contains("khach hang"))
                return "KHACHHANG";

            return kyHieu ?? string.Empty;
        }

        private static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string d = s.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().ToLowerInvariant().Replace('đ', 'd');
        }

        private static int LayMaxSaiMatKhau()
        {
            try
            {
                // Khóa chuẩn: SO_LAN_SAI_MAT_KHAU (khớp dữ liệu mẫu hiện hành); vẫn chấp nhận khóa cũ SO_LAN_SAI_MAT_KHAU_TOI_DA
                object v = DataProvider.ExecuteScalar(
                    "SELECT TOP 1 GIATRI FROM THAMSO_HETHONG " +
                    "WHERE TENTHAMSO IN ('SO_LAN_SAI_MAT_KHAU', 'SO_LAN_SAI_MAT_KHAU_TOI_DA') " +
                    "ORDER BY CASE TENTHAMSO WHEN 'SO_LAN_SAI_MAT_KHAU' THEN 0 ELSE 1 END");
                int n;
                if (v != null && int.TryParse(Convert.ToString(v), out n) && n > 0)
                    return n;
            }
            catch { /* dùng mặc định */ }
            return MAX_SAI_MAC_DINH;
        }

        /// <summary>Ghi NHATKY, không bao giờ làm hỏng luồng đăng nhập nếu ghi lỗi.</summary>
        private static void GhiNhatKy(int? matk, string hanhDong, string ghiChu)
        {
            try
            {
                object id = matk.HasValue ? (object)matk.Value : DBNull.Value;
                DataProvider.ExecuteNonQuery(
                    "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, MABANGHITACDONG, GHICHU) " +
                    "VALUES (@tk, @hd, 'TAIKHOAN', @tk2, @gc)",
                    new SqlParameter("@tk", id),
                    new SqlParameter("@hd", hanhDong),
                    new SqlParameter("@tk2", id),
                    new SqlParameter("@gc", ghiChu ?? (object)DBNull.Value));
            }
            catch
            {
                // bỏ qua
            }
        }

        public static string GetUserId(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return null;
            object result = DataProvider.ExecuteScalar(
                "SELECT COALESCE(MAKH, MANV) FROM TAIKHOAN WHERE TENDANGNHAP = @u",
                new SqlParameter("@u", tenDangNhap));
            return result?.ToString();
        }

        /// <summary>Tên hiển thị: họ tên nhân viên, hoặc tên đơn vị khách hàng, hoặc tên đăng nhập.</summary>
        public static string GetDisplayName(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return null;
            object result = DataProvider.ExecuteScalar(
                "SELECT COALESCE(nv.HOTEN, kh.TENDONVI, tk.TENDANGNHAP) " +
                "FROM TAIKHOAN tk " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = tk.MANV " +
                "LEFT JOIN KHACHHANG kh ON kh.MAKH = tk.MAKH " +
                "WHERE tk.TENDANGNHAP = @u",
                new SqlParameter("@u", tenDangNhap));
            return result?.ToString();
        }

        /// <summary>
        /// Đặt mật khẩu mới. Nhận cả mật khẩu thô lẫn chuỗi đã băm (PBKDF2$...):
        /// mật khẩu thô sẽ được băm trước khi lưu. Đồng thời xóa bộ đếm sai liên tiếp.
        /// </summary>
        public static bool UpdatePassword(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau)) return false;

            string stored = PasswordHasher.IsHashed(matKhau) ? matKhau : PasswordHasher.Hash(matKhau);
            int rows = DataProvider.ExecuteNonQuery(
                "UPDATE TAIKHOAN SET MATKHAUMAHOA = @p, SOLANSAILIENTIEP = 0 WHERE TENDANGNHAP = @u",
                new SqlParameter("@p", stored),
                new SqlParameter("@u", tenDangNhap));
            return rows > 0;
        }

        // ════════════════════════════════════════════════════════════════
        // ⚠ LEGACY — các phương thức dưới đây vẫn viết cho CSDL cũ (Đại Dương Xanh):
        //   bảng TaiKhoan(MATK varchar, MATKHAU_HASH, LOAITAIKHOAN...), KhachHang(EMAILKH...).
        //   Chưa chạy được trên QuanLyBanHang_VNAI, cần port cùng FrmDangKy / FrmTaiKhoan.
        // ════════════════════════════════════════════════════════════════

        // ── Sinh mã ─────────────────────────────────────────────────────
        // Dùng ISNUMERIC + CAST để so sánh theo số thật, không theo ký tự.
        // Overload (conn, tran) dùng bên trong transaction để tránh race condition.

        public static string GenerateNewMaKhachHang()
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(MAKH, 3, LEN(MAKH)) AS INT)), 0) " +
                "FROM KhachHang WHERE MAKH LIKE 'KH%' AND ISNUMERIC(SUBSTRING(MAKH, 3, LEN(MAKH))) = 1");
            int next = Convert.ToInt32(v) + 1;
            return "KH" + next.ToString("D5");
        }

        private static string GenerateNewMaKhachHang(SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(MAKH, 3, LEN(MAKH)) AS INT)), 0) " +
                "FROM KhachHang WHERE MAKH LIKE 'KH%' AND ISNUMERIC(SUBSTRING(MAKH, 3, LEN(MAKH))) = 1",
                conn, tran))
            {
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "KH" + next.ToString("D5");
            }
        }

        public static string GenerateNewMaTaiKhoan()
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(MATK, 3, LEN(MATK)) AS INT)), 0) " +
                "FROM TaiKhoan WHERE MATK LIKE 'TK%' AND ISNUMERIC(SUBSTRING(MATK, 3, LEN(MATK))) = 1");
            int next = Convert.ToInt32(v) + 1;
            return "TK" + next.ToString("D5");
        }

        private static string GenerateNewMaTaiKhoan(SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(MATK, 3, LEN(MATK)) AS INT)), 0) " +
                "FROM TaiKhoan WHERE MATK LIKE 'TK%' AND ISNUMERIC(SUBSTRING(MATK, 3, LEN(MATK))) = 1",
                conn, tran))
            {
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "TK" + next.ToString("D5");
            }
        }

        // ── Đăng ký ─────────────────────────────────────────────────────

        /// <summary>
        /// Đăng ký tài khoản mới.
        /// Trả về (true, null) nếu thành công.
        /// Trả về (false, message) nếu thất bại — message mô tả nguyên nhân cụ thể.
        /// </summary>
        public static (bool Success, string ErrorMessage) DangKyTaiKhoan(TaiKhoanDTO tk, KhachHangDTO kh)
        {
            if (tk == null) throw new ArgumentNullException(nameof(tk));
            if (kh == null) throw new ArgumentNullException(nameof(kh));

            try
            {
                DataProvider.ExecuteTransaction((conn, tran) =>
                {
                    // Kiểm tra tên đăng nhập trùng
                    using (var cmd = new SqlCommand(
                        "SELECT 1 FROM TaiKhoan WHERE TENDANGNHAP = @u", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@u", tk.TenDangNhap);
                        if (cmd.ExecuteScalar() != null)
                            throw new Exception("DUPLICATE_USERNAME");
                    }

                    // Kiểm tra email trùng
                    using (var cmd = new SqlCommand(
                        "SELECT 1 FROM KhachHang WHERE EMAILKH = @e", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@e", kh.Email);
                        if (cmd.ExecuteScalar() != null)
                            throw new Exception("DUPLICATE_EMAIL");
                    }

                    // Kiểm tra SĐT trùng (chỉ khi SĐT không rỗng)
                    string sdt = kh.SoDienThoai ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(sdt))
                    {
                        using (var cmd = new SqlCommand(
                            "SELECT 1 FROM KhachHang WHERE DIENTHOAIKH = @s", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@s", sdt);
                            if (cmd.ExecuteScalar() != null)
                                throw new Exception("DUPLICATE_SDT");
                        }
                    }

                    // Insert KhachHang — sinh mã BÊN TRONG transaction để tránh race condition
                    string makh = GenerateNewMaKhachHang(conn, tran);
                    kh.MaKhachHang = makh;   // cập nhật lại DTO để MATK dùng cùng makh

                    using (var cmd = new SqlCommand(
                        "INSERT INTO KhachHang " +
                        "(MAKH, TENKH, DIACHIKH, DIENTHOAIKH, EMAILKH, TRANGTHAI, NGAYDANGKY) " +
                        "VALUES (@makh, @ten, @dc, @sdt, @email, @trangthai, CONVERT(DATE,GETDATE()))",
                        conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@makh", kh.MaKhachHang);
                        cmd.Parameters.AddWithValue("@ten", kh.HoTen ?? string.Empty);
                        cmd.Parameters.AddWithValue("@dc", kh.DiaChi ?? string.Empty);
                        cmd.Parameters.AddWithValue("@sdt", sdt);
                        cmd.Parameters.AddWithValue("@email", kh.Email ?? string.Empty);
                        cmd.Parameters.AddWithValue("@trangthai", "Hoạt động");
                        cmd.ExecuteNonQuery();
                    }

                    // Insert TaiKhoan — sinh MATK BÊN TRONG transaction
                    string matk = GenerateNewMaTaiKhoan(conn, tran);
                    using (var cmd = new SqlCommand(
                        "INSERT INTO TaiKhoan " +
                        "(MATK, TENDANGNHAP, MATKHAU_HASH, LOAITAIKHOAN, TRANGTHAI, MAKH, MANV) " +
                        "VALUES (@matk, @ten, @pass, @loai, @trangthai, @makh, NULL)",
                        conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@matk", matk);
                        cmd.Parameters.AddWithValue("@ten", tk.TenDangNhap);
                        cmd.Parameters.AddWithValue("@pass", tk.MatKhauHash ?? tk.MatKhau ?? string.Empty);
                        cmd.Parameters.AddWithValue("@loai", "Khách hàng");
                        cmd.Parameters.AddWithValue("@trangthai", "Hoạt động");
                        cmd.Parameters.AddWithValue("@makh", kh.MaKhachHang);
                        cmd.ExecuteNonQuery();
                    }
                });

                return (true, null);
            }
            catch (Exception ex)
            {
                // Lấy message gốc (ExecuteTransaction re-throw nên unwrap nếu cần)
                string msg = ex.InnerException?.Message ?? ex.Message;

                switch (msg)
                {
                    case "DUPLICATE_USERNAME":
                        return (false, "Tên đăng nhập đã tồn tại.");
                    case "DUPLICATE_EMAIL":
                        return (false, "Email đã được đăng ký bởi tài khoản khác.");
                    case "DUPLICATE_SDT":
                        return (false, "Số điện thoại đã được đăng ký bởi tài khoản khác.");
                    default:
                        // Ghi log để debug, hiện thông báo thân thiện
                        System.Diagnostics.Debug.WriteLine("[DangKy] Lỗi DB: " + ex);
                        return (false, "Lỗi hệ thống: " + msg);
                }
            }
        }

        // ════════════════════════════════════════════════════════════════
        // TẠO TÀI KHOẢN CHO NHÂN VIÊN (Admin thực hiện)
        // Chọn NV từ danh sách NV chưa có TK
        // ════════════════════════════════════════════════════════════════
        public static (bool Success, string ErrorMessage) TaoTaiKhoanNhanVien(
            string maNV, string tenDangNhap, string matKhauHash, string loaiTaiKhoan)
        {
            try
            {
                DataProvider.ExecuteTransaction((conn, tran) =>
                {
                    // Kiểm tra tên đăng nhập trùng
                    using (var cmd = new SqlCommand(
                        "SELECT 1 FROM TaiKhoan WHERE TENDANGNHAP = @u", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@u", tenDangNhap);
                        if (cmd.ExecuteScalar() != null)
                            throw new Exception("DUPLICATE_USERNAME");
                    }

                    // Kiểm tra NV đã có TK chưa
                    using (var cmd = new SqlCommand(
                        "SELECT 1 FROM TaiKhoan WHERE MANV = @ma", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@ma", maNV);
                        if (cmd.ExecuteScalar() != null)
                            throw new Exception("NV_ALREADY_HAS_ACCOUNT");
                    }

                    // Sinh MATK bên trong transaction
                    string matk = GenerateNewMaTaiKhoan(conn, tran);

                    using (var cmd = new SqlCommand(
                        "INSERT INTO TaiKhoan (MATK, TENDANGNHAP, MATKHAU_HASH, LOAITAIKHOAN, TRANGTHAI, MAKH, MANV) " +
                        "VALUES (@matk, @ten, @pass, @loai, N'Hoạt động', NULL, @manv)",
                        conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@matk", matk);
                        cmd.Parameters.AddWithValue("@ten", tenDangNhap);
                        cmd.Parameters.AddWithValue("@pass", matKhauHash);
                        cmd.Parameters.AddWithValue("@loai", loaiTaiKhoan);
                        cmd.Parameters.AddWithValue("@manv", maNV);
                        cmd.ExecuteNonQuery();
                    }
                });

                return (true, null);
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.Message ?? ex.Message;
                switch (msg)
                {
                    case "DUPLICATE_USERNAME":
                        return (false, "Tên đăng nhập đã tồn tại.");
                    case "NV_ALREADY_HAS_ACCOUNT":
                        return (false, "Nhân viên này đã có tài khoản rồi.");
                    default:
                        return (false, "Lỗi hệ thống: " + msg);
                }
            }
        }
    }
}
