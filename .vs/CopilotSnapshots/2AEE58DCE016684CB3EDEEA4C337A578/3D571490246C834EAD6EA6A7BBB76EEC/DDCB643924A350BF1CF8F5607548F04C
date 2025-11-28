using System.ComponentModel.DataAnnotations;

namespace TonySuccarBackendAssessment.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(30, MinimumLength = 4)]
        // Example regex: change to your country's IC format if available
        [RegularExpression(@"^[A-Z0-9\-]{4,30}$", ErrorMessage = "Invalid IC number format.")]
        public string ICNumber { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(256)]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(16)]
        [Phone(ErrorMessage = "Invalid phone number.")]
        [RegularExpression(@"^\+\d{7,15}$", ErrorMessage = "Phone must be in E.164 format (e.g. +1234567890).")]
        public string MobileNumber { get; set; } = null!;

        public bool IsMobileVerified { get; set; } = false;
        public bool IsEmailVerified { get; set; } = false;

        public bool PrivacyPolicyAccepted { get; set; } = false;

        // --- Security: store hashed PIN only ---
        // This is required once PIN is set. Never expose it via DTOs.
        [StringLength(512)]
        public string? PinHash { get; set; }

        public bool IsPinVerified { get; set; } = false;

        public bool BiometricsEnabled { get; set; } = false;

        // --- Audit ---
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        //concurency token

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public ICollection<Otp> Otps { get; set; } = new List<Otp>();

    }
}
