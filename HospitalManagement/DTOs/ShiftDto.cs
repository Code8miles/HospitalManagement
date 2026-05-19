// DTOs/ShiftDto.cs
namespace HospitalManagement.DTOs {
    public class ShiftDto {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShiftType { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Today;
        }
    }