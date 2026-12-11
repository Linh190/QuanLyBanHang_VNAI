using _02_VuNgocLinh.DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// frmCauHinhKetNoi (1.1.5.8) - Cấu hình kết nối tới SQL Server (mặc định: QuanLyBanHang_VNAI).
    /// Kết nối được lưu mã hóa (DPAPI, theo người dùng Windows) và được nạp lại mỗi lần mở phần mềm.
    /// </summary>
    public partial class FrmCauHinhKetNoi : Form
    {
        private const string TenDatabaseMacDinh = "QuanLyBanHang_VNAI";

        // Các bảng tối thiểu để phần mềm đăng nhập và chạy được trên CSDL VNAI
        private static readonly string[] BangBatBuoc =
            { "TAIKHOAN", "VAITRO", "NHANVIEN", "KHACHHANG", "THAMSO_HETHONG" };

        private bool _dangNap;      // đang nạp giá trị ban đầu: bỏ qua các sự kiện thay đổi
        private bool _daKetNoi;     // đã bấm "Kết nối" thành công với thông tin hiện tại
        private bool _isBusy;

        public FrmCauHinhKetNoi()
        {
            InitializeComponent();

            // Thiết lập dạng Popup
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        #region Khởi tạo

        private void FrmCauHinhKetNoi_Load(object sender, EventArgs e)
        {
            _dangNap = true;

            cboKieuXacThuc.Items.Clear();
            cboKieuXacThuc.Items.AddRange(new string[]
            {
                "Xác thực của Windows",
                "Xác thực của SQL Server"
            });

            // Hiển thị kết nối đang dùng (không hiển thị lại từ Settings cũ)
            string dbHienTai = TenDatabaseMacDinh;
            try
            {
                var sb = new SqlConnectionStringBuilder(DataProvider.ConnectionString);
                txtTenServer.Text = sb.DataSource;
                if (!string.IsNullOrWhiteSpace(sb.InitialCatalog)) dbHienTai = sb.InitialCatalog;

                if (sb.IntegratedSecurity)
                {
                    cboKieuXacThuc.SelectedIndex = 0;
                }
                else
                {
                    cboKieuXacThuc.SelectedIndex = 1;
                    txtTenDangNhap.Text = sb.UserID;
                    txtMatKhau.Text = sb.Password;
                }
            }
            catch
            {
                txtTenServer.Text = @"LAPTOP-0FBIHDMS\SQLEXPRESS";
                cboKieuXacThuc.SelectedIndex = 0;
            }

            ApDungKieuXacThuc();

            // Database và nút Lưu chỉ mở sau khi bấm "Kết nối" thành công
            cboDatabase.Items.Clear();
            cboDatabase.Items.Add(dbHienTai);
            cboDatabase.Text = dbHienTai;
            VoHieuHoaLuu();

            _dangNap = false;
        }

        private void cboKieuXacThuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungKieuXacThuc();
            if (!_dangNap) VoHieuHoaLuu();
        }

        private void ApDungKieuXacThuc()
        {
            bool isSqlAuth = cboKieuXacThuc.SelectedIndex == 1;
            txtTenDangNhap.Enabled = isSqlAuth;
            txtMatKhau.Enabled = isSqlAuth;

            if (!isSqlAuth)
            {
                txtTenDangNhap.Clear();
                txtMatKhau.Clear();
            }
        }

        /// <summary>Thông tin kết nối vừa bị sửa: bắt buộc bấm "Kết nối" lại trước khi lưu.</summary>
        private void VoHieuHoaLuu()
        {
            _daKetNoi = false;
            cboDatabase.Enabled = false;
            btnLuuThongTin.Enabled = false;
        }

        private void txtTenServer_TextChanged(object sender, EventArgs e) { if (!_dangNap) VoHieuHoaLuu(); }
        private void txtTenDangNhap_TextChanged(object sender, EventArgs e) { if (!_dangNap) VoHieuHoaLuu(); }
        private void txtMatKhau_TextChanged(object sender, EventArgs e) { if (!_dangNap) VoHieuHoaLuu(); }
        private void cboDatabase_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }

        #endregion

        #region Chuỗi kết nối

        /// <summary>
        /// Dựng chuỗi kết nối từ giao diện. Nếu ô "Tên server" chứa nguyên một chuỗi kết nối
        /// (có dấu "=") thì dùng chuỗi đó và chỉ thay Initial Catalog.
        /// Luôn bật MultipleActiveResultSets như chuỗi kết nối mặc định trong App.config.
        /// </summary>
        private string BuildConnectionString(string database, int connectTimeout)
        {
            string serverValue = txtTenServer.Text.Trim();
            SqlConnectionStringBuilder sb;

            if (serverValue.IndexOf('=') >= 0)
            {
                sb = new SqlConnectionStringBuilder(serverValue);   // có thể ném ArgumentException nếu sai cú pháp
            }
            else
            {
                sb = new SqlConnectionStringBuilder { DataSource = serverValue };
                if (cboKieuXacThuc.SelectedIndex == 0)
                {
                    sb.IntegratedSecurity = true;
                }
                else
                {
                    sb.IntegratedSecurity = false;
                    sb.UserID = txtTenDangNhap.Text.Trim();
                    sb.Password = txtMatKhau.Text;
                }
            }

            sb.InitialCatalog = database;
            sb.ConnectTimeout = connectTimeout;
            sb.MultipleActiveResultSets = true;
            return sb.ConnectionString;
        }

        #endregion

        #region NÚT "KẾT NỐI"

        private async void btnKetNoi_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            if (string.IsNullOrWhiteSpace(txtTenServer.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên server!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboKieuXacThuc.SelectedIndex == 1 && string.IsNullOrWhiteSpace(txtTenDangNhap.Text) &&
                txtTenServer.Text.IndexOf('=') < 0)
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập SQL Server!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tempConnectionString;
            try
            {
                tempConnectionString = BuildConnectionString("master", 10);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Chuỗi kết nối không hợp lệ!\n\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string dbDangChon = cboDatabase.Text.Trim();
            SetBusy(true, "Đang kết nối...");
            try
            {
                List<string> databases = await Task.Run(() => GetDatabaseList(tempConnectionString));

                if (databases.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy database nào trên server này!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                cboDatabase.DataSource = databases;

                // Chọn sẵn database đang dùng, nếu không có thì chọn QuanLyBanHang_VNAI
                string chon = databases.FirstOrDefault(d => string.Equals(d, dbDangChon, StringComparison.OrdinalIgnoreCase))
                           ?? databases.FirstOrDefault(d => string.Equals(d, TenDatabaseMacDinh, StringComparison.OrdinalIgnoreCase));
                if (chon != null) cboDatabase.SelectedItem = chon;

                _daKetNoi = true;
                cboDatabase.Enabled = true;

                MessageBox.Show($"Kết nối thành công!\n\nTìm thấy {databases.Count} database.\nVui lòng chọn Database bên dưới.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại!\n\n" + ex.Message, "Thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        /// <summary>Danh sách database ONLINE mà tài khoản hiện tại truy cập được (bỏ database hệ thống).</summary>
        private static List<string> GetDatabaseList(string connectionString)
        {
            List<string> dbList = new List<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT name FROM sys.databases
                                 WHERE state_desc = 'ONLINE'
                                   AND HAS_DBACCESS(name) = 1
                                   AND name NOT IN ('master', 'tempdb', 'model', 'msdb')
                                 ORDER BY name";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dbList.Add(reader["name"].ToString());
                    }
                }
            }
            return dbList;
        }

        #endregion

        #region NÚT "LƯU THÔNG TIN"

        private async void btnLuuThongTin_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            string database = cboDatabase.Text.Trim();
            if (string.IsNullOrWhiteSpace(database))
            {
                MessageBox.Show("Vui lòng chọn Database!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string finalConnectionString;
            try
            {
                finalConnectionString = BuildConnectionString(database, 30);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Chuỗi kết nối không hợp lệ!\n\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra database đã chọn có đúng cấu trúc của hệ thống VNAI không
            string bangThieu;
            SetBusy(true, "Đang kiểm tra database...");
            try
            {
                bangThieu = await Task.Run(() => KiemTraCauTruc(finalConnectionString));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được tới database \"" + database + "\"!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                SetBusy(false, null);
            }

            if (bangThieu != null)
            {
                var tiepTuc = MessageBox.Show(
                    "Database \"" + database + "\" chưa có đủ các bảng của hệ thống VNAI (thiếu: " + bangThieu + ").\n\n" +
                    "Nếu lưu, phần mềm có thể không đăng nhập hoặc hoạt động được. Bạn vẫn muốn lưu kết nối này?",
                    "Cảnh báo: database không đúng cấu trúc",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (tiepTuc != DialogResult.Yes) return;
            }

            try
            {
                // 1) Lưu bền vững (mã hóa) để lần mở phần mềm sau vẫn dùng kết nối này
                ConnectionStore.Save(finalConnectionString);

                // 2) Áp dụng ngay cho toàn bộ chương trình
                DataProvider.ConnectionString = finalConnectionString;
                SqlConnection.ClearAllPools();

                // 3) Ghi lại tên database; không còn lưu mật khẩu dạng văn bản trong Settings
                Properties.Settings.Default.Database = database;
                Properties.Settings.Default.UserID = txtTenDangNhap.Text.Trim();
                Properties.Settings.Default.Password = string.Empty;
                Properties.Settings.Default.Save();

                GhiNhatKy("CAU_HINH_KET_NOI",
                    "Server: " + txtTenServer.Text.Trim() + "; Database: " + database);

                MessageBox.Show("Đã lưu kết nối cơ sở dữ liệu thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lưu thông tin thất bại!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Trả về danh sách bảng còn thiếu (phân cách bằng dấu phẩy), hoặc null nếu đủ.</summary>
        private static string KiemTraCauTruc(string connectionString)
        {
            var coSan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("SELECT name FROM sys.tables", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) coSan.Add(reader["name"].ToString());
                }
            }

            var thieu = BangBatBuoc.Where(b => !coSan.Contains(b)).ToList();
            return thieu.Count == 0 ? null : string.Join(", ", thieu);
        }

        /// <summary>
        /// Ghi nhật ký (NHATKY) nếu đã có người đăng nhập. Lỗi ghi nhật ký không ảnh hưởng việc lưu kết nối.
        /// </summary>
        private static void GhiNhatKy(string hanhDong, string ghiChu)
        {
            int matk;
            if (!int.TryParse(Session.MaTaiKhoan, out matk)) return;

            try
            {
                using (var conn = new SqlConnection(DataProvider.ConnectionString))
                using (var cmd = new SqlCommand(
                    "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, GHICHU) " +
                    "VALUES (@matk, @hd, 'CAU_HINH', @ghichu)", conn))
                {
                    cmd.Parameters.AddWithValue("@matk", matk);
                    cmd.Parameters.AddWithValue("@hd", hanhDong);
                    cmd.Parameters.AddWithValue("@ghichu", ghiChu);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        #endregion

        #region KHÔI PHỤC MẶC ĐỊNH / HỦY

        private void btnMacDinh_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Xóa cấu hình kết nối đã lưu và dùng lại kết nối mặc định trong file cấu hình của phần mềm (App.config)?",
                "Khôi phục mặc định", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                ConnectionStore.Delete();
                DataProvider.ResetToDefault();
                SqlConnection.ClearAllPools();

                MessageBox.Show("Đã khôi phục kết nối mặc định.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khôi phục kết nối mặc định!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Tiện ích chung

        private void SetBusy(bool busy, string message)
        {
            _isBusy = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            btnKetNoi.Enabled = !busy;
            btnMacDinh.Enabled = !busy;
            btnHuyBo.Enabled = !busy;
            btnLuuThongTin.Enabled = !busy && _daKetNoi;

            lblTrangThai.Text = busy ? message : string.Empty;
            lblTrangThai.Visible = busy;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isBusy)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        #endregion
    }

    /// <summary>
    /// Tên cũ của form (FrmKetNoiCSDL), giữ lại để mã chưa đổi tên vẫn biên dịch được.
    /// Có thể xóa lớp này khi không còn nơi nào dùng tên cũ.
    /// </summary>
    [Obsolete("Dùng FrmCauHinhKetNoi")]
    public class FrmKetNoiCSDL : FrmCauHinhKetNoi
    {
    }
}
