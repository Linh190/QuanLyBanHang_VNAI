using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ xem nhật ký hệ thống (QT 1.1.2.15, 1.1.2.16). Chỉ quản trị viên được xem;
    /// không có thao tác sửa hay xóa nhật ký.
    /// </summary>
    public class NhatKyBUS
    {
        public const int SoDongXuatToiDa = 50000;

        private static void YeuCauQuanTri()
        {
            if (!string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Chỉ quản trị viên hệ thống mới được xem nhật ký.");
        }

        public DataTable LayTrang(LocNhatKy loc, int trang, int soDong)
        {
            YeuCauQuanTri();
            return NhatKyDAL.LayTrang(loc, trang, soDong);
        }

        public int Dem(LocNhatKy loc)
        {
            YeuCauQuanTri();
            return NhatKyDAL.Dem(loc);
        }

        public DataTable LayChiTiet(long mank)
        {
            YeuCauQuanTri();
            return NhatKyDAL.LayChiTiet(mank);
        }

        public DataTable LayTaiKhoan() { YeuCauQuanTri(); return NhatKyDAL.LayTaiKhoan(); }
        public DataTable LayHanhDong() { YeuCauQuanTri(); return NhatKyDAL.LayHanhDong(); }
        public DataTable LayDoiTuong() { YeuCauQuanTri(); return NhatKyDAL.LayDoiTuong(); }

        /// <summary>Xuất các dòng khớp bộ lọc ra CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt). Trả về số dòng đã ghi.</summary>
        public int XuatCsv(LocNhatKy loc, string duongDan)
        {
            YeuCauQuanTri();
            DataTable dt = NhatKyDAL.LayDeXuat(loc, SoDongXuatToiDa);

            using (StreamWriter w = new StreamWriter(duongDan, false, new UTF8Encoding(true)))
            {
                w.WriteLine("Mã,Thời gian,Tài khoản,Hành động,Đối tượng,Mã bản ghi,Ghi chú,Dữ liệu cũ,Dữ liệu mới");
                foreach (DataRow r in dt.Rows)
                {
                    string[] o =
                    {
                        Convert.ToString(r["MANK"]),
                        Convert.ToDateTime(r["THOIGIAN"]).ToString("yyyy-MM-dd HH:mm:ss"),
                        r["TENDANGNHAP"] == DBNull.Value ? "(không xác định)" : Convert.ToString(r["TENDANGNHAP"]),
                        TenHanhDong(Convert.ToString(r["HANHDONG"])),
                        TenDoiTuong(r["DOITUONGTACDONG"] == DBNull.Value ? null : Convert.ToString(r["DOITUONGTACDONG"])),
                        r["MABANGHITACDONG"] == DBNull.Value ? string.Empty : Convert.ToString(r["MABANGHITACDONG"]),
                        r["GHICHU"] == DBNull.Value ? string.Empty : Convert.ToString(r["GHICHU"]),
                        AnTruongNhayCam(r["DULIEUCU"] == DBNull.Value ? null : Convert.ToString(r["DULIEUCU"])),
                        AnTruongNhayCam(r["DULIEUMOI"] == DBNull.Value ? null : Convert.ToString(r["DULIEUMOI"]))
                    };
                    w.WriteLine(string.Join(",", Array.ConvertAll(o, Csv)));
                }
            }
            return dt.Rows.Count;
        }

        private static string Csv(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            // Chống chèn công thức khi mở bằng Excel (=, +, -, @ ở đầu ô)
            if ("=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        // ════════════════════════════════════════════════════════════
        //  HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        private static readonly Dictionary<string, string> tenHanhDong = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "DANG_NHAP", "Đăng nhập" },
            { "DANG_XUAT", "Đăng xuất" },
            { "DANG_NHAP_THAT_BAI", "Đăng nhập thất bại" },
            { "KHOA_TAI_KHOAN", "Khóa tài khoản" },
            { "MO_KHOA_TAI_KHOAN", "Mở khóa tài khoản" },
            { "NANG_CAP_MAT_KHAU", "Nâng cấp mật khẩu" },
            { "DAT_LAI_MAT_KHAU", "Đặt lại mật khẩu" },
            { "DOI_MAT_KHAU", "Đổi mật khẩu" },
            { "THEM", "Thêm" },
            { "SUA", "Sửa" },
            { "XOA", "Xóa" },
            { "DUYET", "Duyệt" },
            { "TU_CHOI", "Từ chối" },
            { "CAP_QUYEN", "Cấp thêm quyền" },
            { "THU_HOI_QUYEN", "Thu hồi quyền" },
            { "XOA_QUYEN_RIENG", "Đưa quyền về mặc định" }
        };

        private static readonly Dictionary<string, string> tenDoiTuong = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "TAIKHOAN", "Tài khoản" },
            { "TAIKHOAN_QUYEN", "Quyền riêng của tài khoản" },
            { "VAITRO_QUYEN", "Quyền theo vai trò" },
            { "NHANVIEN", "Hồ sơ nhân viên" },
            { "KHACHHANG", "Khách hàng" },
            { "LEAD", "Lead" },
            { "COHOI", "Cơ hội" },
            { "BAOGIA", "Báo giá" },
            { "DONHANG", "Đơn hàng" },
            { "HOPDONG", "Hợp đồng" },
            { "HOADON", "Hóa đơn" },
            { "THANHTOAN", "Thanh toán" },
            { "THAMSO_HETHONG", "Tham số hệ thống" }
        };

        /// <summary>Tên tiếng Việt của mã hành động; mã lạ giữ nguyên để không giấu thông tin.</summary>
        public static string TenHanhDong(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return string.Empty;
            string ten;
            return tenHanhDong.TryGetValue(ma, out ten) ? ten : ma;
        }

        public static string TenDoiTuong(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return string.Empty;
            string ten;
            return tenDoiTuong.TryGetValue(ma, out ten) ? ten : ma;
        }

        public static bool LaCanhBao(string ma)
        {
            return Array.IndexOf(NhatKyDAL.HanhDongCanhBao, ma) >= 0;
        }

        private static readonly Regex truongNhayCam = new Regex(
            "(\"[^\"]*(?:MATKHAU|PASSWORD|MATKHAUMAHOA)[^\"]*\"\\s*:\\s*)(\"(?:[^\"\\\\]|\\\\.)*\"|[^,}\\s]+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Che giá trị của khóa có chứa MATKHAU / PASSWORD trong chuỗi JSON (phòng trường hợp mã băm
        /// mật khẩu vô tình bị ghi vào nhật ký). Hiển thị và xuất tệp đều đi qua hàm này.
        /// </summary>
        public static string AnTruongNhayCam(string noiDung)
        {
            if (string.IsNullOrEmpty(noiDung)) return noiDung ?? string.Empty;
            return truongNhayCam.Replace(noiDung, "$1\"***\"");
        }
    }
}
