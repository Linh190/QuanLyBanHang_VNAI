using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyHoSoNhanVien. Các thao tác ghi trả về chuỗi lỗi (null = thành công)
    /// để form hiển thị trực tiếp, không cần bắt ngoại lệ.
    /// </summary>
    public class QuanLyHoSoNhanVienBUS
    {
        public const string DangLam = "DANG_LAM";
        public const string Ngung = "NGUNG_HOAT_DONG";

        public const string KhongThayDoi = "Bạn chưa thay đổi thông tin nào.";

        private const string KhongTimThay = "Không tìm thấy nhân viên (có thể đã bị thay đổi). Hãy làm mới danh sách.";

        public DataTable LayDanhSach() { return QuanLyHoSoNhanVienDAL.LayDanhSach(); }

        /// <summary>Một nhân viên theo MANV; null nếu không có.</summary>
        public DataRow LayMot(int manv)
        {
            DataTable dt = QuanLyHoSoNhanVienDAL.LayMot(manv);
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        public List<string> LayPhongBan()
        {
            List<string> ds = new List<string>();
            foreach (DataRow r in QuanLyHoSoNhanVienDAL.LayPhongBan().Rows)
                ds.Add(Convert.ToString(r["PHONGBAN"]));
            return ds;
        }

        public string GoiYMa() { return QuanLyHoSoNhanVienDAL.GoiYMaNoiBo(); }

        // ============================================================
        //  TỰ CẬP NHẬT THÔNG TIN CÁ NHÂN (frmThaydoithongtin, 1.1.4)
        //  Dành cho nhân sự công ty (ADMIN, QLKD, NVKD, KETOAN), không dành cho khách hàng.
        //  Nhân viên chỉ được sửa hồ sơ của CHÍNH MÌNH và chỉ các trường liên hệ / cá nhân.
        // ============================================================

        /// <summary>
        /// Kiểm tra phiên đăng nhập có được tự sửa hồ sơ <paramref name="manv"/> hay không.
        /// Trả về null nếu được, ngược lại là lý do từ chối.
        /// </summary>
        public string KiemTraQuyenTuSua(int manv)
        {
            string ky = (Session.KyHieuVaiTro ?? string.Empty).Trim().ToUpperInvariant();
            if (ky.Length == 0 || ky == "KHACHHANG")
                return "Chức năng này chỉ dành cho nhân sự công ty. Khách hàng vui lòng dùng mục thay đổi thông tin của khách hàng.";

            int dangNhap;
            if (!int.TryParse(Session.MaNhanVien, out dangNhap) || dangNhap != manv)
                return "Bạn chỉ được thay đổi thông tin cá nhân của chính mình.";

            return null;
        }

        /// <summary>Hồ sơ cá nhân (kèm tên đăng nhập, vai trò); null nếu không được phép hoặc không có.</summary>
        public DataRow LayHoSoCaNhan(int manv)
        {
            if (KiemTraQuyenTuSua(manv) != null) return null;
            DataTable dt = QuanLyHoSoNhanVienDAL.LayHoSoCaNhan(manv);
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        /// <summary>
        /// Nhân viên tự cập nhật ngày sinh, giới tính, địa chỉ, số điện thoại, email công việc.
        /// Trả về chuỗi lỗi (null = thành công); trả về <see cref="KhongThayDoi"/> nếu không có gì khác hồ sơ hiện tại.
        /// </summary>
        public string TuCapNhatThongTin(int manv, DateTime? ngaySinh, string gioiTinh, string diaChi, string sdt, string email)
        {
            string loiQuyen = KiemTraQuyenTuSua(manv);
            if (loiQuyen != null) return loiQuyen;

            try
            {
                DataTable tt = QuanLyHoSoNhanVienDAL.LayMot(manv);
                if (tt.Rows.Count == 0) return KhongTimThay;
                DataRow r = tt.Rows[0];

                if (Convert.ToString(r["TRANGTHAILAMVIEC"]) != DangLam)
                    return "Hồ sơ nhân viên đã ngừng hoạt động nên không thể cập nhật.";

                // Các trường nhân viên không được sửa giữ nguyên theo hồ sơ hiện tại (dùng cho kiểm tra ràng buộc)
                HoSoNhanVienDTO d = new HoSoNhanVienDTO
                {
                    MaNoiBo = Convert.ToString(r["MANVNOIBO"]),
                    HoTen = Convert.ToString(r["HOTEN"]),
                    NgaySinh = ngaySinh,
                    GioiTinh = gioiTinh,
                    DiaChi = diaChi,
                    Sdt = sdt,
                    Email = email,
                    NgayVaoLam = r["NGAYVAOLAM"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["NGAYVAOLAM"]),
                    ChucVu = DocChuoi(r, "CHUCVU"),
                    PhongBan = DocChuoi(r, "PHONGBAN"),
                    TrangThai = DangLam
                };

                ChuanHoa(d);
                string loi = KiemTra(d);
                if (loi != null) return loi;

                DateTime? nsCu = r["NGAYSINH"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["NGAYSINH"]).Date;
                if (nsCu == d.NgaySinh
                    && string.Equals(DocChuoi(r, "GIOITINH"), d.GioiTinh, StringComparison.Ordinal)
                    && string.Equals(DocChuoi(r, "DIACHI"), d.DiaChi, StringComparison.Ordinal)
                    && string.Equals(DocChuoi(r, "SDT"), d.Sdt, StringComparison.Ordinal)
                    && string.Equals(DocChuoi(r, "EMAILCONGVIEC"), d.Email, StringComparison.Ordinal))
                    return KhongThayDoi;

                QuanLyHoSoNhanVienDAL.CapNhatThongTinCaNhan(manv, d, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>Giá trị chuỗi của một cột đã chuẩn hoá khoảng trắng; null nếu rỗng.</summary>
        private static string DocChuoi(DataRow r, string cot)
        {
            return r[cot] == DBNull.Value ? null : Hoac(Convert.ToString(r[cot]));
        }

        // ════════════════════════════════════════════════════════════
        //  THÊM / SỬA
        // ════════════════════════════════════════════════════════════
        public string Them(HoSoNhanVienDTO d, out int maMoi)
        {
            maMoi = 0;
            ChuanHoa(d);
            string loi = KiemTra(d);
            if (loi != null) return loi;

            try
            {
                maMoi = QuanLyHoSoNhanVienDAL.Them(d, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        public string CapNhat(int manv, HoSoNhanVienDTO d)
        {
            ChuanHoa(d);
            string loi = KiemTra(d);
            if (loi != null) return loi;

            if (d.TrangThai != DangLam && d.TrangThai != Ngung)
                return "Trạng thái làm việc không hợp lệ.";

            try
            {
                DataTable tt = QuanLyHoSoNhanVienDAL.LayMot(manv);
                if (tt.Rows.Count == 0) return KhongTimThay;

                string cu = Convert.ToString(tt.Rows[0]["TRANGTHAILAMVIEC"]);
                if (d.TrangThai == Ngung && cu != Ngung)
                {
                    DataTable tk = QuanLyHoSoNhanVienDAL.LayTaiKhoanHoatDong(manv);
                    if (tk.Rows.Count > 0)
                        return "Nhân viên còn tài khoản đang hoạt động (" + Convert.ToString(tk.Rows[0]["TENDANGNHAP"]) + ").\n" +
                               "Hãy khóa hoặc ngừng sử dụng tài khoản trong \"Quản lý tài khoản\" trước khi chuyển nhân viên sang ngừng hoạt động.";
                }

                QuanLyHoSoNhanVienDAL.CapNhat(manv, d, LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return DichLoiSql(ex); }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  KIỂM TRA DỮ LIỆU
        // ════════════════════════════════════════════════════════════
        /// <summary>Cắt khoảng trắng thừa; chuỗi rỗng ở trường không bắt buộc thành null.</summary>
        private static void ChuanHoa(HoSoNhanVienDTO d)
        {
            d.MaNoiBo = (d.MaNoiBo ?? string.Empty).Trim().ToUpperInvariant();
            d.HoTen = Regex.Replace((d.HoTen ?? string.Empty).Trim(), @"\s+", " ");
            d.GioiTinh = Hoac(d.GioiTinh);
            d.DiaChi = Hoac(d.DiaChi);
            d.Sdt = Hoac(d.Sdt);
            d.Email = Hoac(d.Email);
            d.ChucVu = Hoac(d.ChucVu);
            d.PhongBan = Hoac(d.PhongBan);
            if (d.NgaySinh.HasValue) d.NgaySinh = d.NgaySinh.Value.Date;
            if (d.NgayVaoLam.HasValue) d.NgayVaoLam = d.NgayVaoLam.Value.Date;
        }

        private static string Hoac(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            return Regex.Replace(s.Trim(), @"\s+", " ");
        }

        private static string KiemTra(HoSoNhanVienDTO d)
        {
            if (!Regex.IsMatch(d.MaNoiBo, @"^[A-Za-z0-9_.\-]{2,20}$"))
                return "Mã nhân viên gồm 2–20 ký tự: chữ không dấu, số, dấu chấm, gạch ngang hoặc gạch dưới.";

            if (d.HoTen.Length == 0) return "Hãy nhập họ và tên.";
            if (d.HoTen.Length > 100) return "Họ và tên tối đa 100 ký tự.";

            if (d.NgaySinh.HasValue)
            {
                if (d.NgaySinh.Value > DateTime.Today) return "Ngày sinh không được ở tương lai.";
                if (d.NgaySinh.Value.AddYears(15) > DateTime.Today) return "Nhân viên phải đủ 15 tuổi.";
            }

            if (d.NgayVaoLam.HasValue && d.NgaySinh.HasValue && d.NgayVaoLam.Value <= d.NgaySinh.Value)
                return "Ngày vào làm phải sau ngày sinh.";

            if (d.GioiTinh != null && d.GioiTinh != "Nam" && d.GioiTinh != "Nữ" && d.GioiTinh != "Khác")
                return "Giới tính không hợp lệ.";

            if (d.Sdt != null && !Regex.IsMatch(d.Sdt, @"^\+?[0-9][0-9 .\-]{7,18}$"))
                return "Số điện thoại không hợp lệ (8–19 chữ số, có thể có dấu cách, chấm, gạch ngang).";

            if (d.Email != null && (d.Email.Length > 100 || !Regex.IsMatch(d.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
                return "Email không hợp lệ.";

            if (d.DiaChi != null && d.DiaChi.Length > 255) return "Địa chỉ tối đa 255 ký tự.";
            if (d.ChucVu != null && d.ChucVu.Length > 50) return "Chức vụ tối đa 50 ký tự.";
            if (d.PhongBan != null && d.PhongBan.Length > 100) return "Phòng ban tối đa 100 ký tự.";

            return null;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        /// <summary>MATK của người đang đăng nhập (để ghi nhật ký); null nếu không xác định.</summary>
        private static int? LayNguoiThucHien()
        {
            int id;
            return int.TryParse(Session.MaTaiKhoan, out id) ? (int?)id : null;
        }

        private static string DichLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if ((ex.Message ?? string.Empty).Contains("UQ_NHANVIEN_MANVNOIBO"))
                    return "Mã nhân viên đã tồn tại. Hãy nhập mã khác.";
                return "Dữ liệu bị trùng với một nhân viên khác.";
            }
            if (ex.Number == 547) return "Dữ liệu không hợp lệ (vi phạm ràng buộc của cơ sở dữ liệu).";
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
