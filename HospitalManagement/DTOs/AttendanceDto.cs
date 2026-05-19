// DTOs/AttendanceDto.cs
namespace HospitalManagement.DTOs {
    public class AttendanceDto {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShiftType { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        //
        public double TotalHours => (End - Start).TotalHours;
        public string Status => TotalHours >= 6 ? "Excellent"
                              : TotalHours >= 4 ? "Good"
                              : "Bad";
        }
    }