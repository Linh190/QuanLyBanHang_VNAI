using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmBaoGiaKhachHang (UC99 - Xem và phản hồi báo giá).
    /// Khách hàng chỉ xem báo giá đã gửi cho CHÍNH đơn vị mình: mã đơn vị luôn lấy từ tài khoản đăng nhập
    /// (TrangChuKhachHangBUS.TimMaKhachHang), form không truyền mã đơn vị vào hàm ghi.
    ///
    /// Phản hồi của khách là kênh hỗ trợ (FR58): hệ thống chỉ ghi nhận loại phản hồi và nội dung, không đổi trạng thái
    /// báo giá; nhân viên kinh doanh xác nhận lại với nhà trường rồi mới cập nhật (frmQuanLyBaoGia).
    /// Hàm ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class BaoGiaKhachHangBUS
    {
        // Tình trạng hiển thị cho khách
        public const string ChoPhanHoi = "CHO_PHAN_HOI";   // đã gửi, chưa phản hồi, còn hạn
        public const string DaPhanHoi = "DA_PHAN_HOI";     // khách đã phản hồi, chờ nhân viên xác nhận
        public const string ChapNhan = "CHAP_NHAN";        // đã được ghi nhận chấp nhận
        public const string TuChoi = "TU_CHOI";            // đã được ghi nhận từ chối
        public const string HetHan = "HET_HAN";            // quá hạn mà chưa phản hồi

        public const string PhanHoiChapNhan = BaoGiaDAL.PhanHoiChapNhan;
        public const string PhanHoiTuChoi = BaoGiaDAL.PhanHoiTuChoi;
        public const string PhanHoiDieuChinh = BaoGiaDAL.PhanHoiDieuChinh;

        private const string ChuaGanDonVi = "Tài khoản này chưa gắn với đơn vị khách hàng nào.";
        private const int ToiDaNoiDung = 1000;

        /// <summary>Mã đơn vị khách hàng của tài khoản đang đăng nhập; null nếu tài khoản không gắn với đơn vị nào.</summary>
        public int? TimMaKhachHang()
        {
            return new TrangChuKhachHangBUS().TimMaKhachHang();
        }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>Báo giá đã gửi cho đơn vị kèm các dòng sản phẩm. Ném lỗi nếu không truy vấn được CSDL.</summary>
        public List<BaoGiaKhachHangDTO> LayDanhSach(int maKh)
        {
            DataTable bg = BaoGiaKhachHangDAL.LayBaoGia(maKh);
            DataTable ct = BaoGiaKhachHangDAL.LayChiTiet(maKh);

            List<BaoGiaKhachHangDTO> ds = new List<BaoGiaKhachHangDTO>();
            Dictionary<int, BaoGiaKhachHangDTO> theoMa = new Dictionary<int, BaoGiaKhachHangDTO>();

            foreach (DataRow r in bg.Rows)
            {
                BaoGiaKhachHangDTO d = new BaoGiaKhachHangDTO();
                d.MaBG = Convert.ToInt32(r["MABG"]);
                d.SoBG = Chuoi(r, "SOBG");
                d.TenCoHoi = Chuoi(r, "TENCOHOI");
                d.NgayBaoGia = Convert.ToDateTime(r["NGAYBAOGIA"]);
                d.NgayHetHan = Convert.ToDateTime(r["NGAYHETHAN"]);
                d.TongTienTruocGiam = So(r, "TONGTIENTRUOCGIAM");
                d.TienGiam = So(r, "TIENGIAM");
                d.TienThue = So(r, "TIENTHUE");
                d.TongThanhToan = So(r, "TONGTHANHTOAN");
                d.ThoiGianGui = Ngay(r, "THOIGIANGUI");
                d.LoaiPhanHoi = Chuoi(r, "LOAIPHANHOI");
                if (d.LoaiPhanHoi.Length == 0) d.LoaiPhanHoi = null;
                d.NoiDungPhanHoi = Chuoi(r, "PHANHOIKHACHHANG");
                d.ThoiGianPhanHoi = Ngay(r, "THOIGIANPHANHOI");
                d.TenNhanVien = Chuoi(r, "TEN_NV");
                d.SdtNhanVien = Chuoi(r, "SDT_NV");
                d.EmailNhanVien = Chuoi(r, "EMAIL_NV");

                DateTime homNay = Convert.ToDateTime(r["HOM_NAY"]).Date;
                d.SoNgayConLai = (int)(d.NgayHetHan.Date - homNay).TotalDays;
                d.TinhTrang = TinhTinhTrang(Chuoi(r, "TRANGTHAI"), d.LoaiPhanHoi, d.SoNgayConLai);
                d.ChoPhepPhanHoi = d.TinhTrang == ChoPhanHoi;

                ds.Add(d);
                theoMa[d.MaBG] = d;
            }

            foreach (DataRow r in ct.Rows)
            {
                BaoGiaKhachHangDTO d;
                if (!theoMa.TryGetValue(Convert.ToInt32(r["MABG"]), out d)) continue;

                ChiTietBaoGiaKhachHangDTO c = new ChiTietBaoGiaKhachHangDTO();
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
            return ds;
        }

        /// <summary>
        /// Tình trạng hiển thị theo trạng thái trong CSDL. Báo giá DA_GUI quá hạn mà chưa phản hồi được coi là hết hạn
        /// ngay cả khi CSDL chưa kịp chuyển trạng thái.
        /// </summary>
        private static string TinhTinhTrang(string trangThai, string loaiPhanHoi, int soNgayConLai)
        {
            switch (trangThai)
            {
                case "CHAP_NHAN": return ChapNhan;
                case "TU_CHOI": return TuChoi;
                case "HET_HAN": return HetHan;
                default:        // DA_GUI
                    if (loaiPhanHoi != null) return DaPhanHoi;
                    return soNgayConLai < 0 ? HetHan : ChoPhanHoi;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PHẢN HỒI
        // ════════════════════════════════════════════════════════════
        /// <summary>
        /// Ghi phản hồi (chấp nhận / từ chối / đề nghị điều chỉnh) cho báo giá của đơn vị đang đăng nhập.
        /// Từ chối và đề nghị điều chỉnh bắt buộc có nội dung để nhân viên biết cần xử lý gì.
        /// </summary>
        public string GuiPhanHoi(PhanHoiBaoGiaInput p)
        {
            try
            {
                if (p == null) return "Thiếu thông tin phản hồi.";

                int? maKh = TimMaKhachHang();
                if (!maKh.HasValue) return ChuaGanDonVi;

                if (p.Loai != PhanHoiChapNhan && p.Loai != PhanHoiTuChoi && p.Loai != PhanHoiDieuChinh)
                    return "Hãy chọn một phản hồi: chấp nhận, đề nghị điều chỉnh hoặc từ chối.";

                string noiDung = (p.NoiDung ?? string.Empty).Trim();
                if (noiDung.Length > ToiDaNoiDung)
                    return "Nội dung phản hồi tối đa " + ToiDaNoiDung + " ký tự.";
                if (p.Loai == PhanHoiTuChoi && noiDung.Length == 0)
                    return "Hãy nhập lý do từ chối để nhân viên phụ trách nắm được.";
                if (p.Loai == PhanHoiDieuChinh && noiDung.Length == 0)
                    return "Hãy nhập nội dung cần điều chỉnh (sản phẩm, số lượng, giá, điều kiện...).";

                BaoGiaKhachHangDAL.GhiPhanHoi(maKh.Value, p.MaBG, p.Loai, noiDung, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (Exception ex) { return "Không thực hiện được: " + Ngan(ex); }
        }

        /// <summary>Tên hiển thị của loại phản hồi.</summary>
        public static string TenPhanHoi(string loai)
        {
            switch (loai)
            {
                case PhanHoiChapNhan: return "Chấp nhận";
                case PhanHoiTuChoi: return "Từ chối";
                case PhanHoiDieuChinh: return "Đề nghị điều chỉnh";
                default: return string.Empty;
            }
        }

        /// <summary>Tên hiển thị của tình trạng báo giá.</summary>
        public static string TenTinhTrang(string tinhTrang)
        {
            switch (tinhTrang)
            {
                case ChoPhanHoi: return "Chờ phản hồi";
                case DaPhanHoi: return "Đã phản hồi";
                case ChapNhan: return "Đã chấp nhận";
                case TuChoi: return "Đã từ chối";
                case HetHan: return "Hết hạn";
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
