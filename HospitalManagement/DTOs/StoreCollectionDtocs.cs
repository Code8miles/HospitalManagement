
namespace HospitalManagement.DTOs {
    public class StoreCollectionDto {
        public int Id { get; set; }
        public int StoreItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int QuantityCollected { get; set; }
        public DateTime DateCollected { get; set; } = DateTime.Now;
        }
    }