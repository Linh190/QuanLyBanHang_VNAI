using System;
using System.Data;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    public class TrangChuKhachHangBUS
    {
        /// <summary>
        /// Mã đơn vị khách hàng (KHACHHANG.MAKH) của tài khoản đang đăng nhập.
        /// Ưu tiên Session.MaKhachHang (đặt khi đăng nhập); nếu trống thì tra bảng TAIKHOAN theo mã tài khoản
        /// hoặc tên đăng nhập. Trả về null nếu tài khoản không gắn với đơn vị nào (vd. tài khoản nhân viên).
        /// </summary>
        public int? TimMaKhachHang()
        {
            int ma;
            if (int.TryParse(Session.MaKhachHang, out ma) && ma > 0) return ma;

            int? maTk = null;
            int tk;
            if (int.TryParse(Session.MaTaiKhoan, out tk)) maTk = tk;

            return TrangChuKhachHangDAL.TimMaKhachHang(maTk, Session.UserName);
        }

        /// <summary>
        /// Lấy toàn bộ dữ liệu cho trang chủ của đơn vị khách hàng <paramref name="maKh"/> (KHACHHANG.MAKH).
        /// Ném lỗi nếu không truy vấn được CSDL (form sẽ bắt và hiển thị thông báo, không làm sập ứng dụng).
        /// </summary>
        /// <param name="maKh">Mã đơn vị khách hàng.</param>
        /// <param name="soViecCanXuLy">Số dòng tối đa của danh sách việc cần xử lý.</param>
        /// <param name="soDonHang">Số dòng tối đa của danh sách đơn hàng.</param>
        public TrangChuKhachHangDTO LayDuLieu(int maKh, int soViecCanXuLy, int soDonHang)
        {
            TrangChuKhachHangDTO dto = new TrangChuKhachHangDTO();
            dto.SoNgayCanhBao = 30;
            dto.TenDonVi = TrangChuKhachHangDAL.LayTenDonVi(maKh);

            DataTable cs = TrangChuKhachHangDAL.LayChiSo(maKh);
            if (cs.Rows.Count > 0)
            {
                DataRow r = cs.Rows[0];
                dto.BaoGiaChoPhanHoi = Convert.ToInt32(r["BG_CHO"]);
                dto.BaoGiaHanSomNhat = r["BG_CHO_HAN"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["BG_CHO_HAN"]);
                dto.DonHangDangTrienKhai = Convert.ToInt32(r["DH_DANG"]);
                dto.GiaTriDonHangDangTrienKhai = Convert.ToDecimal(r["DH_DANG_GT"]);
                dto.HopDongHieuLuc = Convert.ToInt32(r["HD_HIEU_LUC"]);
                dto.GiaTriHopDongHieuLuc = Convert.ToDecimal(r["HD_HIEU_LUC_GT"]);
                dto.HopDongSapHetHan = Convert.ToInt32(r["HD_SAP_HET"]);
                dto.HopDongQuaHan = Convert.ToInt32(r["HD_QUA_HAN"]);
                dto.SoKhoanDaThanhToan = Convert.ToInt32(r["TT_DA_XN"]);
                dto.SoNgayCanhBao = Convert.ToInt32(r["SO_NGAY_CB"]);
            }

            DataTable cn = TrangChuKhachHangDAL.LayCongNo(maKh);
            if (cn.Rows.Count > 0)
            {
                DataRow r = cn.Rows[0];
                dto.SoHopDongTheoDoi = Convert.ToInt32(r["SO_HD"]);
                dto.SoHopDongConCongNo = Convert.ToInt32(r["SO_HD_CON_NO"]);
                dto.TongGiaTriHopDong = Convert.ToDecimal(r["GIA_TRI"]);
                dto.DaXuatHoaDon = Convert.ToDecimal(r["DA_XUAT"]);
                dto.DaThanhToan = Convert.ToDecimal(r["DA_THU"]);
                dto.ChoXacNhan = Convert.ToDecimal(r["CHO_XN"]);
                dto.DieuChinhCongNo = Convert.ToDecimal(r["DIEU_CHINH"]);
                dto.CongNo = dto.TongGiaTriHopDong - dto.DaThanhToan - dto.DieuChinhCongNo;
            }

            dto.ViecCanXuLy = TrangChuKhachHangDAL.LayViecCanXuLy(maKh, dto.SoNgayCanhBao, soViecCanXuLy);
            dto.DonHang = TrangChuKhachHangDAL.LayDonHang(maKh, soDonHang);
            dto.HopDongTheoTrangThai = TrangChuKhachHangDAL.LayHopDongTheoTrangThai(maKh);

            return dto;
        }
    }
}
