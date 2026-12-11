using System;
using System.Data;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    public class TrangChuNhanVienKinhDoanhBUS
    {
        /// <summary>
        /// Lấy toàn bộ dữ liệu cho trang chủ của nhân viên kinh doanh <paramref name="maNv"/> (NHANVIEN.MANV).
        /// Ném lỗi nếu không truy vấn được CSDL (form sẽ bắt và hiển thị thông báo, không làm sập ứng dụng).
        /// </summary>
        /// <param name="soViecCanLam">Số dòng tối đa của danh sách việc cần làm.</param>
        /// <param name="soLichHen">Số dòng tối đa của danh sách lịch hẹn sắp tới.</param>
        public TrangChuNhanVienKinhDoanhDTO LayDuLieu(int maNv, int soViecCanLam, int soLichHen)
        {
            TrangChuNhanVienKinhDoanhDTO dto = new TrangChuNhanVienKinhDoanhDTO();

            DataTable cs = TrangChuNhanVienKinhDoanhDAL.LayChiSo(maNv);
            if (cs.Rows.Count > 0)
            {
                DataRow r = cs.Rows[0];
                dto.LichHenHomNay = Convert.ToInt32(r["LH_HOM_NAY"]);
                dto.LichHenQuaHan = Convert.ToInt32(r["LH_QUA_HAN"]);
                dto.CoHoiDangMo = Convert.ToInt32(r["CH_DANG_MO"]);
                dto.GiaTriCoHoiDangMo = Convert.ToDecimal(r["CH_GIA_TRI"]);
                dto.BaoGiaChoGui = Convert.ToInt32(r["BG_CHO_GUI"]);
                dto.BaoGiaChoTaoDon = Convert.ToInt32(r["BG_CHO_TAO_DON"]);
                dto.LeadDangXuLy = Convert.ToInt32(r["LEAD_DANG_XU_LY"]);
                dto.LeadMoi = Convert.ToInt32(r["LEAD_MOI"]);
            }

            // Chỉ tiêu và doanh số = cộng các kỳ chỉ tiêu chứa ngày hôm nay (thường chỉ có một kỳ)
            foreach (DataRow r in TrangChuNhanVienKinhDoanhDAL.LayChiTieu(maNv).Rows)
            {
                dto.ChiTieuKy += Convert.ToDecimal(r["CHI_TIEU"]);
                dto.DoanhSoKy += Convert.ToDecimal(r["THUC_HIEN"]);

                DateTime tu = Convert.ToDateTime(r["TUNGAY"]);
                DateTime den = Convert.ToDateTime(r["DENNGAY"]);
                if (!dto.ChiTieuTuNgay.HasValue || tu < dto.ChiTieuTuNgay.Value) dto.ChiTieuTuNgay = tu;
                if (!dto.ChiTieuDenNgay.HasValue || den > dto.ChiTieuDenNgay.Value) dto.ChiTieuDenNgay = den;
            }
            dto.CoChiTieu = dto.ChiTieuKy > 0;

            dto.ViecCanLam = TrangChuNhanVienKinhDoanhDAL.LayViecCanLam(maNv, soViecCanLam);
            dto.LichHenSapToi = TrangChuNhanVienKinhDoanhDAL.LayLichHenSapToi(maNv, soLichHen);
            dto.CoHoiTheoGiaiDoan = TrangChuNhanVienKinhDoanhDAL.LayCoHoiTheoGiaiDoan(maNv);

            return dto;
        }
    }
}
