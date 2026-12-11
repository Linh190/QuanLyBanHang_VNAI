using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmTheoDoiHopDong (Khách hàng theo dõi hợp đồng của đơn vị mình). Chỉ ĐỌC.
    /// Mã đơn vị luôn lấy từ tài khoản đăng nhập (TrangChuKhachHangBUS.TimMaKhachHang),
    /// form không tự truyền mã đơn vị tuỳ ý.
    ///
    /// Hợp đồng hiển thị từ khi đã ký: DA_KY → DANG_THUC_HIEN → HET_HAN hoặc THANH_LY.
    /// Công nợ = giá trị − thanh toán đã xác nhận − điều chỉnh (cùng công thức view VW_CONGNO_HOPDONG).
    /// Cảnh báo thời hạn: hợp đồng DANG_THUC_HIEN còn không quá SO_NGAY_CANH_BAO_HOP_DONG ngày là "sắp hết hạn",
    /// đã quá ngày hết hạn là "quá hạn" (cùng điều kiện với trang chủ Khách hàng và Kế toán).
    /// </summary>
    public class HopDongKhachHangBUS
    {
        public const string DaKy = "DA_KY";
        public const string DangThucHien = "DANG_THUC_HIEN";
        public const string HetHan = "HET_HAN";
        public const string ThanhLy = "THANH_LY";

        public const string LoaiMoi = "MOI";
        public const string LoaiPhuLuc = "PHU_LUC";
        public const string LoaiGiaHan = "GIA_HAN";

        public const string ThanhToanDaXacNhan = "DA_XAC_NHAN";
        public const string ThanhToanChoXacNhan = "CHO_XAC_NHAN";

        /// <summary>Số ngày cảnh báo mặc định khi tham số hệ thống chưa có hoặc không hợp lệ.</summary>
        public const int SoNgayCanhBaoMacDinh = 30;

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        /// <summary>
        /// Số ngày cảnh báo hợp đồng sắp hết hạn đang áp dụng; được cập nhật mỗi lần gọi <see cref="LayDanhSach"/>.
        /// </summary>
        public int SoNgayCanhBao { get; private set; } = SoNgayCanhBaoMacDinh;

        /// <summary>Mã đơn vị khách hàng của tài khoản đang đăng nhập; null nếu tài khoản không gắn với đơn vị nào.</summary>
        public int? TimMaKhachHang()
        {
            return new TrangChuKhachHangBUS().TimMaKhachHang();
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Hợp đồng của đơn vị kèm hóa đơn, thanh toán và số liệu công nợ.
        /// Ném lỗi nếu không truy vấn được CSDL (form bắt và hiển thị thông báo).
        /// </summary>
        public List<HopDongKhachHangDTO> LayDanhSach(int maKh)
        {
            DataTable hd = HopDongKhachHangDAL.LayHopDong(maKh);
            DataTable hoaDon = HopDongKhachHangDAL.LayHoaDon(maKh);
            DataTable tt = HopDongKhachHangDAL.LayThanhToan(maKh);
            SoNgayCanhBao = HopDongKhachHangDAL.LaySoNgayCanhBao(SoNgayCanhBaoMacDinh);

            DateTime homNay = DateTime.Today;
            List<HopDongKhachHangDTO> ds = new List<HopDongKhachHangDTO>();
            Dictionary<int, HopDongKhachHangDTO> theoMa = new Dictionary<int, HopDongKhachHangDTO>();

            foreach (DataRow r in hd.Rows)
            {
                HopDongKhachHangDTO d = new HopDongKhachHangDTO();
                d.MaHD = Convert.ToInt32(r["MAHD"]);
                d.SoHopDong = Chuoi(r, "SOHOPDONG");
                d.TenHopDong = Chuoi(r, "TENHOPDONG");
                d.LoaiHopDong = Chuoi(r, "LOAIHOPDONG");
                d.SoHopDongGoc = Chuoi(r, "SOHOPDONG_GOC");
                d.GiaTri = So(r, "GIATRI");
                d.NgayKy = Ngay(r, "NGAYKY");
                d.NgayHieuLuc = Convert.ToDateTime(r["NGAYHIEULUC"]);
                d.NgayHetHan = Ngay(r, "NGAYHETHAN");
                d.NgayThanhLy = Ngay(r, "NGAYTHANHLY");
                d.DieuKhoanThanhToan = Chuoi(r, "DIEUKHOANTHANHTOAN");
                d.TrangThai = Chuoi(r, "TRANGTHAI");
                d.TenNhanVien = Chuoi(r, "TEN_NV");
                d.SdtNhanVien = Chuoi(r, "SDT_NV");
                d.EmailNhanVien = Chuoi(r, "EMAIL_NV");
                d.DaXuatHoaDon = So(r, "DA_XUAT");
                d.DaThanhToan = So(r, "DA_THU");
                d.ChoXacNhan = So(r, "CHO_XN");
                d.DieuChinh = So(r, "DIEU_CHINH");

                d.SoNgayConLai = d.NgayHetHan.HasValue
                    ? (int?)(d.NgayHetHan.Value.Date - homNay).Days
                    : null;
                d.ThoiHan = TinhMucThoiHan(d);

                ds.Add(d);
                theoMa[d.MaHD] = d;
            }

            foreach (DataRow r in hoaDon.Rows)
            {
                HopDongKhachHangDTO d;
                if (!theoMa.TryGetValue(Convert.ToInt32(r["MAHD"]), out d)) continue;

                HoaDonHopDongKhachHangDTO h = new HoaDonHopDongKhachHangDTO();
                h.SoHoaDon = Chuoi(r, "SOHOADON");
                h.KyHieu = Chuoi(r, "KYHIEU");
                h.NgayLap = Convert.ToDateTime(r["NGAYLAP"]);
                h.GiaTriTruocThue = So(r, "GIATRITRUOCTHUE");
                h.TienThue = So(r, "TIENTHUE");
                h.TongGiaTri = So(r, "TONGGIATRI");
                d.HoaDon.Add(h);
            }

            foreach (DataRow r in tt.Rows)
            {
                HopDongKhachHangDTO d;
                if (!theoMa.TryGetValue(Convert.ToInt32(r["MAHD"]), out d)) continue;

                ThanhToanHopDongKhachHangDTO t = new ThanhToanHopDongKhachHangDTO();
                t.NgayThanhToan = Convert.ToDateTime(r["NGAYTHANHTOAN"]);
                t.SoTien = So(r, "SOTIEN");
                t.PhuongThuc = Chuoi(r, "PHUONGTHUC");
                t.MaGiaoDich = Chuoi(r, "MAGIAODICH");
                t.NoiDung = Chuoi(r, "NOIDUNG");
                t.TrangThai = Chuoi(r, "TRANGTHAI");
                t.SoHoaDon = Chuoi(r, "SOHOADON");
                d.ThanhToan.Add(t);
            }
            return ds;
        }

        // ════════════════════════════════════════════════════════════
        //  THỜI HẠN & THANH TOÁN
        // ════════════════════════════════════════════════════════════
        private MucThoiHanHopDong TinhMucThoiHan(HopDongKhachHangDTO d)
        {
            if (d.TrangThai == HetHan || d.TrangThai == ThanhLy) return MucThoiHanHopDong.DaKetThuc;
            if (d.TrangThai != DangThucHien || !d.SoNgayConLai.HasValue) return MucThoiHanHopDong.ConHan;

            if (d.SoNgayConLai.Value < 0) return MucThoiHanHopDong.QuaHan;
            if (d.SoNgayConLai.Value <= SoNgayCanhBao) return MucThoiHanHopDong.SapHet;
            return MucThoiHanHopDong.ConHan;
        }

        /// <summary>Câu giải thích ngắn về thời hạn hiệu lực của hợp đồng, hiển thị dưới phần thông tin chung.</summary>
        public static string MoTaThoiHan(HopDongKhachHangDTO d)
        {
            if (d == null) return string.Empty;

            string han = d.NgayHetHan.HasValue ? d.NgayHetHan.Value.ToString("dd/MM/yyyy") : string.Empty;
            string lienHe = " Vui lòng liên hệ kế toán phụ trách để được hỗ trợ.";

            switch (d.TrangThai)
            {
                case ThanhLy:
                    return "Hợp đồng đã được thanh lý" +
                           (d.NgayThanhLy.HasValue ? " ngày " + d.NgayThanhLy.Value.ToString("dd/MM/yyyy") : string.Empty) + ".";

                case HetHan:
                    return "Hợp đồng đã hết hạn" + (han.Length > 0 ? " từ ngày " + han : string.Empty) + "." +
                           (d.ConCongNo ? " Hợp đồng còn khoản chưa thanh toán." + lienHe : string.Empty);

                case DaKy:
                    return d.NgayHieuLuc.Date > DateTime.Today
                        ? "Hợp đồng đã ký, sẽ có hiệu lực từ ngày " + d.NgayHieuLuc.ToString("dd/MM/yyyy") + "."
                        : "Hợp đồng đã ký, có hiệu lực từ ngày " + d.NgayHieuLuc.ToString("dd/MM/yyyy") + ".";

                case DangThucHien:
                    if (!d.SoNgayConLai.HasValue)
                        return "Hợp đồng đang thực hiện, không ghi ngày hết hạn.";

                    int n = d.SoNgayConLai.Value;
                    if (n < 0)
                        return "Hợp đồng đã quá hạn " + (-n) + " ngày (hết hạn ngày " + han + ")." +
                               " Nếu cần gia hạn hoặc thanh lý, vui lòng liên hệ kế toán phụ trách.";
                    if (n == 0)
                        return "Hợp đồng hết hạn hôm nay (" + han + ")." +
                               " Nếu cần gia hạn hoặc thanh lý, vui lòng liên hệ kế toán phụ trách.";
                    if (d.ThoiHan == MucThoiHanHopDong.SapHet)
                        return "Hợp đồng sắp hết hạn: còn " + n + " ngày (đến " + han + ")." +
                               " Nếu cần gia hạn hoặc thanh lý, vui lòng liên hệ kế toán phụ trách.";
                    return "Hợp đồng đang thực hiện, còn " + n + " ngày hiệu lực (đến " + han + ").";

                default:
                    return string.Empty;
            }
        }

        /// <summary>Câu giải thích ngắn về tình hình thanh toán của hợp đồng.</summary>
        public static string MoTaThanhToan(HopDongKhachHangDTO d)
        {
            if (d == null) return string.Empty;

            string s;
            if (d.GiaTri <= 0m) s = "Hợp đồng không có giá trị cần thanh toán.";
            else if (!d.ConCongNo) s = "Đã thanh toán đủ giá trị hợp đồng.";
            else s = "Còn phải thanh toán " + Tien(d.ConPhaiThanhToan) + ".";

            if (d.DieuChinh > 0m) s += " Đã trừ điều chỉnh công nợ " + Tien(d.DieuChinh) + ".";
            if (d.ChoXacNhan > 0m) s += " Có " + Tien(d.ChoXacNhan) + " đã ghi nhận, đang chờ công ty xác nhận.";
            return s;
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Tên tình trạng hiển thị của hợp đồng: hợp đồng đang thực hiện hiện thêm "Sắp hết hạn" hoặc "Quá hạn"
        /// theo mức cảnh báo thời hạn.
        /// </summary>
        public static string TenTinhTrang(HopDongKhachHangDTO d)
        {
            if (d == null) return string.Empty;

            switch (d.TrangThai)
            {
                case DaKy: return "Đã ký";
                case DangThucHien:
                    if (d.ThoiHan == MucThoiHanHopDong.QuaHan) return "Quá hạn";
                    if (d.ThoiHan == MucThoiHanHopDong.SapHet) return "Sắp hết hạn";
                    return "Đang thực hiện";
                case HetHan: return "Hết hạn";
                case ThanhLy: return "Đã thanh lý";
                default: return d.TrangThai ?? string.Empty;
            }
        }

        /// <summary>Loại hợp đồng: hợp đồng chính, phụ lục hoặc gia hạn (kèm số hợp đồng gốc).</summary>
        public static string TenLoai(HopDongKhachHangDTO d)
        {
            if (d == null) return string.Empty;

            if (d.LoaiHopDong == LoaiPhuLuc)
                return d.SoHopDongGoc.Length > 0 ? "Phụ lục của " + d.SoHopDongGoc : "Phụ lục";
            if (d.LoaiHopDong == LoaiGiaHan)
                return d.SoHopDongGoc.Length > 0 ? "Gia hạn của " + d.SoHopDongGoc : "Gia hạn";
            return "Hợp đồng chính";
        }

        public static string TenPhuongThuc(string phuongThuc)
        {
            switch (phuongThuc)
            {
                case "CHUYEN_KHOAN": return "Chuyển khoản";
                case "TIEN_MAT": return "Tiền mặt";
                case "KHAC": return "Khác";
                default: return phuongThuc ?? string.Empty;
            }
        }

        public static string TenTinhTrangThanhToan(string trangThai)
        {
            switch (trangThai)
            {
                case ThanhToanDaXacNhan: return "Đã xác nhận";
                case ThanhToanChoXacNhan: return "Chờ xác nhận";
                default: return trangThai ?? string.Empty;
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

        private static DateTime? Ngay(DataRow r, string cot)
        {
            object v = r[cot];
            return v == null || v == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(v);
        }
    }
}
