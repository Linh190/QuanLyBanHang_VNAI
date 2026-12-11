using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyHopDongBan (Kế toán, CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: HOPDONG, DONHANG, BAOGIA, COHOI, KHACHHANG, NHANVIEN, THAMSO_HETHONG, NHATKY.
    ///
    /// Quy trình (báo cáo mục 3.1.2.8, DR-17):
    ///   - Tạo        : hợp đồng MOI gom một hoặc nhiều đơn hàng DA_XAC_NHAN của cùng một khách hàng, chưa thuộc hợp đồng nào;
    ///                  lưu ở trạng thái NHAP và gắn DONHANG.MAHD.
    ///   - Cập nhật   : chỉ sửa được hợp đồng NHAP (kể cả hợp đồng bị Quản lý kinh doanh từ chối đã trả về NHAP);
    ///                  hợp đồng MOI được đổi danh sách đơn hàng, khách hàng thì giữ nguyên.
    ///   - Gửi duyệt  : NHAP → CHO_DUYET (hợp đồng MOI phải có ít nhất một đơn hàng).
    ///   - Ký kết     : DA_DUYET → DA_KY (hoặc DANG_THUC_HIEN nếu ngày hiệu lực đã đến) kèm ngày ký và tệp hợp đồng đã ký.
    ///   - Gia hạn    : tạo hợp đồng GIA_HAN mới (NHAP) liên kết HOPDONG.MAHD_GOC với hợp đồng đang thực hiện hoặc đã hết hạn;
    ///                  không gắn đơn hàng.
    ///   - Theo thời hạn: DA_KY đến ngày hiệu lực thì chuyển sang DANG_THUC_HIEN (DongBoTrangThai).
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class HopDongBanDAL
    {
        public const string Nhap = "NHAP";
        public const string ChoDuyet = "CHO_DUYET";
        public const string DaDuyet = "DA_DUYET";
        public const string DaKy = "DA_KY";
        public const string DangThucHien = "DANG_THUC_HIEN";
        public const string HetHan = "HET_HAN";

        public const string LoaiMoi = "MOI";
        public const string LoaiGiaHan = "GIA_HAN";

        public const int DoDaiSoToiDa = 50;
        public const int DoDaiTenToiDa = 200;
        public const int DoDaiDieuKhoanToiDa = 1000;
        public const int DoDaiCanCuToiDa = 500;
        public const int DoDaiDuongDanToiDa = 500;

        private const string KhongTimThay = "Không tìm thấy hợp đồng (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        /// <summary>Hợp đồng kèm khách hàng, người soạn, người duyệt, hợp đồng gốc, số đơn hàng và số ngày còn lại.</summary>
        private const string TruyVanHopDong =
            "SELECT h.MAHD, h.MAKH, kh.MAKHNOIBO, kh.TENDONVI AS TEN_KH, kh.TRANGTHAI AS TT_KH, " +
            "       h.MAHD_GOC, g.SOHOPDONG AS SO_HD_GOC, h.LOAIHOPDONG, h.SOHOPDONG, h.TENHOPDONG, h.GIATRI, " +
            "       h.NGAYKY, h.NGAYHIEULUC, h.NGAYHETHAN, h.DIEUKHOANTHANHTOAN, h.CANCUKYKET, h.GHICHU, h.TRANGTHAI, " +
            "       h.NGAYDUYET, h.YKIENDUYET, h.DUONGDANTEP, h.NGAYTAO, " +
            "       h.MANV, nv.HOTEN AS TEN_NV_SOAN, h.MANV_DUYET, nd.HOTEN AS TEN_NV_DUYET, " +
            "       (SELECT COUNT(*) FROM DONHANG d WHERE d.MAHD = h.MAHD) AS SO_DON, " +
            "       (SELECT ISNULL(SUM(d.TONGTIEN), 0) FROM DONHANG d WHERE d.MAHD = h.MAHD) AS TONG_DON, " +
            "       (SELECT TOP 1 c.SOHOPDONG FROM HOPDONG c WHERE c.MAHD_GOC = h.MAHD AND c.TRANGTHAI <> 'HUY' " +
            "        ORDER BY c.MAHD DESC) AS SO_HD_GIA_HAN, " +
            "       CASE WHEN h.NGAYHETHAN IS NULL THEN NULL " +
            "            ELSE DATEDIFF(DAY, CAST(SYSDATETIME() AS DATE), h.NGAYHETHAN) END AS CON_LAI " +
            "FROM HOPDONG h " +
            "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
            "LEFT JOIN NHANVIEN nv ON nv.MANV = h.MANV " +
            "LEFT JOIN NHANVIEN nd ON nd.MANV = h.MANV_DUYET " +
            "LEFT JOIN HOPDONG g ON g.MAHD = h.MAHD_GOC ";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Toàn bộ hợp đồng (mới tạo nhất trước).</summary>
        public static DataTable LayDanhSach()
        {
            return DataProvider.ExecuteQuery(TruyVanHopDong + "ORDER BY h.NGAYTAO DESC, h.MAHD DESC");
        }

        /// <summary>Một hợp đồng theo mã (cùng các cột với danh sách).</summary>
        public static DataTable LayMot(int maHD)
        {
            return DataProvider.ExecuteQuery(TruyVanHopDong + "WHERE h.MAHD = @id", new SqlParameter("@id", maHD));
        }

        /// <summary>Số ngày cảnh báo hợp đồng sắp hết hạn: tham số hệ thống, mặc định 30 nếu chưa có hoặc không phải số.</summary>
        public static int LaySoNgayCanhBao()
        {
            object v = DataProvider.ExecuteScalar(
                "SELECT ISNULL(TRY_CAST((SELECT TOP 1 GIATRI FROM THAMSO_HETHONG " +
                "WHERE TENTHAMSO = 'SO_NGAY_CANH_BAO_HOP_DONG') AS INT), 30)");
            return v == null || v == DBNull.Value ? 30 : Convert.ToInt32(v);
        }

        /// <summary>Các đơn hàng thuộc một hợp đồng.</summary>
        public static DataTable LayDonHangCuaHopDong(int maHD)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADH, d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI, b.SOBG, ch.TENCOHOI " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "WHERE d.MAHD = @id " +
                "ORDER BY d.NGAYDATHANG, d.MADH",
                new SqlParameter("@id", maHD));
        }

        /// <summary>Khách hàng đang giao dịch có đơn hàng đã xác nhận mà chưa thuộc hợp đồng nào (nguồn để lập hợp đồng mới).</summary>
        public static DataTable LayKhachHangCoDonCho()
        {
            return DataProvider.ExecuteQuery(
                "SELECT kh.MAKH, kh.MAKHNOIBO, kh.TENDONVI, COUNT(*) AS SO_DON, ISNULL(SUM(d.TONGTIEN), 0) AS TONG " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "WHERE d.TRANGTHAI = 'DA_XAC_NHAN' AND d.MAHD IS NULL AND kh.TRANGTHAI = 'HOAT_DONG' " +
                "GROUP BY kh.MAKH, kh.MAKHNOIBO, kh.TENDONVI " +
                "ORDER BY kh.TENDONVI");
        }

        /// <summary>
        /// Đơn hàng của khách hàng có thể gom vào hợp đồng: đã xác nhận và chưa thuộc hợp đồng nào,
        /// cộng thêm các đơn hàng đang thuộc chính hợp đồng maHD (khi sửa; maHD = 0 khi tạo mới). DA_CHON = 1 cho đơn đã thuộc maHD.
        /// </summary>
        public static DataTable LayDonHangCoTheChon(int maKH, int maHD)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADH, d.SODH, d.NGAYDATHANG, d.TONGTIEN, b.SOBG, ch.TENCOHOI, " +
                "       CASE WHEN d.MAHD = @hd THEN 1 ELSE 0 END AS DA_CHON " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "WHERE ch.MAKH = @kh AND d.TRANGTHAI = 'DA_XAC_NHAN' AND (d.MAHD IS NULL OR d.MAHD = @hd) " +
                "ORDER BY d.NGAYDATHANG, d.MADH",
                new SqlParameter("@kh", maKH), new SqlParameter("@hd", maHD));
        }

        /// <summary>Số thứ tự kế tiếp trong năm cho số hợp đồng dạng nnnn/yyyy/HD-VNAI (lớn nhất hiện có + 1).</summary>
        public static int LaySoThuTuTiepTheo(int nam)
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT SOHOPDONG FROM HOPDONG WHERE SOHOPDONG LIKE @p",
                new SqlParameter("@p", "%/" + nam.ToString(CultureInfo.InvariantCulture) + "/HD-VNAI"));

            int max = 0;
            foreach (DataRow r in dt.Rows)
            {
                string s = Convert.ToString(r["SOHOPDONG"]);
                int i = s.IndexOf('/');
                int n;
                if (i > 0 && int.TryParse(s.Substring(0, i), NumberStyles.None, CultureInfo.InvariantCulture, out n) && n > max)
                    max = n;
            }
            return max + 1;
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Tạo hợp đồng mới (NHAP) và gắn các đơn hàng đã chọn. Trả về MAHD vừa tạo.
        /// Ném InvalidOperationException (thông báo hiển thị được) nếu khách hàng đã ngừng giao dịch, số hợp đồng đã dùng
        /// hoặc có đơn hàng không còn đủ điều kiện (đã thuộc hợp đồng khác, chưa xác nhận hoặc của khách hàng khác).
        /// </summary>
        public static int Tao(HopDongBanInput x, int maNvSoan, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                KiemTraKhachHangHoatDong(conn, tran, x.MaKH);
                KiemTraSoChuaDung(conn, tran, x.SoHopDong, 0);

                maMoi = ThemHopDong(conn, tran, x, LoaiMoi, null, maNvSoan);
                LienKetDonHang(conn, tran, maMoi, x.MaKH, DonHangKhongTrung(x.MaDonHang));

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "HOPDONG", maMoi, null,
                    "{\"SOHOPDONG\":\"" + Esc(x.SoHopDong) + "\",\"TRANGTHAI\":\"" + Nhap + "\",\"SO_DON\":" + DonHangKhongTrung(x.MaDonHang).Count + "}",
                    Cat("Kế toán soạn hợp đồng " + x.SoHopDong + " từ " + DonHangKhongTrung(x.MaDonHang).Count + " đơn hàng đã xác nhận"));
            });
            return maMoi;
        }

        /// <summary>
        /// Cập nhật nội dung hợp đồng ở trạng thái NHAP. Khách hàng giữ nguyên. Hợp đồng MOI: đồng bộ danh sách đơn hàng
        /// (bỏ liên kết đơn không còn chọn, gắn đơn mới chọn).
        /// </summary>
        public static void CapNhat(HopDongBanInput x, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string ttHd, loai, soCu;
                int maKhHd;
                decimal giaTriCu;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.TRANGTHAI, h.LOAIHOPDONG, h.MAKH, h.SOHOPDONG, h.GIATRI " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", x.MaHD);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        ttHd = rd.GetString(0);
                        loai = rd.GetString(1);
                        maKhHd = rd.GetInt32(2);
                        soCu = rd.GetString(3);
                        giaTriCu = rd.GetDecimal(4);
                    }
                }

                if (ttHd != Nhap)
                    throw new InvalidOperationException(
                        "Chỉ sửa được hợp đồng ở trạng thái Nháp. Hợp đồng " + soCu + " đã được gửi duyệt hoặc xử lý. Hãy làm mới danh sách.");
                if (maKhHd != x.MaKH)
                    throw new InvalidOperationException("Không đổi được khách hàng của hợp đồng đã lập. Hãy lập hợp đồng mới nếu chọn khách hàng khác.");

                KiemTraSoChuaDung(conn, tran, x.SoHopDong, x.MaHD);

                List<int> dsMoi = DonHangKhongTrung(x.MaDonHang);
                if (loai == LoaiMoi && dsMoi.Count == 0)
                    throw new InvalidOperationException("Hợp đồng phải gồm ít nhất một đơn hàng đã xác nhận.");

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOPDONG SET SOHOPDONG = @so, TENHOPDONG = @ten, GIATRI = @gt, NGAYHIEULUC = @hl, NGAYHETHAN = @hh, " +
                    "DIEUKHOANTHANHTOAN = @dk, CANCUKYKET = @cc, GHICHU = @gc " +
                    "WHERE MAHD = @id AND TRANGTHAI = 'NHAP'", conn, tran))
                {
                    GanThamSoNoiDung(cmd, x);
                    cmd.Parameters.AddWithValue("@id", x.MaHD);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(KhongTimThay);
                }

                if (loai == LoaiMoi)
                {
                    List<int> dsCu = new List<int>();
                    using (SqlCommand cmd = new SqlCommand("SELECT MADH FROM DONHANG WHERE MAHD = @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", x.MaHD);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read()) dsCu.Add(rd.GetInt32(0));
                        }
                    }

                    foreach (int maDH in dsCu)
                    {
                        if (dsMoi.Contains(maDH)) continue;
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE DONHANG SET MAHD = NULL WHERE MADH = @dh AND MAHD = @hd", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@dh", maDH);
                            cmd.Parameters.AddWithValue("@hd", x.MaHD);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    List<int> canThem = new List<int>();
                    foreach (int maDH in dsMoi)
                    {
                        if (!dsCu.Contains(maDH)) canThem.Add(maDH);
                    }
                    LienKetDonHang(conn, tran, x.MaHD, x.MaKH, canThem);
                }

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "HOPDONG", x.MaHD,
                    "{\"SOHOPDONG\":\"" + Esc(soCu) + "\",\"GIATRI\":" + giaTriCu.ToString("0.##", CultureInfo.InvariantCulture) + "}",
                    "{\"SOHOPDONG\":\"" + Esc(x.SoHopDong) + "\",\"GIATRI\":" + x.GiaTri.ToString("0.##", CultureInfo.InvariantCulture) + "}",
                    Cat("Kế toán sửa hợp đồng " + x.SoHopDong));
            });
        }

        /// <summary>Gửi duyệt: NHAP → CHO_DUYET. Hợp đồng MOI phải có ít nhất một đơn hàng; khách hàng phải còn giao dịch.</summary>
        public static void GuiDuyet(int maHD, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string so, tt, loai, ttKh;
                decimal giaTri;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.SOHOPDONG, h.TRANGTHAI, h.LOAIHOPDONG, h.GIATRI, kh.TRANGTHAI " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) " +
                    "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                    "WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        so = rd.GetString(0);
                        tt = rd.GetString(1);
                        loai = rd.GetString(2);
                        giaTri = rd.GetDecimal(3);
                        ttKh = rd.GetString(4);
                    }
                }

                if (tt != Nhap)
                    throw new InvalidOperationException("Hợp đồng " + so + " không còn ở trạng thái Nháp (có thể đã được gửi duyệt). Hãy làm mới danh sách.");
                if (ttKh == "NGUNG_GIAO_DICH")
                    throw new InvalidOperationException("Khách hàng của hợp đồng " + so + " đã ngừng giao dịch nên không gửi duyệt được.");
                if (giaTri <= 0)
                    throw new InvalidOperationException("Giá trị hợp đồng phải lớn hơn 0 trước khi gửi duyệt.");

                if (loai == LoaiMoi)
                {
                    int soDon;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM DONHANG WHERE MAHD = @id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", maHD);
                        soDon = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (soDon == 0)
                        throw new InvalidOperationException("Hợp đồng " + so + " chưa có đơn hàng nào. Hãy cập nhật hợp đồng và chọn đơn hàng trước khi gửi duyệt.");
                }

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOPDONG SET TRANGTHAI = 'CHO_DUYET' WHERE MAHD = @id AND TRANGTHAI = 'NHAP'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOPDONG", maHD,
                    "{\"TRANGTHAI\":\"" + Nhap + "\"}", "{\"TRANGTHAI\":\"" + ChoDuyet + "\"}",
                    Cat("Kế toán gửi hợp đồng " + so + " đến Quản lý kinh doanh duyệt"));
            });
        }

        /// <summary>
        /// Ghi nhận ký kết: DA_DUYET → DA_KY (hoặc DANG_THUC_HIEN nếu ngày hiệu lực đã đến) kèm ngày ký và tệp hợp đồng đã ký.
        /// Trả về trạng thái mới. Ngày ký không được trước ngày Quản lý kinh doanh duyệt.
        /// </summary>
        public static string GhiNhanKy(int maHD, DateTime ngayKy, string duongDanTep, int? nguoiThucHien)
        {
            string ttMoi = null;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string so, tt;
                DateTime hieuLuc;
                DateTime? ngayDuyet;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.SOHOPDONG, h.TRANGTHAI, h.NGAYHIEULUC, h.NGAYDUYET " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maHD);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        so = rd.GetString(0);
                        tt = rd.GetString(1);
                        hieuLuc = rd.GetDateTime(2);
                        ngayDuyet = rd.IsDBNull(3) ? (DateTime?)null : rd.GetDateTime(3);
                    }
                }

                if (tt != DaDuyet)
                    throw new InvalidOperationException("Chỉ ghi nhận ký kết cho hợp đồng đã được duyệt. Hợp đồng " + so + " không còn ở trạng thái Đã duyệt. Hãy làm mới danh sách.");
                if (ngayKy.Date > DateTime.Today)
                    throw new InvalidOperationException("Ngày ký không được ở tương lai.");
                if (ngayDuyet.HasValue && ngayKy.Date < ngayDuyet.Value.Date)
                    throw new InvalidOperationException("Ngày ký không được trước ngày hợp đồng được duyệt (" + ngayDuyet.Value.ToString("dd/MM/yyyy") + ").");

                ttMoi = hieuLuc.Date <= DateTime.Today ? DangThucHien : DaKy;

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE HOPDONG SET TRANGTHAI = @tt, NGAYKY = @ky, DUONGDANTEP = @tep " +
                    "WHERE MAHD = @id AND TRANGTHAI = 'DA_DUYET'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@tt", ttMoi);
                    cmd.Parameters.AddWithValue("@ky", ngayKy.Date);
                    cmd.Parameters.AddWithValue("@tep", duongDanTep);
                    cmd.Parameters.AddWithValue("@id", maHD);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOPDONG", maHD,
                    "{\"TRANGTHAI\":\"" + DaDuyet + "\"}",
                    "{\"TRANGTHAI\":\"" + ttMoi + "\",\"NGAYKY\":\"" + ngayKy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "\"}",
                    Cat("Kế toán ghi nhận ký kết hợp đồng " + so + " ngày " + ngayKy.ToString("dd/MM/yyyy")));
            });
            return ttMoi;
        }

        /// <summary>
        /// Lập hợp đồng gia hạn (NHAP) liên kết với hợp đồng gốc. Hợp đồng gốc phải đang thực hiện hoặc đã hết hạn, có ngày hết hạn,
        /// chưa có hợp đồng gia hạn khác (trừ hợp đồng đã hủy); ngày hiệu lực mới phải sau ngày hết hạn của hợp đồng gốc.
        /// Trả về MAHD của hợp đồng gia hạn.
        /// </summary>
        public static int TaoGiaHan(HopDongBanInput x, int maNvSoan, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string soGoc, ttGoc, ttKh;
                int maKhGoc;
                DateTime? hetHanGoc;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.SOHOPDONG, h.TRANGTHAI, h.MAKH, h.NGAYHETHAN, kh.TRANGTHAI " +
                    "FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) " +
                    "JOIN KHACHHANG kh ON kh.MAKH = h.MAKH " +
                    "WHERE h.MAHD = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", x.MaHdGoc);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                        soGoc = rd.GetString(0);
                        ttGoc = rd.GetString(1);
                        maKhGoc = rd.GetInt32(2);
                        hetHanGoc = rd.IsDBNull(3) ? (DateTime?)null : rd.GetDateTime(3);
                        ttKh = rd.GetString(4);
                    }
                }

                if (ttGoc != DangThucHien && ttGoc != HetHan)
                    throw new InvalidOperationException("Chỉ gia hạn được hợp đồng đang thực hiện hoặc đã hết hạn. Hợp đồng " + soGoc + " không ở các trạng thái đó. Hãy làm mới danh sách.");
                if (!hetHanGoc.HasValue)
                    throw new InvalidOperationException("Hợp đồng " + soGoc + " không có ngày hết hạn nên không cần gia hạn.");
                if (maKhGoc != x.MaKH)
                    throw new InvalidOperationException("Hợp đồng gia hạn phải cùng khách hàng với hợp đồng gốc.");
                if (ttKh != "HOAT_DONG")
                    throw new InvalidOperationException("Khách hàng đã ngừng giao dịch nên không lập được hợp đồng gia hạn.");
                if (x.NgayHieuLuc.Date <= hetHanGoc.Value.Date)
                    throw new InvalidOperationException("Ngày hiệu lực của hợp đồng gia hạn phải sau ngày hết hạn của hợp đồng gốc (" + hetHanGoc.Value.ToString("dd/MM/yyyy") + ").");

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 SOHOPDONG FROM HOPDONG WHERE MAHD_GOC = @id AND TRANGTHAI <> 'HUY'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", x.MaHdGoc);
                    object v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value)
                        throw new InvalidOperationException("Hợp đồng " + soGoc + " đã có hợp đồng gia hạn " + Convert.ToString(v) + ".");
                }

                KiemTraSoChuaDung(conn, tran, x.SoHopDong, 0);

                maMoi = ThemHopDong(conn, tran, x, LoaiGiaHan, x.MaHdGoc, maNvSoan);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "HOPDONG", maMoi, null,
                    "{\"SOHOPDONG\":\"" + Esc(x.SoHopDong) + "\",\"LOAIHOPDONG\":\"" + LoaiGiaHan + "\",\"TRANGTHAI\":\"" + Nhap + "\"}",
                    Cat("Kế toán lập hợp đồng gia hạn " + x.SoHopDong + " cho hợp đồng " + soGoc));
            });
            return maMoi;
        }

        /// <summary>
        /// Hợp đồng đã ký đến ngày hiệu lực thì chuyển sang đang thực hiện (bước 7 của quy trình).
        /// Trả về số hợp đồng đã chuyển.
        /// </summary>
        public static int DongBoTrangThai(int? nguoiThucHien)
        {
            int soChuyen = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                DataTable ds = new DataTable();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MAHD, SOHOPDONG FROM HOPDONG WITH (UPDLOCK, ROWLOCK) " +
                    "WHERE TRANGTHAI = 'DA_KY' AND NGAYHIEULUC <= CAST(SYSDATETIME() AS DATE)", conn, tran))
                using (SqlDataAdapter ad = new SqlDataAdapter(cmd))
                {
                    ad.Fill(ds);
                }

                foreach (DataRow r in ds.Rows)
                {
                    int ma = Convert.ToInt32(r["MAHD"]);
                    int n;
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE HOPDONG SET TRANGTHAI = 'DANG_THUC_HIEN' WHERE MAHD = @id AND TRANGTHAI = 'DA_KY'", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", ma);
                        n = cmd.ExecuteNonQuery();
                    }
                    if (n == 0) continue;

                    QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOPDONG", ma,
                        "{\"TRANGTHAI\":\"" + DaKy + "\"}", "{\"TRANGTHAI\":\"" + DangThucHien + "\"}",
                        Cat("Hợp đồng " + Convert.ToString(r["SOHOPDONG"]) + " đến ngày hiệu lực, chuyển sang đang thực hiện"));
                    soChuyen++;
                }
            });
            return soChuyen;
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Hợp đồng đang thực hiện đã quá ngày hết hạn mà không có hợp đồng gia hạn (trừ hợp đồng đã hủy) thì chuyển sang hết hạn
        /// (bước 10 của quy trình). Trả về số hợp đồng đã chuyển.
        /// </summary>
        public static int DongBoHetHan(int? nguoiThucHien)
        {
            int soChuyen = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                DataTable ds = new DataTable();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT h.MAHD, h.SOHOPDONG FROM HOPDONG h WITH (UPDLOCK, ROWLOCK) " +
                    "WHERE h.TRANGTHAI = 'DANG_THUC_HIEN' AND h.NGAYHETHAN IS NOT NULL " +
                    "  AND h.NGAYHETHAN < CAST(SYSDATETIME() AS DATE) " +
                    "  AND NOT EXISTS (SELECT 1 FROM HOPDONG c WHERE c.MAHD_GOC = h.MAHD AND c.TRANGTHAI <> 'HUY')", conn, tran))
                using (SqlDataAdapter ad = new SqlDataAdapter(cmd))
                {
                    ad.Fill(ds);
                }

                foreach (DataRow r in ds.Rows)
                {
                    int ma = Convert.ToInt32(r["MAHD"]);
                    int n;
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE HOPDONG SET TRANGTHAI = 'HET_HAN' WHERE MAHD = @id AND TRANGTHAI = 'DANG_THUC_HIEN'", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", ma);
                        n = cmd.ExecuteNonQuery();
                    }
                    if (n == 0) continue;

                    QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "DOI_TRANG_THAI", "HOPDONG", ma,
                        "{\"TRANGTHAI\":\"" + DangThucHien + "\"}", "{\"TRANGTHAI\":\"" + HetHan + "\"}",
                        Cat("Hợp đồng " + Convert.ToString(r["SOHOPDONG"]) + " quá hạn mà chưa gia hạn, chuyển sang hết hạn"));
                    soChuyen++;
                }
            });
            return soChuyen;
        }

        private static int ThemHopDong(SqlConnection conn, SqlTransaction tran, HopDongBanInput x, string loai, int? maGoc, int maNvSoan)
        {
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO HOPDONG (MAKH, MAHD_GOC, LOAIHOPDONG, MANV, SOHOPDONG, TENHOPDONG, GIATRI, NGAYHIEULUC, NGAYHETHAN, " +
                "                     DIEUKHOANTHANHTOAN, CANCUKYKET, GHICHU) " +
                "VALUES (@kh, @goc, @loai, @nv, @so, @ten, @gt, @hl, @hh, @dk, @cc, @gc); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
            {
                GanThamSoNoiDung(cmd, x);
                cmd.Parameters.AddWithValue("@kh", x.MaKH);
                cmd.Parameters.AddWithValue("@goc", maGoc.HasValue ? (object)maGoc.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@nv", maNvSoan);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Tham số nội dung dùng chung cho INSERT và UPDATE: @so, @ten, @gt, @hl, @hh, @dk, @cc, @gc.</summary>
        private static void GanThamSoNoiDung(SqlCommand cmd, HopDongBanInput x)
        {
            cmd.Parameters.AddWithValue("@so", x.SoHopDong.Trim());
            cmd.Parameters.AddWithValue("@ten", x.TenHopDong.Trim());

            SqlParameter gt = new SqlParameter("@gt", SqlDbType.Decimal);
            gt.Precision = 18;
            gt.Scale = 2;
            gt.Value = x.GiaTri;
            cmd.Parameters.Add(gt);

            cmd.Parameters.AddWithValue("@hl", x.NgayHieuLuc.Date);
            cmd.Parameters.AddWithValue("@hh", x.NgayHetHan.HasValue ? (object)x.NgayHetHan.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@dk", QuanLyKhachHangDAL.Gt(x.DieuKhoanThanhToan));
            cmd.Parameters.AddWithValue("@cc", QuanLyKhachHangDAL.Gt(x.CanCuKyKet));
            cmd.Parameters.AddWithValue("@gc", QuanLyKhachHangDAL.Gt(x.GhiChu));
        }

        /// <summary>Gắn đơn hàng vào hợp đồng; mỗi đơn phải đã xác nhận, chưa thuộc hợp đồng nào và của đúng khách hàng.</summary>
        private static void LienKetDonHang(SqlConnection conn, SqlTransaction tran, int maHD, int maKH, List<int> dsMaDH)
        {
            foreach (int maDH in dsMaDH)
            {
                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE d SET d.MAHD = @hd " +
                    "FROM DONHANG d " +
                    "JOIN BAOGIA b ON b.MABG = d.MABG " +
                    "JOIN COHOI c ON c.MACH = b.MACH " +
                    "WHERE d.MADH = @dh AND d.MAHD IS NULL AND d.TRANGTHAI = 'DA_XAC_NHAN' AND c.MAKH = @kh", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@hd", maHD);
                    cmd.Parameters.AddWithValue("@dh", maDH);
                    cmd.Parameters.AddWithValue("@kh", maKH);
                    n = cmd.ExecuteNonQuery();
                }

                if (n == 0)
                    throw new InvalidOperationException(
                        "Đơn hàng " + SoDon(conn, tran, maDH) + " không còn đủ điều kiện (đã thuộc hợp đồng khác, chưa xác nhận hoặc không phải của khách hàng này). Hãy làm mới và chọn lại.");
            }
        }

        private static string SoDon(SqlConnection conn, SqlTransaction tran, int maDH)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT SODH FROM DONHANG WHERE MADH = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maDH);
                object v = cmd.ExecuteScalar();
                return v == null || v == DBNull.Value ? "#" + maDH : Convert.ToString(v).Trim();
            }
        }

        private static List<int> DonHangKhongTrung(List<int> ds)
        {
            List<int> kq = new List<int>();
            if (ds == null) return kq;
            foreach (int m in ds)
            {
                if (!kq.Contains(m)) kq.Add(m);
            }
            return kq;
        }

        private static void KiemTraKhachHangHoatDong(SqlConnection conn, SqlTransaction tran, int maKH)
        {
            string tt;
            using (SqlCommand cmd = new SqlCommand("SELECT TRANGTHAI FROM KHACHHANG WHERE MAKH = @k", conn, tran))
            {
                cmd.Parameters.AddWithValue("@k", maKH);
                object v = cmd.ExecuteScalar();
                if (v == null || v == DBNull.Value)
                    throw new InvalidOperationException("Không tìm thấy khách hàng. Hãy làm mới danh sách.");
                tt = Convert.ToString(v);
            }
            if (tt != "HOAT_DONG")
                throw new InvalidOperationException("Khách hàng đã ngừng giao dịch nên không lập được hợp đồng.");
        }

        private static void KiemTraSoChuaDung(SqlConnection conn, SqlTransaction tran, string soHopDong, int boQuaMaHD)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM HOPDONG WHERE SOHOPDONG = @so AND MAHD <> @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@so", soHopDong.Trim());
                cmd.Parameters.AddWithValue("@id", boQuaMaHD);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Số hợp đồng " + soHopDong.Trim() + " đã được dùng cho hợp đồng khác. Hãy nhập số khác.");
            }
        }

        private static string Esc(string s)
        {
            return (s ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }
    }
}
