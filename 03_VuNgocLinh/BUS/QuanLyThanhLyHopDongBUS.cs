using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyThanhLyHopDong (Kế toán, UC79, UC81 → UC83): cập nhật thanh lý hợp đồng kèm tệp biên bản,
    /// hủy hợp đồng kèm lý do và xem lại biên bản nghiệm thu, thanh lý.
    /// Biên bản thanh lý lập ngoài hệ thống; hệ thống chỉ lưu ngày thanh lý và tệp biên bản (tailieu\thanhly).
    /// Quy tắc nghiệp vụ quyết định ở QuanLyThanhLyHopDongDAL (kiểm tra trong giao dịch); lớp này kiểm tra dữ liệu nhập,
    /// phân quyền theo vai trò và lưu tệp. Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyThanhLyHopDongBUS
    {
        public const string TtNhap = QuanLyThanhLyHopDongDAL.Nhap;
        public const string TtChoDuyet = QuanLyThanhLyHopDongDAL.ChoDuyet;
        public const string TtDaDuyet = QuanLyThanhLyHopDongDAL.DaDuyet;
        public const string TtDaKy = QuanLyThanhLyHopDongDAL.DaKy;
        public const string TtDangThucHien = QuanLyThanhLyHopDongDAL.DangThucHien;
        public const string TtHetHan = QuanLyThanhLyHopDongDAL.HetHan;
        public const string TtThanhLy = QuanLyThanhLyHopDongDAL.ThanhLy;
        public const string TtHuy = QuanLyThanhLyHopDongDAL.Huy;

        public const int DoDaiLyDo = QuanLyThanhLyHopDongDAL.DoDaiLyDoToiDa;
        public const int DungLuongTepToiDaMB = 20;

        /// <summary>Định dạng tệp biên bản thanh lý được nhận (bản quét hoặc ảnh chụp biên bản đã ký).</summary>
        public static readonly string[] DuoiTepChoPhep = { ".pdf", ".png", ".jpg", ".jpeg" };

        private const string KhongCoQuyen = "Trang này chỉ dành cho Kế toán.";
        private const string KhongCoHoSo = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

        // ═════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ═════════════════════════════════════════════════════
        public bool LaKeToan
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "KETOAN", StringComparison.OrdinalIgnoreCase); }
        }

        private int LayMaNV()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            int maNV;
            if (!int.TryParse(Session.MaNhanVien, out maNV) || maNV <= 0) throw new InvalidOperationException(KhongCoHoSo);
            return maNV;
        }

        // ═════════════════════════════════════════════════════
        //  ĐỌC
        // ═════════════════════════════════════════════════════
        public DataTable LayDanhSach()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyThanhLyHopDongDAL.LayDanhSach();
        }

        public DataTable LayBienBanNghiemThu(int maHD)
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyThanhLyHopDongDAL.LayBienBanNghiemThu(maHD);
        }

        public DataTable LayDonHang(int maHD)
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyThanhLyHopDongDAL.LayDonHang(maHD);
        }

        // ═════════════════════════════════════════════════════
        //  GHI
        // ═════════════════════════════════════════════════════

        /// <summary>
        /// Cập nhật thanh lý: kiểm tra ngày và tệp biên bản, sao chép tệp vào tailieu\thanhly rồi chuyển hợp đồng sang Đã thanh lý.
        /// chapNhanConNo = true khi người dùng đã xác nhận thanh lý dù hợp đồng còn công nợ chưa xử lý.
        /// </summary>
        public string ThanhLy(int maHD, string soHopDong, DateTime ngayThanhLy, string tepNguon, bool chapNhanConNo)
        {
            string tepDaLuu = null;
            try
            {
                LayMaNV();
                if (maHD <= 0) return "Không xác định được hợp đồng cần thanh lý.";
                if (ngayThanhLy.Date > DateTime.Today) return "Ngày thanh lý không được ở tương lai.";

                string loiTep = KiemTraTep(tepNguon);
                if (loiTep != null) return loiTep;

                tepDaLuu = LuuTepThanhLy(tepNguon, soHopDong);
                QuanLyThanhLyHopDongDAL.ThanhLyHopDong(maHD, ngayThanhLy, tepDaLuu, chapNhanConNo, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { XoaTepNeuCo(tepDaLuu); return ex.Message; }
            catch (SqlException ex) { XoaTepNeuCo(tepDaLuu); return DichLoiSql(ex); }
            catch (IOException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp biên bản thanh lý: " + Ngan(ex); }
            catch (UnauthorizedAccessException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp biên bản thanh lý: " + Ngan(ex); }
            catch (Exception ex) { XoaTepNeuCo(tepDaLuu); return "Không thanh lý được hợp đồng: " + Ngan(ex); }
        }

        /// <summary>Hủy hợp đồng kèm lý do bắt buộc. soDonGo trả về số đơn hàng đã được gỡ liên kết khỏi hợp đồng.</summary>
        public string Huy(int maHD, string lyDo, out int soDonGo)
        {
            soDonGo = 0;
            try
            {
                LayMaNV();
                if (maHD <= 0) return "Không xác định được hợp đồng cần hủy.";

                string ly = (lyDo ?? string.Empty).Trim();
                if (ly.Length == 0) return "Hãy nhập lý do hủy hợp đồng.";
                if (ly.Length > DoDaiLyDo) return "Lý do hủy tối đa " + DoDaiLyDo + " ký tự.";

                soDonGo = QuanLyThanhLyHopDongDAL.HuyHopDong(maHD, ly, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không hủy được hợp đồng: " + Ngan(ex); }
        }

        // ═════════════════════════════════════════════════════
        //  QUY TẮC HIỂN THỊ (dùng chung cho form để bật / tắt nút)
        // ═════════════════════════════════════════════════════
        public static bool CoTheThanhLy(string tt)
        {
            return tt == TtDangThucHien || tt == TtHetHan;
        }

        public static bool CoTheHuy(string tt)
        {
            return tt == TtNhap || tt == TtChoDuyet || tt == TtDaDuyet || tt == TtDaKy || tt == TtDangThucHien;
        }

        public static string TenTrangThai(string tt)
        {
            return HopDongBanBUS.TenTrangThai(tt);
        }

        public static string TenKetQuaNghiemThu(string kq)
        {
            switch (kq)
            {
                case "DAT": return "Đạt";
                case "CHUA_CHAP_NHAN": return "Chưa chấp nhận";
                default: return kq;
            }
        }

        public static string TenTrangThaiDonHang(string tt)
        {
            switch (tt)
            {
                case "MOI": return "Mới";
                case "DA_XAC_NHAN": return "Đã xác nhận";
                case "DANG_TRIEN_KHAI": return "Đang triển khai";
                case "HOAN_THANH": return "Hoàn thành";
                case "HUY": return "Đã hủy";
                default: return tt;
            }
        }

        // ═════════════════════════════════════════════════════
        //  TỆP BIÊN BẢN
        // ═════════════════════════════════════════════════════

        /// <summary>Kiểm tra tệp biên bản người dùng chọn: tồn tại, đúng định dạng, không quá lớn. Trả về chuỗi lỗi (null = hợp lệ).</summary>
        public static string KiemTraTep(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return "Hãy chọn tệp biên bản thanh lý (PDF hoặc hình ảnh).";
            try
            {
                if (!File.Exists(duongDan)) return "Không tìm thấy tệp đã chọn.";

                string duoi = Path.GetExtension(duongDan).ToLowerInvariant();
                if (Array.IndexOf(DuoiTepChoPhep, duoi) < 0) return "Biên bản thanh lý chỉ nhận định dạng PDF, PNG hoặc JPG.";

                long byteToiDa = (long)DungLuongTepToiDaMB * 1024 * 1024;
                if (new FileInfo(duongDan).Length > byteToiDa) return "Tệp biên bản tối đa " + DungLuongTepToiDaMB + " MB.";
                return null;
            }
            catch (Exception ex)
            {
                return "Không đọc được tệp đã chọn: " + Ngan(ex);
            }
        }

        /// <summary>Mở tệp (hợp đồng đã ký, biên bản nghiệm thu hoặc thanh lý) bằng phần mềm mặc định của Windows. Trả về chuỗi lỗi (null = thành công).</summary>
        public static string MoTep(string tuongDoi)
        {
            return QuanLyNghiemThuBUS.MoTep(tuongDoi);
        }

        public static bool TepTonTai(string tuongDoi)
        {
            return QuanLyNghiemThuBUS.TepTonTai(tuongDoi);
        }

        private static string ThuMucChuongTrinh()
        {
            string goc = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);
            if (!goc.EndsWith(Path.DirectorySeparatorChar.ToString())) goc += Path.DirectorySeparatorChar;
            return goc;
        }

        /// <summary>
        /// Sao chép tệp vào tailieu\thanhly và trả về đường dẫn tương đối (dùng dấu /).
        /// Tên tệp theo số hợp đồng: 0012/2026/HD-VNAI → BBTL-0012-2026.pdf; trùng tên thì thêm mốc thời gian.
        /// </summary>
        private static string LuuTepThanhLy(string tepNguon, string soHopDong)
        {
            string duoi = Path.GetExtension(tepNguon).ToLowerInvariant();
            string ten = "BBTL-" + PhanSo(soHopDong);

            string thuMuc = Path.Combine(ThuMucChuongTrinh(), "tailieu", "thanhly");
            Directory.CreateDirectory(thuMuc);

            string tenDayDu = ten + duoi;
            if (File.Exists(Path.Combine(thuMuc, tenDayDu)))
                tenDayDu = ten + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + duoi;

            File.Copy(tepNguon, Path.Combine(thuMuc, tenDayDu), false);
            return "tailieu/thanhly/" + tenDayDu;
        }

        /// <summary>0012/2026/HD-VNAI → 0012-2026; số hợp đồng không đúng mẫu thì giữ lại các ký tự chữ và số.</summary>
        private static string PhanSo(string so)
        {
            string[] p = (so ?? string.Empty).Split('/');
            if (p.Length >= 2 && p[0].Length > 0 && p[1].Length == 4) return p[0] + "-" + p[1];

            string s = string.Empty;
            foreach (char c in so ?? string.Empty)
            {
                if (char.IsLetterOrDigit(c)) s += c;
            }
            return s.Length > 0 ? s : "HDB";
        }

        private static void XoaTepNeuCo(string tuongDoi)
        {
            if (string.IsNullOrEmpty(tuongDoi)) return;
            try
            {
                string full = QuanLyNghiemThuBUS.DuongDanDayDu(tuongDoi);
                if (full != null && File.Exists(full)) File.Delete(full);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[QuanLyThanhLyHopDongBUS] Không xóa được tệp tạm: " + ex.Message);
            }
        }

        // ═════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ═════════════════════════════════════════════════════
        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 547)
                return "Dữ liệu không thỏa ràng buộc của CSDL (trạng thái, ngày thanh lý hoặc lý do hủy). Hãy kiểm tra lại.";
            return QuanLyKhachHangBUS.DichLoiSql(ex);
        }

        private static string Ngan(Exception ex)
        {
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
