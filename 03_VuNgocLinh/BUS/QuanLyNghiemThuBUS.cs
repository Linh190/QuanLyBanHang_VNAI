using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyNghiemThu (chỉ Nhân viên kinh doanh): ghi nhận bàn giao, nghiệm thu kèm biên bản đã ký
    /// và xem lại các lần nghiệm thu của đơn hàng (FR41, UC79, UC80, UC83).
    /// Phạm vi dữ liệu do tài khoản đăng nhập quyết định: chỉ đơn hàng do chính nhân viên lập (DONHANG.MANV).
    /// Việc ký biên bản diễn ra ngoài hệ thống; hệ thống chỉ ghi nhận kết quả và lưu tệp biên bản đã ký.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyNghiemThuBUS
    {
        public const string Dat = QuanLyNghiemThuDAL.Dat;
        public const string ChuaChapNhan = QuanLyNghiemThuDAL.ChuaChapNhan;

        public const int DoDaiNoiDungToiDa = QuanLyNghiemThuDAL.DoDaiNoiDungToiDa;
        public const int DoDaiLyDoToiDa = QuanLyNghiemThuDAL.DoDaiLyDoToiDa;
        public const int DungLuongTepToiDaMB = 10;

        /// <summary>Định dạng tệp biên bản được nhận (PF-04: PDF và hình ảnh).</summary>
        public static readonly string[] DuoiTepChoPhep = { ".pdf", ".png", ".jpg", ".jpeg" };

        private const string KhongCoQuyen = "Trang này chỉ dành cho Nhân viên kinh doanh.";
        private const string KhongCoHoSo = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════
        public bool LaNhanVienKinhDoanh
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "NVKD", StringComparison.OrdinalIgnoreCase); }
        }

        private int LayMaNV()
        {
            if (!LaNhanVienKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            int maNV;
            if (!int.TryParse(Session.MaNhanVien, out maNV) || maNV <= 0) throw new InvalidOperationException(KhongCoHoSo);
            return maNV;
        }

        public static string TenKetQua(string ketQua)
        {
            switch (ketQua)
            {
                case Dat: return "Đạt";
                case ChuaChapNhan: return "Chưa chấp nhận";
                default: return ketQua;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>Các biên bản nghiệm thu của đơn hàng do nhân viên đang đăng nhập lập. Ném ngoại lệ nếu không đủ quyền hoặc không truy vấn được CSDL.</summary>
        public DataTable LayDanhSach()
        {
            return QuanLyNghiemThuDAL.LayDanhSach(LayMaNV());
        }

        /// <summary>Đơn hàng đang triển khai, thuộc hợp đồng có hiệu lực và chưa nghiệm thu đạt (nguồn để ghi nhận nghiệm thu).</summary>
        public DataTable LayDonHangCanNghiemThu()
        {
            return QuanLyNghiemThuDAL.LayDonHangCanNghiemThu(LayMaNV());
        }

        /// <summary>Gợi ý nội dung nghiệm thu theo các sản phẩm trong đơn hàng, theo mẫu của dữ liệu hiện có.</summary>
        public string GoiYNoiDung(string soDH, int maDH)
        {
            DataTable sp = QuanLyNghiemThuDAL.LayTenSanPham(maDH, LayMaNV());
            string ds = string.Empty;
            foreach (DataRow r in sp.Rows)
            {
                string ten = Convert.ToString(r["TENSP"]).Trim();
                if (ten.Length == 0) continue;
                ds += (ds.Length > 0 ? ", " : string.Empty) + ten;
            }

            string s = "Bàn giao và nghiệm thu triển khai AISAVA" + (ds.Length > 0 ? " (" + ds + ")" : string.Empty)
                     + " theo phạm vi đơn hàng " + soDH;
            return s.Length <= DoDaiNoiDungToiDa ? s : s.Substring(0, DoDaiNoiDungToiDa);
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Ghi nhận một lần bàn giao / nghiệm thu cho đơn hàng (UC80).
        /// ketQua = Dat: bắt buộc có ngayNghiemThu; đơn hàng chuyển sang Hoàn thành.
        /// ketQua = ChuaChapNhan: bắt buộc có lý do; đơn hàng giữ trạng thái Đang triển khai.
        /// tepNguon là tệp biên bản đã ký trên máy; được sao chép vào thư mục tailieu\nghiemthu cạnh chương trình.
        /// maNT trả về MANT đã lưu (0 nếu chưa lưu).
        /// </summary>
        public string GhiNhan(int maDH, DateTime ngayBanGiao, string ketQua, DateTime? ngayNghiemThu,
                              string noiDung, string lyDo, string tepNguon, out int maNT)
        {
            maNT = 0;
            string tepDaLuu = null;
            try
            {
                int maNV = LayMaNV();

                if (maDH <= 0) return "Hãy chọn đơn hàng cần ghi nhận nghiệm thu.";
                if (ketQua != Dat && ketQua != ChuaChapNhan) return "Hãy chọn kết quả nghiệm thu.";

                if (ngayBanGiao.Date > DateTime.Today) return "Ngày bàn giao không được ở tương lai.";

                noiDung = (noiDung ?? string.Empty).Trim();
                if (noiDung.Length == 0) return "Hãy nhập nội dung bàn giao, nghiệm thu.";
                if (noiDung.Length > DoDaiNoiDungToiDa) return "Nội dung tối đa " + DoDaiNoiDungToiDa + " ký tự.";

                lyDo = (lyDo ?? string.Empty).Trim();
                if (ketQua == Dat)
                {
                    if (!ngayNghiemThu.HasValue) return "Hãy nhập ngày nghiệm thu.";
                    if (ngayNghiemThu.Value.Date > DateTime.Today) return "Ngày nghiệm thu không được ở tương lai.";
                    if (ngayNghiemThu.Value.Date < ngayBanGiao.Date) return "Ngày nghiệm thu không được trước ngày bàn giao.";
                    lyDo = string.Empty;
                }
                else
                {
                    if (lyDo.Length == 0) return "Hãy ghi lý do nhà trường chưa chấp nhận nghiệm thu.";
                    if (lyDo.Length > DoDaiLyDoToiDa) return "Lý do tối đa " + DoDaiLyDoToiDa + " ký tự.";
                    ngayNghiemThu = null;
                }

                string loiTep = KiemTraTep(tepNguon);
                if (loiTep != null) return loiTep;

                DataTable tt = QuanLyNghiemThuDAL.LayThongTinDon(maDH);
                if (tt.Rows.Count == 0) throw new InvalidOperationException("Không tìm thấy đơn hàng (có thể đã bị thay đổi). Hãy làm mới danh sách.");
                if (Convert.ToInt32(tt.Rows[0]["MANV"]) != maNV)
                    throw new InvalidOperationException("Bạn chỉ ghi nhận nghiệm thu cho đơn hàng do chính mình lập.");

                string soDH = Convert.ToString(tt.Rows[0]["SODH"]);
                int soLan = Convert.ToInt32(tt.Rows[0]["SO_LAN"]);

                tepDaLuu = LuuTep(tepNguon, soDH, ketQua, soLan);

                maNT = QuanLyNghiemThuDAL.GhiNhan(maDH, maNV, ngayBanGiao, ketQua, ngayNghiemThu, noiDung, lyDo,
                    tepDaLuu, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { XoaTepNeuCo(tepDaLuu); return ex.Message; }
            catch (SqlException ex) { XoaTepNeuCo(tepDaLuu); return DichLoiSql(ex); }
            catch (IOException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp biên bản: " + Ngan(ex); }
            catch (UnauthorizedAccessException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp biên bản: " + Ngan(ex); }
            catch (Exception ex) { XoaTepNeuCo(tepDaLuu); return "Không ghi nhận được nghiệm thu: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TỆP BIÊN BẢN
        // ════════════════════════════════════════════════════════════

        /// <summary>Thư mục gốc để suy ra đường dẫn tương đối của tệp (thư mục chạy chương trình, có dấu \ ở cuối).</summary>
        private static string ThuMucChuongTrinh()
        {
            string goc = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);
            if (!goc.EndsWith(Path.DirectorySeparatorChar.ToString())) goc += Path.DirectorySeparatorChar;
            return goc;
        }

        /// <summary>Đường dẫn đầy đủ của tệp theo đường dẫn tương đối lưu trong CSDL; null nếu rỗng hoặc trỏ ra ngoài thư mục chương trình.</summary>
        public static string DuongDanDayDu(string tuongDoi)
        {
            if (string.IsNullOrWhiteSpace(tuongDoi)) return null;
            try
            {
                string goc = ThuMucChuongTrinh();
                string full = Path.GetFullPath(Path.Combine(goc, tuongDoi.Trim().Replace('/', Path.DirectorySeparatorChar)));
                return full.StartsWith(goc, StringComparison.OrdinalIgnoreCase) ? full : null;
            }
            catch (ArgumentException) { return null; }
            catch (NotSupportedException) { return null; }
            catch (PathTooLongException) { return null; }
        }

        public static bool TepTonTai(string tuongDoi)
        {
            string full = DuongDanDayDu(tuongDoi);
            return full != null && File.Exists(full);
        }

        /// <summary>Mở tệp biên bản bằng phần mềm mặc định của Windows. Trả về chuỗi lỗi (null = thành công).</summary>
        public static string MoTep(string tuongDoi)
        {
            string full = DuongDanDayDu(tuongDoi);
            if (full == null) return "Đường dẫn tệp biên bản không hợp lệ.";
            if (!File.Exists(full)) return "Không tìm thấy tệp biên bản trên máy này:\n" + tuongDoi;
            try
            {
                Process.Start(new ProcessStartInfo(full) { UseShellExecute = true });
                return null;
            }
            catch (Exception ex)
            {
                return "Không mở được tệp biên bản: " + Ngan(ex);
            }
        }

        /// <summary>Kiểm tra tệp người dùng chọn: tồn tại, đúng định dạng, không quá lớn. Trả về chuỗi lỗi (null = hợp lệ).</summary>
        public static string KiemTraTep(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return "Hãy chọn tệp biên bản đã ký (PDF hoặc hình ảnh).";
            try
            {
                if (!File.Exists(duongDan)) return "Không tìm thấy tệp đã chọn.";

                string duoi = Path.GetExtension(duongDan).ToLowerInvariant();
                if (Array.IndexOf(DuoiTepChoPhep, duoi) < 0) return "Tệp biên bản chỉ nhận định dạng PDF, PNG hoặc JPG.";

                long byteToiDa = (long)DungLuongTepToiDaMB * 1024 * 1024;
                if (new FileInfo(duongDan).Length > byteToiDa) return "Tệp biên bản tối đa " + DungLuongTepToiDaMB + " MB.";
                return null;
            }
            catch (Exception ex)
            {
                return "Không đọc được tệp đã chọn: " + Ngan(ex);
            }
        }

        /// <summary>
        /// Sao chép tệp vào tailieu\nghiemthu và trả về đường dẫn tương đối (dùng dấu /, như dữ liệu hiện có).
        /// Tên tệp theo mẫu BBNT-nnnn-yyyy-DAT.pdf hoặc BBNT-nnnn-yyyy-L1.pdf (L = lần chưa chấp nhận); trùng tên thì thêm mốc thời gian.
        /// </summary>
        private static string LuuTep(string tepNguon, string soDH, string ketQua, int soLanTruoc)
        {
            string duoi = Path.GetExtension(tepNguon).ToLowerInvariant();
            string hau = ketQua == Dat ? "DAT" : "L" + (soLanTruoc + 1);
            string ten = "BBNT-" + PhanSoDon(soDH) + "-" + hau;

            string thuMuc = Path.Combine(ThuMucChuongTrinh(), "tailieu", "nghiemthu");
            Directory.CreateDirectory(thuMuc);

            string tenDayDu = ten + duoi;
            if (File.Exists(Path.Combine(thuMuc, tenDayDu)))
                tenDayDu = ten + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + duoi;

            File.Copy(tepNguon, Path.Combine(thuMuc, tenDayDu), false);
            return "tailieu/nghiemthu/" + tenDayDu;
        }

        /// <summary>DH-2026-0002 → 0002-2026; số đơn không đúng mẫu thì giữ lại các ký tự chữ và số.</summary>
        private static string PhanSoDon(string soDH)
        {
            string[] p = (soDH ?? string.Empty).Split('-');
            if (p.Length == 3 && p[1].Length == 4 && p[2].Length > 0) return p[2] + "-" + p[1];

            string s = string.Empty;
            foreach (char c in soDH ?? string.Empty)
            {
                if (char.IsLetterOrDigit(c)) s += c;
            }
            return s.Length > 0 ? s : "DH";
        }

        private static void XoaTepNeuCo(string tuongDoi)
        {
            if (string.IsNullOrEmpty(tuongDoi)) return;
            try
            {
                string full = DuongDanDayDu(tuongDoi);
                if (full != null && File.Exists(full)) File.Delete(full);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[QuanLyNghiemThuBUS] Không xóa được tệp tạm: " + ex.Message);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 547)
                return "Dữ liệu không thỏa ràng buộc của CSDL (kết quả, ngày nghiệm thu hoặc lý do chưa chấp nhận). Hãy kiểm tra lại.";
            if (ex.Number == 2627 || ex.Number == 2601)
                return "Dữ liệu bị trùng với một biên bản nghiệm thu khác. Hãy làm mới danh sách.";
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
