using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyNhanVienKinhDoanh (chỉ Quản lý kinh doanh):
    /// xem nhân viên kinh doanh, phân công khách hàng / cơ hội, giao chỉ tiêu và xem tiến độ.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyNhanVienKinhDoanhBUS
    {
        private const string ChiQuanLy = "Chỉ Quản lý kinh doanh được thực hiện thao tác này.";

        public bool LaQuanLyKinhDoanh
        {
            get { return string.Equals(Session.KyHieuVaiTro, "QLKD", StringComparison.OrdinalIgnoreCase); }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC (ném ngoại lệ nếu không đủ quyền; form hiển thị lỗi tải dữ liệu)
        // ════════════════════════════════════════════════════════════
        public DataTable LayDanhSach()
        {
            YeuCauQuanLy();
            return QuanLyNhanVienKinhDoanhDAL.LayDanhSach();
        }

        public DataTable LayChiTieu(int maNV)
        {
            YeuCauQuanLy();
            return QuanLyNhanVienKinhDoanhDAL.LayChiTieu(maNV);
        }

        public DataTable LayKhachHangDeChon()
        {
            YeuCauQuanLy();
            return QuanLyNhanVienKinhDoanhDAL.LayKhachHangDeChon();
        }

        public DataTable LayCoHoiDeChon()
        {
            YeuCauQuanLy();
            return QuanLyNhanVienKinhDoanhDAL.LayCoHoiDeChon();
        }

        // ════════════════════════════════════════════════════════════
        //  PHÂN CÔNG
        // ════════════════════════════════════════════════════════════
        public string PhanCongKhachHang(int maNV, IList<int> dsMaKH, bool kemCoHoi, out KetQuaPhanCong ketQua)
        {
            ketQua = null;
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                if (maNV <= 0) return "Chưa xác định nhân viên nhận phân công.";
                if (dsMaKH == null || dsMaKH.Count == 0) return "Hãy chọn ít nhất một khách hàng.";

                ketQua = QuanLyNhanVienKinhDoanhDAL.PhanCongKhachHang(maNV, dsMaKH, kemCoHoi, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string PhanCongCoHoi(int maNV, IList<int> dsMaCH, out KetQuaPhanCong ketQua)
        {
            ketQua = null;
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                if (maNV <= 0) return "Chưa xác định nhân viên nhận phân công.";
                if (dsMaCH == null || dsMaCH.Count == 0) return "Hãy chọn ít nhất một cơ hội.";

                ketQua = QuanLyNhanVienKinhDoanhDAL.PhanCongCoHoi(maNV, dsMaCH, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  CHỈ TIÊU
        // ════════════════════════════════════════════════════════════
        public string LuuChiTieu(ChiTieuInput ct)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                if (ct.MaNV <= 0) return "Chưa xác định nhân viên được giao chỉ tiêu.";

                ct.TuNgay = ct.TuNgay.Date;
                ct.DenNgay = ct.DenNgay.Date;
                ct.GhiChu = (ct.GhiChu ?? string.Empty).Trim();

                if (ct.DenNgay < ct.TuNgay) return "Ngày kết thúc phải từ ngày bắt đầu trở đi.";
                if ((ct.DenNgay - ct.TuNgay).TotalDays > 1100) return "Một kỳ chỉ tiêu tối đa khoảng 3 năm.";
                if (ct.ChiTieuDoanhThu <= 0) return "Chỉ tiêu doanh thu phải lớn hơn 0.";
                if (ct.ChiTieuDoanhThu > 9999999999999m) return "Chỉ tiêu doanh thu quá lớn.";
                if (ct.GhiChu.Length > 500) return "Ghi chú tối đa 500 ký tự.";

                int maQuanLy;
                if (!int.TryParse(Session.MaNhanVien, out maQuanLy))
                    return "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

                QuanLyNhanVienKinhDoanhDAL.LuuChiTieu(ct, maQuanLy, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string XoaChiTieu(int maChiTieu)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                QuanLyNhanVienKinhDoanhDAL.XoaChiTieu(maChiTieu, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private void YeuCauQuanLy()
        {
            if (!LaQuanLyKinhDoanh) throw new InvalidOperationException(ChiQuanLy);
        }

        /// <summary>MATK của người đang đăng nhập (để ghi nhật ký).</summary>
        private static int? LayNguoiThucHien()
        {
            int id;
            if (int.TryParse(Session.MaTaiKhoan, out id)) return id;
            return QuanLyNhanVienKinhDoanhDAL.LayMaTaiKhoan(Session.UserName);
        }

        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
                return "Dữ liệu bị trùng (có thể kỳ chỉ tiêu này đã được giao). Hãy làm mới danh sách.";
            if (ex.Number == 547) return "Dữ liệu tham chiếu không hợp lệ.";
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
