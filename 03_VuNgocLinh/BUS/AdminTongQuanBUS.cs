using System;
using System.Data;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    public class AdminTongQuanBUS
    {
        /// <summary>
        /// Lấy toàn bộ dữ liệu cho trang Tổng quan quản trị. Ném lỗi nếu không truy vấn được CSDL
        /// (form sẽ bắt và hiển thị thông báo, không làm sập ứng dụng).
        /// </summary>
        public AdminTongQuanDTO LayDuLieu(int soDongNhatKy)
        {
            AdminTongQuanDTO dto = new AdminTongQuanDTO();

            DataTable cs = AdminTongQuanDAL.LayChiSo();
            if (cs.Rows.Count > 0)
            {
                DataRow r = cs.Rows[0];
                dto.TongTaiKhoan = Convert.ToInt32(r["TONG_TK"]);
                dto.TaiKhoanHoatDong = Convert.ToInt32(r["TK_HOAT_DONG"]);
                dto.TaiKhoanBiKhoa = Convert.ToInt32(r["TK_KHOA"]);
                dto.TaiKhoanNgung = Convert.ToInt32(r["TK_NGUNG"]);
                dto.NhanVienDangLam = Convert.ToInt32(r["NV_DANG_LAM"]);
                dto.DangNhapSai24h = Convert.ToInt32(r["DN_SAI_24H"]);
            }

            dto.TheoVaiTro = AdminTongQuanDAL.LayTaiKhoanTheoVaiTro();
            dto.BiKhoa = AdminTongQuanDAL.LayTaiKhoanBiKhoa();
            dto.NhatKyGanDay = AdminTongQuanDAL.LayNhatKyGanDay(soDongNhatKy);
            return dto;
        }
    }
}
