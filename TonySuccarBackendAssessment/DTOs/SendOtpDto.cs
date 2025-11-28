using System.ComponentModel.DataAnnotations;
using TonySuccarBackendAssessment.Enums;

namespace TonySuccarBackendAssessment.Dtos
{
    public class SendOtpDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public OtpType OtpType { get; set; }
    }
}
