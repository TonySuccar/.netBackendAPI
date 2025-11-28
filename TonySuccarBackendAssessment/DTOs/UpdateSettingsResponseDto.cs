namespace TonySuccarBackendAssessment.Dtos
{
    public class UpdateSettingsResponseDto
    {
        public Guid UserId { get; set; }
        public string Message { get; set; } = null!;
        public bool PrivacyPolicyAccepted { get; set; }
        public bool BiometricsEnabled { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
