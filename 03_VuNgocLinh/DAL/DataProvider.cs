using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Lưu chuỗi kết nối do quản trị viên cấu hình (frmCauHinhKetNoi) ra file được mã hóa bằng DPAPI
    /// theo người dùng Windows hiện tại: %APPDATA%\03_VuNgocLinh\Connection.dat.
    /// Không lưu mật khẩu dạng văn bản; file chỉ giải mã được trên đúng máy và tài khoản Windows đã lưu.
    /// </summary>
    public static class ConnectionStore
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "03_VuNgocLinh", "Connection.dat");

        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("VNAI.QuanLyBanHang.Connection");

        /// <summary>Trả về chuỗi kết nối đã lưu, hoặc null nếu chưa có / không đọc được.</summary>
        public static string Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;

                byte[] enc = File.ReadAllBytes(FilePath);
                byte[] raw = ProtectedData.Unprotect(enc, Entropy, DataProtectionScope.CurrentUser);
                string cs = Encoding.UTF8.GetString(raw);

                new SqlConnectionStringBuilder(cs);   // kiểm tra cú pháp
                return cs;
            }
            catch
            {
                return null;
            }
        }

        public static void Save(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Chuỗi kết nối rỗng.", nameof(connectionString));

            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            byte[] raw = Encoding.UTF8.GetBytes(connectionString);
            byte[] enc = ProtectedData.Protect(raw, Entropy, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(FilePath, enc);
        }

        public static void Delete()
        {
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }
    }

    public static class DataProvider
    {
        // Load default connection string from App.config (key = "QuanLyDichVu").
        // If missing, fall back to the requested local server/database.
        private static string _connectionString = LoadDefaultConnectionString();

        public static string ConnectionString
        {
            get => _connectionString;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ConnectionString cannot be null or empty.", nameof(value));
                _connectionString = value;
            }
        }

        /// <summary>Nạp lại kết nối ban đầu (kết nối đã lưu nếu còn, nếu không thì App.config). Gọi ConnectionStore.Delete() trước để quay về mặc định.</summary>
        public static void ResetToDefault()
        {
            _connectionString = LoadDefaultConnectionString();
        }

        private static string LoadDefaultConnectionString()
        {
            // Ưu tiên kết nối do quản trị viên cấu hình ở frmCauHinhKetNoi
            string saved = ConnectionStore.Load();
            if (!string.IsNullOrWhiteSpace(saved)) return saved;

            try
            {
                var cs = ConfigurationManager.ConnectionStrings["QuanLyDichVu"]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(cs)) return cs;
            }
            catch
            {
                // ignore and fallback
            }

            // Fallback to the database specified in your SQL script (QuanLyBanHang_VNAI).
            return @"Data Source=LAPTOP-0FBIHDMS\SQLEXPRESS;Initial Catalog=QuanLyBanHang_VNAI;Integrated Security=True;MultipleActiveResultSets=True;Connect Timeout=30;";
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                adapter.Fill(dt);
            }
            return dt;
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        // Thêm vào DataProvider.cs
        public static bool TestConnection()
        {
            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(ConnectionString))
                { conn.Open(); return true; }
            }
            catch { return false; }
        }

        public static void ExecuteTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        action(conn, tran);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}