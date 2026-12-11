using System.Collections.Generic;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Một dòng kết quả của tìm kiếm toàn cục (ô tìm kiếm ở thanh tiêu đề FrmMain).</summary>
    public class KetQuaTimKiemDTO
    {
        /// <summary>Mã định danh hiển thị (số hợp đồng, số báo giá, mã khách hàng…); có thể rỗng.</summary>
        public string Ma { get; set; }

        /// <summary>Dòng chính: tên đối tượng.</summary>
        public string TieuDe { get; set; }

        /// <summary>Dòng phụ: thông tin tóm tắt (khách hàng, vị trí, số điện thoại, số tiền…).</summary>
        public string MoTa { get; set; }

        /// <summary>Từ khóa điền vào ô tìm kiếm của form đích để lọc đúng đối tượng này.</summary>
        public string TuKhoaLoc { get; set; }
    }

    /// <summary>Kết quả của một phân hệ nghiệp vụ.</summary>
    public class NhomKetQuaTimKiemDTO
    {
        /// <summary>Tên nhóm hiển thị (Khách hàng, Hợp đồng…).</summary>
        public string Ten { get; set; }

        /// <summary>Biểu tượng emoji của nhóm.</summary>
        public string Icon { get; set; }

        /// <summary>Key của mục menu (VnaiMenuItem.Key) của vai trò hiện tại sẽ mở khi chọn kết quả.</summary>
        public string KeyForm { get; set; }

        /// <summary>true: còn nhiều kết quả hơn số đang hiển thị.</summary>
        public bool CoThem { get; set; }

        public List<KetQuaTimKiemDTO> KetQua { get; set; } = new List<KetQuaTimKiemDTO>();
    }
}
