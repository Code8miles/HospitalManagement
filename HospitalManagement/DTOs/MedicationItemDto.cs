
namespace HospitalManagement.DTOs {
    public class MedicationItemDto {
        public int StoreItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Description { get; set; } = string.Empty;
        }
    }