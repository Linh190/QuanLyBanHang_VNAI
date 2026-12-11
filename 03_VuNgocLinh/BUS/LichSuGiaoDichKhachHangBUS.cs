using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmLichSuGiaoDich (Khách hàng xem lịch sử giao dịch của đơn vị mình). Chỉ ĐỌC.
    /// Mã đơn vị luôn lấy từ tài khoản đăng nhập (TrangChuKhachHangBUS.TimMaKhachHang),
    /// form không tự truyền mã đơn vị tuỳ ý.
    ///
    /// Ba loại giao dịch: hóa đơn công ty đã xuất, khoản thanh toán của đơn vị (đã xác nhận hoặc chờ công ty
    /// xác nhận) và điều chỉnh giảm công nợ. Cùng phạm vi dữ liệu với frmTheoDoiHopDong.
    /// </summary>
    public class LichSuGiaoDichKhachHangBUS
    {
        public const string HoaDon = "HOA_DON";
        public const string ThanhToan = "THANH_TOAN";
        public const string DieuChinh = "DIEU_CHINH";

        public const string ThanhToanDaXacNhan = "DA_XAC_NHAN";
        public const string ThanhToanChoXacNhan = "CHO_XAC_NHAN";

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        /// <summary>Mã đơn vị khách hàng của tài khoản đang đăng nhập; null nếu tài khoản không gắn với đơn vị nào.</summary>
        public int? TimMaKhachHang()
        {
            return new TrangChuKhachHangBUS().TimMaKhachHang();
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Toàn bộ giao dịch của đơn vị, mới nhất trước.
        /// Ném lỗi nếu không truy vấn được CSDL (form bắt và hiển thị thông báo).
        /// </summary>
        public List<GiaoDichKhachHangDTO> LayDanhSach(int maKh)
        {
            DataTable dt = LichSuGiaoDichKhachHangDAL.LayGiaoDich(maKh);
            List<GiaoDichKhachHangDTO> ds = new List<GiaoDichKhachHangDTO>();

            foreach (DataRow r in dt.Rows)
            {
                GiaoDichKhachHangDTO g = new GiaoDichKhachHangDTO();
                g.Loai = Chuoi(r, "LOAI");
                g.Ngay = Convert.ToDateTime(r["NGAY"]);
                g.NgayGhiNhan = Convert.ToDateTime(r["NGAYTAO"]);
                g.MaHD = Convert.ToInt32(r["MAHD"]);
                g.SoHopDong = Chuoi(r, "SOHOPDONG");
                g.SoHoaDon = Chuoi(r, "SOHOADON");
                g.KyHieu = Chuoi(r, "KYHIEU");
                g.SoTien = So(r, "SOTIEN");
                g.TrangThai = Chuoi(r, "TRANGTHAI");
                g.PhuongThuc = Chuoi(r, "PHUONGTHUC");
                g.MaGiaoDich = Chuoi(r, "MAGIAODICH");
                g.NoiDung = Chuoi(r, "NOIDUNG");
                ds.Add(g);
            }
            return ds;
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        public static string TenLoai(string loai)
        {
            switch (loai)
            {
                case HoaDon: return "Hóa đơn";
                case ThanhToan: return "Thanh toán";
                case DieuChinh: return "Điều chỉnh công nợ";
                default: return loai ?? string.Empty;
            }
        }

        /// <summary>Tình trạng hiển thị: hóa đơn "Có hiệu lực", thanh toán "Đã xác nhận" / "Chờ xác nhận", điều chỉnh "Đã ghi nhận".</summary>
        public static string TenTinhTrang(GiaoDichKhachHangDTO g)
        {
            if (g == null) return string.Empty;

            switch (g.Loai)
            {
                case HoaDon: return "Có hiệu lực";
                case ThanhToan: return HopDongKhachHangBUS.TenTinhTrangThanhToan(g.TrangThai);
                case DieuChinh: return "Đã ghi nhận";
                default: return g.TrangThai ?? string.Empty;
            }
        }

        /// <summary>Số hóa đơn kèm ký hiệu (ví dụ C26TVN-00000012); rỗng nếu giao dịch không gắn hóa đơn.</summary>
        public static string SoChungTu(GiaoDichKhachHangDTO g)
        {
            if (g == null || string.IsNullOrWhiteSpace(g.SoHoaDon)) return string.Empty;
            return string.IsNullOrWhiteSpace(g.KyHieu) ? g.SoHoaDon : g.KyHieu + "-" + g.SoHoaDon;
        }

        /// <summary>Dòng nội dung ngắn hiển thị trong danh sách.</summary>
        public static string TieuDe(GiaoDichKhachHangDTO g)
        {
            if (g == null) return string.Empty;

            string chungTu = SoChungTu(g);
            switch (g.Loai)
            {
                case HoaDon:
                    return chungTu.Length > 0 ? "Hóa đơn " + chungTu : "Hóa đơn";

                case ThanhToan:
                    if (!string.IsNullOrWhiteSpace(g.NoiDung)) return g.NoiDung;
                    return chungTu.Length > 0
                        ? "Thanh toán theo hóa đơn " + chungTu
                        : "Thanh toán " + HopDongKhachHangBUS.TenPhuongThuc(g.PhuongThuc).ToLower(ViVN);

                case DieuChinh:
                    return "Công ty điều chỉnh giảm công nợ";

                default:
                    return string.Empty;
            }
        }

        /// <summary>Câu mô tả đầy đủ một giao dịch, hiển thị ở phần chi tiết bên dưới danh sách.</summary>
        public static string MoTaChiTiet(GiaoDichKhachHangDTO g)
        {
            if (g == null) return string.Empty;

            string ngay = g.Ngay.ToString("dd/MM/yyyy");
            string hopDong = g.SoHopDong.Length > 0 ? " thuộc hợp đồng " + g.SoHopDong : string.Empty;
            string chungTu = SoChungTu(g);

            switch (g.Loai)
            {
                case HoaDon:
                    return "Hóa đơn " + (chungTu.Length > 0 ? chungTu + " " : string.Empty) + "lập ngày " + ngay +
                           ", giá trị " + Tien(g.SoTien) + hopDong + ".";

                case ThanhToan:
                    string s = "Thanh toán " + Tien(g.SoTien) + " ngày " + ngay + " bằng " +
                               HopDongKhachHangBUS.TenPhuongThuc(g.PhuongThuc).ToLower(ViVN);
                    if (!string.IsNullOrWhiteSpace(g.MaGiaoDich)) s += ", mã giao dịch " + g.MaGiaoDich;
                    if (chungTu.Length > 0) s += ", cho hóa đơn " + chungTu;
                    s += hopDong + ".";
                    if (!string.IsNullOrWhiteSpace(g.NoiDung)) s += " Nội dung: " + g.NoiDung + ".";
                    if (g.TrangThai == ThanhToanChoXacNhan)
                        s += " Khoản này đã được ghi nhận, đang chờ công ty xác nhận.";
                    return s;

                case DieuChinh:
                    return "Công ty điều chỉnh giảm công nợ " + Tien(g.SoTien) + " ngày " + ngay + hopDong +
                           ". Số tiền này được trừ vào khoản còn phải thanh toán của hợp đồng.";

                default:
                    return string.Empty;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        private static string Tien(decimal v)
        {
            return v.ToString("N0", ViVN) + " đ";
        }

        private static string Chuoi(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v);
        }

        private static decimal So(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }
    }
}
