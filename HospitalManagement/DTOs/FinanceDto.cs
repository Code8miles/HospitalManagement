
namespace HospitalManagement.DTOs {
    public class FinanceDto {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int TotalBill { get; set; }
        public int AmountPaid { get; set; }
        public int Balance => TotalBill - AmountPaid;
        public string Status => Balance <= 0 ? "Paid" : "Owing";
        }
    }