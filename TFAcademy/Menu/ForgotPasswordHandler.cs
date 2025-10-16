using TFAcademy.Services.Abstract;

namespace TFAcademy.Menu
{
    public static class ForgotPasswordHandler
    {
        public static void Execute(IUserService userService)
        {
            Console.Clear();
            Console.WriteLine("=== Parol Yenileme ===");

            Console.Write("Email daxil edin: ");
            string email = Console.ReadLine()?.Trim();

            try
            {
                userService.SendPasswordResetOtp(email);

                Console.Write("Gelen OTP-ni daxil edin: ");
                string otp = Console.ReadLine()?.Trim();

                Console.Write("Yeni Password daxil edin: ");
                string newPassword = Console.ReadLine()?.Trim();

                userService.ResetPassword(email, otp, newPassword);

                Console.WriteLine("Parol ugurla deyisdirildi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta: {ex.Message}");
            }

            Console.WriteLine("Esas menyuya qayitmaq ucunn Enter duymasini basin...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}
