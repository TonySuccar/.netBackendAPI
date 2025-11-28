using System.ComponentModel.DataAnnotations;
using TonySuccarBackendAssessment.Enums;

namespace TonySuccarBackendAssessment.Dtos
{
    public class VerifyOtpDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = null!;

        [Required]
        public OtpType OtpType { get; set; }
    }
}
