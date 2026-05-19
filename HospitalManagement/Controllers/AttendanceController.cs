using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {
    [Authorize]
    public class AttendanceController : Controller {
        private readonly IAttendanceService _service;
        private readonly IEmployeeService _employeeService;
        private readonly IShiftService _shiftService;

        public AttendanceController(
            IAttendanceService service,
            IEmployeeService employeeService,
            IShiftService shiftService) {
            _service = service;
            _employeeService = employeeService;
            _shiftService = shiftService;
            }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var records = await _service.GetAllAttendancesAsync();
            return View(records);
            }

        [HttpGet]
        public async Task<IActionResult> Create() {
            ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
            ViewBag.Shifts = await _shiftService.GetShiftsAsync();
            return View(new AttendanceDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AttendanceDto dto) {
            if (!ModelState.IsValid) {
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                ViewBag.Shifts = await _shiftService.GetShiftsAsync();
                return View(dto);
                }

            try {
                await _service.AddAttendanceAsync(dto);
                TempData["Success"] = "Attendance recorded successfully.";
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                ViewBag.Shifts = await _shiftService.GetShiftsAsync();
                return View(dto);
                }
            }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var dto = await _service.GetAttendanceByIdAsync(id);
            if (dto == null) return NotFound();

            ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
            ViewBag.Shifts = await _shiftService.GetShiftsAsync();
            return View("Create", dto);   
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AttendanceDto dto) {
            if (!ModelState.IsValid) {
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                ViewBag.Shifts = await _shiftService.GetShiftsAsync();
                return View("Create", dto);
                }

            try {
                await _service.UpdateAttendanceAsync(dto);
                TempData["Success"] = "Attendance updated successfully.";
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                ViewBag.Shifts = await _shiftService.GetShiftsAsync();
                return View("Create", dto);
                }
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) {
            try {
                await _service.DeleteAttendanceAsync(id);
                TempData["Success"] = "Attendance deleted successfully.";
                }
            catch (InvalidOperationException) {
                TempData["Error"] = "Unable to delete attendance.";
                }
            return RedirectToAction(nameof(Index));
            }
        }
    }