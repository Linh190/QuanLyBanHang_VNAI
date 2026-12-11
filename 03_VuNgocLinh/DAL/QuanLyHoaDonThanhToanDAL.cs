using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn và ghi dữ liệu cho trang frmQuanLyHoaDonThanhToanCongNo (Kế toán, UC84 → UC90).
    /// Bảng dùng: HOADON, THANHTOAN, DIEUCHINH_CONGNO, HOPDONG, KHACHHANG, NHANVIEN, THAMSO_HETHONG, NHATKY; view VW_CONGNO_HOPDONG.
    /// Quy tắc nghiệp vụ (kiểm tra trong giao dịch, có khóa dòng hợp đồng để hai kế toán không ghi chồng nhau):
    ///   • Công nợ hợp đồng = giá trị hợp đồng − tổng thanh toán đã xác nhận − tổng điều chỉnh giảm (theo VW_CONGNO_HOPDONG).
    ///   • Tổng giá trị hóa đơn còn hiệu lực không vượt giá trị hợp đồng.
    ///   • Tổng thanh toán (đã xác nhận và chờ xác nhận) không vượt công nợ còn lại của hợp đồng.
    ///   • Mỗi lần thu tiền là một bản ghi riêng; sai sót thì hủy khoản thanh toán kèm lý do, không ghi đè.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch. Vi phạm quy tắc ném InvalidOperationException (thông báo tiếng Việt).
    /// </summary>
    public static class QuanLyHoaDonThanhToanDAL
    {
        // ── Trạng thái hóa đơn (CK_HOADON_TT) ──
        public const string HdHieuLuc = "HIEU_LUC";
        public const string HdHuy = "HUY";
        public const string HdDaThayThe = "DA_THAY_THE";
        public const string HdDaDieuChinh = "DA_DIEU_CHINH";

        // ── Trạng thái thanh toán (CK_THANHTOAN_TT) ──
        public const string TtChoXacNhan = "CHO_XAC_NHAN";
        public const string TtDaXacNhan = "DA_XAC_NHAN";
        public const string TtHuy = "HUY";

        // ── Phương thức thanh toán (CK_THANHTOAN_PT) ──
        public const string PtTienMat = "TIEN_MAT";
        public const string PtChuyenKhoan = "CHUYEN_KHOAN";
        public const string PtKhac = "KHAC";

        // ── Độ dài cột ──
        public const int DoDaiSoHoaDon = 20;
        public const int DoDaiKyHieu = 20;
        public const int DoDaiGhiChu = 500;
        public const int DoDaiMaGiaoDich = 50;
        public const int DoDaiNoiDung = 1000;
        public const int DoDaiLyDo = 500;
        public const int DoDaiDuongDanTep = 500;

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Công nợ theo hợp đồng (từ hợp đồng đã ký trở đi). CON_PHAI_THU có thể âm nếu dữ liệu cũ thu vượt.</summary>
        public static DataTable LayCongNoHopDong()
        {
            return DataProvider.ExecuteQuery(
                "SELECT v.MAHD, h.SOHOPDONG, h.TENHOPDONG, h.MAKH, k.MAKHNOIBO, k.TENDONVI AS TEN_KH, " +
                "       h.TRANGTHAI, h.NGAYKY, h.NGAYHETHAN, " +
                "       v.GIATRI, v.DA_XUAT_HOA_DON, v.DA_THU, v.DIEU_CHINH, v.CON_PHAI_THU, " +
                "       ISNULL(cho.TIEN, 0) AS CHO_XAC_NHAN, tt.NGAY_CUOI AS NGAY_THU_CUOI " +
                "FROM VW_CONGNO_HOPDONG v " +
                "JOIN HOPDONG h ON h.MAHD = v.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS TIEN FROM THANHTOAN WHERE MAHD = v.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN') cho " +
                "OUTER APPLY (SELECT MAX(NGAYTHANHTOAN) AS NGAY_CUOI FROM THANHTOAN WHERE MAHD = v.MAHD AND TRANGTHAI = 'DA_XAC_NHAN') tt " +
                "ORDER BY k.TENDONVI, h.NGAYTAO DESC, v.MAHD DESC");
        }

        /// <summary>Toàn bộ hóa đơn (mới lập nhất trước) kèm số đã thu gắn với từng hóa đơn.</summary>
        public static DataTable LayHoaDon()
        {
            return DataProvider.ExecuteQuery(
                "SELECT hd.MAHOADON, hd.MAHD, h.SOHOPDONG, h.TENHOPDONG, h.MAKH, k.MAKHNOIBO, k.TENDONVI AS TEN_KH, " +
                "       hd.SOHOADON, hd.KYHIEU, hd.NGAYLAP, hd.GIATRITRUOCTHUE, hd.TIENTHUE, hd.TONGGIATRI, " +
                "       hd.TRANGTHAI, hd.DUONGDANTEP, hd.GHICHU, hd.NGAYTAO, nv.HOTEN AS TEN_NV, " +
                "       ISNULL(tt.DA_THU, 0) AS DA_THU_HOADON, ISNULL(tt.SO_LAN, 0) AS SO_THANH_TOAN " +
                "FROM HOADON hd " +
                "JOIN HOPDONG h ON h.MAHD = hd.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = hd.MANV " +
                "OUTER APPLY (SELECT SUM(CASE WHEN TRANGTHAI = 'DA_XAC_NHAN' THEN SOTIEN ELSE 0 END) AS DA_THU, " +
                "                    COUNT(CASE WHEN TRANGTHAI <> 'HUY' THEN 1 END) AS SO_LAN " +
                "             FROM THANHTOAN WHERE MAHOADON = hd.MAHOADON) tt " +
                "ORDER BY hd.NGAYLAP DESC, hd.MAHOADON DESC");
        }

        /// <summary>Toàn bộ khoản thanh toán (ngày thanh toán mới nhất trước).</summary>
        public static DataTable LayThanhToan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT t.MATT, t.MAHD, h.SOHOPDONG, h.TENHOPDONG, h.MAKH, k.MAKHNOIBO, k.TENDONVI AS TEN_KH, " +
                "       t.MAHOADON, hd.SOHOADON, hd.KYHIEU, t.SOTIEN, t.NGAYTHANHTOAN, t.PHUONGTHUC, t.MAGIAODICH, " +
                "       t.NOIDUNG, t.TRANGTHAI, t.LYDOHUY, t.NGAYTAO, nv.HOTEN AS TEN_NV " +
                "FROM THANHTOAN t " +
                "JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "LEFT JOIN HOADON hd ON hd.MAHOADON = t.MAHOADON " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = t.MANV " +
                "ORDER BY t.NGAYTHANHTOAN DESC, t.MATT DESC");
        }

        /// <summary>Toàn bộ lần điều chỉnh công nợ (mới nhất trước).</summary>
        public static DataTable LayDieuChinh()
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADC, d.MAHD, d.SOTIEN, d.LYDO, d.NGAYTAO, nv.HOTEN AS TEN_NV " +
                "FROM DIEUCHINH_CONGNO d LEFT JOIN NHANVIEN nv ON nv.MANV = d.MANV " +
                "ORDER BY d.NGAYTAO DESC, d.MADC DESC");
        }

        /// <summary>Hợp đồng có thể ghi nhận hóa đơn / thanh toán (đã ký, đang thực hiện hoặc hết hạn), kèm số liệu công nợ.</summary>
        public static DataTable LayHopDongGhiNhan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT v.MAHD, h.SOHOPDONG, h.TENHOPDONG, h.MAKH, k.MAKHNOIBO, k.TENDONVI AS TEN_KH, h.TRANGTHAI, " +
                "       v.GIATRI, v.DA_XUAT_HOA_DON, v.DA_THU, v.DIEU_CHINH, v.CON_PHAI_THU " +
                "FROM VW_CONGNO_HOPDONG v " +
                "JOIN HOPDONG h ON h.MAHD = v.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "WHERE h.TRANGTHAI IN ('DA_KY', 'DANG_THUC_HIEN', 'HET_HAN') " +
                "ORDER BY k.TENDONVI, h.SOHOPDONG");
        }

        /// <summary>Hóa đơn còn hiệu lực của một hợp đồng kèm số tiền chưa gắn thanh toán (để chọn khi ghi nhận thanh toán).</summary>
        public static DataTable LayHoaDonHieuLucCuaHopDong(int maHD)
        {
            return DataProvider.ExecuteQuery(
                "SELECT hd.MAHOADON, hd.SOHOADON, hd.KYHIEU, hd.NGAYLAP, hd.TONGGIATRI, " +
                "       hd.TONGGIATRI - ISNULL(tt.DA_GAN, 0) AS CON_LAI " +
                "FROM HOADON hd " +
                "OUTER APPLY (SELECT SUM(SOTIEN) AS DA_GAN FROM THANHTOAN WHERE MAHOADON = hd.MAHOADON AND TRANGTHAI <> 'HUY') tt " +
                "WHERE hd.MAHD = @m AND hd.TRANGTHAI = 'HIEU_LUC' " +
                "ORDER BY hd.NGAYLAP, hd.MAHOADON",
                new SqlParameter("@m", maHD));
        }

        /// <summary>Thông tin một khoản thanh toán để lập phiếu thu (kèm địa chỉ, mã số thuế của đơn vị nộp tiền).</summary>
        public static DataRow LayThongTinPhieuThu(int maTT)
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT t.MATT, t.MAHD, h.SOHOPDONG, h.TENHOPDONG, k.TENDONVI, k.DIACHI, k.MASOTHUE, " +
                "       t.SOTIEN, t.NGAYTHANHTOAN, t.PHUONGTHUC, t.MAGIAODICH, t.NOIDUNG, t.TRANGTHAI, " +
                "       hd.SOHOADON, hd.KYHIEU, nv.HOTEN AS TEN_NV " +
                "FROM THANHTOAN t " +
                "JOIN HOPDONG h ON h.MAHD = t.MAHD " +
                "JOIN KHACHHANG k ON k.MAKH = h.MAKH " +
                "LEFT JOIN HOADON hd ON hd.MAHOADON = t.MAHOADON " +
                "LEFT JOIN NHANVIEN nv ON nv.MANV = t.MANV " +
                "WHERE t.MATT = @t",
                new SqlParameter("@t", maTT));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>Một số tham số của công ty (mã số thuế, hotline, email hỗ trợ) để in trên phiếu thu.</summary>
        public static DataTable LayThamSoCongTy()
        {
            return DataProvider.ExecuteQuery(
                "SELECT TENTHAMSO, GIATRI FROM THAMSO_HETHONG WHERE TENTHAMSO IN ('MA_SO_THUE', 'HOTLINE', 'EMAIL_HO_TRO')");
        }

        // ════════════════════════════════════════════════════════════
        //  HÓA ĐƠN
        // ════════════════════════════════════════════════════════════

        /// <summary>Ghi nhận hóa đơn mới (trạng thái Hiệu lực). Trả về MAHOADON vừa tạo.</summary>
        public static int ThemHoaDon(HoaDonInput x, int maNV, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, x.MaHD);
                KiemTraHopDongGhiDuoc(s);

                decimal conXuat = s.GiaTri - s.HoaDonHieuLuc;
                if (x.TongGiaTri > conXuat)
                    throw new InvalidOperationException("Tổng giá trị hóa đơn vượt giá trị hợp đồng. Giá trị hợp đồng " + Tien(s.GiaTri)
                        + ", đã xuất hóa đơn " + Tien(s.HoaDonHieuLuc) + ", còn có thể ghi nhận tối đa " + Tien(conXuat < 0 ? 0 : conXuat) + ".");

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO HOADON (MAHD, MANV, SOHOADON, KYHIEU, NGAYLAP, GIATRITRUOCTHUE, TIENTHUE, TONGGIATRI, TRANGTHAI, DUONGDANTEP, GHICHU) " +
                    "VALUES (@hd, @nv, @so, @ky, @ngay, @truoc, @thue, @tong, 'HIEU_LUC', @tep, @gc); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS int);", conn, tran))
                {
                    ThamSoHoaDon(cmd, x, true);
                    cmd.Parameters.Add("@nv", SqlDbType.Int).Value = maNV;
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "HOADON", maMoi, null, MoTaHoaDon(x),
                    "Ghi nhận hóa đơn " + x.KyHieu + "/" + x.SoHoaDon + " cho hợp đồng " + s.SoHopDong);
            });
            return maMoi;
        }

        /// <summary>
        /// Cập nhật hóa đơn đang Hiệu lực. Nếu x.DuongDanTep rỗng thì giữ tệp cũ.
        /// Trả về đường dẫn tệp cũ khi tệp được thay (để tầng trên xóa tệp thừa), ngược lại null.
        /// </summary>
        public static string CapNhatHoaDon(HoaDonInput x, int? nguoiThucHien)
        {
            string tepCu = null;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                int maHD = LayMaHdTheoKhoa(conn, tran, "HOADON", "MAHOADON", x.MaHoaDon);
                if (maHD <= 0) throw new InvalidOperationException("Không tìm thấy hóa đơn cần cập nhật.");

                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, maHD);
                KiemTraHopDongGhiDuoc(s);

                string cu, ttCu, tepHienTai;
                decimal tongCu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT SOHOADON, KYHIEU, NGAYLAP, GIATRITRUOCTHUE, TIENTHUE, TONGGIATRI, TRANGTHAI, DUONGDANTEP " +
                    "FROM HOADON WHERE MAHOADON = @id", conn, tran))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = x.MaHoaDon;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn cần cập nhật.");
                        HoaDonInput c = new HoaDonInput
                        {
                            SoHoaDon = r.GetString(0),
                            KyHieu = r.GetString(1),
                            NgayLap = r.GetDateTime(2),
                            GiaTriTruocThue = r.GetDecimal(3),
                            TienThue = r.GetDecimal(4)
                        };
                        tongCu = r.GetDecimal(5);
                        ttCu = r.GetString(6);
                        tepHienTai = r.IsDBNull(7) ? null : r.GetString(7);
                        cu = MoTaHoaDon(c);
                    }
                }

                if (ttCu != HdHieuLuc)
                    throw new InvalidOperationException("Chỉ cập nhật được hóa đơn đang hiệu lực. Hóa đơn đã hủy / thay thế / điều chỉnh chỉ để xem.");

                decimal conXuat = s.GiaTri - (s.HoaDonHieuLuc - tongCu);
                if (x.TongGiaTri > conXuat)
                    throw new InvalidOperationException("Tổng giá trị hóa đơn vượt giá trị hợp đồng. Giá trị hợp đồng " + Tien(s.GiaTri)
                        + ", các hóa đơn khác đã xuất " + Tien(s.HoaDonHieuLuc - tongCu) + ", hóa đơn này tối đa " + Tien(conXuat < 0 ? 0 : conXuat) + ".");

                decimal daGan = TongThanhToanGanHoaDon(conn, tran, x.MaHoaDon);
                if (daGan > x.TongGiaTri)
                    throw new InvalidOperationException("Hóa đơn đã gắn thanh toán " + Tien(daGan) + ", lớn hơn giá trị mới " + Tien(x.TongGiaTri)
                        + ". Hãy hủy hoặc chuyển bớt thanh toán trước khi giảm giá trị hóa đơn.");

                bool doiTep = !string.IsNullOrWhiteSpace(x.DuongDanTep);
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOADON SET SOHOADON = @so, KYHIEU = @ky, NGAYLAP = @ngay, GIATRITRUOCTHUE = @truoc, TIENTHUE = @thue, " +
                    "       TONGGIATRI = @tong, GHICHU = @gc" + (doiTep ? ", DUONGDANTEP = @tep" : string.Empty) + " " +
                    "WHERE MAHOADON = @id AND TRANGTHAI = 'HIEU_LUC'", conn, tran))
                {
                    ThamSoHoaDon(cmd, x, false);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = x.MaHoaDon;
                    if (doiTep) cmd.Parameters.Add("@tep", SqlDbType.VarChar, DoDaiDuongDanTep).Value = x.DuongDanTep;
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Hóa đơn đã thay đổi trạng thái, hãy tải lại danh sách.");
                }

                if (doiTep) tepCu = tepHienTai;

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "HOADON", x.MaHoaDon, cu, MoTaHoaDon(x),
                    "Cập nhật hóa đơn " + x.KyHieu + "/" + x.SoHoaDon + " của hợp đồng " + s.SoHopDong);
            });
            return tepCu;
        }

        /// <summary>Hóa đơn Hiệu lực → Hủy / Đã thay thế / Đã điều chỉnh (việc điều chỉnh, thay thế làm trên phần mềm hóa đơn điện tử; ở đây chỉ cập nhật trạng thái).</summary>
        public static void DoiTrangThaiHoaDon(int maHoaDon, string ttMoi, string lyDo, int? nguoiThucHien)
        {
            if (ttMoi != HdHuy && ttMoi != HdDaThayThe && ttMoi != HdDaDieuChinh)
                throw new InvalidOperationException("Trạng thái hóa đơn mới không hợp lệ.");

            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                int maHD = LayMaHdTheoKhoa(conn, tran, "HOADON", "MAHOADON", maHoaDon);
                if (maHD <= 0) throw new InvalidOperationException("Không tìm thấy hóa đơn.");

                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, maHD);
                KiemTraHopDongGhiDuoc(s);

                string ttCu, soHd, kyHieu, ghiChuCu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TRANGTHAI, SOHOADON, KYHIEU, GHICHU FROM HOADON WHERE MAHOADON = @id", conn, tran))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maHoaDon;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn.");
                        ttCu = r.GetString(0);
                        soHd = r.GetString(1);
                        kyHieu = r.GetString(2);
                        ghiChuCu = r.IsDBNull(3) ? null : r.GetString(3);
                    }
                }

                if (ttCu != HdHieuLuc)
                    throw new InvalidOperationException("Hóa đơn không còn hiệu lực nên không đổi trạng thái được nữa.");

                if (ttMoi == HdHuy)
                {
                    decimal daGan = TongThanhToanGanHoaDon(conn, tran, maHoaDon);
                    if (daGan > 0)
                        throw new InvalidOperationException("Hóa đơn đang có thanh toán gắn kèm (" + Tien(daGan) + "). Hãy hủy các khoản thanh toán đó trước khi hủy hóa đơn.");
                }

                string ghiChuMoi = NoiGhiChu(ghiChuCu, "[" + TenTrangThaiHoaDon(ttMoi) + " " + DateTime.Today.ToString("dd/MM/yyyy") + "] " + lyDo);
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOADON SET TRANGTHAI = @tt, GHICHU = @gc WHERE MAHOADON = @id AND TRANGTHAI = 'HIEU_LUC'", conn, tran))
                {
                    cmd.Parameters.Add("@tt", SqlDbType.VarChar, 20).Value = ttMoi;
                    cmd.Parameters.Add("@gc", SqlDbType.NVarChar, DoDaiGhiChu).Value = ghiChuMoi;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maHoaDon;
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Hóa đơn đã thay đổi trạng thái, hãy tải lại danh sách.");
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOADON", maHoaDon,
                    "TRANGTHAI=" + ttCu, "TRANGTHAI=" + ttMoi,
                    TenTrangThaiHoaDon(ttMoi) + " hóa đơn " + kyHieu + "/" + soHd + ": " + lyDo);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  THANH TOÁN
        // ════════════════════════════════════════════════════════════

        /// <summary>Ghi nhận một khoản thanh toán (Chờ xác nhận hoặc Đã xác nhận ngay). Trả về MATT vừa tạo.</summary>
        public static int GhiNhanThanhToan(ThanhToanInput x, int maNV, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, x.MaHD);
                KiemTraHopDongGhiDuoc(s);

                decimal conThu = s.GiaTri - s.DieuChinh - s.DaThu - s.ChoXacNhan;
                if (x.SoTien > conThu)
                    throw new InvalidOperationException("Số tiền vượt công nợ còn lại của hợp đồng. Giá trị hợp đồng " + Tien(s.GiaTri)
                        + (s.DieuChinh > 0 ? ", đã điều chỉnh giảm " + Tien(s.DieuChinh) : string.Empty)
                        + ", đã thu " + Tien(s.DaThu)
                        + (s.ChoXacNhan > 0 ? ", đang chờ xác nhận " + Tien(s.ChoXacNhan) : string.Empty)
                        + ". Có thể ghi nhận tối đa " + Tien(conThu < 0 ? 0 : conThu) + ".");

                if (x.MaHoaDon.HasValue)
                {
                    decimal tongHd;
                    string ttHd;
                    int maHdCuaHoaDon;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT MAHD, TONGGIATRI, TRANGTHAI FROM HOADON WHERE MAHOADON = @id", conn, tran))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = x.MaHoaDon.Value;
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn đã chọn.");
                            maHdCuaHoaDon = r.GetInt32(0);
                            tongHd = r.GetDecimal(1);
                            ttHd = r.GetString(2);
                        }
                    }
                    if (maHdCuaHoaDon != x.MaHD) throw new InvalidOperationException("Hóa đơn đã chọn không thuộc hợp đồng này.");
                    if (ttHd != HdHieuLuc) throw new InvalidOperationException("Chỉ gắn thanh toán với hóa đơn đang hiệu lực.");

                    decimal daGan = TongThanhToanGanHoaDon(conn, tran, x.MaHoaDon.Value);
                    if (daGan + x.SoTien > tongHd)
                        throw new InvalidOperationException("Số tiền vượt giá trị hóa đơn đã chọn. Hóa đơn " + Tien(tongHd) + ", đã gắn thanh toán "
                            + Tien(daGan) + ", còn lại " + Tien(tongHd - daGan < 0 ? 0 : tongHd - daGan) + ".");
                }

                string ttMoi = x.XacNhanNgay ? TtDaXacNhan : TtChoXacNhan;
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO THANHTOAN (MAHD, MAHOADON, MANV, SOTIEN, NGAYTHANHTOAN, PHUONGTHUC, MAGIAODICH, NOIDUNG, TRANGTHAI) " +
                    "VALUES (@hd, @hdon, @nv, @tien, @ngay, @pt, @gd, @nd, @tt); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS int);", conn, tran))
                {
                    cmd.Parameters.Add("@hd", SqlDbType.Int).Value = x.MaHD;
                    cmd.Parameters.Add("@hdon", SqlDbType.Int).Value = x.MaHoaDon.HasValue ? (object)x.MaHoaDon.Value : DBNull.Value;
                    cmd.Parameters.Add("@nv", SqlDbType.Int).Value = maNV;
                    SqlParameter pTien = cmd.Parameters.Add("@tien", SqlDbType.Decimal);
                    pTien.Precision = 18; pTien.Scale = 2; pTien.Value = x.SoTien;
                    cmd.Parameters.Add("@ngay", SqlDbType.Date).Value = x.NgayThanhToan.Date;
                    cmd.Parameters.Add("@pt", SqlDbType.VarChar, 30).Value = x.PhuongThuc;
                    cmd.Parameters.Add("@gd", SqlDbType.VarChar, DoDaiMaGiaoDich).Value = string.IsNullOrEmpty(x.MaGiaoDich) ? (object)DBNull.Value : x.MaGiaoDich;
                    cmd.Parameters.Add("@nd", SqlDbType.NVarChar, DoDaiNoiDung).Value = string.IsNullOrEmpty(x.NoiDung) ? (object)DBNull.Value : x.NoiDung;
                    cmd.Parameters.Add("@tt", SqlDbType.VarChar, 20).Value = ttMoi;
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "THANHTOAN", maMoi, null,
                    "SOTIEN=" + x.SoTien.ToString("0.##", CultureInfo.InvariantCulture)
                    + "; NGAY=" + x.NgayThanhToan.ToString("yyyy-MM-dd") + "; PHUONGTHUC=" + x.PhuongThuc + "; TRANGTHAI=" + ttMoi,
                    "Ghi nhận thanh toán " + Tien(x.SoTien) + " cho hợp đồng " + s.SoHopDong + (x.XacNhanNgay ? " (xác nhận ngay)" : " (chờ xác nhận)"));
            });
            return maMoi;
        }

        /// <summary>Chờ xác nhận → Đã xác nhận; kiểm tra lại không vượt công nợ trong giao dịch.</summary>
        public static void XacNhanThanhToan(int maTT, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                int maHD = LayMaHdTheoKhoa(conn, tran, "THANHTOAN", "MATT", maTT);
                if (maHD <= 0) throw new InvalidOperationException("Không tìm thấy khoản thanh toán.");

                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, maHD);
                KiemTraHopDongGhiDuoc(s);

                decimal soTien;
                string tt;
                using (SqlCommand cmd = new SqlCommand("SELECT SOTIEN, TRANGTHAI FROM THANHTOAN WHERE MATT = @id", conn, tran))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maTT;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new InvalidOperationException("Không tìm thấy khoản thanh toán.");
                        soTien = r.GetDecimal(0);
                        tt = r.GetString(1);
                    }
                }
                if (tt != TtChoXacNhan) throw new InvalidOperationException("Khoản thanh toán này không ở trạng thái chờ xác nhận.");

                if (s.DaThu + soTien > s.GiaTri - s.DieuChinh)
                    throw new InvalidOperationException("Xác nhận khoản này sẽ làm tổng số đã thu vượt công nợ của hợp đồng. Đã thu " + Tien(s.DaThu)
                        + ", công nợ sau điều chỉnh " + Tien(s.GiaTri - s.DieuChinh) + ".");

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE THANHTOAN SET TRANGTHAI = 'DA_XAC_NHAN' WHERE MATT = @id AND TRANGTHAI = 'CHO_XAC_NHAN'", conn, tran))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maTT;
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Khoản thanh toán đã thay đổi trạng thái, hãy tải lại danh sách.");
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "THANHTOAN", maTT,
                    "TRANGTHAI=" + TtChoXacNhan, "TRANGTHAI=" + TtDaXacNhan,
                    "Xác nhận đã nhận " + Tien(soTien) + " của hợp đồng " + s.SoHopDong);
            });
        }

        /// <summary>Hủy khoản thanh toán (Chờ xác nhận hoặc Đã xác nhận) kèm lý do; dữ liệu cũ vẫn được giữ lại.</summary>
        public static void HuyThanhToan(int maTT, string lyDo, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                int maHD = LayMaHdTheoKhoa(conn, tran, "THANHTOAN", "MATT", maTT);
                if (maHD <= 0) throw new InvalidOperationException("Không tìm thấy khoản thanh toán.");

                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, maHD);
                KiemTraHopDongGhiDuoc(s);

                decimal soTien;
                string tt;
                using (SqlCommand cmd = new SqlCommand("SELECT SOTIEN, TRANGTHAI FROM THANHTOAN WHERE MATT = @id", conn, tran))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maTT;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new InvalidOperationException("Không tìm thấy khoản thanh toán.");
                        soTien = r.GetDecimal(0);
                        tt = r.GetString(1);
                    }
                }
                if (tt == TtHuy) throw new InvalidOperationException("Khoản thanh toán này đã được hủy trước đó.");

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE THANHTOAN SET TRANGTHAI = 'HUY', LYDOHUY = @ly WHERE MATT = @id AND TRANGTHAI <> 'HUY'", conn, tran))
                {
                    cmd.Parameters.Add("@ly", SqlDbType.NVarChar, DoDaiLyDo).Value = lyDo;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maTT;
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Khoản thanh toán đã thay đổi trạng thái, hãy tải lại danh sách.");
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "HUY_THANH_TOAN", "THANHTOAN", maTT,
                    "TRANGTHAI=" + tt, "TRANGTHAI=" + TtHuy,
                    "Hủy thanh toán " + Tien(soTien) + " của hợp đồng " + s.SoHopDong + ": " + lyDo);
            });
        }

        // ════════════════════════════════════════════════════════════
        //  ĐIỀU CHỈNH CÔNG NỢ
        // ════════════════════════════════════════════════════════════

        /// <summary>Điều chỉnh giảm công nợ của hợp đồng kèm lý do (ví dụ khách chuyển thiếu phí ngân hàng). Trả về MADC vừa tạo.</summary>
        public static int DieuChinhCongNo(DieuChinhCongNoInput x, int maNV, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                SoLieuHopDong s = KhoaVaDocHopDong(conn, tran, x.MaHD);
                KiemTraHopDongGhiDuoc(s);

                decimal conLai = s.GiaTri - s.DieuChinh - s.DaThu - s.ChoXacNhan;
                if (x.SoTien > conLai)
                    throw new InvalidOperationException("Số tiền điều chỉnh vượt công nợ còn lại của hợp đồng. Công nợ còn lại (sau khi trừ khoản chờ xác nhận) là "
                        + Tien(conLai < 0 ? 0 : conLai) + ".");

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO DIEUCHINH_CONGNO (MAHD, MANV, SOTIEN, LYDO) OUTPUT INSERTED.MADC VALUES (@hd, @nv, @tien, @ly)", conn, tran))
                {
                    cmd.Parameters.Add("@hd", SqlDbType.Int).Value = x.MaHD;
                    cmd.Parameters.Add("@nv", SqlDbType.Int).Value = maNV;
                    SqlParameter pTien = cmd.Parameters.Add("@tien", SqlDbType.Decimal);
                    pTien.Precision = 18; pTien.Scale = 2; pTien.Value = x.SoTien;
                    cmd.Parameters.Add("@ly", SqlDbType.NVarChar, DoDaiLyDo).Value = x.LyDo;
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DIEU_CHINH_CONG_NO", "DIEUCHINH_CONGNO", maMoi, null,
                    "SOTIEN=" + x.SoTien.ToString("0.##", CultureInfo.InvariantCulture),
                    "Điều chỉnh giảm công nợ " + Tien(x.SoTien) + " của hợp đồng " + s.SoHopDong + ": " + x.LyDo);
            });
            return maMoi;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH NỘI BỘ
        // ════════════════════════════════════════════════════════════

        /// <summary>Số liệu của hợp đồng đọc trong giao dịch (đã khóa dòng hợp đồng).</summary>
        private sealed class SoLieuHopDong
        {
            public string SoHopDong;
            public string TrangThai;
            public decimal GiaTri;
            public decimal HoaDonHieuLuc;
            public decimal DaThu;
            public decimal ChoXacNhan;
            public decimal DieuChinh;
        }

        /// <summary>Khóa dòng hợp đồng (UPDLOCK, HOLDLOCK) rồi đọc các tổng; mọi thao tác ghi đều đi qua đây để được tuần tự hóa.</summary>
        private static SoLieuHopDong KhoaVaDocHopDong(SqlConnection conn, SqlTransaction tran, int maHD)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT h.SOHOPDONG, h.TRANGTHAI, h.GIATRI, " +
                "  ISNULL((SELECT SUM(TONGGIATRI) FROM HOADON WHERE MAHD = h.MAHD AND TRANGTHAI = 'HIEU_LUC'), 0), " +
                "  ISNULL((SELECT SUM(SOTIEN) FROM THANHTOAN WHERE MAHD = h.MAHD AND TRANGTHAI = 'DA_XAC_NHAN'), 0), " +
                "  ISNULL((SELECT SUM(SOTIEN) FROM THANHTOAN WHERE MAHD = h.MAHD AND TRANGTHAI = 'CHO_XAC_NHAN'), 0), " +
                "  ISNULL((SELECT SUM(SOTIEN) FROM DIEUCHINH_CONGNO WHERE MAHD = h.MAHD), 0) " +
                "FROM HOPDONG h WITH (UPDLOCK, HOLDLOCK) WHERE h.MAHD = @m", conn, tran))
            {
                cmd.Parameters.Add("@m", SqlDbType.Int).Value = maHD;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hợp đồng.");
                    return new SoLieuHopDong
                    {
                        SoHopDong = r.GetString(0),
                        TrangThai = r.GetString(1),
                        GiaTri = r.GetDecimal(2),
                        HoaDonHieuLuc = r.GetDecimal(3),
                        DaThu = r.GetDecimal(4),
                        ChoXacNhan = r.GetDecimal(5),
                        DieuChinh = r.GetDecimal(6)
                    };
                }
            }
        }

        /// <summary>Chỉ hợp đồng đã ký, đang thực hiện hoặc hết hạn mới ghi nhận / thay đổi hóa đơn, thanh toán, công nợ.</summary>
        private static void KiemTraHopDongGhiDuoc(SoLieuHopDong s)
        {
            if (s.TrangThai == "DA_KY" || s.TrangThai == "DANG_THUC_HIEN" || s.TrangThai == "HET_HAN") return;
            if (s.TrangThai == "THANH_LY" || s.TrangThai == "HUY")
                throw new InvalidOperationException("Hợp đồng " + s.SoHopDong + " đã " + (s.TrangThai == "HUY" ? "hủy" : "thanh lý")
                    + ", không ghi nhận hay thay đổi hóa đơn, thanh toán, công nợ được nữa.");
            throw new InvalidOperationException("Hợp đồng " + s.SoHopDong + " chưa được ký kết nên chưa ghi nhận hóa đơn, thanh toán, công nợ.");
        }

        /// <summary>Lấy MAHD của một hóa đơn / khoản thanh toán (chưa khóa); 0 nếu không có.</summary>
        private static int LayMaHdTheoKhoa(SqlConnection conn, SqlTransaction tran, string bang, string cot, int ma)
        {
            // bang, cot là hằng do code truyền vào, không lấy từ người dùng
            using (SqlCommand cmd = new SqlCommand("SELECT MAHD FROM " + bang + " WHERE " + cot + " = @id", conn, tran))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = ma;
                object v = cmd.ExecuteScalar();
                return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
            }
        }

        /// <summary>Tổng số tiền các khoản thanh toán chưa hủy đang gắn với một hóa đơn.</summary>
        private static decimal TongThanhToanGanHoaDon(SqlConnection conn, SqlTransaction tran, int maHoaDon)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(SUM(SOTIEN), 0) FROM THANHTOAN WHERE MAHOADON = @id AND TRANGTHAI <> 'HUY'", conn, tran))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = maHoaDon;
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        /// <summary>Thêm các tham số chung của hóa đơn. themHdTep = true khi INSERT (có @hd và @tep).</summary>
        private static void ThamSoHoaDon(SqlCommand cmd, HoaDonInput x, bool themHdTep)
        {
            if (themHdTep)
            {
                cmd.Parameters.Add("@hd", SqlDbType.Int).Value = x.MaHD;
                cmd.Parameters.Add("@tep", SqlDbType.VarChar, DoDaiDuongDanTep).Value = x.DuongDanTep ?? string.Empty;
            }
            cmd.Parameters.Add("@so", SqlDbType.VarChar, DoDaiSoHoaDon).Value = x.SoHoaDon;
            cmd.Parameters.Add("@ky", SqlDbType.VarChar, DoDaiKyHieu).Value = x.KyHieu;
            cmd.Parameters.Add("@ngay", SqlDbType.Date).Value = x.NgayLap.Date;
            SqlParameter truoc = cmd.Parameters.Add("@truoc", SqlDbType.Decimal);
            truoc.Precision = 18; truoc.Scale = 2; truoc.Value = x.GiaTriTruocThue;
            SqlParameter thue = cmd.Parameters.Add("@thue", SqlDbType.Decimal);
            thue.Precision = 18; thue.Scale = 2; thue.Value = x.TienThue;
            SqlParameter tong = cmd.Parameters.Add("@tong", SqlDbType.Decimal);
            tong.Precision = 18; tong.Scale = 2; tong.Value = x.TongGiaTri;
            cmd.Parameters.Add("@gc", SqlDbType.NVarChar, DoDaiGhiChu).Value = string.IsNullOrEmpty(x.GhiChu) ? (object)DBNull.Value : x.GhiChu;
        }

        private static string MoTaHoaDon(HoaDonInput x)
        {
            return "KYHIEU=" + x.KyHieu + "; SOHOADON=" + x.SoHoaDon + "; NGAYLAP=" + x.NgayLap.ToString("yyyy-MM-dd")
                + "; TRUOCTHUE=" + x.GiaTriTruocThue.ToString("0.##", CultureInfo.InvariantCulture)
                + "; THUE=" + x.TienThue.ToString("0.##", CultureInfo.InvariantCulture);
        }

        public static string TenTrangThaiHoaDon(string tt)
        {
            switch (tt)
            {
                case HdHieuLuc: return "Hiệu lực";
                case HdHuy: return "Đã hủy";
                case HdDaThayThe: return "Đã thay thế";
                case HdDaDieuChinh: return "Đã điều chỉnh";
                default: return tt;
            }
        }

        /// <summary>Nối ghi chú mới vào ghi chú cũ, giữ tối đa 500 ký tự (cắt phần cũ nhất nếu quá dài).</summary>
        private static string NoiGhiChu(string cu, string them)
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(cu)) sb.Append(cu.Trim()).Append(" | ");
            sb.Append(them);
            string s = sb.ToString();
            return s.Length <= DoDaiGhiChu ? s : s.Substring(s.Length - DoDaiGhiChu);
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0") + " đ";
        }
    }
}
