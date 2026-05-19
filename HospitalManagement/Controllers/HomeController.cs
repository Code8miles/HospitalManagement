using HospitalManagement.Models;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {
    [Authorize]
    public class HomeController : Controller {
        private readonly IEmployeeService _employeeService;
        private readonly IStoreService _storeService;
        private readonly IFinanceService _financeService;
        private readonly IAdmissionService _admissionService;
        private readonly IShiftService _shiftService;

        public HomeController(
            IEmployeeService employeeService,
            IStoreService storeService,
            IFinanceService financeService,
            IAdmissionService admissionService,
            IShiftService shiftService) {
            _employeeService = employeeService;
            _storeService = storeService;
            _financeService = financeService;
            _admissionService = admissionService;
            _shiftService = shiftService;
            }

        public async Task<IActionResult> Index() {
            var vm = new DashboardViewModel
                {
                TotalEmployees = await _employeeService.GetTotalCountAsync(),

                TotalStoreItems = await _storeService.GetTotalItemsAsync(),
                ItemsCollected = await _storeService.GetCollectedItemsAsync(),
                ItemsRemaining = await _storeService.GetRemainingItemsAsync(),

                TotalBill = (int)await _financeService.GetTotalBillAsync(),
                BillPaid = (int)await _financeService.GetTotalPaidAsync(),

                TotalPatientsAdmitted = await _admissionService.GetTotalAdmittedAsync(),

                StaffOnShift = await _shiftService.GetActiveShiftCountAsync(),
                };

            return View(vm);
            }

        public IActionResult Privacy() => View();
        }
    }