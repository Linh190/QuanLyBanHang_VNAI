using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Giá trị hiện tại của các tham số hệ thống mà frmThamSoHeThong cho chỉnh sửa,
    /// kèm giá trị gốc đọc từ CSDL (để phát hiện người khác vừa sửa khi lưu).
    /// </summary>
    public sealed class ThamSoCauHinh
    {
        // Số lần đăng nhập sai liên tiếp tối đa
        public int SoLanSaiToiDa;          // giá trị dùng để hiển thị (đã hợp lệ; mặc định nếu thiếu / sai)
        public string GocSoLanSai;         // chuỗi đang lưu trong CSDL (null nếu chưa có)
        public bool CoSoLanSai;            // tham số đã có trong CSDL
        public bool HopLeSoLanSai;         // giá trị đang lưu là số nguyên nằm trong khoảng cho phép

        // Số ngày cảnh báo hợp đồng sắp hết hạn
        public int SoNgayCanhBao;
        public string GocSoNgay;
        public bool CoSoNgay;
        public bool HopLeSoNgay;

        /// <summary>Toàn bộ dòng THAMSO_HETHONG (TENTHAMSO, GIATRI, MOTA).</summary>
        public DataTable TatCa;

        /// <summary>Cần ghi lại dù người dùng không đổi số: tham số thiếu hoặc giá trị lưu không hợp lệ.</summary>
        public bool CanLuuSoLanSai { get { return !CoSoLanSai || !HopLeSoLanSai; } }
        public bool CanLuuSoNgay { get { return !CoSoNgay || !HopLeSoNgay; } }
    }

    /// <summary>Kết quả thao tác ghi: Loi = null là thành công, ThongBao là câu mô tả để hiển thị.</summary>
    public sealed class KetQuaThamSo
    {
        public string Loi;
        public string ThongBao;
        public bool ThanhCong { get { return Loi == null; } }
    }

    /// <summary>
    /// Nghiệp vụ trang frmThamSoHeThong (QT 1.1.2.8 b8, 1.1.2.16 b2).
    ///
    /// Tham số quản lý:
    ///   SO_LAN_SAI_MAT_KHAU        : đăng nhập sai liên tiếp quá số lần này thì khóa tài khoản (TaiKhoanDAL.TryLogin).
    ///   SO_NGAY_CANH_BAO_HOP_DONG  : cảnh báo hợp đồng sắp hết hạn (VW_HOPDONG_SAP_HET_HAN).
    ///
    /// Chỉ quản trị viên được xem / sửa. Giá trị có hiệu lực ngay vì nơi dùng đọc lại từ CSDL ở mỗi lần cần.
    /// Thao tác ghi trả về KetQuaThamSo, không ném ngoại lệ ra form.
    /// </summary>
    public class ThamSoBUS
    {
        public const string KhoaSoLanSai = "SO_LAN_SAI_MAT_KHAU";
        public const string KhoaSoNgayCanhBao = "SO_NGAY_CANH_BAO_HOP_DONG";

        // Khoảng cho phép: tối thiểu 3 lần để một lần gõ nhầm không dẫn tới khóa ngay, tối đa 10 để chặn dò mật khẩu.
        public const int SaiToiThieu = 3;
        public const int SaiToiDa = 10;
        public const int SaiMacDinh = 5;

        public const int NgayToiThieu = 1;
        public const int NgayToiDa = 365;
        public const int NgayMacDinh = 30;

        public const string MoTaSoLanSai = "Số lần đăng nhập sai liên tiếp trước khi khóa tài khoản";
        public const string MoTaSoNgay = "Số ngày cảnh báo hợp đồng sắp hết hạn";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public ThamSoCauHinh Doc()
        {
            string loi = KiemTraQuanTri();
            if (loi != null) throw new UnauthorizedAccessException(loi);

            DataTable dt = ThamSoDAL.LayTatCa();
            ThamSoCauHinh ch = new ThamSoCauHinh { TatCa = dt };

            DocMot(dt, KhoaSoLanSai, SaiToiThieu, SaiToiDa, SaiMacDinh,
                out ch.SoLanSaiToiDa, out ch.GocSoLanSai, out ch.CoSoLanSai, out ch.HopLeSoLanSai);
            DocMot(dt, KhoaSoNgayCanhBao, NgayToiThieu, NgayToiDa, NgayMacDinh,
                out ch.SoNgayCanhBao, out ch.GocSoNgay, out ch.CoSoNgay, out ch.HopLeSoNgay);

            return ch;
        }

        private static void DocMot(DataTable dt, string khoa, int min, int max, int macDinh,
                                   out int giaTri, out string goc, out bool co, out bool hopLe)
        {
            giaTri = macDinh;
            goc = null;
            co = false;
            hopLe = false;

            foreach (DataRow r in dt.Rows)
            {
                if (!string.Equals(Convert.ToString(r["TENTHAMSO"]), khoa, StringComparison.OrdinalIgnoreCase))
                    continue;

                co = true;
                goc = r["GIATRI"] == DBNull.Value ? null : Convert.ToString(r["GIATRI"]);

                int n;
                if (goc != null && int.TryParse(goc.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)
                    && n >= min && n <= max)
                {
                    giaTri = n;
                    hopLe = true;
                }
                break;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Lưu hai tham số. goc là giá trị form đã tải; nếu CSDL đã khác goc (người khác vừa sửa) thì từ chối.
        /// Chỉ ghi tham số thực sự thay đổi (hoặc đang thiếu / không hợp lệ trong CSDL).
        /// </summary>
        public KetQuaThamSo Luu(int soLanSai, int soNgay, ThamSoCauHinh goc)
        {
            string loi = KiemTraQuanTri();
            if (loi != null) return Loi(loi);
            if (goc == null) return Loi("Chưa có dữ liệu gốc để so sánh. Hãy làm mới rồi thử lại.");

            if (soLanSai < SaiToiThieu || soLanSai > SaiToiDa)
                return Loi("Số lần đăng nhập sai tối đa phải từ " + SaiToiThieu + " đến " + SaiToiDa + ".");
            if (soNgay < NgayToiThieu || soNgay > NgayToiDa)
                return Loi("Số ngày cảnh báo hợp đồng phải từ " + NgayToiThieu + " đến " + NgayToiDa + ".");

            List<ThamSoThayDoi> ds = new List<ThamSoThayDoi>();

            if (goc.CanLuuSoLanSai || soLanSai != goc.SoLanSaiToiDa)
                ds.Add(new ThamSoThayDoi
                {
                    Ten = KhoaSoLanSai,
                    GiaTriMoi = soLanSai.ToString(CultureInfo.InvariantCulture),
                    GiaTriCu = goc.GocSoLanSai,
                    MoTa = MoTaSoLanSai
                });

            if (goc.CanLuuSoNgay || soNgay != goc.SoNgayCanhBao)
                ds.Add(new ThamSoThayDoi
                {
                    Ten = KhoaSoNgayCanhBao,
                    GiaTriMoi = soNgay.ToString(CultureInfo.InvariantCulture),
                    GiaTriCu = goc.GocSoNgay,
                    MoTa = MoTaSoNgay
                });

            if (ds.Count == 0)
                return new KetQuaThamSo { ThongBao = "Không có thay đổi nào để lưu." };

            try
            {
                ThamSoDAL.Luu(ds, LayNguoiThucHien());
                return new KetQuaThamSo
                {
                    ThongBao = "Đã lưu " + ds.Count + " tham số. Có hiệu lực ngay, không cần khởi động lại."
                };
            }
            catch (InvalidOperationException ex) { return Loi(ex.Message); }
            catch (SqlException ex) { return Loi(DichLoiSql(ex)); }
            catch (Exception ex) { return Loi("Không lưu được: " + Ngan(ex)); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static KetQuaThamSo Loi(string loi)
        {
            return new KetQuaThamSo { Loi = loi };
        }

        private static string KiemTraQuanTri()
        {
            return string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase)
                ? null
                : "Chỉ quản trị viên hệ thống mới được xem và thay đổi tham số hệ thống.";
        }

        /// <summary>MATK của người đang đăng nhập (để ghi nhật ký).</summary>
        private static int? LayNguoiThucHien()
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id)) return id;
            return QuanLyTaiKhoanDAL.LayMaTaiKhoan(Session.UserName);
        }

        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 208) return "Chưa có bảng THAMSO_HETHONG trong cơ sở dữ liệu (" + Ngan(ex) + "). Hãy chạy file tạo CSDL.";
            if (ex.Number == 2627 || ex.Number == 2601) return "Tham số vừa được tạo bởi người khác. Hãy làm mới rồi thử lại.";
            return "Lỗi cơ sở dữ liệu: " + Ngan(ex);
        }

        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
