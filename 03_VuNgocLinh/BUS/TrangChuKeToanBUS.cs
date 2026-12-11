using System;
using System.Data;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    public class TrangChuKeToanBUS
    {
        /// <summary>
        /// Lấy toàn bộ dữ liệu cho trang chủ kế toán.
        /// Ném lỗi nếu không truy vấn được CSDL (form sẽ bắt và hiển thị thông báo, không làm sập ứng dụng).
        /// </summary>
        /// <param name="soViecCanLam">Số dòng tối đa của danh sách việc cần làm.</param>
        /// <param name="soHopDongSapHetHan">Số dòng tối đa của danh sách hợp đồng sắp hết hạn.</param>
        public TrangChuKeToanDTO LayDuLieu(int soViecCanLam, int soHopDongSapHetHan)
        {
            TrangChuKeToanDTO dto = new TrangChuKeToanDTO();
            dto.SoNgayCanhBao = 30;

            DataTable cs = TrangChuKeToanDAL.LayChiSo();
            if (cs.Rows.Count > 0)
            {
                DataRow r = cs.Rows[0];
                dto.DonHangChoLapHopDong = Convert.ToInt32(r["DH_CHO_HD"]);
                dto.GiaTriDonHangChoLapHopDong = Convert.ToDecimal(r["DH_CHO_HD_GT"]);
                dto.HoaDonCanGhiNhan = Convert.ToInt32(r["HOADON_CAN_GHI"]);
                dto.ThanhToanChoXacNhan = Convert.ToInt32(r["TT_CHO"]);
                dto.GiaTriThanhToanChoXacNhan = Convert.ToDecimal(r["TT_CHO_GT"]);
                dto.HopDongDangThucHien = Convert.ToInt32(r["HD_DANG_TH"]);
                dto.GiaTriHopDongDangThucHien = Convert.ToDecimal(r["HD_DANG_TH_GT"]);
                dto.HopDongSapHetHan = Convert.ToInt32(r["HD_SAP_HET"]);
                dto.HopDongQuaHan = Convert.ToInt32(r["HD_QUA_HAN"]);
                dto.SoNgayCanhBao = Convert.ToInt32(r["SO_NGAY_CB"]);
            }

            DataTable cn = TrangChuKeToanDAL.LayCongNo();
            if (cn.Rows.Count > 0)
            {
                DataRow r = cn.Rows[0];
                dto.SoHopDongTheoDoiCongNo = Convert.ToInt32(r["SO_HD"]);
                dto.SoHopDongConCongNo = Convert.ToInt32(r["SO_HD_CON_NO"]);
                dto.TongGiaTriHopDong = Convert.ToDecimal(r["GIA_TRI"]);
                dto.DaXuatHoaDon = Convert.ToDecimal(r["DA_XUAT"]);
                dto.DaThu = Convert.ToDecimal(r["DA_THU"]);
                dto.DieuChinhCongNo = Convert.ToDecimal(r["DIEU_CHINH"]);
                dto.CongNo = dto.TongGiaTriHopDong - dto.DaThu - dto.DieuChinhCongNo;
            }

            dto.ViecCanLam = TrangChuKeToanDAL.LayViecCanLam(dto.SoNgayCanhBao, soViecCanLam);
            dto.HopDongSapHetHanDanhSach = TrangChuKeToanDAL.LayHopDongSapHetHan(dto.SoNgayCanhBao, soHopDongSapHetHan);
            dto.HopDongTheoTrangThai = TrangChuKeToanDAL.LayHopDongTheoTrangThai();

            return dto;
        }
    }
}
