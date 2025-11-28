namespace TonySuccarBackendAssessment.Dtos
{
    public class PinResponseDto
    {
        public Guid UserId { get; set; }
        public string Message { get; set; } = null!;
        public bool Success { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
