// Models/Shift.cs
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class Shift {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string ShiftType { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;
        }
    }