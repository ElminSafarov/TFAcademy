using System;
using System.Net;
using System.Net.Mail;

namespace TFAcademy.Helper
{
    public static class EmailHelper
    {
        public static string SendVerificationCode(string toEmail)
        {
            try
            {
                var fromAddress = new MailAddress("fridcamalov19@gmail.com", "Texniki Fənlər Akademiyası");
                var toAddress = new MailAddress(toEmail);
                const string fromPassword = "nabevnuseskhicjc"; // Gmail App Password

                string code = GenerateVerificationCode();

                string subject = "Email Təsdiq Kodu";
                string body = $"Sizin OTP kodunuz: {code}";

                using var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword),
                    EnableSsl = true
                };

                using var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                };

                smtp.Send(message);

                Console.WriteLine($"Tesdiq kodu {toEmail} unvanına gonderildi.");
                return code;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Tesdiq kodu gönderile bilmedi: {ex.Message}");
                return null;
            }
        }

        private static string GenerateVerificationCode()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var code = new char[6];
            for (int i = 0; i < code.Length; i++)
                code[i] = chars[random.Next(chars.Length)];
            return new string(code);
        }
    }
}
