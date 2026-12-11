using System.Data;

namespace _02_VuNgocLinh.DTO
{
    /// <summary>Dữ liệu hiển thị của trang frmAdminTongQuan.</summary>
    public class AdminTongQuanDTO
    {
        public int TongTaiKhoan { get; set; }
        public int TaiKhoanHoatDong { get; set; }
        public int TaiKhoanBiKhoa { get; set; }
        public int TaiKhoanNgung { get; set; }
        public int NhanVienDangLam { get; set; }
        public int DangNhapSai24h { get; set; }

        /// <summary>Cột: TENVAITRO, KYHIEUVAITRO, SO_TK, SO_KHOA.</summary>
        public DataTable TheoVaiTro { get; set; }

        /// <summary>Cột: TENDANGNHAP, TENVAITRO, CHU_TK, SOLANSAILIENTIEP, LANDANGNHAPCUOI.</summary>
        public DataTable BiKhoa { get; set; }

        /// <summary>Cột: THOIGIAN, TENDANGNHAP, HANHDONG, DOITUONGTACDONG, GHICHU.</summary>
        public DataTable NhatKyGanDay { get; set; }
    }
}
