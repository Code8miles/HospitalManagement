// Models/StoreItem.cs
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class StoreItem {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int TotalQuantity { get; set; }
        public int QuantityCollected { get; set; } = 0;
        public int QuantityLeft { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.Now;

        public ICollection<StoreCollection> Collections { get; set; } = new List<StoreCollection>();
        }
    }