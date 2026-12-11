using System;
using System.Collections.Generic;
using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Sáu loại báo cáo của frmBaoCaoThongKe (FR50 – FR55). Thứ tự khớp cboLoaiBaoCao.</summary>
    public enum LoaiBaoCao
    {
        DoanhThu = 0,
        NhanVienKinhDoanh = 1,
        KhachHang = 2,
        NhomGiaiPhapSanPham = 3,
        HopDongCongNo = 4,
        CoHoiKinhDoanh = 5
    }

    /// <summary>Cách gom nhóm của báo cáo cơ hội kinh doanh.</summary>
    public enum GopNhomCoHoi
    {
        GiaiDoan = 0,
        NguonCoHoi = 1,
        NhanVienPhuTrach = 2
    }

    /// <summary>Cách chia kỳ của báo cáo doanh thu. Giao diện cho chọn Ngày / Tuần / Tháng / Quý / Năm (rdoNgay, rdoTuan, rdoThang, rdoQuy, rdoNam); TuDong vẫn được tầng BUS / DAL hỗ trợ nhưng giao diện không dùng.</summary>
    public enum KyBaoCao
    {
        TuDong = 0,
        Ngay = 1,
        Tuan = 2,
        Thang = 3,
        Quy = 4,
        Nam = 5
    }

    /// <summary>Kiểu hiển thị của một cột trong bảng báo cáo.</summary>
    public enum KieuCot
    {
        Chu,
        So,
        Tien,
        Ngay,
        Thang,
        PhanTram
    }

    /// <summary>Điều kiện lọc người dùng chọn. null = không lọc theo tiêu chí đó.</summary>
    public class BoLocBaoCao
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }

        /// <summary>Nhân viên phụ trách (xem BaoCaoThongKeDAL về cách gán chứng từ cho nhân viên).</summary>
        public int? MaNV { get; set; }

        public int? MaKH { get; set; }
        public int? MaNhom { get; set; }

        /// <summary>Tên hiển thị của các mục đã chọn (chỉ để in lên tiêu đề báo cáo và tệp xuất).</summary>
        public string TenNV { get; set; }
        public string TenKH { get; set; }
        public string TenNhom { get; set; }

        /// <summary>Chỉ dùng cho báo cáo cơ hội kinh doanh.</summary>
        public GopNhomCoHoi GopNhom { get; set; }

        /// <summary>Cách chia kỳ, chỉ dùng cho báo cáo doanh thu. TuDong = chia theo độ dài khoảng thời gian.</summary>
        public KyBaoCao Ky { get; set; }
    }

    /// <summary>Định nghĩa một cột của bảng báo cáo.</summary>
    public class CotBaoCao
    {
        /// <summary>Tên cột trong DataTable.</summary>
        public string Ten { get; set; }

        /// <summary>Tiêu đề hiển thị.</summary>
        public string TieuDe { get; set; }

        public KieuCot Kieu { get; set; }

        /// <summary>Độ rộng tương đối của cột.</summary>
        public float TrongSo { get; set; }

        public CotBaoCao(string ten, string tieuDe, KieuCot kieu, float trongSo)
        {
            Ten = ten;
            TieuDe = tieuDe;
            Kieu = kieu;
            TrongSo = trongSo;
        }
    }

    /// <summary>Một thẻ chỉ số ở đầu trang (tối đa 4 thẻ).</summary>
    public class TheChiSo
    {
        public string Nhan { get; set; }
        public string GiaTri { get; set; }
        public string GhiChu { get; set; }

        /// <summary>0 = trung tính, 1 = tốt (xanh), 2 = cần chú ý (đỏ).</summary>
        public int MucDo { get; set; }
    }

    /// <summary>Một thanh của biểu đồ. LaTien = true thì GiaTri là số tiền (VND).</summary>
    public class MucBieuDo
    {
        public string Nhan { get; set; }
        public decimal GiaTri { get; set; }
        public bool LaTien { get; set; }
    }

    /// <summary>Danh mục cho các ô lọc.</summary>
    public class DanhMucBaoCao
    {
        /// <summary>Cột: MANV, HOTEN.</summary>
        public DataTable NhanVien { get; set; }

        /// <summary>Cột: MAKH, TENDONVI.</summary>
        public DataTable KhachHang { get; set; }

        /// <summary>Cột: MANHOM, TENGIAIPHAP.</summary>
        public DataTable NhomGiaiPhap { get; set; }
    }

    /// <summary>Kết quả một lần xem báo cáo.</summary>
    public class KetQuaBaoCao
    {
        public LoaiBaoCao Loai { get; set; }
        public string TieuDe { get; set; }

        /// <summary>Mô tả khoảng thời gian và bộ lọc đã áp dụng (in lên tệp xuất).</summary>
        public string DieuKienLoc { get; set; }

        /// <summary>Cách tính các chỉ tiêu và thời điểm chốt dữ liệu.</summary>
        public string CachTinh { get; set; }

        public DataTable Bang { get; set; }
        public List<CotBaoCao> Cot { get; set; } = new List<CotBaoCao>();
        public List<TheChiSo> The { get; set; } = new List<TheChiSo>();

        public string TieuDeBieuDo { get; set; }
        public List<MucBieuDo> BieuDo { get; set; } = new List<MucBieuDo>();

        public DateTime ThoiDiemLap { get; set; }
    }
}
