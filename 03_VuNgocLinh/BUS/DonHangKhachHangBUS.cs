using System;
using System.Collections.Generic;
using System.Data;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>Trạng thái của một bước trên thanh tiến độ đơn hàng.</summary>
    public enum BuocTienDo
    {
        /// <summary>Chưa tới bước này.</summary>
        Cho,
        /// <summary>Đang ở bước này.</summary>
        DangLam,
        /// <summary>Đã xong.</summary>
        Xong,
        /// <summary>Có vướng mắc cần xử lý (vd. nhà trường chưa chấp nhận nghiệm thu).</summary>
        VuongMac
    }

    /// <summary>
    /// Nghiệp vụ trang frmTheoDoiDonHang (UC100 - Theo dõi đơn hàng). Chỉ ĐỌC.
    /// Khách hàng chỉ xem đơn hàng của CHÍNH đơn vị mình: mã đơn vị luôn lấy từ tài khoản đăng nhập
    /// (TrangChuKhachHangBUS.TimMaKhachHang), form không tự truyền mã đơn vị tuỳ ý.
    ///
    /// Luồng đơn hàng: MOI → DA_XAC_NHAN → DANG_TRIEN_KHAI → HOAN_THANH; HUY khi đơn bị hủy.
    /// Thanh tiến độ gồm 5 bước: Đặt hàng, Xác nhận, Triển khai, Nghiệm thu, Hoàn thành.
    /// </summary>
    public class DonHangKhachHangBUS
    {
        public const string Moi = QuanLyDonHangDAL.Moi;
        public const string DaXacNhan = QuanLyDonHangDAL.DaXacNhan;
        public const string DangTrienKhai = QuanLyDonHangDAL.DangTrienKhai;
        public const string HoanThanh = QuanLyDonHangDAL.HoanThanh;
        public const string Huy = QuanLyDonHangDAL.Huy;

        public const string NghiemThuDat = "DAT";
        public const string NghiemThuChuaChapNhan = "CHUA_CHAP_NHAN";

        /// <summary>Tên 5 bước của thanh tiến độ, theo đúng thứ tự trong <see cref="TinhTienDo"/>.</summary>
        public static readonly string[] TenCacBuoc = { "Đặt hàng", "Xác nhận", "Triển khai", "Nghiệm thu", "Hoàn thành" };

        /// <summary>Mã đơn vị khách hàng của tài khoản đang đăng nhập; null nếu tài khoản không gắn với đơn vị nào.</summary>
        public int? TimMaKhachHang()
        {
            return new TrangChuKhachHangBUS().TimMaKhachHang();
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Đơn hàng của đơn vị kèm các dòng sản phẩm và các lần nghiệm thu.
        /// Ném lỗi nếu không truy vấn được CSDL (form bắt và hiển thị thông báo).
        /// </summary>
        public List<DonHangKhachHangDTO> LayDanhSach(int maKh)
        {
            DataTable dh = DonHangKhachHangDAL.LayDonHang(maKh);
            DataTable ct = DonHangKhachHangDAL.LayChiTiet(maKh);
            DataTable nt = DonHangKhachHangDAL.LayNghiemThu(maKh);

            List<DonHangKhachHangDTO> ds = new List<DonHangKhachHangDTO>();
            Dictionary<int, DonHangKhachHangDTO> theoMa = new Dictionary<int, DonHangKhachHangDTO>();

            foreach (DataRow r in dh.Rows)
            {
                DonHangKhachHangDTO d = new DonHangKhachHangDTO();
                d.MaDH = Convert.ToInt32(r["MADH"]);
                d.SoDH = Chuoi(r, "SODH");
                d.NgayDatHang = Convert.ToDateTime(r["NGAYDATHANG"]);
                d.TongTien = So(r, "TONGTIEN");
                d.TrangThai = Chuoi(r, "TRANGTHAI");
                d.SoBG = Chuoi(r, "SOBG");
                d.TenCoHoi = Chuoi(r, "TENCOHOI");
                d.SoHopDong = Chuoi(r, "SOHOPDONG");
                d.TrangThaiHopDong = Chuoi(r, "TT_HOPDONG");
                d.TenNhanVien = Chuoi(r, "TEN_NV");
                d.SdtNhanVien = Chuoi(r, "SDT_NV");
                d.EmailNhanVien = Chuoi(r, "EMAIL_NV");

                ds.Add(d);
                theoMa[d.MaDH] = d;
            }

            foreach (DataRow r in ct.Rows)
            {
                DonHangKhachHangDTO d;
                if (!theoMa.TryGetValue(Convert.ToInt32(r["MADH"]), out d)) continue;

                ChiTietDonHangKhachHangDTO c = new ChiTietDonHangKhachHangDTO();
                c.TenSP = Chuoi(r, "TENSP");
                c.DonViTinh = Chuoi(r, "DONVITINH");
                c.TenGoi = Chuoi(r, "TENGOI");
                c.MoTa = Chuoi(r, "MOTATAITHOIDIEM");
                c.SoLuong = So(r, "SOLUONG");
                c.DonGia = So(r, "DONGIA");
                c.TyLeGiam = So(r, "TYLEGIAM");
                c.ThueSuat = So(r, "THUESUAT");
                c.ThanhTien = So(r, "THANHTIEN");
                d.ChiTiet.Add(c);
            }

            foreach (DataRow r in nt.Rows)
            {
                DonHangKhachHangDTO d;
                if (!theoMa.TryGetValue(Convert.ToInt32(r["MADH"]), out d)) continue;

                NghiemThuKhachHangDTO n = new NghiemThuKhachHangDTO();
                n.NgayBanGiao = Ngay(r, "NGAYBANGIAO");
                n.NgayNghiemThu = Ngay(r, "NGAYNGHIEMTHU");
                n.NoiDung = Chuoi(r, "NOIDUNG");
                n.KetQua = Chuoi(r, "KETQUA");
                n.LyDoChuaChapNhan = Chuoi(r, "LYDOCHUACHAPNHAN");
                d.NghiemThu.Add(n);
            }
            return ds;
        }

        // ════════════════════════════════════════════════════════════
        //  TIẾN ĐỘ
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Trạng thái 5 bước (xem <see cref="TenCacBuoc"/>) của đơn hàng; null nếu đơn đã hủy (không có tiến độ).
        /// Đơn đang triển khai: chưa có biên bản thì đang ở bước Triển khai; có biên bản "Đạt" thì Nghiệm thu xong và
        /// chỉ còn chờ công ty hoàn tất; biên bản gần nhất "Chưa chấp nhận" thì bước Nghiệm thu đang vướng mắc.
        /// </summary>
        public static BuocTienDo[] TinhTienDo(DonHangKhachHangDTO d)
        {
            if (d == null) return null;

            switch (d.TrangThai)
            {
                case Moi:
                    return new[] { BuocTienDo.Xong, BuocTienDo.DangLam, BuocTienDo.Cho, BuocTienDo.Cho, BuocTienDo.Cho };

                case DaXacNhan:
                    return new[] { BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.DangLam, BuocTienDo.Cho, BuocTienDo.Cho };

                case DangTrienKhai:
                    string kq = d.KetQuaNghiemThuGanNhat;
                    if (kq == null)
                        return new[] { BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.DangLam, BuocTienDo.Cho, BuocTienDo.Cho };
                    if (kq == NghiemThuDat)
                        return new[] { BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.DangLam };
                    return new[] { BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.VuongMac, BuocTienDo.Cho };

                case HoanThanh:
                    return new[] { BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.Xong, BuocTienDo.Xong };

                default:    // HUY hoặc trạng thái lạ
                    return null;
            }
        }

        /// <summary>Câu giải thích ngắn về tình trạng hiện tại của đơn hàng, hiển thị dưới thanh tiến độ.</summary>
        public static string MoTaTienDo(DonHangKhachHangDTO d)
        {
            if (d == null) return string.Empty;

            switch (d.TrangThai)
            {
                case Moi:
                    return "Công ty đã tiếp nhận đơn hàng. Nhân viên phụ trách sẽ xác nhận lại với nhà trường trong thời gian sớm nhất.";

                case DaXacNhan:
                    return "Đơn hàng đã được xác nhận. Công ty sẽ bắt đầu triển khai và liên hệ nhà trường để thống nhất kế hoạch.";

                case DangTrienKhai:
                    string kq = d.KetQuaNghiemThuGanNhat;
                    if (kq == null)
                        return "Đơn hàng đang được triển khai. Sau khi bàn giao, hai bên sẽ lập biên bản nghiệm thu.";
                    if (kq == NghiemThuDat)
                        return "Nhà trường đã nghiệm thu" + NgayNghiemThuGanNhat(d) + ". Công ty đang hoàn tất đơn hàng.";
                    return "Lần nghiệm thu gần nhất chưa được nhà trường chấp nhận. Công ty sẽ điều chỉnh theo đề nghị và bàn giao lại.";

                case HoanThanh:
                    return "Đơn hàng đã hoàn thành" + NgayNghiemThuGanNhat(d) + ". Cảm ơn nhà trường đã sử dụng dịch vụ.";

                case Huy:
                    return "Đơn hàng đã được hủy. Vui lòng liên hệ nhân viên phụ trách nếu cần thêm thông tin.";

                default:
                    return string.Empty;
            }
        }

        private static string NgayNghiemThuGanNhat(DonHangKhachHangDTO d)
        {
            for (int i = d.NghiemThu.Count - 1; i >= 0; i--)
            {
                NghiemThuKhachHangDTO n = d.NghiemThu[i];
                if (n.KetQua == NghiemThuDat && n.NgayNghiemThu.HasValue)
                    return " ngày " + n.NgayNghiemThu.Value.ToString("dd/MM/yyyy");
            }
            return string.Empty;
        }

        // ════════════════════════════════════════════════════════════
        //  TÊN HIỂN THỊ
        // ════════════════════════════════════════════════════════════
        /// <summary>Tên hiển thị của tình trạng đơn hàng.</summary>
        public static string TenTrangThai(string trangThai)
        {
            switch (trangThai)
            {
                case Moi: return "Mới tiếp nhận";
                case DaXacNhan: return "Đã xác nhận";
                case DangTrienKhai: return "Đang triển khai";
                case HoanThanh: return "Hoàn thành";
                case Huy: return "Đã hủy";
                default: return trangThai ?? string.Empty;
            }
        }

        /// <summary>Tên hiển thị của kết quả nghiệm thu.</summary>
        public static string TenKetQuaNghiemThu(string ketQua)
        {
            switch (ketQua)
            {
                case NghiemThuDat: return "Đạt";
                case NghiemThuChuaChapNhan: return "Chưa chấp nhận";
                default: return ketQua ?? string.Empty;
            }
        }

        /// <summary>Tên hiển thị của trạng thái hợp đồng (chỉ các trạng thái khách được xem).</summary>
        public static string TenTrangThaiHopDong(string trangThai)
        {
            switch (trangThai)
            {
                case "DA_KY": return "Đã ký";
                case "DANG_THUC_HIEN": return "Đang thực hiện";
                case "HET_HAN": return "Hết hạn";
                case "THANH_LY": return "Đã thanh lý";
                default: return string.Empty;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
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
