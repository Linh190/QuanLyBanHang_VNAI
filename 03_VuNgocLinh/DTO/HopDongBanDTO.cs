using System;
using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Dữ liệu nhập khi tạo, sửa hoặc gia hạn một hợp đồng bán (form → BUS → DAL), CSDL QuanLyBanHang_VNAI.
    /// Dùng cho trang frmQuanLyHopDongBan (Kế toán).
    /// </summary>
    public class HopDongBanInput
    {
        /// <summary>HOPDONG.MAHD khi cập nhật; 0 khi tạo mới hoặc gia hạn.</summary>
        public int MaHD { get; set; }

        public int MaKH { get; set; }

        /// <summary>Hợp đồng được gia hạn (HOPDONG.MAHD_GOC); chỉ dùng khi Loai = GIA_HAN.</summary>
        public int MaHdGoc { get; set; }

        /// <summary>MOI | GIA_HAN (cột HOPDONG.LOAIHOPDONG).</summary>
        public string Loai { get; set; }

        public string SoHopDong { get; set; }
        public string TenHopDong { get; set; }
        public decimal GiaTri { get; set; }
        public DateTime NgayHieuLuc { get; set; }

        /// <summary>null = hợp đồng không thời hạn.</summary>
        public DateTime? NgayHetHan { get; set; }

        public string DieuKhoanThanhToan { get; set; }
        public string CanCuKyKet { get; set; }

        /// <summary>Yêu cầu tùy chỉnh theo từng trường (HOPDONG.GHICHU).</summary>
        public string GhiChu { get; set; }

        /// <summary>Các đơn hàng đã xác nhận được gom vào hợp đồng mới (DONHANG.MADH); trống với hợp đồng gia hạn.</summary>
        public List<int> MaDonHang { get; set; } = new List<int>();
    }
}
