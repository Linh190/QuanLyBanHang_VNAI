using System;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyCoHoi (chỉ Quản lý kinh doanh): tạo, cập nhật, xem, đóng / mở lại,
    /// xóa và lọc cơ hội kinh doanh. Nhân viên kinh doanh dùng trang riêng frmCoHoiKinhDoanh.
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class QuanLyCoHoiBUS
    {
        public const string DangMo = "DANG_MO";
        public const string ThanhCong = "THANH_CONG";
        public const string ThatBai = "THAT_BAI";
        public const string DaDong = "DA_DONG";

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
            return QuanLyCoHoiDAL.LayDanhSach();
        }

        public DataTable LayKhachHang()
        {
            YeuCauQuanLy();
            return QuanLyCoHoiDAL.LayKhachHang();
        }

        public DataTable LayNhanVienPhuTrach()
        {
            YeuCauQuanLy();
            return QuanLyKhachHangDAL.LayNhanVienPhuTrach();
        }

        public DataTable LaySanPham(int maCH)
        {
            YeuCauQuanLy();
            return QuanLyCoHoiDAL.LaySanPham(maCH);
        }

        public DataTable LaySanPhamDaChon(int maCH)
        {
            YeuCauQuanLy();
            return QuanLyCoHoiDAL.LaySanPhamDaChon(maCH);
        }

        // ════════════════════════════════════════════════════════════
        //  TẠO / SỬA
        // ════════════════════════════════════════════════════════════
        public string ThemCoHoi(CoHoiInput ch, out int maMoi)
        {
            maMoi = 0;
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;

                string loi = KiemTra(ch, true);
                if (loi != null) return loi;

                int maQuanLy;
                if (!int.TryParse(Session.MaNhanVien, out maQuanLy))
                    return "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

                maMoi = QuanLyCoHoiDAL.ThemCoHoi(ch, maQuanLy, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string SuaCoHoi(CoHoiInput ch)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;

                string loi = KiemTra(ch, false);
                if (loi != null) return loi;

                QuanLyCoHoiDAL.SuaCoHoi(ch, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  ĐÓNG / MỞ LẠI / XÓA
        // ════════════════════════════════════════════════════════════
        /// <summary>trangThaiMoi: THANH_CONG | THAT_BAI | DA_DONG. THAT_BAI bắt buộc có lý do.</summary>
        public string DongCoHoi(int maCH, string trangThaiMoi, string lyDo)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                if (trangThaiMoi != ThanhCong && trangThaiMoi != ThatBai && trangThaiMoi != DaDong)
                    return "Hãy chọn kết quả đóng cơ hội.";

                lyDo = (lyDo ?? string.Empty).Trim();
                if (trangThaiMoi == ThatBai && lyDo.Length == 0) return "Hãy nhập lý do thất bại.";
                if (lyDo.Length > 480) return "Lý do / ghi chú tối đa 480 ký tự.";

                QuanLyCoHoiDAL.DongCoHoi(maCH, trangThaiMoi, lyDo, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string MoLaiCoHoi(int maCH)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                QuanLyCoHoiDAL.MoLaiCoHoi(maCH, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string XoaCoHoi(int maCH)
        {
            try
            {
                if (!LaQuanLyKinhDoanh) return ChiQuanLy;
                QuanLyCoHoiDAL.XoaCoHoi(maCH, LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        private static string KiemTra(CoHoiInput ch, bool laThem)
        {
            ch.TenCoHoi = Cat(ch.TenCoHoi);
            ch.NhuCau = Cat(ch.NhuCau);
            ch.GiaiDoan = Cat(ch.GiaiDoan);
            ch.NguonCoHoi = Cat(ch.NguonCoHoi);
            ch.GhiChu = Cat(ch.GhiChu);

            if (ch.TenCoHoi.Length == 0) return "Hãy nhập tên cơ hội.";
            if (ch.TenCoHoi.Length > 200) return "Tên cơ hội tối đa 200 ký tự.";
            if (laThem && ch.MaKH <= 0) return "Hãy chọn khách hàng.";
            if (laThem && ch.MaNVPhuTrach <= 0) return "Hãy chọn nhân viên phụ trách.";
            if (!laThem && ch.MaCH <= 0) return "Chưa xác định cơ hội cần sửa.";

            if (ch.GiaTriDuKien <= 0) return "Giá trị dự kiến phải lớn hơn 0.";
            if (ch.GiaTriDuKien > 9999999999999m) return "Giá trị dự kiến quá lớn.";
            if (ch.TyLeThanhCong < 0 || ch.TyLeThanhCong > 100) return "Tỷ lệ thành công phải từ 0 đến 100%.";

            if (ch.GiaiDoan.Length > 50) return "Giai đoạn tối đa 50 ký tự.";
            if (ch.NguonCoHoi.Length > 100) return "Nguồn cơ hội tối đa 100 ký tự.";
            if (ch.NhuCau.Length > 1000) return "Nhu cầu tối đa 1000 ký tự.";
            if (ch.GhiChu.Length > 500) return "Ghi chú tối đa 500 ký tự.";

            // Tạo mới: hạn chốt không được ở quá khứ. Sửa: giữ nguyên hạn cũ (có thể đã quá hạn) vẫn được.
            if (laThem && ch.NgayDuKienChot.HasValue && ch.NgayDuKienChot.Value.Date < DateTime.Today)
                return "Ngày dự kiến chốt không được ở trong quá khứ.";

            return null;
        }

        private static string Cat(string s)
        {
            return (s ?? string.Empty).Trim();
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
            return QuanLyCoHoiDAL.LayMaTaiKhoan(Session.UserName);
        }

        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 547)
                return "Không thực hiện được vì dữ liệu còn liên quan (báo giá, hoạt động...) hoặc tham chiếu không hợp lệ.";
            if (ex.Number == 2627 || ex.Number == 2601)
                return "Dữ liệu bị trùng. Hãy làm mới danh sách rồi thử lại.";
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
