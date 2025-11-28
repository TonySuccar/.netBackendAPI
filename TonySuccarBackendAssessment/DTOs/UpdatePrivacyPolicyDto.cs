using System.ComponentModel.DataAnnotations;

namespace TonySuccarBackendAssessment.Dtos
{
    public class UpdatePrivacyPolicyDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public bool PrivacyPolicyAccepted { get; set; }
    }
}
