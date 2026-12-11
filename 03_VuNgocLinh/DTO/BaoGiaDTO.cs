using System;
using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>
    /// Một dòng sản phẩm của báo giá (bảng CHITIETBAOGIA).
    /// Công thức (khớp dữ liệu mẫu và ràng buộc CK_BAOGIA_TONG):
    ///   trước giảm = SL × đơn giá;  giảm = trước giảm × %giảm;  thành tiền = trước giảm − giảm;  thuế = thành tiền × %thuế.
    /// Mỗi số tiền làm tròn 2 chữ số ngay khi tính để tổng của báo giá luôn khớp tuyệt đối.
    /// </summary>
    public class ChiTietBaoGiaDTO
    {
        public int MaSP { get; set; }
        public int? MaGoiGia { get; set; }

        /// <summary>MOTATAITHOIDIEM (tối đa 500 ký tự): mô tả sản phẩm / gói tại thời điểm lập báo giá.</summary>
        public string MoTa { get; set; }

        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }

        /// <summary>Tỷ lệ giảm, đơn vị %.</summary>
        public decimal TyLeGiam { get; set; }

        /// <summary>Thuế suất, đơn vị %.</summary>
        public decimal ThueSuat { get; set; }

        // Chỉ để hiển thị trong hộp thoại (không lưu CSDL)
        public string TenSP { get; set; }
        public string TenGoi { get; set; }
        public string DonViTinh { get; set; }

        /// <summary>Hạn mức giảm của gói giá; null nếu dòng không gắn gói giá.</summary>
        public decimal? HanMucGiam { get; set; }

        public decimal ThanhTruocGiam { get { return Lam(SoLuong * DonGia); } }
        public decimal TienGiam { get { return Lam(ThanhTruocGiam * TyLeGiam / 100m); } }
        public decimal ThanhTien { get { return ThanhTruocGiam - TienGiam; } }
        public decimal TienThue { get { return Lam(ThanhTien * ThueSuat / 100m); } }

        public bool VuotHanMuc
        {
            get { return HanMucGiam.HasValue && TyLeGiam > HanMucGiam.Value; }
        }

        public static decimal Lam(decimal v)
        {
            return Math.Round(v, 2, MidpointRounding.AwayFromZero);
        }

        public ChiTietBaoGiaDTO Sao()
        {
            return (ChiTietBaoGiaDTO)MemberwiseClone();
        }
    }

    /// <summary>Báo giá (bảng BAOGIA) cùng các dòng sản phẩm. Dùng khi lập mới hoặc sửa báo giá nháp.</summary>
    public class BaoGiaDTO
    {
        public int MaBG { get; set; }
        public int MaCH { get; set; }
        public int MaNV { get; set; }
        public string SoBG { get; set; }
        public DateTime NgayBaoGia { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string GhiChu { get; set; }

        private readonly List<ChiTietBaoGiaDTO> chiTiet = new List<ChiTietBaoGiaDTO>();
        public List<ChiTietBaoGiaDTO> ChiTiet { get { return chiTiet; } }

        public decimal TongTienTruocGiam
        {
            get { decimal s = 0m; foreach (ChiTietBaoGiaDTO d in chiTiet) s += d.ThanhTruocGiam; return s; }
        }

        public decimal TienGiam
        {
            get { decimal s = 0m; foreach (ChiTietBaoGiaDTO d in chiTiet) s += d.TienGiam; return s; }
        }

        public decimal TienThue
        {
            get { decimal s = 0m; foreach (ChiTietBaoGiaDTO d in chiTiet) s += d.TienThue; return s; }
        }

        public decimal TongThanhToan
        {
            get { return TongTienTruocGiam - TienGiam + TienThue; }
        }
    }
}
