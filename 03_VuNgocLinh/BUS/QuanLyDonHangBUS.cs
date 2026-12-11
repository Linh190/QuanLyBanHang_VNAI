using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệm vụ trang frmQuanLyDonHang (chỉ Nhân viên kinh doanh): tạo đơn hàng từ báo giá khách đã chấp nhận,
    /// cập nhật trạng thái, xem danh sách / chi tiết và tìm đơn hàng (UC67–UC71).
    /// Phạm vi dữ liệu do tài khoản đăng nhập quyết định: chỉ đơn hàng do chính nhân viên lập (DONHANG.MANV).
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyDonHangBUS
    {
        public const string Moi = QuanLyDonHangDAL.Moi;
        public const string DaXacNhan = QuanLyDonHangDAL.DaXacNhan;
        public const string DangTrienKhai = QuanLyDonHangDAL.DangTrienKhai;
        public const string HoanThanh = QuanLyDonHangDAL.HoanThanh;
        public const string Huy = QuanLyDonHangDAL.Huy;

        public const int DoDaiGhiChuToiDa = QuanLyDonHangDAL.DoDaiGhiChuToiDa;
        public const int DoDaiLyDoHuyToiDa = 200;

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

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI: THAO TÁC NÀO ĐƯỢC PHÉP (form dùng để bật / tắt nút)
        // ════════════════════════════════════════════════════════════

        /// <summary>Trạng thái kế tiếp trên luồng chính (null nếu đơn đã hoàn thành hoặc đã hủy).</summary>
        public static string TrangThaiTiepTheo(string trangThai) { return QuanLyDonHangDAL.TrangThaiTiepTheo(trangThai); }

        /// <summary>Hủy được khi đơn còn đang xử lý và chưa gắn vào hợp đồng.</summary>
        public static bool DuocHuy(string trangThai, bool daCoHopDong) { return QuanLyDonHangDAL.DangXuLy(trangThai) && !daCoHopDong; }

        public static bool DuocSuaGhiChu(string trangThai) { return QuanLyDonHangDAL.DangXuLy(trangThai); }

        public static string TenTrangThai(string trangThai)
        {
            switch (trangThai)
            {
                case Moi: return "Mới";
                case DaXacNhan: return "Đã xác nhận";
                case DangTrienKhai: return "Đang triển khai";
                case HoanThanh: return "Hoàn thành";
                case Huy: return "Đã hủy";
                default: return trangThai;
            }
        }

        /// <summary>Tên nút chuyển sang trạng thái kế tiếp.</summary>
        public static string TenBuocTiepTheo(string trangThai)
        {
            switch (TrangThaiTiepTheo(trangThai))
            {
                case DaXacNhan: return "Xác nhận đơn hàng";
                case DangTrienKhai: return "Bắt đầu triển khai";
                case HoanThanh: return "Đánh dấu hoàn thành";
                default: return string.Empty;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>Đơn hàng do nhân viên đang đăng nhập lập. Ném ngoại lệ nếu không đủ quyền hoặc không truy vấn được CSDL.</summary>
        public DataTable LayDanhSach()
        {
            return QuanLyDonHangDAL.LayDanhSach(LayMaNV());
        }

        /// <summary>Các dòng sản phẩm của mọi đơn hàng trong danh sách (lọc theo cột MADH ở form).</summary>
        public DataTable LayChiTiet()
        {
            return QuanLyDonHangDAL.LayChiTiet(LayMaNV());
        }

        /// <summary>Báo giá khách đã chấp nhận và chưa có đơn hàng (nguồn để tạo đơn hàng mới).</summary>
        public DataTable LayBaoGiaDeTaoDon()
        {
            return QuanLyDonHangDAL.LayBaoGiaDeTaoDon(LayMaNV());
        }

        public DataTable LayChiTietBaoGia(int maBG)
        {
            return QuanLyDonHangDAL.LayChiTietBaoGia(maBG, LayMaNV());
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>Tạo đơn hàng mới từ báo giá đã chấp nhận (UC68). maDH trả về MADH đã lưu (0 nếu chưa lưu).</summary>
        public string TaoDon(int maBG, DateTime ngayDat, string ghiChu, out int maDH)
        {
            maDH = 0;
            try
            {
                int maNV = LayMaNV();
                if (maBG <= 0) return "Hãy chọn báo giá khách hàng đã chấp nhận.";
                if (ngayDat.Date > DateTime.Today) return "Ngày đặt hàng không được ở tương lai.";

                ghiChu = (ghiChu ?? string.Empty).Trim();
                if (ghiChu.Length > DoDaiGhiChuToiDa) return "Ghi chú tối đa " + DoDaiGhiChuToiDa + " ký tự.";

                maDH = QuanLyDonHangDAL.TaoTuBaoGia(maBG, maNV, ngayDat, ghiChu, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không tạo được đơn hàng: " + Ngan(ex); }
        }

        /// <summary>
        /// Chuyển đơn hàng sang trạng thái kế tiếp hoặc hủy (UC69).
        /// Hủy bắt buộc có lý do (tối đa DoDaiLyDoHuyToiDa ký tự); các trạng thái khác bỏ qua lyDo.
        /// </summary>
        public string CapNhatTrangThai(int maDH, string trangThaiMoi, string lyDo)
        {
            try
            {
                int maNV = LayMaNV();

                if (trangThaiMoi == Huy)
                {
                    lyDo = (lyDo ?? string.Empty).Trim();
                    if (lyDo.Length == 0) return "Hãy ghi lý do hủy đơn hàng.";
                    if (lyDo.Length > DoDaiLyDoHuyToiDa) return "Lý do hủy tối đa " + DoDaiLyDoHuyToiDa + " ký tự.";
                }

                QuanLyDonHangDAL.CapNhatTrangThai(maDH, maNV, trangThaiMoi, lyDo, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không cập nhật được trạng thái: " + Ngan(ex); }
        }

        public string SuaGhiChu(int maDH, string ghiChu)
        {
            try
            {
                int maNV = LayMaNV();

                ghiChu = (ghiChu ?? string.Empty).Trim();
                if (ghiChu.Length > DoDaiGhiChuToiDa) return "Ghi chú tối đa " + DoDaiGhiChuToiDa + " ký tự.";

                QuanLyDonHangDAL.CapNhatGhiChu(maDH, maNV, ghiChu, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không lưu được ghi chú: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string DichLoiSql(SqlException ex)
        {
            string m = ex.Message ?? string.Empty;
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if (m.Contains("UQ_DONHANG_MABG")) return "Báo giá này đã có đơn hàng. Hãy làm mới danh sách.";
                if (m.Contains("UQ_DONHANG_SODH")) return "Số đơn hàng bị trùng, hãy thử lại.";
                return "Dữ liệu bị trùng với một đơn hàng khác.";
            }
            if (ex.Number == 547) return "Dữ liệu không thỏa ràng buộc của CSDL (ví dụ đơn hàng đã gắn hợp đồng).";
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
