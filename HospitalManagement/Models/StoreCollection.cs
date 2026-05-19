// Models/StoreCollection.cs
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class StoreCollection {
        public int Id { get; set; }
        public int StoreItemId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int QuantityCollected { get; set; }
        public DateTime DateCollected { get; set; } = DateTime.Now;

        public StoreItem StoreItem { get; set; } = null!;
        }
    }