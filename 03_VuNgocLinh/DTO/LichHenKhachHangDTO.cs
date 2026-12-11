using System;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu nhập cho một lịch hẹn / hoạt động chăm sóc khách hàng (bảng HOATDONG).
    /// Loai: GAP_MAT | CUOC_GOI | DEMO | TAP_HUAN | KHAC. TrangThai: LEN_LICH | HOAN_THANH | HUY.
    /// </summary>
    public class LichHenInput
    {
        public int MaHoatDong { get; set; }           // 0 = thêm mới
        public int MaKH { get; set; }
        public int MaNV { get; set; }                 // nhân viên phụ trách / ghi nhận
        public int? MaCH { get; set; }                // cơ hội liên quan (không bắt buộc)
        public string Loai { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime ThoiGianDuKien { get; set; }
        public DateTime? ThoiGianHoanTat { get; set; }
        public string TrangThai { get; set; }
        public string KetQua { get; set; }
        public string NguoiThamDu { get; set; }
    }
}
