using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ lịch hẹn & chăm sóc khách hàng (hộp thoại FrmLichHenChamSoc), dùng chung cho
    /// Quản lý kinh doanh (mọi khách hàng) và Nhân viên kinh doanh (chỉ khách hàng do mình phụ trách).
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class LichHenKhachHangBUS
    {
        public const string LenLich = "LEN_LICH";
        public const string HoanThanh = "HOAN_THANH";
        public const string Huy = "HUY";

        private static readonly string[] CacLoai = { "GAP_MAT", "CUOC_GOI", "DEMO", "TAP_HUAN", "KHAC" };
        private static readonly string[] CacTrangThai = { LenLich, HoanThanh, Huy };

        private readonly QuanLyKhachHangBUS khBus = new QuanLyKhachHangBUS();

        public bool LaNhanVienKinhDoanh
        {
            get { return khBus.LaNhanVienKinhDoanh; }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhSach(int maKH) { return LichHenKhachHangDAL.LayDanhSach(maKH); }
        public DataTable LayCoHoi(int maKH) { return LichHenKhachHangDAL.LayCoHoi(maKH); }
        public DataTable LayNhanVienPhuTrach() { return khBus.LayNhanVienPhuTrach(); }

        /// <summary>MANV của nhân viên kinh doanh đang đăng nhập; null nếu là Quản lý kinh doanh.</summary>
        public int? MaNhanVienPhamVi { get { return khBus.MaNhanVienPhamVi; } }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════
        public string Luu(LichHenInput lh, out int ma)
        {
            ma = lh.MaHoatDong;
            try
            {
                string loi = khBus.KiemTraQuyen(lh.MaKH);
                if (loi != null) return loi;

                lh.TieuDe = Cat(lh.TieuDe);
                lh.NoiDung = Cat(lh.NoiDung);
                lh.KetQua = Cat(lh.KetQua);
                lh.NguoiThamDu = Cat(lh.NguoiThamDu);

                if (lh.TieuDe.Length == 0) return "Hãy nhập tiêu đề lịch hẹn.";
                if (Array.IndexOf(CacLoai, lh.Loai) < 0) return "Hãy chọn loại hoạt động.";
                if (Array.IndexOf(CacTrangThai, lh.TrangThai) < 0) return "Trạng thái không hợp lệ.";

                loi = QuaDai(lh.TieuDe, 200, "Tiêu đề") ?? QuaDai(lh.NoiDung, 1000, "Nội dung")
                      ?? QuaDai(lh.KetQua, 1000, "Kết quả") ?? QuaDai(lh.NguoiThamDu, 300, "Người tham dự");
                if (loi != null) return loi;

                // Nhân viên kinh doanh luôn là người phụ trách lịch của chính mình
                int? phamVi = khBus.MaNhanVienPhamVi;
                if (phamVi.HasValue) lh.MaNV = phamVi.Value;
                if (lh.MaNV <= 0) return "Hãy chọn nhân viên phụ trách.";

                if (lh.MaCH.HasValue && !CoHoiThuocKhachHang(lh.MaKH, lh.MaCH.Value))
                    return "Cơ hội đã chọn không thuộc khách hàng này.";

                if (lh.TrangThai == HoanThanh)
                {
                    if (!lh.ThoiGianHoanTat.HasValue) lh.ThoiGianHoanTat = DateTime.Now;
                    if (lh.ThoiGianHoanTat.Value > DateTime.Now.AddMinutes(5))
                        return "Thời điểm hoàn tất không được ở tương lai.";
                    if (lh.KetQua.Length == 0) return "Hãy nhập kết quả của buổi làm việc.";
                }
                else
                {
                    lh.ThoiGianHoanTat = null;
                }

                ma = LichHenKhachHangDAL.Luu(lh, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return "Lỗi cơ sở dữ liệu: " + Ngan(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>Xóa lịch hẹn chưa thực hiện hoặc đã hủy. Lịch đã hoàn thành được giữ làm lịch sử chăm sóc.</summary>
        public string Xoa(int maKH, int maHoatDong)
        {
            try
            {
                string loi = khBus.KiemTraQuyen(maKH);
                if (loi != null) return loi;

                string tt = LichHenKhachHangDAL.LayTrangThai(maKH, maHoatDong);
                if (tt == null) return "Không tìm thấy lịch hẹn. Hãy làm mới danh sách.";
                if (tt == HoanThanh)
                    return "Lịch hẹn đã hoàn thành là lịch sử chăm sóc khách hàng nên được giữ lại. " +
                           "Bạn chỉ xóa được lịch chưa thực hiện hoặc đã hủy.";

                LichHenKhachHangDAL.Xoa(maKH, maHoatDong, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return "Lỗi cơ sở dữ liệu: " + Ngan(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static bool CoHoiThuocKhachHang(int maKH, int maCH)
        {
            foreach (DataRow r in LichHenKhachHangDAL.LayCoHoi(maKH).Rows)
            {
                if (Convert.ToInt32(r["MACH"]) == maCH) return true;
            }
            return false;
        }

        private static string QuaDai(string s, int toiDa, string ten)
        {
            return s.Length > toiDa ? ten + " tối đa " + toiDa + " ký tự." : null;
        }

        private static string Cat(string s)
        {
            return (s ?? string.Empty).Trim();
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
