
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class PatientMedication {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int StoreItemId { get; set; }
        public StoreItem StoreItem { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        }
    }