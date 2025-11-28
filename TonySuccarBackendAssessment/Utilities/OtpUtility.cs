using TonySuccarBackendAssessment.Enums;
using TonySuccarBackendAssessment.Models;

namespace TonySuccarBackendAssessment.Utilities.OtpUtility
{
    public static class OtpUtility
    {
        /// <summary>
        /// Generates a random 6-digit OTP code
        /// </summary>
        public static string GenerateOtpCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        /// <summary>
        /// Simulates sending OTP via email or SMS
        /// </summary>
        public static void SimulateSendOtp(User user, OtpType otpType, string otpCode)
        {
            if (otpType == OtpType.Email)
            {
                // Simulate email sending
                Console.WriteLine($"[SIMULATED EMAIL] Sending OTP to {user.Email}");
                Console.WriteLine($"[SIMULATED EMAIL] OTP Code: {otpCode}");
                Console.WriteLine($"[SIMULATED EMAIL] Subject: Your OTP Code");
                Console.WriteLine($"[SIMULATED EMAIL] Body: Your one-time password is: {otpCode}. It expires in 10 minutes.");
            }
            else if (otpType == OtpType.Mobile)
            {
                // Simulate SMS sending
                Console.WriteLine($"[SIMULATED SMS] Sending OTP to {user.MobileNumber}");
                Console.WriteLine($"[SIMULATED SMS] OTP Code: {otpCode}");
                Console.WriteLine($"[SIMULATED SMS] Message: Your OTP is {otpCode}. Valid for 10 minutes.");
            }
        }
    }
}
