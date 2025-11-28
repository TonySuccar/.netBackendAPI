using TonySuccarBackendAssessment.Enums;

namespace TonySuccarBackendAssessment.Dtos
{
    public class OtpResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public OtpType Type { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Message { get; set; } = null!;
    }
}
