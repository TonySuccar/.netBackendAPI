using System.ComponentModel.DataAnnotations;
using TonySuccarBackendAssessment.Enums;

namespace TonySuccarBackendAssessment.Models
{
    public class Otp
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // The user this OTP belongs to
        [Required]
        public Guid UserId { get; set; }

        // Navigation property for EF Core
        public User? User { get; set; }

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = null!;  // e.g., 6-digit numeric code

        [Required]
        public OtpType Type { get; set; } = OtpType.Email;

        [Required]
        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;

        // Optional: track number of attempts for security
        public int Attempts { get; set; } = 0;

        // Audit
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Concurrency token
        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}
