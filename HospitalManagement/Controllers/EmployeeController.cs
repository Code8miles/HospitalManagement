using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HospitalManagement.Controllers {
    [Authorize]
    public class EmployeeController : Controller {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service) {
            _service = service;
            }

        
        private async Task LoadDepartmentStatsAsync() {
            var stats = await _service.GetDepartmentStatsAsync();
            ViewBag.DepartmentStats = stats;
            ViewBag.TotalEmployees = stats?.Values.Sum() ?? 0;
            }

      
        [HttpGet]
        public async Task<IActionResult> Index() {
            var employees = await _service.GetAllEmployeesAsync();
            return View(employees);
            }

        
        [HttpGet]
        public async Task<IActionResult> Detail(int id) {
            var employee = await _service.GetEmployeeByIdAsync(id);
            if (employee == null)
                return NotFound();

            return View(employee);
            }

        
        [HttpGet]
        public async Task<IActionResult> Create() {
            await LoadDepartmentStatsAsync();
            return View(new EmployeeDto());
            }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeDto employeeDto) {
            if (!ModelState.IsValid) {
                await LoadDepartmentStatsAsync();
                return View(employeeDto);
                }

            try {
                await _service.AddEmployeeAsync(employeeDto);
                TempData["Success"] = "Employee created successfully.";
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                await LoadDepartmentStatsAsync();
                return View(employeeDto);
                }
            }

        
        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var dto = await _service.GetEmployeeByIdAsync(id);
            if (dto == null)
                return NotFound();

            await LoadDepartmentStatsAsync();
            return View("Create", dto);   
            }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeDto employeeDto) {
            if (!ModelState.IsValid) {
                await LoadDepartmentStatsAsync();
                return View("Create", employeeDto);
                }

            try {
                await _service.UpdateEmployeeAsync(employeeDto);
                TempData["Success"] = "Employee updated successfully.";
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                await LoadDepartmentStatsAsync();
                return View("Create", employeeDto);
                }
            }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) {
            try {
                await _service.DeleteEmployeeAsync(id);
                TempData["Success"] = "Employee deleted successfully.";
                }
            catch (InvalidOperationException) {
                TempData["Error"] = "Unable to delete employee.";
                return NotFound();
                }

            return RedirectToAction(nameof(Index));
            }
        }
    }