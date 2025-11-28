namespace TonySuccarBackendAssessment.Dtos
{
    public class UserResponseDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string ICNumber { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public bool IsMobileVerified { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool PrivacyPolicyAccepted { get; set; }
        public bool BiometricsEnabled { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
