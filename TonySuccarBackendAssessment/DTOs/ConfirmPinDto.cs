using System.ComponentModel.DataAnnotations;

namespace TonySuccarBackendAssessment.Dtos
{
    public class ConfirmPinDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 4, ErrorMessage = "PIN must be between 4 and 6 digits.")]
        [RegularExpression(@"^\d{4,6}$", ErrorMessage = "PIN must contain only digits.")]
        public string Pin { get; set; } = null!;
    }
}
