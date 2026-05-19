namespace HospitalManagement.Models {
    public class DashboardViewModel {
        // Employees
        public int TotalEmployees { get; set; }

        // Store
        public int TotalStoreItems { get; set; }
        public int ItemsCollected { get; set; }
        public int ItemsRemaining { get; set; }

        // Finance
        public int TotalBill { get; set; }
        public int BillPaid { get; set; }
        public int Outstanding => TotalBill - BillPaid;

        // Admissions
        public int TotalPatientsAdmitted { get; set; }

        // Shifts
        public int StaffOnShift { get; set; }
        }
    }