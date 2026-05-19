
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models {
    public class Finance {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Contact { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Address { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue)]
        public int TotalBill { get; set; }

        [Range(0, int.MaxValue)]
        public int AmountPaid { get; set; }

        public int Balance => TotalBill - AmountPaid;
        public string Status => Balance <= 0 ? "Paid" : "Owing";
        }
    }