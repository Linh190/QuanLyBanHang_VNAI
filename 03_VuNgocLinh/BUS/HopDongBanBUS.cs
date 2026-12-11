using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyHopDongBan (Kế toán): soạn, cập nhật, gửi duyệt, ghi nhận ký kết và gia hạn hợp đồng bán
    /// (UC72 → UC77). Quy tắc nghiệp vụ nằm ở HopDongBanDAL (kiểm tra trong giao dịch); lớp này kiểm tra dữ liệu nhập,
    /// phân quyền theo vai trò và lưu tệp hợp đồng đã ký.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class HopDongBanBUS
    {
        public const string Nhap = HopDongBanDAL.Nhap;
        public const string ChoDuyet = HopDongBanDAL.ChoDuyet;
        public const string DaDuyet = HopDongBanDAL.DaDuyet;
        public const string DaKy = HopDongBanDAL.DaKy;
        public const string DangThucHien = HopDongBanDAL.DangThucHien;
        public const string HetHan = HopDongBanDAL.HetHan;

        public const string LoaiMoi = HopDongBanDAL.LoaiMoi;
        public const string LoaiGiaHan = HopDongBanDAL.LoaiGiaHan;

        public const int DoDaiSoToiDa = HopDongBanDAL.DoDaiSoToiDa;
        public const int DoDaiTenToiDa = HopDongBanDAL.DoDaiTenToiDa;
        public const int DoDaiDieuKhoanToiDa = HopDongBanDAL.DoDaiDieuKhoanToiDa;
        public const int DoDaiCanCuToiDa = HopDongBanDAL.DoDaiCanCuToiDa;
        public const int DungLuongTepToiDaMB = 20;

        /// <summary>Giá trị tối đa của cột DECIMAL(18,2).</summary>
        private const decimal GiaTriToiDa = 9999999999999999m;

        /// <summary>Định dạng tệp hợp đồng đã ký được nhận (PDF và hình ảnh).</summary>
        public static readonly string[] DuoiTepChoPhep = { ".pdf", ".png", ".jpg", ".jpeg" };

        private const string KhongCoQuyen = "Trang này chỉ dành cho Kế toán.";
        private const string KhongCoHoSo = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════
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

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhSach()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return HopDongBanDAL.LayDanhSach();
        }

        public DataTable LayDonHangCuaHopDong(int maHD)
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return HopDongBanDAL.LayDonHangCuaHopDong(maHD);
        }

        public DataTable LayKhachHangCoDonCho()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return HopDongBanDAL.LayKhachHangCoDonCho();
        }

        public DataTable LayDonHangCoTheChon(int maKH, int maHD)
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return HopDongBanDAL.LayDonHangCoTheChon(maKH, maHD);
        }

        public int LaySoNgayCanhBao()
        {
            return HopDongBanDAL.LaySoNgayCanhBao();
        }

        /// <summary>Gợi ý số hợp đồng kế tiếp trong năm, dạng nnnn/yyyy/HD-VNAI (người dùng có thể sửa).</summary>
        public string GoiYSoHopDong()
        {
            int nam = DateTime.Today.Year;
            int stt = HopDongBanDAL.LaySoThuTuTiepTheo(nam);
            return stt.ToString("0000", CultureInfo.InvariantCulture) + "/" + nam.ToString(CultureInfo.InvariantCulture) + "/HD-VNAI";
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        public static string TenTrangThai(string tt)
        {
            switch (tt)
            {
                case Nhap: return "Nháp";
                case ChoDuyet: return "Chờ duyệt";
                case DaDuyet: return "Đã duyệt";
                case DaKy: return "Đã ký";
                case DangThucHien: return "Đang thực hiện";
                case HetHan: return "Hết hạn";
                case "THANH_LY": return "Đã thanh lý";
                case "HUY": return "Đã hủy";
                default: return tt;
            }
        }

        public static string TenLoai(string loai)
        {
            switch (loai)
            {
                case LoaiGiaHan: return "Gia hạn";
                case "PHU_LUC": return "Phụ lục";
                default: return "Hợp đồng mới";
            }
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Soạn hợp đồng mới (Nháp) từ các đơn hàng đã xác nhận của một khách hàng. maHD trả về MAHD vừa tạo.</summary>
        public string Tao(HopDongBanInput x, out int maHD)
        {
            maHD = 0;
            try
            {
                int maNV = LayMaNV();
                string loi = KiemTra(x, true);
                if (loi != null) return loi;
                if (x.MaDonHang == null || x.MaDonHang.Count == 0)
                    return "Hãy chọn ít nhất một đơn hàng đã xác nhận để lập hợp đồng.";

                x.Loai = LoaiMoi;
                maHD = HopDongBanDAL.Tao(x, maNV, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không lưu được hợp đồng: " + Ngan(ex); }
        }

        /// <summary>Cập nhật hợp đồng đang ở trạng thái Nháp (kể cả hợp đồng bị Quản lý kinh doanh từ chối).</summary>
        public string CapNhat(HopDongBanInput x)
        {
            try
            {
                LayMaNV();
                if (x.MaHD <= 0) return "Không xác định được hợp đồng cần cập nhật.";

                string loi = KiemTra(x, true);
                if (loi != null) return loi;

                HopDongBanDAL.CapNhat(x, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không cập nhật được hợp đồng: " + Ngan(ex); }
        }

        /// <summary>Gửi duyệt: Nháp → Chờ duyệt.</summary>
        public string GuiDuyet(int maHD)
        {
            try
            {
                LayMaNV();
                HopDongBanDAL.GuiDuyet(maHD, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không gửi duyệt được hợp đồng: " + Ngan(ex); }
        }

        /// <summary>
        /// Ghi nhận ký kết: sao chép tệp hợp đồng đã ký vào tailieu\hopdong rồi chuyển Đã duyệt → Đã ký
        /// (hoặc Đang thực hiện nếu ngày hiệu lực đã đến). ttMoi trả về trạng thái mới.
        /// </summary>
        public string GhiNhanKy(int maHD, string soHopDong, DateTime ngayKy, string tepNguon, out string ttMoi)
        {
            ttMoi = null;
            string tepDaLuu = null;
            try
            {
                LayMaNV();
                if (maHD <= 0) return "Không xác định được hợp đồng cần ghi nhận ký kết.";
                if (ngayKy.Date > DateTime.Today) return "Ngày ký không được ở tương lai.";

                string loiTep = KiemTraTep(tepNguon);
                if (loiTep != null) return loiTep;

                tepDaLuu = LuuTep(tepNguon, soHopDong);
                ttMoi = HopDongBanDAL.GhiNhanKy(maHD, ngayKy, tepDaLuu, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { XoaTepNeuCo(tepDaLuu); return ex.Message; }
            catch (SqlException ex) { XoaTepNeuCo(tepDaLuu); return DichLoiSql(ex); }
            catch (IOException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp hợp đồng: " + Ngan(ex); }
            catch (UnauthorizedAccessException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp hợp đồng: " + Ngan(ex); }
            catch (Exception ex) { XoaTepNeuCo(tepDaLuu); return "Không ghi nhận được ký kết: " + Ngan(ex); }
        }

        /// <summary>Lập hợp đồng gia hạn (Nháp) liên kết với hợp đồng gốc; không gắn đơn hàng. maHD trả về MAHD vừa tạo.</summary>
        public string TaoGiaHan(HopDongBanInput x, out int maHD)
        {
            maHD = 0;
            try
            {
                int maNV = LayMaNV();
                if (x.MaHdGoc <= 0) return "Không xác định được hợp đồng gốc cần gia hạn.";

                string loi = KiemTra(x, true);
                if (loi != null) return loi;

                x.Loai = LoaiGiaHan;
                maHD = HopDongBanDAL.TaoGiaHan(x, maNV, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không lập được hợp đồng gia hạn: " + Ngan(ex); }
        }

        /// <summary>Hợp đồng đã ký đến ngày hiệu lực thì chuyển sang đang thực hiện. soChuyen trả về số hợp đồng đã chuyển.</summary>
        public string DongBoTrangThai(out int soChuyen)
        {
            soChuyen = 0;
            try
            {
                LayMaNV();
                soChuyen = HopDongBanDAL.DongBoTrangThai(QuanLyKhachHangBUS.LayNguoiThucHien())
                           + HopDongBanDAL.DongBoHetHan(QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không đồng bộ được trạng thái hợp đồng: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU NHẬP
        // ════════════════════════════════════════════════════════════
        private static string KiemTra(HopDongBanInput x, bool canGiaTri)
        {
            if (x == null) return "Thiếu dữ liệu hợp đồng.";
            if (x.MaKH <= 0) return "Hãy chọn khách hàng.";

            x.SoHopDong = (x.SoHopDong ?? string.Empty).Trim();
            x.TenHopDong = (x.TenHopDong ?? string.Empty).Trim();
            x.DieuKhoanThanhToan = (x.DieuKhoanThanhToan ?? string.Empty).Trim();
            x.CanCuKyKet = (x.CanCuKyKet ?? string.Empty).Trim();
            x.GhiChu = (x.GhiChu ?? string.Empty).Trim();

            if (x.SoHopDong.Length == 0) return "Hãy nhập số hợp đồng.";
            if (x.SoHopDong.Length > DoDaiSoToiDa) return "Số hợp đồng tối đa " + DoDaiSoToiDa + " ký tự.";
            if (x.TenHopDong.Length == 0) return "Hãy nhập tên hợp đồng.";
            if (x.TenHopDong.Length > DoDaiTenToiDa) return "Tên hợp đồng tối đa " + DoDaiTenToiDa + " ký tự.";

            if (canGiaTri)
            {
                if (x.GiaTri <= 0) return "Giá trị hợp đồng phải lớn hơn 0.";
                if (x.GiaTri > GiaTriToiDa) return "Giá trị hợp đồng quá lớn.";
            }

            if (x.NgayHetHan.HasValue && x.NgayHetHan.Value.Date < x.NgayHieuLuc.Date)
                return "Ngày hết hạn không được trước ngày hiệu lực.";

            if (x.DieuKhoanThanhToan.Length > DoDaiDieuKhoanToiDa) return "Điều khoản thanh toán tối đa " + DoDaiDieuKhoanToiDa + " ký tự.";
            if (x.CanCuKyKet.Length > DoDaiCanCuToiDa) return "Căn cứ ký kết tối đa " + DoDaiCanCuToiDa + " ký tự.";
            return null;
        }

        // ════════════════════════════════════════════════════════════
        //  TỆP HỢP ĐỒNG ĐÃ KÝ
        // ════════════════════════════════════════════════════════════

        /// <summary>Kiểm tra tệp người dùng chọn: tồn tại, đúng định dạng, không quá lớn. Trả về chuỗi lỗi (null = hợp lệ).</summary>
        public static string KiemTraTep(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return "Hãy chọn tệp hợp đồng đã ký (PDF hoặc hình ảnh).";
            try
            {
                if (!File.Exists(duongDan)) return "Không tìm thấy tệp đã chọn.";

                string duoi = Path.GetExtension(duongDan).ToLowerInvariant();
                if (Array.IndexOf(DuoiTepChoPhep, duoi) < 0) return "Tệp hợp đồng chỉ nhận định dạng PDF, PNG hoặc JPG.";

                long byteToiDa = (long)DungLuongTepToiDaMB * 1024 * 1024;
                if (new FileInfo(duongDan).Length > byteToiDa) return "Tệp hợp đồng tối đa " + DungLuongTepToiDaMB + " MB.";
                return null;
            }
            catch (Exception ex)
            {
                return "Không đọc được tệp đã chọn: " + Ngan(ex);
            }
        }

        /// <summary>Mở tệp hợp đồng bằng phần mềm mặc định của Windows. Trả về chuỗi lỗi (null = thành công).</summary>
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
        /// Sao chép tệp vào tailieu\hopdong và trả về đường dẫn tương đối (dùng dấu /).
        /// Tên tệp theo số hợp đồng: 0001/2026/HD-VNAI → HD-0001-2026-DAKY.pdf; trùng tên thì thêm mốc thời gian.
        /// </summary>
        private static string LuuTep(string tepNguon, string soHopDong)
        {
            string duoi = Path.GetExtension(tepNguon).ToLowerInvariant();
            string ten = "HD-" + PhanSo(soHopDong) + "-DAKY";

            string thuMuc = Path.Combine(ThuMucChuongTrinh(), "tailieu", "hopdong");
            Directory.CreateDirectory(thuMuc);

            string tenDayDu = ten + duoi;
            if (File.Exists(Path.Combine(thuMuc, tenDayDu)))
                tenDayDu = ten + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + duoi;

            File.Copy(tepNguon, Path.Combine(thuMuc, tenDayDu), false);
            return "tailieu/hopdong/" + tenDayDu;
        }

        /// <summary>0001/2026/HD-VNAI → 0001-2026; số hợp đồng không đúng mẫu thì giữ lại các ký tự chữ và số.</summary>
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
                Debug.WriteLine("[HopDongBanBUS] Không xóa được tệp tạm: " + ex.Message);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
                return "Số hợp đồng đã được dùng cho hợp đồng khác. Hãy nhập số khác.";
            if (ex.Number == 547)
                return "Dữ liệu không thỏa ràng buộc của CSDL (giá trị, ngày hiệu lực / hết hạn hoặc trạng thái). Hãy kiểm tra lại.";
            return QuanLyKhachHangBUS.DichLoiSql(ex);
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
