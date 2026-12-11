using System;
using System.Data;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    public class QuanLyKinhDoanhTongQuanBUS
    {
        /// <summary>
        /// Lấy toàn bộ dữ liệu cho trang Tổng quan quản lý kinh doanh. Ném lỗi nếu không truy vấn được CSDL
        /// (form sẽ bắt và hiển thị thông báo, không làm sập ứng dụng).
        /// </summary>
        public QuanLyKinhDoanhTongQuanDTO LayDuLieu(int soDongCanXuLy)
        {
            QuanLyKinhDoanhTongQuanDTO dto = new QuanLyKinhDoanhTongQuanDTO();

            DataTable cs = QuanLyKinhDoanhTongQuanDAL.LayChiSo();
            if (cs.Rows.Count > 0)
            {
                DataRow r = cs.Rows[0];
                dto.DoanhThuThangNay = Convert.ToDecimal(r["DT_THANG_NAY"]);
                dto.DoanhThuThangTruoc = Convert.ToDecimal(r["DT_THANG_TRUOC"]);
                dto.CoHoiDangMo = Convert.ToInt32(r["CH_DANG_MO"]);
                dto.GiaTriCoHoiDangMo = Convert.ToDecimal(r["CH_GIA_TRI"]);
                dto.BaoGiaChoDuyet = Convert.ToInt32(r["BG_CHO_DUYET"]);
                dto.HopDongChoDuyet = Convert.ToInt32(r["HD_CHO_DUYET"]);
                dto.LeadChuaPhanCong = Convert.ToInt32(r["LEAD_CHUA_PC"]);
            }

            dto.DoanhThu6Thang = QuanLyKinhDoanhTongQuanDAL.LayDoanhThu6Thang();
            dto.CoHoiTheoGiaiDoan = QuanLyKinhDoanhTongQuanDAL.LayCoHoiTheoGiaiDoan();
            dto.CanXuLy = QuanLyKinhDoanhTongQuanDAL.LayCanXuLy(soDongCanXuLy);
            dto.ChiTieuNhanVien = QuanLyKinhDoanhTongQuanDAL.LayChiTieuNhanVien();

            // Chỉ tiêu và doanh số của cả đội = cộng các dòng chỉ tiêu của kỳ hiện tại
            foreach (DataRow r in dto.ChiTieuNhanVien.Rows)
            {
                dto.ChiTieuKy += Convert.ToDecimal(r["CHI_TIEU"]);
                dto.DoanhSoKy += Convert.ToDecimal(r["THUC_HIEN"]);
            }
            dto.CoChiTieu = dto.ChiTieuKy > 0;

            return dto;
        }
    }
}
