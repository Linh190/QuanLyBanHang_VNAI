namespace _02_VuNgocLinh.GUI.Pages.QuanLyKinhDoanh
{
    /// <summary>
    /// Mục của ComboBox: hiển thị Ten, giữ Ma. Dùng chung cho frmQuanLyKhachHang, FrmThemSuaKhachHang,
    /// FrmThemSuaLichHen... (để file chứa form luôn bắt đầu bằng lớp form thì Designer mới mở được).
    /// </summary>
    internal sealed class MucChonKH
    {
        public int Ma { get; private set; }
        public string Ten { get; private set; }

        public MucChonKH(int ma, string ten)
        {
            Ma = ma;
            Ten = ten;
        }

        public override string ToString()
        {
            return Ten;
        }
    }
}
