
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.DTOs {
    public class ForgotPasswordDto {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        }
    }