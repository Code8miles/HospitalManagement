
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class Patient {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public int Age { get; set; }

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Complaint { get; set; } = string.Empty;

        [Required, MaxLength(1000)]
        public string Observation { get; set; } = string.Empty;

        public DateTime DateAdmitted { get; set; } = DateTime.Now;

        public ICollection<PatientMedication> Medications { get; set; }
            = new List<PatientMedication>();
        }
    }