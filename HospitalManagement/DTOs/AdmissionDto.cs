// DTOs/AdmissionDto.cs
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.DTOs {
    public class AdmissionDto {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, Range(1, 150)]
        public int Age { get; set; }

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Complaint { get; set; } = string.Empty;

        [Required]
        public string Observation { get; set; } = string.Empty;

        public DateTime DateAdmitted { get; set; } = DateTime.Now;

        public List<MedicationItemDto> Medications { get; set; } = new();
        }
    }