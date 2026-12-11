using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyHoaDonThanhToanCongNo (Kế toán, UC84 → UC90): ghi nhận hóa đơn điện tử, ghi nhận / xác nhận / hủy thanh toán,
    /// điều chỉnh công nợ, xem lịch sử thanh toán, xuất phiếu thu và theo dõi công nợ theo hợp đồng / khách hàng.
    /// Hóa đơn điện tử phát hành ngoài hệ thống: hệ thống chỉ ghi nhận số hóa đơn, ký hiệu, ngày lập, giá trị và tệp.
    /// Quy tắc nghiệp vụ quyết định ở QuanLyHoaDonThanhToanDAL (kiểm tra trong giao dịch); lớp này kiểm tra dữ liệu nhập,
    /// phân quyền theo vai trò và lưu tệp. Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyHoaDonThanhToanBUS
    {
        public const string HdHieuLuc = QuanLyHoaDonThanhToanDAL.HdHieuLuc;
        public const string HdHuy = QuanLyHoaDonThanhToanDAL.HdHuy;
        public const string HdDaThayThe = QuanLyHoaDonThanhToanDAL.HdDaThayThe;
        public const string HdDaDieuChinh = QuanLyHoaDonThanhToanDAL.HdDaDieuChinh;

        public const string TtChoXacNhan = QuanLyHoaDonThanhToanDAL.TtChoXacNhan;
        public const string TtDaXacNhan = QuanLyHoaDonThanhToanDAL.TtDaXacNhan;
        public const string TtHuy = QuanLyHoaDonThanhToanDAL.TtHuy;

        public const string PtTienMat = QuanLyHoaDonThanhToanDAL.PtTienMat;
        public const string PtChuyenKhoan = QuanLyHoaDonThanhToanDAL.PtChuyenKhoan;
        public const string PtKhac = QuanLyHoaDonThanhToanDAL.PtKhac;

        public const int DoDaiSoHoaDon = QuanLyHoaDonThanhToanDAL.DoDaiSoHoaDon;
        public const int DoDaiKyHieu = QuanLyHoaDonThanhToanDAL.DoDaiKyHieu;
        public const int DoDaiGhiChu = QuanLyHoaDonThanhToanDAL.DoDaiGhiChu;
        public const int DoDaiMaGiaoDich = QuanLyHoaDonThanhToanDAL.DoDaiMaGiaoDich;
        public const int DoDaiNoiDung = QuanLyHoaDonThanhToanDAL.DoDaiNoiDung;
        public const int DoDaiLyDo = 400;           // chừa chỗ cho tiền tố ngày / trạng thái khi nối vào GHICHU (500 ký tự)
        public const int DungLuongTepToiDaMB = 20;

        // Phân loại công nợ của hợp đồng
        public const string CnChuaThanhToan = "Chưa thanh toán";
        public const string CnMotPhan = "Thanh toán một phần";
        public const string CnDaDu = "Đã thanh toán đủ";

        /// <summary>Giá trị tối đa của cột DECIMAL(18,2).</summary>
        private const decimal GiaTriToiDa = 9999999999999999m;

        /// <summary>Định dạng tệp hóa đơn điện tử được nhận (PDF, XML của hóa đơn điện tử và hình ảnh).</summary>
        public static readonly string[] DuoiTepChoPhep = { ".pdf", ".xml", ".png", ".jpg", ".jpeg" };

        private const string TenCongTy = "CÔNG TY CỔ PHẦN GIẢI PHÁP PHẦN MỀM VIỆT NAM AI";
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
        public DataTable LayCongNoHopDong()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyHoaDonThanhToanDAL.LayCongNoHopDong();
        }

        public DataTable LayHoaDon()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyHoaDonThanhToanDAL.LayHoaDon();
        }

        public DataTable LayThanhToan()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyHoaDonThanhToanDAL.LayThanhToan();
        }

        public DataTable LayDieuChinh()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyHoaDonThanhToanDAL.LayDieuChinh();
        }

        public DataTable LayHopDongGhiNhan()
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyHoaDonThanhToanDAL.LayHopDongGhiNhan();
        }

        public DataTable LayHoaDonHieuLucCuaHopDong(int maHD)
        {
            if (!LaKeToan) throw new InvalidOperationException(KhongCoQuyen);
            return QuanLyHoaDonThanhToanDAL.LayHoaDonHieuLucCuaHopDong(maHD);
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ VÀ PHÂN LOẠI
        // ════════════════════════════════════════════════════════════
        public static string TenTrangThaiHoaDon(string tt)
        {
            return QuanLyHoaDonThanhToanDAL.TenTrangThaiHoaDon(tt);
        }

        public static string TenTrangThaiThanhToan(string tt)
        {
            switch (tt)
            {
                case TtChoXacNhan: return "Chờ xác nhận";
                case TtDaXacNhan: return "Đã xác nhận";
                case TtHuy: return "Đã hủy";
                default: return tt;
            }
        }

        public static string TenPhuongThuc(string pt)
        {
            switch (pt)
            {
                case PtTienMat: return "Tiền mặt";
                case PtChuyenKhoan: return "Chuyển khoản";
                case PtKhac: return "Khác";
                default: return pt;
            }
        }

        public static string TenTrangThaiHopDong(string tt)
        {
            return HopDongBanBUS.TenTrangThai(tt);
        }

        /// <summary>
        /// Phân loại công nợ theo hợp đồng: đã thanh toán đủ khi công nợ còn lại ≤ 0 (gồm cả trường hợp được điều chỉnh giảm hết);
        /// chưa thanh toán khi chưa thu và chưa điều chỉnh đồng nào; còn lại là thanh toán một phần.
        /// </summary>
        public static string PhanLoaiCongNo(decimal conPhaiThu, decimal daThu, decimal dieuChinh)
        {
            if (conPhaiThu <= 0) return CnDaDu;
            if (daThu <= 0 && dieuChinh <= 0) return CnChuaThanhToan;
            return CnMotPhan;
        }

        // ════════════════════════════════════════════════════════════
        //  GHI: HÓA ĐƠN
        // ════════════════════════════════════════════════════════════

        /// <summary>Ghi nhận hóa đơn mới: lưu tệp vào tailieu\hoadon rồi ghi CSDL (hủy tệp nếu ghi lỗi). maHoaDon trả về MAHOADON vừa tạo.</summary>
        public string GhiNhanHoaDon(HoaDonInput x, string tepNguon, out int maHoaDon)
        {
            maHoaDon = 0;
            string tepDaLuu = null;
            try
            {
                int maNV = LayMaNV();
                string loi = KiemTraHoaDon(x);
                if (loi != null) return loi;

                loi = KiemTraTep(tepNguon, true);
                if (loi != null) return loi;

                tepDaLuu = LuuTepHoaDon(tepNguon, x.KyHieu, x.SoHoaDon);
                x.DuongDanTep = tepDaLuu;
                maHoaDon = QuanLyHoaDonThanhToanDAL.ThemHoaDon(x, maNV, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { XoaTepNeuCo(tepDaLuu); return ex.Message; }
            catch (SqlException ex) { XoaTepNeuCo(tepDaLuu); return DichLoiSql(ex); }
            catch (IOException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp hóa đơn: " + Ngan(ex); }
            catch (UnauthorizedAccessException ex) { XoaTepNeuCo(tepDaLuu); return "Không lưu được tệp hóa đơn: " + Ngan(ex); }
            catch (Exception ex) { XoaTepNeuCo(tepDaLuu); return "Không ghi nhận được hóa đơn: " + Ngan(ex); }
        }

        /// <summary>Cập nhật hóa đơn Hiệu lực. tepNguon rỗng = giữ tệp cũ; có tệp mới thì thay và xóa tệp cũ sau khi lưu thành công.</summary>
        public string CapNhatHoaDon(HoaDonInput x, string tepNguon)
        {
            string tepMoi = null;
            try
            {
                LayMaNV();
                if (x.MaHoaDon <= 0) return "Không xác định được hóa đơn cần cập nhật.";

                string loi = KiemTraHoaDon(x);
                if (loi != null) return loi;

                bool coTepMoi = !string.IsNullOrWhiteSpace(tepNguon);
                if (coTepMoi)
                {
                    loi = KiemTraTep(tepNguon, true);
                    if (loi != null) return loi;
                    tepMoi = LuuTepHoaDon(tepNguon, x.KyHieu, x.SoHoaDon);
                }
                x.DuongDanTep = tepMoi;

                string tepCu = QuanLyHoaDonThanhToanDAL.CapNhatHoaDon(x, QuanLyKhachHangBUS.LayNguoiThucHien());
                if (tepCu != null) XoaTepNeuCo(tepCu);
                return null;
            }
            catch (InvalidOperationException ex) { XoaTepNeuCo(tepMoi); return ex.Message; }
            catch (SqlException ex) { XoaTepNeuCo(tepMoi); return DichLoiSql(ex); }
            catch (IOException ex) { XoaTepNeuCo(tepMoi); return "Không lưu được tệp hóa đơn: " + Ngan(ex); }
            catch (UnauthorizedAccessException ex) { XoaTepNeuCo(tepMoi); return "Không lưu được tệp hóa đơn: " + Ngan(ex); }
            catch (Exception ex) { XoaTepNeuCo(tepMoi); return "Không cập nhật được hóa đơn: " + Ngan(ex); }
        }

        /// <summary>Hóa đơn Hiệu lực → Hủy / Đã thay thế / Đã điều chỉnh, kèm lý do (bắt buộc).</summary>
        public string DoiTrangThaiHoaDon(int maHoaDon, string ttMoi, string lyDo)
        {
            try
            {
                LayMaNV();
                if (maHoaDon <= 0) return "Không xác định được hóa đơn.";

                lyDo = (lyDo ?? string.Empty).Trim();
                if (lyDo.Length == 0) return "Hãy nhập lý do.";
                if (lyDo.Length > DoDaiLyDo) return "Lý do tối đa " + DoDaiLyDo + " ký tự.";

                QuanLyHoaDonThanhToanDAL.DoiTrangThaiHoaDon(maHoaDon, ttMoi, lyDo, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không đổi được trạng thái hóa đơn: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  GHI: THANH TOÁN
        // ════════════════════════════════════════════════════════════

        /// <summary>Ghi nhận khoản thanh toán mới. maTT trả về MATT vừa tạo.</summary>
        public string GhiNhanThanhToan(ThanhToanInput x, out int maTT)
        {
            maTT = 0;
            try
            {
                int maNV = LayMaNV();
                string loi = KiemTraThanhToan(x);
                if (loi != null) return loi;

                maTT = QuanLyHoaDonThanhToanDAL.GhiNhanThanhToan(x, maNV, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không ghi nhận được thanh toán: " + Ngan(ex); }
        }

        /// <summary>Xác nhận đã nhận tiền: Chờ xác nhận → Đã xác nhận.</summary>
        public string XacNhanThanhToan(int maTT)
        {
            try
            {
                LayMaNV();
                if (maTT <= 0) return "Không xác định được khoản thanh toán.";
                QuanLyHoaDonThanhToanDAL.XacNhanThanhToan(maTT, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không xác nhận được thanh toán: " + Ngan(ex); }
        }

        /// <summary>Hủy khoản thanh toán kèm lý do (bắt buộc); khoản đã hủy vẫn được giữ trong lịch sử.</summary>
        public string HuyThanhToan(int maTT, string lyDo)
        {
            try
            {
                LayMaNV();
                if (maTT <= 0) return "Không xác định được khoản thanh toán.";

                lyDo = (lyDo ?? string.Empty).Trim();
                if (lyDo.Length == 0) return "Hãy nhập lý do hủy.";
                if (lyDo.Length > DoDaiLyDo) return "Lý do tối đa " + DoDaiLyDo + " ký tự.";

                QuanLyHoaDonThanhToanDAL.HuyThanhToan(maTT, lyDo, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không hủy được thanh toán: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  GHI: ĐIỀU CHỈNH CÔNG NỢ
        // ════════════════════════════════════════════════════════════
        public string DieuChinhCongNo(DieuChinhCongNoInput x)
        {
            try
            {
                int maNV = LayMaNV();
                if (x == null || x.MaHD <= 0) return "Hãy chọn hợp đồng cần điều chỉnh công nợ.";
                if (x.SoTien <= 0) return "Số tiền điều chỉnh phải lớn hơn 0.";
                if (x.SoTien > GiaTriToiDa) return "Số tiền điều chỉnh quá lớn.";

                x.LyDo = (x.LyDo ?? string.Empty).Trim();
                if (x.LyDo.Length == 0) return "Hãy nhập lý do điều chỉnh công nợ.";
                if (x.LyDo.Length > QuanLyHoaDonThanhToanDAL.DoDaiLyDo) return "Lý do tối đa " + QuanLyHoaDonThanhToanDAL.DoDaiLyDo + " ký tự.";

                QuanLyHoaDonThanhToanDAL.DieuChinhCongNo(x, maNV, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không điều chỉnh được công nợ: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU NHẬP
        // ════════════════════════════════════════════════════════════
        private static string KiemTraHoaDon(HoaDonInput x)
        {
            if (x == null) return "Thiếu dữ liệu hóa đơn.";
            if (x.MaHD <= 0) return "Hãy chọn hợp đồng.";

            x.SoHoaDon = (x.SoHoaDon ?? string.Empty).Trim();
            x.KyHieu = (x.KyHieu ?? string.Empty).Trim();
            x.GhiChu = (x.GhiChu ?? string.Empty).Trim();

            if (x.KyHieu.Length == 0) return "Hãy nhập ký hiệu hóa đơn.";
            if (x.KyHieu.Length > DoDaiKyHieu) return "Ký hiệu hóa đơn tối đa " + DoDaiKyHieu + " ký tự.";
            if (x.SoHoaDon.Length == 0) return "Hãy nhập số hóa đơn.";
            if (x.SoHoaDon.Length > DoDaiSoHoaDon) return "Số hóa đơn tối đa " + DoDaiSoHoaDon + " ký tự.";

            if (x.NgayLap.Date > DateTime.Today) return "Ngày lập hóa đơn không được ở tương lai.";
            if (x.GiaTriTruocThue <= 0) return "Giá trị trước thuế phải lớn hơn 0.";
            if (x.TienThue < 0) return "Tiền thuế không được âm.";
            if (x.TongGiaTri > GiaTriToiDa) return "Giá trị hóa đơn quá lớn.";
            if (x.GhiChu.Length > DoDaiGhiChu) return "Ghi chú tối đa " + DoDaiGhiChu + " ký tự.";
            return null;
        }

        private static string KiemTraThanhToan(ThanhToanInput x)
        {
            if (x == null) return "Thiếu dữ liệu thanh toán.";
            if (x.MaHD <= 0) return "Hãy chọn hợp đồng.";
            if (x.SoTien <= 0) return "Số tiền thanh toán phải lớn hơn 0.";
            if (x.SoTien > GiaTriToiDa) return "Số tiền thanh toán quá lớn.";
            if (x.NgayThanhToan.Date > DateTime.Today) return "Ngày thanh toán không được ở tương lai.";

            if (x.PhuongThuc != PtTienMat && x.PhuongThuc != PtChuyenKhoan && x.PhuongThuc != PtKhac)
                return "Hãy chọn phương thức thanh toán.";

            x.MaGiaoDich = (x.MaGiaoDich ?? string.Empty).Trim();
            x.NoiDung = (x.NoiDung ?? string.Empty).Trim();
            if (x.MaGiaoDich.Length > DoDaiMaGiaoDich) return "Mã giao dịch tối đa " + DoDaiMaGiaoDich + " ký tự.";
            if (x.NoiDung.Length > DoDaiNoiDung) return "Nội dung tối đa " + DoDaiNoiDung + " ký tự.";
            return null;
        }

        // ════════════════════════════════════════════════════════════
        //  TỆP HÓA ĐƠN
        // ════════════════════════════════════════════════════════════

        /// <summary>Kiểm tra tệp hóa đơn người dùng chọn: tồn tại, đúng định dạng, không quá lớn. Trả về chuỗi lỗi (null = hợp lệ).</summary>
        public static string KiemTraTep(string duongDan, bool batBuoc)
        {
            if (string.IsNullOrWhiteSpace(duongDan))
                return batBuoc ? "Hãy chọn tệp hóa đơn điện tử (PDF, XML hoặc hình ảnh)." : null;
            try
            {
                if (!File.Exists(duongDan)) return "Không tìm thấy tệp đã chọn.";

                string duoi = Path.GetExtension(duongDan).ToLowerInvariant();
                if (Array.IndexOf(DuoiTepChoPhep, duoi) < 0) return "Tệp hóa đơn chỉ nhận định dạng PDF, XML, PNG hoặc JPG.";

                long byteToiDa = (long)DungLuongTepToiDaMB * 1024 * 1024;
                if (new FileInfo(duongDan).Length > byteToiDa) return "Tệp hóa đơn tối đa " + DungLuongTepToiDaMB + " MB.";
                return null;
            }
            catch (Exception ex)
            {
                return "Không đọc được tệp đã chọn: " + Ngan(ex);
            }
        }

        public static bool TepTonTai(string tuongDoi)
        {
            return QuanLyNghiemThuBUS.TepTonTai(tuongDoi);
        }

        /// <summary>Mở tệp (hóa đơn, phiếu thu) bằng phần mềm mặc định của Windows. Trả về chuỗi lỗi (null = thành công).</summary>
        public static string MoTep(string tuongDoi)
        {
            string full = QuanLyNghiemThuBUS.DuongDanDayDu(tuongDoi);
            if (full == null) return "Đường dẫn tệp không hợp lệ.";
            if (!File.Exists(full)) return "Không tìm thấy tệp trên máy này:\n" + tuongDoi;
            try
            {
                Process.Start(new ProcessStartInfo(full) { UseShellExecute = true });
                return null;
            }
            catch (Exception ex)
            {
                return "Không mở được tệp: " + Ngan(ex);
            }
        }

        private static string ThuMucChuongTrinh()
        {
            string goc = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);
            if (!goc.EndsWith(Path.DirectorySeparatorChar.ToString())) goc += Path.DirectorySeparatorChar;
            return goc;
        }

        /// <summary>
        /// Sao chép tệp vào tailieu\hoadon và trả về đường dẫn tương đối (dùng dấu /).
        /// Tên tệp theo ký hiệu và số hóa đơn: 1C26TAA / 0000123 → HDDT-1C26TAA-0000123.pdf; trùng tên thì thêm mốc thời gian.
        /// </summary>
        private static string LuuTepHoaDon(string tepNguon, string kyHieu, string soHoaDon)
        {
            string duoi = Path.GetExtension(tepNguon).ToLowerInvariant();
            string ten = "HDDT-" + GiuChuVaSo(kyHieu, "KH") + "-" + GiuChuVaSo(soHoaDon, "SO");

            string thuMuc = Path.Combine(ThuMucChuongTrinh(), "tailieu", "hoadon");
            Directory.CreateDirectory(thuMuc);

            string tenDayDu = ten + duoi;
            if (File.Exists(Path.Combine(thuMuc, tenDayDu)))
                tenDayDu = ten + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + duoi;

            File.Copy(tepNguon, Path.Combine(thuMuc, tenDayDu), false);
            return "tailieu/hoadon/" + tenDayDu;
        }

        private static string GiuChuVaSo(string s, string macDinh)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in s ?? string.Empty)
            {
                if (c < 128 && char.IsLetterOrDigit(c)) sb.Append(c);
            }
            return sb.Length > 0 ? sb.ToString() : macDinh;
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
                Debug.WriteLine("[QuanLyHoaDonThanhToanBUS] Không xóa được tệp: " + ex.Message);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PHIẾU THU (UC89)
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Lập phiếu thu cho khoản thanh toán Đã xác nhận: tạo tệp HTML tailieu\phieuthu\PT-nnnnnn.html (mở bằng trình duyệt để in).
        /// tuongDoi trả về đường dẫn tương đối của tệp. Trả về chuỗi lỗi (null = thành công).
        /// </summary>
        public string XuatPhieuThu(int maTT, out string tuongDoi)
        {
            tuongDoi = null;
            try
            {
                LayMaNV();
                DataRow r = QuanLyHoaDonThanhToanDAL.LayThongTinPhieuThu(maTT);
                if (r == null) return "Không tìm thấy khoản thanh toán.";
                if (Convert.ToString(r["TRANGTHAI"]) != TtDaXacNhan)
                    return "Chỉ lập phiếu thu cho khoản thanh toán đã xác nhận.";

                string mst = string.Empty, hotline = string.Empty, email = string.Empty;
                try
                {
                    foreach (DataRow p in QuanLyHoaDonThanhToanDAL.LayThamSoCongTy().Rows)
                    {
                        string ten = Convert.ToString(p["TENTHAMSO"]);
                        string gt = Convert.ToString(p["GIATRI"]);
                        if (ten == "MA_SO_THUE") mst = gt;
                        else if (ten == "HOTLINE") hotline = gt;
                        else if (ten == "EMAIL_HO_TRO") email = gt;
                    }
                }
                catch (SqlException ex)
                {
                    Debug.WriteLine("[QuanLyHoaDonThanhToanBUS] Không đọc được tham số công ty: " + ex.Message);
                }

                string html = DungPhieuThu(r, mst, hotline, email);

                string thuMuc = Path.Combine(ThuMucChuongTrinh(), "tailieu", "phieuthu");
                Directory.CreateDirectory(thuMuc);
                string ten2 = "PT-" + maTT.ToString("000000", CultureInfo.InvariantCulture) + ".html";
                File.WriteAllText(Path.Combine(thuMuc, ten2), html, new UTF8Encoding(true));

                tuongDoi = "tailieu/phieuthu/" + ten2;
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (IOException ex) { return "Không lưu được phiếu thu: " + Ngan(ex); }
            catch (UnauthorizedAccessException ex) { return "Không lưu được phiếu thu: " + Ngan(ex); }
            catch (Exception ex) { return "Không lập được phiếu thu: " + Ngan(ex); }
        }

        private static string DungPhieuThu(DataRow r, string mst, string hotline, string email)
        {
            int maTT = Convert.ToInt32(r["MATT"]);
            decimal soTien = Convert.ToDecimal(r["SOTIEN"]);
            DateTime ngay = Convert.ToDateTime(r["NGAYTHANHTOAN"]);

            string soPhieu = "PT-" + maTT.ToString("000000", CultureInfo.InvariantCulture);
            string nguoiNop = Chuoi(r, "TENDONVI");
            string diaChi = Chuoi(r, "DIACHI");
            string mstKh = Chuoi(r, "MASOTHUE");
            string soHd = Chuoi(r, "SOHOPDONG");
            string tenHd = Chuoi(r, "TENHOPDONG");
            string lyDo = Chuoi(r, "NOIDUNG");
            if (lyDo.Length == 0) lyDo = "Thanh toán theo hợp đồng " + soHd;

            string hoaDon = Chuoi(r, "SOHOADON").Length == 0 ? "Không gắn hóa đơn" : Chuoi(r, "KYHIEU") + " / " + Chuoi(r, "SOHOADON");
            string maGd = Chuoi(r, "MAGIAODICH");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"vi\"><head><meta charset=\"utf-8\"><title>" + H(soPhieu) + "</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;color:#0f172a;margin:0;padding:32px;background:#f3f4f8}");
            sb.AppendLine(".phieu{max-width:760px;margin:0 auto;background:#fff;padding:36px 44px;border:1px solid #e5e7eb}");
            sb.AppendLine(".dau{display:flex;justify-content:space-between;gap:24px;font-size:13px;line-height:1.5}");
            sb.AppendLine(".dau b{font-size:14px}");
            sb.AppendLine("h1{text-align:center;margin:26px 0 4px;font-size:26px;letter-spacing:2px}");
            sb.AppendLine(".ngay{text-align:center;color:#475569;margin-bottom:22px;font-size:14px}");
            sb.AppendLine("table.tt{width:100%;border-collapse:collapse;font-size:14px}");
            sb.AppendLine("table.tt td{padding:7px 0;vertical-align:top;border-bottom:1px dotted #cbd5e1}");
            sb.AppendLine("table.tt td.n{width:170px;color:#475569}");
            sb.AppendLine(".tien{font-size:20px;font-weight:700}");
            sb.AppendLine(".ky{display:flex;justify-content:space-around;text-align:center;margin-top:34px;font-size:13px}");
            sb.AppendLine(".ky div{width:30%}.ky i{display:block;color:#64748b;font-size:12px;margin-bottom:64px}");
            sb.AppendLine(".cuoi{margin-top:26px;color:#64748b;font-size:12px;text-align:center}");
            sb.AppendLine("@media print{body{background:#fff;padding:0}.phieu{border:none;max-width:none}}");
            sb.AppendLine("</style></head><body><div class=\"phieu\">");

            sb.AppendLine("<div class=\"dau\"><div><b>" + H(TenCongTy) + "</b><br>"
                + (mst.Length > 0 ? "Mã số thuế: " + H(mst) + "<br>" : string.Empty)
                + (hotline.Length > 0 ? "Hotline: " + H(hotline) : string.Empty) + "</div>"
                + "<div style=\"text-align:right\">Số: <b>" + H(soPhieu) + "</b></div></div>");

            sb.AppendLine("<h1>PHIẾU THU</h1>");
            sb.AppendLine("<div class=\"ngay\">Ngày " + ngay.Day.ToString("00") + " tháng " + ngay.Month.ToString("00") + " năm " + ngay.Year + "</div>");

            sb.AppendLine("<table class=\"tt\">");
            Dong(sb, "Người nộp tiền", nguoiNop + (mstKh.Length > 0 ? " (MST: " + mstKh + ")" : string.Empty));
            if (diaChi.Length > 0) Dong(sb, "Địa chỉ", diaChi);
            Dong(sb, "Lý do nộp", lyDo);
            Dong(sb, "Hợp đồng", soHd + (tenHd.Length > 0 ? " – " + tenHd : string.Empty));
            Dong(sb, "Hóa đơn liên quan", hoaDon);
            Dong(sb, "Phương thức", TenPhuongThuc(Chuoi(r, "PHUONGTHUC")) + (maGd.Length > 0 ? " – mã giao dịch " + maGd : string.Empty));
            sb.AppendLine("<tr><td class=\"n\">Số tiền</td><td><span class=\"tien\">" + H(soTien.ToString("N0")) + " đồng</span></td></tr>");
            Dong(sb, "Bằng chữ", BangChu(soTien));
            sb.AppendLine("</table>");

            sb.AppendLine("<div class=\"ky\"><div><b>Người nộp tiền</b><i>(Ký, ghi rõ họ tên)</i></div>"
                + "<div><b>Kế toán</b><i>(Ký, ghi rõ họ tên)</i>" + H(Chuoi(r, "TEN_NV")) + "</div>"
                + "<div><b>Người lập phiếu</b><i>(Ký, ghi rõ họ tên)</i></div></div>");

            sb.AppendLine("<div class=\"cuoi\">Đã nhận đủ số tiền ghi trên."
                + (email.Length > 0 ? " Liên hệ hỗ trợ: " + H(email) + "." : string.Empty) + "</div>");
            sb.AppendLine("</div></body></html>");
            return sb.ToString();
        }

        private static void Dong(StringBuilder sb, string nhan, string giaTri)
        {
            sb.AppendLine("<tr><td class=\"n\">" + H(nhan) + "</td><td>" + H(giaTri) + "</td></tr>");
        }

        private static string H(string s)
        {
            return WebUtility.HtmlEncode(s ?? string.Empty);
        }

        // ── Đọc số tiền bằng chữ ──
        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

        /// <summary>Số tiền bằng chữ, ví dụ 1.250.000 → "Một triệu hai trăm năm mươi nghìn đồng chẵn."</summary>
        public static string BangChu(decimal soTien)
        {
            long n = (long)Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
            if (n <= 0) return "Không đồng.";

            int[] nhom = new int[6];                // nhóm 3 chữ số, từ thấp lên cao
            int soNhom = 0;
            while (n > 0 && soNhom < nhom.Length)
            {
                nhom[soNhom++] = (int)(n % 1000);
                n /= 1000;
            }

            StringBuilder sb = new StringBuilder();
            bool daCoSo = false;
            for (int i = soNhom - 1; i >= 0; i--)
            {
                if (nhom[i] == 0) continue;
                if (daCoSo) sb.Append(' ');
                sb.Append(DocBaChuSo(nhom[i], daCoSo));

                string donVi = (i % 3 == 1 ? "nghìn" : (i % 3 == 2 ? "triệu" : string.Empty)) + (i >= 3 ? " tỷ" : string.Empty);
                if (donVi.Length > 0) sb.Append(' ').Append(donVi.Trim());
                daCoSo = true;
            }

            string kq = sb.ToString().Trim();
            return char.ToUpperInvariant(kq[0]) + kq.Substring(1) + " đồng chẵn.";
        }

        /// <summary>Đọc một nhóm 0..999; docDayDu = true khi phía trước đã có nhóm lớn hơn (đọc "không trăm", "lẻ").</summary>
        private static string DocBaChuSo(int n, bool docDayDu)
        {
            int tram = n / 100, chuc = (n % 100) / 10, donVi = n % 10;
            StringBuilder sb = new StringBuilder();

            if (tram > 0 || docDayDu) sb.Append(ChuSo[tram]).Append(" trăm");

            if (chuc > 1)
            {
                sb.Append(' ').Append(ChuSo[chuc]).Append(" mươi");
                if (donVi == 1) sb.Append(" mốt");
                else if (donVi == 4) sb.Append(" tư");
                else if (donVi == 5) sb.Append(" lăm");
                else if (donVi > 0) sb.Append(' ').Append(ChuSo[donVi]);
            }
            else if (chuc == 1)
            {
                sb.Append(" mười");
                if (donVi == 5) sb.Append(" lăm");
                else if (donVi > 0) sb.Append(' ').Append(ChuSo[donVi]);
            }
            else if (donVi > 0)
            {
                if (tram > 0 || docDayDu) sb.Append(" lẻ");
                sb.Append(' ').Append(ChuSo[donVi]);
            }
            return sb.ToString().Trim();
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        /// <summary>Đọc số tiền (đồng) người dùng nhập: chấp nhận dấu chấm, dấu phẩy, khoảng trắng và chữ đ làm phân cách; chỉ nhận số nguyên dương.</summary>
        public static bool TryDocSoTien(string text, out decimal giaTri)
        {
            giaTri = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;

            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (c >= '0' && c <= '9') sb.Append(c);
                else if (c == '.' || c == ',' || c == ' ' || c == '\u00A0' || c == 'đ' || c == 'Đ') continue;
                else return false;
            }
            if (sb.Length == 0 || sb.Length > 16) return false;
            return decimal.TryParse(sb.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out giaTri);
        }

        private static string DichLoiSql(SqlException ex)
        {
            string m = ex.Message ?? string.Empty;
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if (m.Contains("UQ_HOADON_SOKYHIEU")) return "Hóa đơn với ký hiệu và số này đã được ghi nhận. Hãy kiểm tra lại số hóa đơn.";
                if (m.Contains("UQ_HOADON_HD")) return "Hóa đơn này đã tồn tại.";
                return "Dữ liệu bị trùng với một bản ghi khác.";
            }
            if (ex.Number == 547)
                return "Dữ liệu không thỏa ràng buộc của CSDL (giá trị, trạng thái hoặc liên kết hóa đơn – hợp đồng). Hãy kiểm tra lại.";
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
