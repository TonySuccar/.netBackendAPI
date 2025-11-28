using TonySuccarBackendAssessment.Enums;

namespace TonySuccarBackendAssessment.Dtos
{
    public class VerifyOtpResponseDto
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = null!;
        public OtpType? VerificationType { get; set; }
    }
}
