// ShiftController.cs
using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {

    [Authorize]
    public class ShiftController : Controller {
        private readonly IShiftService _shift;
        private readonly IEmployeeService _employeeService; 

        public ShiftController(IShiftService shift, IEmployeeService employeeService) {
            _shift = shift;
            _employeeService = employeeService; 
            }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var shifts = await _shift.GetShiftsAsync();
            return View(shifts);
            }

        [HttpGet]
        public async Task<IActionResult> Detail(int id) {
            try {
                var shift = await _shift.GetShiftByIdAsync(id);
                return View(shift);
                }
            catch (InvalidDataException) {
                return NotFound();
                }
            }

        [HttpGet]
        public async Task<IActionResult> Create() {
            ViewBag.Employees = await _employeeService.GetAllEmployeesAsync(); 
            return View(new ShiftDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShiftDto shiftDto) {
            if (!ModelState.IsValid) {
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                return View(shiftDto);
                }
            try {
                await _shift.AddShiftAsync(shiftDto);
                return RedirectToAction(nameof(Index));
                }
            catch (Exception ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                return View(shiftDto);
                }
            }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            try {
                var dto = await _shift.GetShiftByIdAsync(id);
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync(); 
                return View("Create", dto);
                }
            catch (InvalidDataException) {
                return NotFound();
                }
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ShiftDto shiftDto) {
            if (!ModelState.IsValid) {
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                return View("Create", shiftDto);
                }
            try {
                await _shift.UpdateShiftAsync(shiftDto);
                return RedirectToAction(nameof(Index));
                }
            catch (Exception ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Employees = await _employeeService.GetAllEmployeesAsync();
                return View("Create", shiftDto);
                }
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) {
            try {
                await _shift.DeleteShiftAsync(id);
                }
            catch (InvalidOperationException) {
                return NotFound();
                }
            return RedirectToAction(nameof(Index));
            }
        }
    }