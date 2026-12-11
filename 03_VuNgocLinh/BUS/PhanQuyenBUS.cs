using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>Thao tác trên quyền riêng của một tài khoản.</summary>
    public enum ThaoTacQuyen
    {
        CapThem,      // cấp thêm quyền mà vai trò không có (hoặc khôi phục quyền đã bị thu hồi)
        ThuHoi,       // thu hồi quyền mà vai trò có (hoặc bỏ quyền đã cấp thêm)
        VeMacDinh     // xóa quyền riêng, quay về đúng theo vai trò
    }

    /// <summary>
    /// Nghiệp vụ trang frmPhanQuyen. Các thao tác ghi trả về chuỗi lỗi (null = thành công)
    /// để form hiển thị trực tiếp, không cần bắt ngoại lệ.
    ///
    /// Ràng buộc nghiệp vụ:
    ///   • Chỉ tài khoản có vai trò ADMIN được thay đổi phân quyền.
    ///   • Quyền "cổng khách hàng" (KH_TUXEM, BG_PHANHOI, DH_THEODOI) chỉ dành cho vai trò / tài khoản Khách hàng và ngược lại.
    ///   • Không gỡ PQ_QUANLY, TK_QUANLY khỏi vai trò ADMIN và không thu hồi hai quyền này
    ///     của tài khoản ADMIN hay của chính mình (tránh tự khóa mất quyền quản trị).
    /// </summary>
    public class PhanQuyenBUS
    {
        // Ký hiệu quyền theo bảng QUYEN trong script CSDL
        public const string QuyenPhanQuyen = "PQ_QUANLY";
        public const string QuyenTaiKhoan = "TK_QUANLY";

        /// <summary>Không còn dùng (KH_QUANLY là quyền nhân viên, không phải quyền cổng khách hàng). Giữ lại để code cũ không lỗi biên dịch.</summary>
        public const string TienToCongKhachHang = "KH_";

        /// <summary>Quyền của cổng khách hàng, chỉ dành cho vai trò Khách hàng (khớp bảng QUYEN trong script).</summary>
        private static readonly HashSet<string> QuyenCongKhachHang =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "KH_TUXEM", "BG_PHANHOI", "DH_THEODOI" };

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhMucQuyen() { return PhanQuyenDAL.LayDanhMucQuyen(); }
        public DataTable LayVaiTro() { return PhanQuyenDAL.LayVaiTro(); }
        public DataTable LayVaiTroQuyen() { return PhanQuyenDAL.LayVaiTroQuyen(); }
        public DataTable LayTaiKhoan() { return PhanQuyenDAL.LayTaiKhoan(); }
        public DataTable LayQuyenRieng(int matk) { return PhanQuyenDAL.LayQuyenRieng(matk); }

        /// <summary>
        /// Tài khoản đang đăng nhập có hiệu lực quyền kyHieuQuyen hay không (dùng để kiểm soát chức năng).
        /// Lỗi truy vấn được coi là KHÔNG có quyền.
        /// </summary>
        public bool CoQuyen(string kyHieuQuyen)
        {
            try
            {
                int? nguoi = LayNguoiThucHien();
                return nguoi.HasValue && PhanQuyenDAL.CoQuyen(nguoi.Value, kyHieuQuyen);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool LaQuyenCongKhachHang(string kyHieuQuyen)
        {
            return kyHieuQuyen != null && QuyenCongKhachHang.Contains(kyHieuQuyen);
        }

        /// <summary>Quyền lõi: mất hai quyền này thì không còn ai vào được trang phân quyền / quản lý tài khoản.</summary>
        public static bool LaQuyenLoi(string kyHieuQuyen)
        {
            return string.Equals(kyHieuQuyen, QuyenPhanQuyen, StringComparison.OrdinalIgnoreCase)
                || string.Equals(kyHieuQuyen, QuyenTaiKhoan, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Tên nhóm chức năng hiển thị, suy ra từ tiền tố của ký hiệu quyền (vd. LEAD_XEM -> "Khách hàng &amp; bán hàng").</summary>
        public static string NhomChucNang(string kyHieuQuyen)
        {
            if (string.IsNullOrEmpty(kyHieuQuyen)) return "Khác";

            // Quyền cổng khách hàng dùng chung tiền tố KH_/BG_/DH_ với quyền nhân viên nên xét trước theo danh sách
            if (LaQuyenCongKhachHang(kyHieuQuyen)) return "Cổng khách hàng";

            string tienTo = kyHieuQuyen.Split('_')[0].ToUpperInvariant();
            switch (tienTo)
            {
                case "TK":      // TK_QUANLY
                case "NV":      // NV_QUANLY
                case "PQ":      // PQ_QUANLY
                    return "Tài khoản & phân quyền";
                case "NK":      // NK_XEM
                case "DB":      // DB_SAOLUU, DB_CAUHINH
                    return "Hệ thống";
                case "KH":      // KH_QUANLY
                case "CH":      // CH_QUANLY
                case "CT":      // CT_GIAO
                case "LS":      // LS_XEM
                    return "Khách hàng & bán hàng";
                case "SP":      // SP_QUANLY
                    return "Danh mục sản phẩm";
                case "BG":      // BG_LAP, BG_DUYET
                case "DH":      // DH_QUANLY
                    return "Báo giá & đơn hàng";
                case "HD":      // HD_QUANLY, HD_DUYET
                case "TT":      // TT_QUANLY
                    return "Hợp đồng & tài chính";
                case "BC":      // BC_XEM
                    return "Báo cáo";
                default:
                    return "Khác";
            }
        }

        // ════════════════════════════════════════════════════════════
        //  GÁN VAI TRÒ CHO TÀI KHOẢN
        // ════════════════════════════════════════════════════════════
        /// <summary>Đổi vai trò của tài khoản (kiểm tra loại chủ tài khoản, quản trị viên cuối cùng, tự đổi mình, ghi nhật ký).</summary>
        public string GanVaiTro(int matk, int maVaiTroMoi)
        {
            string loi = KiemTraQuanTri();
            if (loi != null) return loi;
            return new QuanLyTaiKhoanBUS().DoiVaiTro(matk, maVaiTroMoi);
        }

        // ════════════════════════════════════════════════════════════
        //  QUYỀN THEO VAI TRÒ (ma trận vai trò – quyền)
        // ════════════════════════════════════════════════════════════
        /// <summary>Lưu thay đổi quyền của nhiều vai trò trong một giao dịch.</summary>
        public string LuuQuyenVaiTro(IList<ThayDoiQuyenVaiTro> ds, out int soThem, out int soBo)
        {
            soThem = 0;
            soBo = 0;

            if (ds == null || ds.Count == 0) return "Không có thay đổi nào để lưu.";
            string loi = KiemTraQuanTri();
            if (loi != null) return loi;

            try
            {
                Dictionary<int, string> quyen = DocDanhMuc();
                Dictionary<int, string> vaiTro = DocVaiTro();

                foreach (ThayDoiQuyenVaiTro d in ds)
                {
                    string kyVaiTro;
                    if (!vaiTro.TryGetValue(d.MaVaiTro, out kyVaiTro))
                        return "Vai trò không tồn tại (có thể đã bị thay đổi). Hãy làm mới.";
                    bool vaiTroKhach = kyVaiTro == "KHACHHANG";

                    foreach (int q in d.Them)
                    {
                        string ky;
                        if (!quyen.TryGetValue(q, out ky))
                            return "Có quyền không còn trong danh mục. Hãy làm mới.";
                        if (vaiTroKhach != LaQuyenCongKhachHang(ky))
                        {
                            return vaiTroKhach
                                ? "Vai trò Khách hàng chỉ được cấp quyền của cổng khách hàng (\"" + ky + "\" không hợp lệ)."
                                : "Quyền cổng khách hàng \"" + ky + "\" chỉ dành cho vai trò Khách hàng.";
                        }
                    }

                    if (kyVaiTro == "ADMIN")
                    {
                        foreach (int q in d.Bo)
                        {
                            string ky;
                            if (quyen.TryGetValue(q, out ky) && LaQuyenLoi(ky))
                                return "Không thể gỡ quyền \"" + ky + "\" khỏi vai trò Quản trị viên (sẽ không ai còn quản lý được phân quyền).";
                        }
                    }
                }

                PhanQuyenDAL.LuuQuyenVaiTro(ds, LayNguoiThucHien());

                foreach (ThayDoiQuyenVaiTro d in ds)
                {
                    soThem += d.Them.Count;
                    soBo += d.Bo.Count;
                }
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  QUYỀN RIÊNG CỦA TÀI KHOẢN (cấp thêm / thu hồi)
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Cấp thêm / thu hồi / đưa về mặc định các quyền maQuyen của tài khoản matk.
        /// Trả về chuỗi lỗi (null = thành công); ketQua là câu mô tả kết quả để hiển thị.
        /// </summary>
        public string DatQuyenRieng(int matk, IList<int> maQuyen, ThaoTacQuyen thaoTac, out string ketQua)
        {
            ketQua = null;
            if (maQuyen == null || maQuyen.Count == 0) return "Hãy chọn ít nhất một quyền.";

            string loi = KiemTraQuanTri();
            if (loi != null) return loi;

            try
            {
                DataTable tt = QuanLyTaiKhoanDAL.LayMotTaiKhoan(matk);
                if (tt.Rows.Count == 0) return "Không tìm thấy tài khoản (có thể đã bị thay đổi). Hãy làm mới danh sách.";

                DataRow tk = tt.Rows[0];
                int maVaiTro = Convert.ToInt32(tk["MAVAITRO"]);
                string kyVaiTro = Convert.ToString(tk["KYHIEUVAITRO"]);
                bool laKhach = tk["MAKH"] != DBNull.Value;
                int? nguoi = LayNguoiThucHien();

                Dictionary<int, string> quyen = DocDanhMuc();

                HashSet<int> theoVaiTro = new HashSet<int>();
                foreach (DataRow r in PhanQuyenDAL.LayVaiTroQuyen().Rows)
                {
                    if (Convert.ToInt32(r["MAVAITRO"]) == maVaiTro)
                        theoVaiTro.Add(Convert.ToInt32(r["MAQUYEN"]));
                }

                Dictionary<int, bool> rieng = new Dictionary<int, bool>();
                foreach (DataRow r in PhanQuyenDAL.LayQuyenRieng(matk).Rows)
                    rieng[Convert.ToInt32(r["MAQUYEN"])] = Convert.ToBoolean(r["CHOPHEP"]);

                List<int> cap = new List<int>();
                List<int> thu = new List<int>();
                List<int> xoa = new List<int>();
                int boQua = 0;

                foreach (int q in maQuyen.Distinct())
                {
                    string ky;
                    if (!quyen.TryGetValue(q, out ky))
                        return "Có quyền không còn trong danh mục. Hãy làm mới.";

                    bool theoVT = theoVaiTro.Contains(q);
                    bool coRieng = rieng.ContainsKey(q);
                    bool riengLaCap = coRieng && rieng[q];

                    switch (thaoTac)
                    {
                        case ThaoTacQuyen.CapThem:
                            if (laKhach != LaQuyenCongKhachHang(ky))
                            {
                                return laKhach
                                    ? "Tài khoản khách hàng chỉ được cấp quyền của cổng khách hàng (\"" + ky + "\" không hợp lệ)."
                                    : "Quyền cổng khách hàng \"" + ky + "\" chỉ dành cho tài khoản khách hàng.";
                            }
                            if (theoVT)
                            {
                                if (coRieng && !riengLaCap) xoa.Add(q);   // đang bị thu hồi -> khôi phục theo vai trò
                                else boQua++;                              // vai trò đã có
                            }
                            else
                            {
                                if (riengLaCap) boQua++;                   // đã được cấp thêm
                                else cap.Add(q);
                            }
                            break;

                        case ThaoTacQuyen.ThuHoi:
                            if (LaQuyenLoi(ky) && (kyVaiTro == "ADMIN" || (nguoi.HasValue && nguoi.Value == matk)))
                                return "Không thể thu hồi quyền \"" + ky + "\" của tài khoản quản trị (sẽ không ai còn quản lý được phân quyền).";
                            if (theoVT)
                            {
                                if (coRieng && !riengLaCap) boQua++;       // đã bị thu hồi
                                else thu.Add(q);
                            }
                            else
                            {
                                if (riengLaCap) xoa.Add(q);                // bỏ quyền đã cấp thêm
                                else boQua++;                              // vốn không có quyền này
                            }
                            break;

                        default:   // ThaoTacQuyen.VeMacDinh
                            if (coRieng) xoa.Add(q);
                            else boQua++;
                            break;
                    }
                }

                if (cap.Count + thu.Count + xoa.Count == 0)
                {
                    ketQua = "Không có thay đổi: các quyền đã chọn đã ở đúng trạng thái yêu cầu.";
                    return null;
                }

                PhanQuyenDAL.ApDungQuyenRieng(matk, cap, thu, xoa, nguoi);

                List<string> phan = new List<string>();
                if (cap.Count > 0) phan.Add("cấp thêm " + cap.Count + " quyền");
                if (thu.Count > 0) phan.Add("thu hồi " + thu.Count + " quyền");
                if (xoa.Count > 0) phan.Add("đưa " + xoa.Count + " quyền về mặc định theo vai trò");
                ketQua = "Đã " + string.Join(", ", phan) + ".";
                if (boQua > 0) ketQua += " Bỏ qua " + boQua + " quyền không thay đổi.";
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string KiemTraQuanTri()
        {
            return string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase)
                ? null
                : "Chỉ quản trị viên hệ thống mới được thay đổi phân quyền.";
        }

        private static Dictionary<int, string> DocDanhMuc()
        {
            Dictionary<int, string> kq = new Dictionary<int, string>();
            foreach (DataRow r in PhanQuyenDAL.LayDanhMucQuyen().Rows)
                kq[Convert.ToInt32(r["MAQUYEN"])] = Convert.ToString(r["KYHIEUQUYEN"]);
            return kq;
        }

        private static Dictionary<int, string> DocVaiTro()
        {
            Dictionary<int, string> kq = new Dictionary<int, string>();
            foreach (DataRow r in QuanLyTaiKhoanDAL.LayVaiTro().Rows)
                kq[Convert.ToInt32(r["MAVAITRO"])] = Convert.ToString(r["KYHIEUVAITRO"]);
            return kq;
        }

        /// <summary>MATK của người đang đăng nhập (để ghi nhật ký và chặn tự thu hồi quyền lõi của mình).</summary>
        private static int? LayNguoiThucHien()
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id)) return id;
            return QuanLyTaiKhoanDAL.LayMaTaiKhoan(Session.UserName);
        }

        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 547) return "Vai trò, tài khoản hoặc quyền không còn hợp lệ. Hãy làm mới rồi thử lại.";
            if (ex.Number == 208) return "Chưa có bảng phân quyền trong cơ sở dữ liệu (" + Ngan(ex) + "). Hãy chạy file tạo CSDL.";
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
