
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class Attendance {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string ShiftType { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        
        public double TotalHours => (End - Start).TotalHours;

       
        public string Status => TotalHours >= 6 ? "Excellent"
                              : TotalHours >= 4 ? "Good"
                              : "Bad";
        }
    }