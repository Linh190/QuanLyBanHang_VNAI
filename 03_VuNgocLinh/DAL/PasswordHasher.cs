using System;
using System.Security.Cryptography;
using System.Text;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Băm / kiểm tra mật khẩu theo định dạng lưu trong cột TAIKHOAN.MATKHAUMAHOA:
    ///     PBKDF2$&lt;số vòng lặp&gt;$&lt;salt base64&gt;$&lt;hash base64&gt;
    /// Thuật toán: PBKDF2-HMAC-SHA256, salt 16 byte, hash 32 byte (khớp file seed_dangnhap.sql).
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int DefaultIterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        /// <summary>true nếu chuỗi đã ở dạng PBKDF2$...$...$...</summary>
        public static bool IsHashed(string stored)
        {
            return !string.IsNullOrEmpty(stored)
                && stored.StartsWith(Prefix + "$", StringComparison.Ordinal)
                && stored.Split('$').Length == 4;
        }

        public static string Hash(string plain)
        {
            if (plain == null) throw new ArgumentNullException(nameof(plain));

            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            byte[] hash = Derive(plain, salt, DefaultIterations, HashSize);
            return string.Format("{0}${1}${2}${3}",
                Prefix, DefaultIterations, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        public static bool Verify(string plain, string stored)
        {
            if (string.IsNullOrEmpty(plain) || !IsHashed(stored)) return false;

            try
            {
                string[] parts = stored.Split('$');
                int iterations = int.Parse(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);

                byte[] actual = Derive(plain, salt, iterations, expected.Length);
                return FixedTimeEquals(actual, expected);
            }
            catch (FormatException) { return false; }
            catch (OverflowException) { return false; }
        }

        /// <summary>
        /// Định dạng CŨ: SHA-256 (hex 64 ký tự, không salt) của mật khẩu UTF-8.
        /// Chỉ dùng để chấp nhận tài khoản nhập từ nguồn cũ; sau khi đăng nhập đúng, DAL sẽ
        /// băm lại bằng PBKDF2 và ghi đè (xem TaiKhoanDAL.TryLogin).
        /// </summary>
        public static bool IsLegacySha256(string stored)
        {
            if (string.IsNullOrEmpty(stored) || stored.Length != 64) return false;
            foreach (char c in stored)
            {
                bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!hex) return false;
            }
            return true;
        }

        public static bool VerifyLegacySha256(string plain, string stored)
        {
            if (string.IsNullOrEmpty(plain) || !IsLegacySha256(stored)) return false;

            byte[] actual;
            using (SHA256 sha = SHA256.Create())
                actual = sha.ComputeHash(Encoding.UTF8.GetBytes(plain));

            byte[] expected = new byte[32];
            for (int i = 0; i < 32; i++)
                expected[i] = Convert.ToByte(stored.Substring(i * 2, 2), 16);

            return FixedTimeEquals(actual, expected);
        }

        private static byte[] Derive(string plain, byte[] salt, int iterations, int length)
        {
            // Rfc2898DeriveBytes + HashAlgorithmName có từ .NET Framework 4.7.2 (project dùng 4.8)
            using (var kdf = new Rfc2898DeriveBytes(plain, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(length);
        }

        // So sánh thời gian cố định, tránh lộ thông tin qua thời gian phản hồi
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
