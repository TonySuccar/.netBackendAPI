using System.ComponentModel.DataAnnotations;

namespace TonySuccarBackendAssessment.Dtos
{
    public class CreateUserDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        private string _icNumber = null!;
        [Required]
        [StringLength(30, MinimumLength = 4)]
        [RegularExpression(@"^[A-Z0-9\-]{4,30}$", ErrorMessage = "Invalid IC number format.")]
        public string ICNumber 
        { 
            get => _icNumber;
            set => _icNumber = value?.Trim().ToUpperInvariant() ?? null!;
        }

        private string _email = null!;
        [Required]
        [StringLength(256)]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email 
        { 
            get => _email;
            set => _email = value?.Trim().ToLowerInvariant() ?? null!;
        }

        private string _mobileNumber = null!;
        [Required]
        [StringLength(16)]
        [Phone(ErrorMessage = "Invalid phone number.")]
        [RegularExpression(@"^\+\d{7,15}$", ErrorMessage = "Phone must be in E.164 format (e.g. +1234567890).")]
        public string MobileNumber 
        { 
            get => _mobileNumber;
            set => _mobileNumber = value?.Trim() ?? null!;
        }
    }
}