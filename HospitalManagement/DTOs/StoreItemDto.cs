
namespace HospitalManagement.DTOs {
    public class StoreItemDto {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public int QuantityCollected { get; set; }
        public int QuantityLeft { get; set; }          
        public DateTime DateAdded { get; set; } = DateTime.Now; 
        }
    }