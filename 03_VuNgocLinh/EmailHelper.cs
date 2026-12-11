using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace _02_VuNgocLinh.Helpers
{
    /// <summary>
    /// Gửi email qua Gmail SMTP (TLS port 587).
    ///
    /// ╔══════════════════════════════════════════════════════════════╗
    /// ║  HƯỚNG DẪN CẤU HÌNH (bắt buộc trước khi chạy)             ║
    /// ║                                                              ║
    /// ║  1. Đăng nhập Gmail: vnglinh19@gmail.com                    ║
    /// ║  2. Vào: myaccount.google.com → Bảo mật                     ║
    /// ║     → Xác minh 2 bước (bật nếu chưa bật)                   ║
    /// ║     → Mật khẩu ứng dụng → Tạo mật khẩu (16 ký tự)         ║
    /// ║  3. Dán 16 ký tự đó vào hằng SENDER_PASS bên dưới          ║
    /// ║     Ví dụ: "abcd efgh ijkl mnop"                            ║
    /// ╚══════════════════════════════════════════════════════════════╝
    /// </summary>
    public static class EmailHelper
    {
        private const string SMTP_HOST = "smtp.gmail.com";
        private const int SMTP_PORT = 587;

        private const string SENDER_EMAIL = "vnglinh19@gmail.com";
        private const string SENDER_PASS = "";
        private const string SENDER_NAME = "VNAI";

        /// <summary>Chi tiết lỗi của lần gửi gần nhất (null nếu thành công hoặc chưa gửi).</summary>
        public static string LastError { get; private set; }

        /// <summary>
        /// Email nhận mã OTP thay cho email của tài khoản (App.config → appSettings, khóa "OtpEmailOverride").
        /// Dùng khi email trong CSDL là email giả lập. Để trống = gửi tới đúng email của tài khoản
        /// (thuộc tính này khi đó trả về null).
        /// </summary>
        public static string OtpEmailOverride
        {
            get
            {
                string v = ConfigurationManager.AppSettings["OtpEmailOverride"];
                return string.IsNullOrWhiteSpace(v) ? null : v.Trim();
            }
        }

        private static string DongTaiKhoan(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return string.Empty;
            return "<p style='color:#444; margin:0 0 12px;'>Tài khoản: <strong>"
                   + WebUtility.HtmlEncode(tenDangNhap) + "</strong></p>";
        }

        // ──────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Gửi mã xác minh OTP tới <paramref name="toEmail"/> (đồng bộ).
        /// Trả về <c>true</c> nếu gửi thành công.
        /// </summary>
        public static bool GuiMaXacMinh(string toEmail, string verificationCode, string tenDangNhap = null)
        {
            try
            {
                LastError = null;
                using (var client = BuildSmtpClient())
                using (var mail = BuildMailMessage(toEmail, verificationCode, tenDangNhap))
                {
                    client.Send(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null)
                    msg += "\n\nInner: " + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    msg += "\n" + ex.InnerException.InnerException.Message;

                LastError = msg;
                System.Diagnostics.Debug.WriteLine("[EmailHelper] " + msg);
                return false;
            }
        }

        /// <summary>
        /// Phiên bản bất đồng bộ — dùng khi gọi từ async method.
        /// Trả về <c>true</c> nếu gửi thành công.
        /// </summary>
        public static async Task<bool> GuiMaXacMinhAsync(string toEmail, string verificationCode, string tenDangNhap = null)
        {
            try
            {
                LastError = null;
                using (var client = BuildSmtpClient())
                using (var mail = BuildMailMessage(toEmail, verificationCode, tenDangNhap))
                {
                    await client.SendMailAsync(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "[EmailHelper] Lỗi gửi mail (async): " + ex.Message);
                LastError = ex.Message
                    + (ex.InnerException != null ? "\n" + ex.InnerException.Message : string.Empty);
                return false;
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        
       

        /// <summary>
        /// Địa chỉ thực sự nhận mã: OtpEmailOverride (nếu cấu hình) hoặc email của tài khoản.
        /// </summary>
        public static string ResolveRecipient(string accountEmail)
        {
            return OtpEmailOverride ?? accountEmail;
        }

        /// <summary>Che bớt email để hiển thị: vnglinh19@gmail.com -> vn***@gmail.com.</summary>
        public static string MaskEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return string.Empty;
            int at = email.IndexOf('@');
            if (at <= 0) return email;
            string local = email.Substring(0, at);
            string hienThi = local.Length <= 2 ? local.Substring(0, 1) : local.Substring(0, 2);
            return hienThi + "***" + email.Substring(at);
        }

        /// <summary>Sinh mã OTP 6 chữ số bằng bộ sinh số ngẫu nhiên mật mã (000000 - 999999).</summary>
        public static string TaoMaOtp()
        {
            byte[] b = new byte[4];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
                rng.GetBytes(b);
            uint n = BitConverter.ToUInt32(b, 0) % 1000000u;
            return n.ToString("D6");
        }

        private static string DongChuyenHuong(string emailDangKy)
        {
            if (OtpEmailOverride == null || string.IsNullOrWhiteSpace(emailDangKy)) return string.Empty;
            return "<p style='color:#92400e; background:#fef3c7; border-radius:6px; padding:8px 12px; "
                   + "margin:0 0 12px; font-size:12px;'>Chế độ thử nghiệm: email đăng ký của tài khoản là <strong>"
                   + WebUtility.HtmlEncode(emailDangKy) + "</strong>; mã được chuyển tới hộp thư này.</p>";
        }

        private static SmtpClient BuildSmtpClient()
        {
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12;

            return new SmtpClient(SMTP_HOST, SMTP_PORT)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    SENDER_EMAIL,
                    SENDER_PASS),
                Timeout = 20000
            };
        }
        private static MailMessage BuildMailMessage(string toEmail, string code, string tenDangNhap = null)
        {
            var mail = new MailMessage
            {
                From = new MailAddress(SENDER_EMAIL, SENDER_NAME),
                Subject = "[VNAI] Mã xác minh đặt lại mật khẩu",
                IsBodyHtml = true,
                Body = BuildEmailBody(code, tenDangNhap, toEmail)
            };
            mail.To.Add(ResolveRecipient(toEmail));
            return mail;
        }

        private static string BuildEmailBody(string code, string tenDangNhap, string emailDangKy = null)
        {
            return $@"
<div style='font-family:Segoe UI,Arial,sans-serif; max-width:500px; margin:auto;
            border:1px solid #c8dded; border-radius:10px; overflow:hidden;
            box-shadow:0 2px 8px rgba(0,120,180,.15);'>

  <!-- Header -->
  <div style='background:#4F46E5; padding:22px 28px;'>
    <h2 style='color:#fff; margin:0; font-size:20px; letter-spacing:.5px;'>
      🔒 Đặt lại mật khẩu
    </h2>
    <p style='color:#a8c8e8; margin:5px 0 0; font-size:13px;'>
      VNAI – Hệ thống thông tin quản lý bán hàng
    </p>
  </div>

  <!-- Body -->
  <div style='padding:28px; background:#ffffff;'>
    <p style='color:#1C3046; margin:0 0 12px;'>Xin chào,</p>{DongTaiKhoan(tenDangNhap)}{DongChuyenHuong(emailDangKy)}
    <p style='color:#444; margin:0 0 20px;'>
      Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.
      Vui lòng sử dụng mã xác minh dưới đây:
    </p>

    <!-- OTP box -->
    <div style='text-align:center; margin:24px 0;'>
      <span style='display:inline-block; font-size:38px; font-weight:bold;
                   letter-spacing:12px; color:#4F46E5;
                   background:#EBF5FB; padding:14px 32px;
                   border-radius:10px; border:2px solid #C8DDED;'>
        {code}
      </span>
    </div>

    <p style='color:#555; margin:0 0 8px;'>
      ⏱ Mã có hiệu lực trong <strong>10 phút</strong> kể từ khi nhận được email này.
    </p>
    <p style='color:#555; margin:0 0 20px;'>
      Nếu bạn không yêu cầu đặt lại mật khẩu, hãy bỏ qua email này.
      Tài khoản của bạn vẫn an toàn.
    </p>

    <hr style='border:none; border-top:1px solid #e0e8f0; margin:20px 0;'/>
    <p style='color:#aaa; font-size:11px; margin:0;'>
      © {DateTime.Now.Year} VNAI · Email này được gửi tự động, vui lòng không trả lời.
    </p>
  </div>
</div>";
        }
    }
}