using System.ComponentModel.DataAnnotations;

namespace TonySuccarBackendAssessment.Dtos
{
    public class UpdateBiometricsDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public bool BiometricsEnabled { get; set; }
    }
}
