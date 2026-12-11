using System;
using System.Data;
using System.Data.SqlClient;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyDonHang (Nhân viên kinh doanh, CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: DONHANG, CHITIETDONHANG, BAOGIA, CHITIETBAOGIA, COHOI, KHACHHANG, HOPDONG, NGHIEMTHU, SANPHAM, GOIGIA, NHATKY.
    /// Chỉ làm việc với đơn hàng do chính nhân viên lập (DONHANG.MANV).
    /// Luồng trạng thái: MOI → DA_XAC_NHAN → DANG_TRIEN_KHAI → HOAN_THANH; HUY khi còn đang xử lý và chưa gắn hợp đồng.
    /// Mỗi báo giá chỉ có tối đa một đơn hàng (UQ_DONHANG_MABG); đơn đã gắn hợp đồng (MAHD) không được hủy (CK_DONHANG_HD).
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// Lưu ý: DonHangDAL (cũ, bảng DonDichVu) không dùng cho trang này.
    /// </summary>
    public static class QuanLyDonHangDAL
    {
        public const string Moi = "MOI";
        public const string DaXacNhan = "DA_XAC_NHAN";
        public const string DangTrienKhai = "DANG_TRIEN_KHAI";
        public const string HoanThanh = "HOAN_THANH";
        public const string Huy = "HUY";

        public const int DoDaiGhiChuToiDa = 500;

        private const string KhongTimThay = "Không tìm thấy đơn hàng (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string KhongPhaiCuaBan = "Bạn chỉ thao tác được trên đơn hàng do chính mình lập.";

        // ════════════════════════════════════════════════════════════
        //  QUY TẮC TRẠNG THÁI
        // ════════════════════════════════════════════════════════════

        /// <summary>Trạng thái kế tiếp trên luồng chính; null nếu đơn đã hoàn thành hoặc đã hủy.</summary>
        public static string TrangThaiTiepTheo(string tt)
        {
            switch (tt)
            {
                case Moi: return DaXacNhan;
                case DaXacNhan: return DangTrienKhai;
                case DangTrienKhai: return HoanThanh;
                default: return null;
            }
        }

        /// <summary>Đơn còn đang xử lý (chưa hoàn thành, chưa hủy).</summary>
        public static bool DangXuLy(string tt)
        {
            return tt == Moi || tt == DaXacNhan || tt == DangTrienKhai;
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Đơn hàng do nhân viên maNV lập (mới nhất trước), kèm báo giá, cơ hội, khách hàng, hợp đồng.</summary>
        public static DataTable LayDanhSach(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT d.MADH, d.MABG, d.MAHD, d.SODH, d.NGAYDATHANG, d.TONGTIEN, d.TRANGTHAI, d.GHICHU, d.NGAYTAO, " +
                "       b.SOBG, b.NGAYBAOGIA, b.MACH, ch.TENCOHOI, ch.MAKH, kh.MAKHNOIBO, kh.TENDONVI, kh.TRANGTHAI AS TT_KH, " +
                "       hd.SOHOPDONG, hd.TRANGTHAI AS TT_HOPDONG, " +
                "       (SELECT COUNT(*) FROM CHITIETDONHANG c WHERE c.MADH = d.MADH) AS SO_DONG, " +
                "       (SELECT COUNT(*) FROM NGHIEMTHU n WHERE n.MADH = d.MADH) AS SO_NGHIEMTHU " +
                "FROM DONHANG d " +
                "JOIN BAOGIA b ON b.MABG = d.MABG " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "LEFT JOIN HOPDONG hd ON hd.MAHD = d.MAHD " +
                "WHERE d.MANV = @nv " +
                "ORDER BY d.NGAYTAO DESC, d.MADH DESC",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Các dòng sản phẩm của mọi đơn hàng do nhân viên lập (một lần cho cả danh sách).</summary>
        public static DataTable LayChiTiet(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MADH, c.MACTDH, c.MASP, sp.TENSP, sp.DONVITINH, c.MAGOIGIA, gg.TENGOI, " +
                "       c.MOTATAITHOIDIEM, c.SOLUONG, c.DONGIA, c.TYLEGIAM, c.THUESUAT, c.THANHTIEN " +
                "FROM CHITIETDONHANG c " +
                "JOIN DONHANG d ON d.MADH = c.MADH " +
                "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
                "LEFT JOIN GOIGIA gg ON gg.MAGOIGIA = c.MAGOIGIA AND gg.MASP = c.MASP " +
                "WHERE d.MANV = @nv " +
                "ORDER BY c.MADH, c.MACTDH",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>
        /// Báo giá có thể tạo đơn hàng: do nhân viên lập, khách đã chấp nhận, chưa có đơn hàng,
        /// khách hàng chưa ngừng giao dịch.
        /// </summary>
        public static DataTable LayBaoGiaDeTaoDon(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT b.MABG, b.SOBG, b.NGAYBAOGIA, b.TONGTHANHTOAN, b.THOIGIANPHANHOI, " +
                "       ch.TENCOHOI, kh.MAKHNOIBO, kh.TENDONVI " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "WHERE b.MANV = @nv AND b.TRANGTHAI = 'CHAP_NHAN' AND kh.TRANGTHAI <> 'NGUNG_GIAO_DICH' " +
                "  AND NOT EXISTS (SELECT 1 FROM DONHANG d WHERE d.MABG = b.MABG) " +
                "ORDER BY b.THOIGIANPHANHOI DESC, b.MABG DESC",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Các dòng sản phẩm của một báo giá do nhân viên lập (xem trước khi tạo đơn hàng).</summary>
        public static DataTable LayChiTietBaoGia(int maBG, int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MABG, c.MACTBG, c.MASP, sp.TENSP, sp.DONVITINH, c.MAGOIGIA, gg.TENGOI, " +
                "       c.MOTATAITHOIDIEM, c.SOLUONG, c.DONGIA, c.TYLEGIAM, c.THUESUAT, c.THANHTIEN " +
                "FROM CHITIETBAOGIA c " +
                "JOIN BAOGIA b ON b.MABG = c.MABG " +
                "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
                "LEFT JOIN GOIGIA gg ON gg.MAGOIGIA = c.MAGOIGIA AND gg.MASP = c.MASP " +
                "WHERE c.MABG = @id AND b.MANV = @nv " +
                "ORDER BY c.MACTBG",
                new SqlParameter("@id", maBG), new SqlParameter("@nv", maNV));
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Tạo đơn hàng (trạng thái MOI) từ báo giá khách đã chấp nhận, trong một giao dịch:
        /// khóa báo giá, kiểm tra điều kiện, cấp số đơn hàng DH-yyyy-nnnn, sao chép các dòng sản phẩm và tổng giá trị.
        /// Trả về MADH vừa tạo. Ném InvalidOperationException (thông báo hiển thị được) nếu không đủ điều kiện.
        /// </summary>
        public static int TaoTuBaoGia(int maBG, int maNV, DateTime ngayDat, string ghiChu, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                string soBg, ttBg, ttKh;
                int nvBg;
                DateTime ngayBg;
                decimal tong;

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT b.SOBG, b.TRANGTHAI, b.MANV, b.NGAYBAOGIA, b.TONGTHANHTOAN, kh.TRANGTHAI " +
                    "FROM BAOGIA b WITH (UPDLOCK, ROWLOCK) " +
                    "JOIN COHOI ch ON ch.MACH = b.MACH " +
                    "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                    "WHERE b.MABG = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maBG);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                            throw new InvalidOperationException("Không tìm thấy báo giá đã chọn (có thể đã bị thay đổi). Hãy chọn lại.");
                        soBg = rd.GetString(0);
                        ttBg = rd.GetString(1);
                        nvBg = rd.GetInt32(2);
                        ngayBg = rd.GetDateTime(3);
                        tong = rd.GetDecimal(4);
                        ttKh = rd.GetString(5);
                    }
                }

                if (nvBg != maNV)
                    throw new InvalidOperationException("Bạn chỉ tạo được đơn hàng từ báo giá do chính mình lập.");
                if (ttBg != "CHAP_NHAN")
                    throw new InvalidOperationException("Chỉ tạo được đơn hàng từ báo giá khách hàng đã chấp nhận.");
                if (ttKh == "NGUNG_GIAO_DICH")
                    throw new InvalidOperationException("Khách hàng của báo giá đã ngừng giao dịch nên không tạo được đơn hàng.");
                if (ngayDat.Date < ngayBg.Date)
                    throw new InvalidOperationException(
                        "Ngày đặt hàng không được trước ngày lập báo giá (" + ngayBg.ToString("dd/MM/yyyy") + ").");

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 SODH FROM DONHANG WITH (UPDLOCK, HOLDLOCK) WHERE MABG = @bg", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@bg", maBG);
                    object co = cmd.ExecuteScalar();
                    if (co != null && co != DBNull.Value)
                        throw new InvalidOperationException(
                            "Báo giá " + soBg + " đã có đơn hàng " + Convert.ToString(co) + ". Mỗi báo giá chỉ tạo được một đơn hàng.");
                }

                string soDh = TaoSoDH(conn, tran, ngayDat.Year);

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO DONHANG (MABG, MANV, SODH, NGAYDATHANG, TONGTIEN, TRANGTHAI, GHICHU) " +
                    "VALUES (@bg, @nv, @so, @ngay, @tong, 'MOI', @gc); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@bg", maBG);
                    cmd.Parameters.AddWithValue("@nv", maNV);
                    cmd.Parameters.AddWithValue("@so", soDh);
                    cmd.Parameters.AddWithValue("@ngay", ngayDat.Date);
                    cmd.Parameters.AddWithValue("@tong", tong);
                    cmd.Parameters.AddWithValue("@gc", string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim());
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                int soDong;
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO CHITIETDONHANG (MADH, MASP, MAGOIGIA, MOTATAITHOIDIEM, SOLUONG, DONGIA, TYLEGIAM, THUESUAT, THANHTIEN) " +
                    "SELECT @dh, MASP, MAGOIGIA, MOTATAITHOIDIEM, SOLUONG, DONGIA, TYLEGIAM, THUESUAT, THANHTIEN " +
                    "FROM CHITIETBAOGIA WHERE MABG = @bg ORDER BY MACTBG", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@dh", maMoi);
                    cmd.Parameters.AddWithValue("@bg", maBG);
                    soDong = cmd.ExecuteNonQuery();
                }
                if (soDong == 0)
                    throw new InvalidOperationException("Báo giá " + soBg + " không có dòng sản phẩm nào nên không tạo được đơn hàng.");

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "DONHANG", maMoi, null,
                    "{\"SODH\":\"" + soDh + "\",\"SOBG\":\"" + soBg + "\",\"TRANGTHAI\":\"" + Moi + "\"}",
                    Cat("Tạo đơn hàng " + soDh + " từ báo giá " + soBg + " (" + soDong + " dòng)"));
            });
            return maMoi;
        }

        /// <summary>
        /// Cập nhật trạng thái theo luồng MOI → DA_XAC_NHAN → DANG_TRIEN_KHAI → HOAN_THANH, hoặc hủy (HUY).
        /// Hủy: chỉ khi đơn còn đang xử lý và chưa gắn hợp đồng; lý do hủy được ghi vào cuối ghi chú của đơn.
        /// </summary>
        public static void CapNhatTrangThai(int maDH, int maNV, string trangThaiMoi, string lyDo, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                DonHangKhoa k = Khoa(conn, tran, maDH);
                if (k.MaNV != maNV) throw new InvalidOperationException(KhongPhaiCuaBan);

                string ghiChuMoi = k.GhiChu;
                if (trangThaiMoi == Huy)
                {
                    if (!DangXuLy(k.TrangThai))
                        throw new InvalidOperationException("Đơn hàng đã hoàn thành hoặc đã hủy nên không hủy được. Hãy làm mới danh sách.");
                    if (k.MaHD.HasValue)
                        throw new InvalidOperationException(
                            "Đơn hàng đã được gắn vào hợp đồng nên không hủy được. " +
                            "Hãy trao đổi với Kế toán và Quản lý kinh doanh để xử lý hợp đồng trước.");

                    string dong = "[Hủy " + DateTime.Today.ToString("dd/MM/yyyy") + "] " + (lyDo ?? string.Empty).Trim();
                    ghiChuMoi = string.IsNullOrWhiteSpace(k.GhiChu) ? dong : k.GhiChu.TrimEnd() + Environment.NewLine + dong;
                    if (ghiChuMoi.Length > DoDaiGhiChuToiDa)
                        throw new InvalidOperationException(
                            "Ghi chú của đơn hàng đã dài, không đủ chỗ ghi lý do hủy. " +
                            "Hãy rút gọn ghi chú bằng nút \"Sửa ghi chú\" rồi hủy lại.");
                }
                else if (TrangThaiTiepTheo(k.TrangThai) != trangThaiMoi)
                {
                    throw new InvalidOperationException(
                        "Không chuyển được đơn hàng sang trạng thái này từ trạng thái hiện tại. Hãy làm mới danh sách.");
                }

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE DONHANG SET TRANGTHAI = @moi, GHICHU = @gc WHERE MADH = @id AND TRANGTHAI = @cu", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@moi", trangThaiMoi);
                    cmd.Parameters.AddWithValue("@gc", string.IsNullOrWhiteSpace(ghiChuMoi) ? (object)DBNull.Value : ghiChuMoi);
                    cmd.Parameters.AddWithValue("@id", maDH);
                    cmd.Parameters.AddWithValue("@cu", k.TrangThai);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien,
                    trangThaiMoi == Huy ? "HUY" : "DOI_TRANG_THAI", "DONHANG", maDH,
                    "{\"TRANGTHAI\":\"" + k.TrangThai + "\"}", "{\"TRANGTHAI\":\"" + trangThaiMoi + "\"}",
                    Cat(trangThaiMoi == Huy
                        ? "Hủy đơn hàng " + k.SoDH
                        : "Cập nhật trạng thái đơn hàng " + k.SoDH + ": " + k.TrangThai + " → " + trangThaiMoi));
            });
        }

        /// <summary>Sửa ghi chú của đơn hàng còn đang xử lý (bổ sung hồ sơ mua sắm, thỏa thuận với nhà trường...).</summary>
        public static void CapNhatGhiChu(int maDH, int maNV, string ghiChu, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                DonHangKhoa k = Khoa(conn, tran, maDH);
                if (k.MaNV != maNV) throw new InvalidOperationException(KhongPhaiCuaBan);
                if (!DangXuLy(k.TrangThai))
                    throw new InvalidOperationException("Đơn hàng đã hoàn thành hoặc đã hủy nên không sửa ghi chú. Hãy làm mới danh sách.");

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE DONHANG SET GHICHU = @gc WHERE MADH = @id AND TRANGTHAI = @cu", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@gc", string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim());
                    cmd.Parameters.AddWithValue("@id", maDH);
                    cmd.Parameters.AddWithValue("@cu", k.TrangThai);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "DONHANG", maDH, null, null,
                    Cat("Sửa ghi chú đơn hàng " + k.SoDH));
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private sealed class DonHangKhoa
        {
            public string SoDH;
            public string TrangThai;
            public string GhiChu;
            public int MaNV;
            public int? MaHD;
        }

        /// <summary>Đọc và khóa dòng đơn hàng (UPDLOCK) trong giao dịch; ném lỗi nếu không tồn tại.</summary>
        private static DonHangKhoa Khoa(SqlConnection conn, SqlTransaction tran, int maDH)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT SODH, TRANGTHAI, MANV, MAHD, GHICHU FROM DONHANG WITH (UPDLOCK, ROWLOCK) WHERE MADH = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maDH);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                    DonHangKhoa k = new DonHangKhoa();
                    k.SoDH = rd.GetString(0);
                    k.TrangThai = rd.GetString(1);
                    k.MaNV = rd.GetInt32(2);
                    k.MaHD = rd.IsDBNull(3) ? (int?)null : rd.GetInt32(3);
                    k.GhiChu = rd.IsDBNull(4) ? null : rd.GetString(4);
                    return k;
                }
            }
        }

        /// <summary>Số đơn hàng kế tiếp trong năm: DH-yyyy-nnnn (khóa HOLDLOCK để hai người tạo cùng lúc không trùng số).</summary>
        private static string TaoSoDH(SqlConnection conn, SqlTransaction tran, int nam)
        {
            string tienTo = "DH-" + nam + "-";
            int ke;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(SODH, 9, 4) AS INT)), 0) + 1 " +
                "FROM DONHANG WITH (UPDLOCK, HOLDLOCK) " +
                "WHERE SODH LIKE @mau", conn, tran))
            {
                cmd.Parameters.AddWithValue("@mau", tienTo + "[0-9][0-9][0-9][0-9]");
                ke = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return tienTo + ke.ToString("0000");
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }
    }
}
