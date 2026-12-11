using System;
using System.Data;
using System.Globalization;
using _02_VuNgocLinh.DAL;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>Kết quả một lần tra cứu: danh sách sản phẩm khớp điều kiện và các gói giá đang áp dụng.</summary>
    public class KetQuaTraCuuSanPham
    {
        public DataTable SanPham { get; set; }
        public DataTable GoiGia { get; set; }
    }

    /// <summary>
    /// Nghiệp vụ trang frmTraCuuSanPham: kiểm tra điều kiện tìm, gọi DAL, dựng cột hiển thị khoảng giá.
    /// Khách hàng chỉ xem thông tin công khai (tên, nhóm, loại, giá, gói giá). Quản lý và nhân viên kinh doanh xem thêm
    /// mã sản phẩm và hạn mức giảm giá tối đa của từng gói (thông tin nội bộ, không hiển thị cho khách hàng).
    /// </summary>
    public class TraCuuSanPhamBUS
    {
        private const int DoDaiTuKhoaToiDa = 100;

        /// <summary>true với Quản lý kinh doanh và Nhân viên kinh doanh.</summary>
        public bool CoThongTinNoiBo
        {
            get
            {
                string ky = Session.KyHieuVaiTro ?? string.Empty;
                return string.Equals(ky, "QLKD", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(ky, "NVKD", StringComparison.OrdinalIgnoreCase);
            }
        }

        public DataTable LayNhom()
        {
            return TraCuuSanPhamDAL.LayNhom();
        }

        /// <summary>Tìm sản phẩm. Ném ArgumentException (thông báo tiếng Việt) nếu điều kiện tìm không hợp lệ.</summary>
        public KetQuaTraCuuSanPham TimKiem(string tuKhoa, int? maNhom, string loai, decimal? giaTu, decimal? giaDen)
        {
            if (giaTu.HasValue && giaTu.Value < 0m) throw new ArgumentException("Giá từ không được âm.");
            if (giaDen.HasValue && giaDen.Value < 0m) throw new ArgumentException("Giá đến không được âm.");
            if (giaTu.HasValue && giaDen.HasValue && giaTu.Value > giaDen.Value)
                throw new ArgumentException("Giá từ phải nhỏ hơn hoặc bằng giá đến.");

            string kw = (tuKhoa ?? string.Empty).Trim();
            if (kw.Length > DoDaiTuKhoaToiDa)
                throw new ArgumentException("Từ khóa tối đa " + DoDaiTuKhoaToiDa + " ký tự.");
            string mauTim = kw.Length == 0 ? null : "%" + ThoatKyTu(kw) + "%";

            DataTable sp = TraCuuSanPhamDAL.TimSanPham(mauTim, CoThongTinNoiBo, maNhom, string.IsNullOrEmpty(loai) ? null : loai, giaTu, giaDen);

            CultureInfo vi = new CultureInfo("vi-VN");
            sp.Columns.Add("GIA", typeof(string));
            foreach (DataRow r in sp.Rows)
            {
                decimal thap = Convert.ToDecimal(r["GIA_THAP"]);
                decimal cao = Convert.ToDecimal(r["GIA_CAO"]);
                r["GIA"] = thap == cao
                    ? thap.ToString("N0", vi) + " đ"
                    : thap.ToString("N0", vi) + " – " + cao.ToString("N0", vi) + " đ";
            }

            return new KetQuaTraCuuSanPham { SanPham = sp, GoiGia = TraCuuSanPhamDAL.LayGoiGia() };
        }

        /// <summary>Thoát các ký tự đặc biệt của LIKE (% _ [ \) để từ khóa được hiểu đúng nghĩa chữ.</summary>
        private static string ThoatKyTu(string s)
        {
            return s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
        }
    }
}
