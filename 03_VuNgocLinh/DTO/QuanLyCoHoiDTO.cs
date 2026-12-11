using System;
using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Dữ liệu nhập cho trang quản lý cơ hội (bảng COHOI + COHOI_SANPHAM).</summary>
    public class CoHoiInput
    {
        public int MaCH { get; set; }                       // 0 = tạo mới
        public int MaKH { get; set; }                       // khách hàng (chỉ dùng khi tạo mới)
        public int MaNVPhuTrach { get; set; }               // nhân viên phụ trách (chỉ dùng khi tạo mới)
        public string TenCoHoi { get; set; }
        public string NhuCau { get; set; }
        public decimal GiaTriDuKien { get; set; }
        public DateTime? NgayDuKienChot { get; set; }
        public string GiaiDoan { get; set; }
        public decimal TyLeThanhCong { get; set; }          // 0..100
        public string NguonCoHoi { get; set; }
        public string GhiChu { get; set; }
        public IList<int> DanhSachMaSP { get; set; }        // sản phẩm / giải pháp khách quan tâm (có thể rỗng)
    }
}
