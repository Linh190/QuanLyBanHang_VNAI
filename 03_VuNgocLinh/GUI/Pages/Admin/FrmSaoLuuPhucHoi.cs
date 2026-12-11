using _02_VuNgocLinh.DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace _02_VuNgocLinh.GUI.Pages.Admin
{
    /// <summary>
    /// frmSaoLuuPhucHoi (1.1.5.7) - Sao lưu / phục hồi CSDL QuanLyBanHang_VNAI (SQL Server).
    /// Chỉ dành cho vai trò ADMIN. Backup/Restore chạy bằng T-SQL thuần (không cần SQL Server Agent),
    /// trên luồng nền để giao diện không bị treo.
    /// </summary>
    public partial class FrmSaoLuuPhucHoi : Form
    {
        // Cấu hình lịch tự động backup được lưu ra file XML cạnh thư mục cài đặt
        // (tránh phải sửa Properties.Settings.settings của project).
        private static readonly string ConfigFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "03_VuNgocLinh", "BackupSchedule.xml");

        // Timer chạy nền để kiểm tra lịch tự động backup (chỉ hoạt động khi app đang mở)
        private static System.Threading.Timer _scheduleTimer;
        private static readonly object _timerLock = new object();

        private BackupScheduleConfig _scheduleConfig;
        private bool _isBusy = false;

        public FrmSaoLuuPhucHoi()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        #region Khởi tạo

        private void FrmSaoLuuPhucHoi_Load(object sender, EventArgs e)
        {
            // Chỉ quản trị viên hệ thống được sao lưu / phục hồi
            if (!string.Equals(Session.KyHieuVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Chỉ quản trị viên hệ thống mới được sao lưu / phục hồi dữ liệu.",
                    "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(Close));
                return;
            }

            string dbName = GetCurrentDatabaseName();
            string server = GetCurrentServerName();
            lblDatabaseHienTai.Text = "Database hiện tại: " +
                (string.IsNullOrEmpty(dbName) ? "(chưa kết nối)" : dbName) +
                (string.IsNullOrEmpty(server) ? "" : "  -  Server: " + server);

            _scheduleConfig = LoadScheduleConfig();

            txtThuMucBackup.Text = string.IsNullOrWhiteSpace(_scheduleConfig.ThuMucBackup)
                ? ThuMucMacDinh()
                : _scheduleConfig.ThuMucBackup;

            cboDinhKy.Items.Clear();
            cboDinhKy.Items.AddRange(new string[] { "Mỗi ngày", "Mỗi tuần", "Mỗi tháng" });
            cboDinhKy.SelectedIndex = (int)_scheduleConfig.DinhKy;

            dtpGioChay.Format = DateTimePickerFormat.Custom;
            dtpGioChay.CustomFormat = "HH:mm";
            dtpGioChay.ShowUpDown = true;
            dtpGioChay.Value = DateTime.Today.Add(_scheduleConfig.GioChay);

            chkBatLichTuDong.Checked = _scheduleConfig.BatLich;
            CapNhatTrangThaiLich();

            TaiDanhSachBackup();
            ApplyTimerToStatusLabel();
        }

        /// <summary>
        /// Thư mục backup mặc định: C:\VNAI_Backup. Lệnh BACKUP chạy bằng tài khoản dịch vụ SQL Server
        /// (không phải người dùng Windows), nên thư mục trong Documents / Desktop thường bị từ chối truy cập.
        /// Thư mục con trực tiếp của ổ hệ thống thường cho phép cả hai bên.
        /// </summary>
        private static string ThuMucMacDinh()
        {
            string goc = Path.GetPathRoot(Environment.SystemDirectory);
            return Path.Combine(goc, "VNAI_Backup");
        }

        private static string GetCurrentDatabaseName()
        {
            try
            {
                return new SqlConnectionStringBuilder(DataProvider.ConnectionString).InitialCatalog;
            }
            catch
            {
                return null;
            }
        }

        private static string GetCurrentServerName()
        {
            try
            {
                return new SqlConnectionStringBuilder(DataProvider.ConnectionString).DataSource;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Đặt tên database trong dấu [] (escape ký tự ]).</summary>
        private static string Q(string name)
        {
            return "[" + (name ?? string.Empty).Replace("]", "]]") + "]";
        }

        #endregion

        #region SAO LƯU (BACKUP)

        private void btnChonThuMuc_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn thư mục lưu file backup (.bak)";
                if (Directory.Exists(txtThuMucBackup.Text))
                    dlg.SelectedPath = txtThuMucBackup.Text;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtThuMucBackup.Text = dlg.SelectedPath;
                    TaiDanhSachBackup();
                }
            }
        }

        private async void btnSaoLuuNgay_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            string dbName = GetCurrentDatabaseName();
            if (string.IsNullOrWhiteSpace(dbName))
            {
                MessageBox.Show("Không xác định được Database hiện tại. Vui lòng kiểm tra lại kết nối CSDL!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string folder = txtThuMucBackup.Text.Trim();
            if (string.IsNullOrWhiteSpace(folder))
            {
                MessageBox.Show("Vui lòng chọn thư mục lưu file backup!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Directory.CreateDirectory(folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo thư mục backup!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fileName = $"{dbName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string fullPath = Path.Combine(folder, fileName);

            SetBusy(true, "Đang sao lưu dữ liệu...");
            try
            {
                await Task.Run(() => ThucHienBackup(dbName, fullPath));
                GhiNhatKy("SAO_LUU", "Sao lưu " + dbName + " -> " + fileName, MaTaiKhoanHienTai());

                MessageBox.Show($"Sao lưu thành công!\n\nFile: {fileName}\nThư mục: {folder}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachBackup();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sao lưu thất bại!\n\n" + GiaiThichLoi(ex), "Thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        /// <summary>
        /// BACKUP DATABASE bằng T-SQL thuần (không cần SQL Server Agent), có CHECKSUM,
        /// rồi RESTORE VERIFYONLY để chắc chắn file backup đọc lại được.
        /// </summary>
        private static void ThucHienBackup(string dbName, string fullPath)
        {
            string sql = "BACKUP DATABASE " + Q(dbName) + @"
TO DISK = @path
WITH FORMAT, INIT, CHECKSUM, NAME = @backupName, SKIP, NOREWIND, NOUNLOAD, STATS = 10;";

            using (var conn = new SqlConnection(DataProvider.ConnectionString))
            {
                conn.Open();

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = 0; // backup có thể mất nhiều thời gian với CSDL lớn
                    cmd.Parameters.AddWithValue("@path", fullPath);
                    cmd.Parameters.AddWithValue("@backupName", "Backup full cua " + dbName);
                    cmd.ExecuteNonQuery();
                }

                using (var verify = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @path WITH CHECKSUM;", conn))
                {
                    verify.CommandTimeout = 0;
                    verify.Parameters.AddWithValue("@path", fullPath);
                    verify.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region PHỤC HỒI (RESTORE)

        private void btnChonFileRestore_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "SQL Server Backup (*.bak)|*.bak|Tất cả file (*.*)|*.*";
                dlg.Title = "Chọn file backup để phục hồi";
                if (Directory.Exists(txtThuMucBackup.Text))
                    dlg.InitialDirectory = txtThuMucBackup.Text;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtFileRestore.Text = dlg.FileName;
                }
            }
        }

        private async void btnPhucHoi_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            string filePath = txtFileRestore.Text.Trim();
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("Vui lòng chọn một file backup (.bak) hợp lệ!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dbName = GetCurrentDatabaseName();
            if (string.IsNullOrWhiteSpace(dbName))
            {
                MessageBox.Show("Không xác định được Database hiện tại. Vui lòng kiểm tra lại kết nối CSDL!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đọc tên database gốc trong file backup để tránh ghi đè nhầm bằng dữ liệu của CSDL khác
            string dbTrongFile;
            try
            {
                dbTrongFile = DocTenDatabaseTrongBackup(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được file backup!\n\n" + GiaiThichLoi(ex), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Phục hồi sẽ GHI ĐÈ toàn bộ dữ liệu hiện tại của Database \"{dbName}\" " +
                $"bằng dữ liệu trong file:\n\n{Path.GetFileName(filePath)}\n\n" +
                "Toàn bộ thay đổi sau thời điểm backup sẽ bị mất. Bạn có chắc chắn muốn tiếp tục?",
                "Xác nhận phục hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes) return;

            if (!string.IsNullOrEmpty(dbTrongFile) &&
                !string.Equals(dbTrongFile, dbName, StringComparison.OrdinalIgnoreCase))
            {
                var confirm2 = MessageBox.Show(
                    $"File này được sao lưu từ database \"{dbTrongFile}\", KHÁC với database hiện tại \"{dbName}\".\n\n" +
                    $"Nếu tiếp tục, toàn bộ dữ liệu của \"{dbName}\" sẽ bị thay bằng dữ liệu của \"{dbTrongFile}\" " +
                    "và phần mềm có thể không chạy được nếu cấu trúc bảng khác nhau.\n\nBạn vẫn muốn tiếp tục?",
                    "Cảnh báo: file backup của database khác",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button2);

                if (confirm2 != DialogResult.Yes) return;
            }

            SetBusy(true, "Đang phục hồi dữ liệu...");
            try
            {
                await Task.Run(() => ThucHienRestore(dbName, filePath));

                // Các kết nối cũ trong pool đã bị ngắt khi restore: bỏ hết để lần truy vấn sau mở kết nối mới
                SqlConnection.ClearAllPools();

                // Ghi nhật ký vào CSDL vừa được phục hồi (nếu tài khoản không còn trong bản backup thì ghi không gắn tài khoản)
                GhiNhatKy("PHUC_HOI", "Phục hồi " + dbName + " từ " + Path.GetFileName(filePath), MaTaiKhoanHienTai());

                MessageBox.Show("Phục hồi dữ liệu thành công!\n\nVui lòng khởi động lại phần mềm để áp dụng thay đổi.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SqlConnection.ClearAllPools();
                MessageBox.Show("Phục hồi thất bại!\n\n" + GiaiThichLoi(ex), "Thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private static SqlConnection MoKetNoiMaster()
        {
            var masterBuilder = new SqlConnectionStringBuilder(DataProvider.ConnectionString)
            {
                InitialCatalog = "master"
            };
            var conn = new SqlConnection(masterBuilder.ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Đọc DatabaseName của bản sao lưu mới nhất trong file (RESTORE HEADERONLY).</summary>
        private static string DocTenDatabaseTrongBackup(string filePath)
        {
            using (var conn = MoKetNoiMaster())
            using (var cmd = new SqlCommand("RESTORE HEADERONLY FROM DISK = @path", conn))
            {
                cmd.Parameters.AddWithValue("@path", filePath);
                string ten = null;
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        object v = reader["DatabaseName"];
                        if (v != null && v != DBNull.Value) ten = v.ToString();
                    }
                }
                return ten;
            }
        }

        /// <summary>
        /// RESTORE DATABASE: chuyển SINGLE_USER (ngắt các kết nối khác), restore với REPLACE,
        /// rồi trả về MULTI_USER. Phải kết nối tới database "master" để restore.
        /// </summary>
        private static void ThucHienRestore(string dbName, string filePath)
        {
            using (var conn = MoKetNoiMaster())
            {
                var fileMap = LayDanhSachFile(conn, dbName, filePath);

                ExecNonQuery(conn, $@"
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = @dbName)
BEGIN
    ALTER DATABASE {Q(dbName)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
END", dbName);

                try
                {
                    string moveClause = string.Join(",\n", fileMap.Select(f =>
                        $"MOVE N'{f.LogicalName.Replace("'", "''")}' TO N'{f.PhysicalName.Replace("'", "''")}'"));

                    string restoreSql = $@"RESTORE DATABASE {Q(dbName)}
FROM DISK = @path
WITH REPLACE, RECOVERY, STATS = 10
{(string.IsNullOrEmpty(moveClause) ? "" : "," + moveClause)};";

                    using (var cmd = new SqlCommand(restoreSql, conn))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@path", filePath);
                        cmd.ExecuteNonQuery();
                    }
                }
                finally
                {
                    // Luôn cố gắng đưa database về MULTI_USER dù restore thành công hay lỗi
                    try
                    {
                        ExecNonQuery(conn, $@"
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = @dbName)
BEGIN
    ALTER DATABASE {Q(dbName)} SET MULTI_USER;
END", dbName);
                    }
                    catch { /* bỏ qua lỗi phụ khi khôi phục trạng thái multi-user */ }
                }
            }
        }

        private class BackupFileInfo
        {
            public string LogicalName;
            public string PhysicalName;
        }

        /// <summary>
        /// Đọc danh sách file trong .bak (RESTORE FILELISTONLY) và quyết định đường dẫn vật lý khi restore:
        /// 1) nếu database đã tồn tại và có file cùng tên logic -> ghi đè đúng file hiện tại;
        /// 2) nếu không -> đặt vào thư mục data / log mặc định của SQL Server instance;
        /// 3) nếu không lấy được thư mục mặc định -> giữ đường dẫn gốc trong file backup.
        /// </summary>
        private static List<BackupFileInfo> LayDanhSachFile(SqlConnection conn, string dbName, string filePath)
        {
            var result = new List<BackupFileInfo>();

            var hienTai = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var cmdCur = new SqlCommand(
                "SELECT name, physical_name FROM sys.master_files WHERE database_id = DB_ID(@dbName)", conn))
            {
                cmdCur.Parameters.AddWithValue("@dbName", dbName);
                using (var r = cmdCur.ExecuteReader())
                {
                    while (r.Read())
                        hienTai[r["name"].ToString()] = r["physical_name"].ToString();
                }
            }

            string dataPath = null, logPath = null;
            try
            {
                using (var cmdPath = new SqlCommand(
                    "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(512)), " +
                    "CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS nvarchar(512))", conn))
                using (var r = cmdPath.ExecuteReader())
                {
                    if (r.Read())
                    {
                        dataPath = r.IsDBNull(0) ? null : r.GetString(0);
                        logPath = r.IsDBNull(1) ? null : r.GetString(1);
                    }
                }
            }
            catch { /* một số phiên bản SQL Server không hỗ trợ property này */ }

            using (var cmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @path", conn))
            {
                cmd.Parameters.AddWithValue("@path", filePath);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string logicalName = reader["LogicalName"].ToString();
                        string originalPhysical = reader["PhysicalName"].ToString();
                        bool laLog = string.Equals(reader["Type"].ToString(), "L", StringComparison.OrdinalIgnoreCase);

                        string newPhysical;
                        string cur;
                        if (hienTai.TryGetValue(logicalName, out cur))
                        {
                            newPhysical = cur;
                        }
                        else
                        {
                            string folder = laLog ? (string.IsNullOrEmpty(logPath) ? dataPath : logPath) : dataPath;
                            newPhysical = string.IsNullOrEmpty(folder)
                                ? originalPhysical
                                : Path.Combine(folder, Path.GetFileName(originalPhysical));
                        }

                        result.Add(new BackupFileInfo { LogicalName = logicalName, PhysicalName = newPhysical });
                    }
                }
            }

            return result;
        }

        private static void ExecNonQuery(SqlConnection conn, string sql, string dbName)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@dbName", dbName);
                cmd.ExecuteNonQuery();
            }
        }

        #endregion

        #region DANH SÁCH BACKUP ĐÃ TẠO

        private void TaiDanhSachBackup()
        {
            lvDanhSachBackup.Items.Clear();

            string folder = txtThuMucBackup.Text.Trim();
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return;

            try
            {
                var files = new DirectoryInfo(folder)
                    .GetFiles("*.bak")
                    .OrderByDescending(f => f.LastWriteTime);

                foreach (var f in files)
                {
                    var item = new ListViewItem(f.Name);
                    item.SubItems.Add(f.LastWriteTime.ToString("dd/MM/yyyy HH:mm:ss"));
                    item.SubItems.Add(FormatFileSize(f.Length));
                    item.Tag = f.FullName;
                    lvDanhSachBackup.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc danh sách file backup!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            double size = bytes;
            int unitIndex = 0;
            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }
            return $"{size:0.##} {units[unitIndex]}";
        }

        private void btnLamMoiDanhSach_Click(object sender, EventArgs e)
        {
            TaiDanhSachBackup();
        }

        private void btnMoThuMuc_Click(object sender, EventArgs e)
        {
            string folder = txtThuMucBackup.Text.Trim();
            if (!Directory.Exists(folder))
            {
                MessageBox.Show("Thư mục backup không tồn tại!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            System.Diagnostics.Process.Start("explorer.exe", folder);
        }

        private void btnXoaBackup_Click(object sender, EventArgs e)
        {
            if (lvDanhSachBackup.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn file backup cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullPath = lvDanhSachBackup.SelectedItems[0].Tag as string;
            string fileName = Path.GetFileName(fullPath);

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa file backup \"{fileName}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                File.Delete(fullPath);
                GhiNhatKy("XOA_FILE_SAO_LUU", "Xóa file " + fileName, MaTaiKhoanHienTai());
                TaiDanhSachBackup();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa file backup!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvDanhSachBackup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDanhSachBackup.SelectedItems.Count > 0)
            {
                txtFileRestore.Text = lvDanhSachBackup.SelectedItems[0].Tag as string;
            }
        }

        #endregion

        #region LỊCH TỰ ĐỘNG BACKUP

        public enum DinhKyBackup { HangNgay = 0, HangTuan = 1, HangThang = 2 }

        [Serializable]
        public class BackupScheduleConfig
        {
            public bool BatLich { get; set; } = false;
            public DinhKyBackup DinhKy { get; set; } = DinhKyBackup.HangNgay;
            public TimeSpan GioChay { get; set; } = new TimeSpan(23, 0, 0);
            public string ThuMucBackup { get; set; } = "";
            public string DatabaseName { get; set; } = "";
            public DateTime? LanChayCuoi { get; set; } = null;
        }

        private void chkBatLichTuDong_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatTrangThaiLich();
        }

        private void CapNhatTrangThaiLich()
        {
            bool batLich = chkBatLichTuDong.Checked;
            cboDinhKy.Enabled = batLich;
            dtpGioChay.Enabled = batLich;
        }

        private void btnLuuLich_Click(object sender, EventArgs e)
        {
            string folder = txtThuMucBackup.Text.Trim();
            if (chkBatLichTuDong.Checked && string.IsNullOrWhiteSpace(folder))
            {
                MessageBox.Show("Vui lòng chọn thư mục lưu backup trước khi bật lịch tự động!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _scheduleConfig.BatLich = chkBatLichTuDong.Checked;
            _scheduleConfig.DinhKy = (DinhKyBackup)cboDinhKy.SelectedIndex;
            _scheduleConfig.GioChay = dtpGioChay.Value.TimeOfDay;
            _scheduleConfig.ThuMucBackup = folder;
            _scheduleConfig.DatabaseName = GetCurrentDatabaseName();

            try
            {
                SaveScheduleConfig(_scheduleConfig);
                KhoiDongHoacDungTimer(_scheduleConfig);

                GhiNhatKy("CAU_HINH_LICH_SAO_LUU",
                    _scheduleConfig.BatLich
                        ? "Bật lịch " + cboDinhKy.SelectedItem + " lúc " + dtpGioChay.Value.ToString("HH:mm")
                        : "Tắt lịch tự động sao lưu",
                    MaTaiKhoanHienTai());

                MessageBox.Show(
                    _scheduleConfig.BatLich
                        ? "Đã bật lịch tự động sao lưu!\n\n" +
                          "Lưu ý: lịch chỉ chạy khi phần mềm đang được mở."
                        : "Đã tắt lịch tự động sao lưu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ApplyTimerToStatusLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu cấu hình lịch backup!\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private BackupScheduleConfig LoadScheduleConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    var serializer = new XmlSerializer(typeof(BackupScheduleConfig));
                    using (var stream = File.OpenRead(ConfigFilePath))
                    {
                        return (BackupScheduleConfig)serializer.Deserialize(stream);
                    }
                }
            }
            catch
            {
                // Nếu file cấu hình lỗi/hỏng -> dùng cấu hình mặc định
            }
            return new BackupScheduleConfig();
        }

        private void SaveScheduleConfig(BackupScheduleConfig config)
        {
            string dir = Path.GetDirectoryName(ConfigFilePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            var serializer = new XmlSerializer(typeof(BackupScheduleConfig));
            using (var stream = File.Create(ConfigFilePath))
            {
                serializer.Serialize(stream, config);
            }
        }

        /// <summary>
        /// Khởi động/khởi động lại bộ đếm thời gian kiểm tra lịch (kiểm tra mỗi phút).
        /// Gọi tĩnh nên có thể được khởi động ngay từ FrmMain khi ứng dụng mở lên,
        /// không cần người dùng phải mở form này trước.
        /// </summary>
        public static void KhoiDongHoacDungTimer(BackupScheduleConfig config)
        {
            lock (_timerLock)
            {
                _scheduleTimer?.Dispose();
                _scheduleTimer = null;

                if (config == null || !config.BatLich) return;

                _scheduleTimer = new System.Threading.Timer(_ => KiemTraVaChayLichNenCanThiet(),
                    null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            }
        }

        /// <summary>
        /// Gọi khi ứng dụng khởi động (vd. trong FrmMain) để kích hoạt lịch đã lưu trước đó.
        /// </summary>
        public static void KhoiTaoLichTuFileCauHinh()
        {
            try
            {
                if (!File.Exists(ConfigFilePath)) return;

                var serializer = new XmlSerializer(typeof(BackupScheduleConfig));
                BackupScheduleConfig config;
                using (var stream = File.OpenRead(ConfigFilePath))
                {
                    config = (BackupScheduleConfig)serializer.Deserialize(stream);
                }
                KhoiDongHoacDungTimer(config);
            }
            catch
            {
                // bỏ qua nếu file cấu hình không hợp lệ
            }
        }

        private static void KiemTraVaChayLichNenCanThiet()
        {
            try
            {
                if (!File.Exists(ConfigFilePath)) return;

                var serializer = new XmlSerializer(typeof(BackupScheduleConfig));
                BackupScheduleConfig config;
                using (var stream = File.OpenRead(ConfigFilePath))
                {
                    config = (BackupScheduleConfig)serializer.Deserialize(stream);
                }

                if (!config.BatLich || string.IsNullOrWhiteSpace(config.ThuMucBackup)) return;

                DateTime now = DateTime.Now;
                bool isTimeMatch = Math.Abs((now.TimeOfDay - config.GioChay).TotalMinutes) < 1;
                if (!isTimeMatch) return;

                bool alreadyRanToday = config.LanChayCuoi.HasValue &&
                    config.LanChayCuoi.Value.Date == now.Date;

                bool shouldRun;
                switch (config.DinhKy)
                {
                    case DinhKyBackup.HangTuan:
                        shouldRun = !alreadyRanToday && now.DayOfWeek == DayOfWeek.Monday;
                        break;
                    case DinhKyBackup.HangThang:
                        shouldRun = !alreadyRanToday && now.Day == 1;
                        break;
                    default: // Hàng ngày
                        shouldRun = !alreadyRanToday;
                        break;
                }

                if (!shouldRun) return;

                // Luôn backup database của kết nối hiện tại (bỏ qua tên database cũ có thể còn trong file cấu hình)
                string dbName = GetCurrentDatabaseName();
                if (string.IsNullOrWhiteSpace(dbName)) return;

                Directory.CreateDirectory(config.ThuMucBackup);
                string fileName = $"{dbName}_{now:yyyyMMdd_HHmmss}_auto.bak";
                string fullPath = Path.Combine(config.ThuMucBackup, fileName);

                ThucHienBackup(dbName, fullPath);
                GhiNhatKy("SAO_LUU_TU_DONG", "Sao lưu tự động " + dbName + " -> " + fileName, null);

                config.LanChayCuoi = now;
                var serializerSave = new XmlSerializer(typeof(BackupScheduleConfig));
                using (var stream = File.Create(ConfigFilePath))
                {
                    serializerSave.Serialize(stream, config);
                }
            }
            catch
            {
                // Backup nền chạy ngầm: không hiển thị lỗi gây phiền người dùng,
                // lần kiểm tra kế tiếp (1 phút sau) sẽ thử lại nếu vẫn trong khung giờ.
            }
        }

        private void ApplyTimerToStatusLabel()
        {
            if (_scheduleConfig.BatLich)
            {
                string dinhKyText = cboDinhKy.SelectedItem?.ToString() ?? "";
                lblTrangThaiLich.Text = $"Đang bật: {dinhKyText} lúc {dtpGioChay.Value:HH:mm}" +
                    (_scheduleConfig.LanChayCuoi.HasValue
                        ? $" (lần chạy gần nhất: {_scheduleConfig.LanChayCuoi.Value:dd/MM/yyyy HH:mm})"
                        : " (chưa chạy lần nào)");
                lblTrangThaiLich.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblTrangThaiLich.Text = "Đang tắt lịch tự động sao lưu.";
                lblTrangThaiLich.ForeColor = System.Drawing.Color.Gray;
            }
        }

        #endregion

        #region Nhật ký (bảng NHATKY của CSDL VNAI)

        private static int? MaTaiKhoanHienTai()
        {
            int ma;
            return int.TryParse(Session.MaTaiKhoan, out ma) ? (int?)ma : null;
        }

        /// <summary>
        /// Ghi một dòng vào NHATKY. Lỗi khi ghi nhật ký không được làm hỏng thao tác chính;
        /// nếu MATK không hợp lệ (vd. sau khi phục hồi, tài khoản không còn trong bản backup)
        /// thì ghi lại không gắn tài khoản.
        /// </summary>
        private static void GhiNhatKy(string hanhDong, string ghiChu, int? matk)
        {
            if (TryGhiNhatKy(hanhDong, ghiChu, matk)) return;
            if (matk.HasValue) TryGhiNhatKy(hanhDong, ghiChu, null);
        }

        private static bool TryGhiNhatKy(string hanhDong, string ghiChu, int? matk)
        {
            try
            {
                if (ghiChu != null && ghiChu.Length > 500) ghiChu = ghiChu.Substring(0, 500);

                using (var conn = new SqlConnection(DataProvider.ConnectionString))
                using (var cmd = new SqlCommand(
                    "INSERT INTO NHATKY (MATK, HANHDONG, DOITUONGTACDONG, GHICHU) " +
                    "VALUES (@matk, @hd, 'DATABASE', @ghichu)", conn))
                {
                    cmd.Parameters.AddWithValue("@matk", matk.HasValue ? (object)matk.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@hd", hanhDong);
                    cmd.Parameters.AddWithValue("@ghichu", (object)ghiChu ?? DBNull.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Tiện ích chung

        /// <summary>Thêm gợi ý khi lỗi do dịch vụ SQL Server không có quyền với thư mục / file backup.</summary>
        private static string GiaiThichLoi(Exception ex)
        {
            string msg = ex.Message;
            if (ex is SqlException)
            {
                string lower = msg.ToLowerInvariant();
                if (lower.Contains("operating system error 5") ||
                    lower.Contains("access is denied") ||
                    lower.Contains("cannot open backup device"))
                {
                    msg += "\n\nDịch vụ SQL Server không có quyền truy cập thư mục / file này " +
                           "(lệnh backup và restore chạy bằng tài khoản dịch vụ SQL Server, không phải tài khoản Windows của bạn). " +
                           "Hãy dùng thư mục khác, ví dụ C:\\VNAI_Backup, hoặc cấp quyền Modify cho tài khoản dịch vụ SQL Server trên thư mục đó.";
                }
            }
            return msg;
        }

        private void SetBusy(bool busy, string message)
        {
            _isBusy = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            btnSaoLuuNgay.Enabled = !busy;
            btnPhucHoi.Enabled = !busy;
            btnChonThuMuc.Enabled = !busy;
            btnChonFileRestore.Enabled = !busy;
            btnXoaBackup.Enabled = !busy;
            btnLamMoiDanhSach.Enabled = !busy;
            btnLuuLich.Enabled = !busy;
            btnDong.Enabled = !busy;

            lblTrangThai.Text = busy ? message : "";
            lblTrangThai.Visible = busy;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Không cho đóng form khi đang sao lưu / phục hồi
            if (_isBusy)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
