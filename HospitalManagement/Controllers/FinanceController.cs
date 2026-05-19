// Controllers/FinanceController.cs
using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {

    [Authorize]
    public class FinanceController : Controller {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService) {
            _financeService = financeService;
            }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var finances = await _financeService.GetAllFinancesAsync();
            return View(finances);
            }

        [HttpGet]
        public async Task<IActionResult> Detail(int id) {
            var finance = await _financeService.GetFinanceByIdAsync(id); 
            if (finance == null) return NotFound();                       
            return View(finance);
            }

        [HttpGet]
        public IActionResult Create() {
            return View(new FinanceDto());
            }

        [HttpPost]                    
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinanceDto dto) {
            if (!ModelState.IsValid) return View(dto); 

            try {
                await _financeService.AddFinanceAsync(dto);
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
                }
            }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var dto = await _financeService.GetFinanceByIdAsync(id); 
            if (dto == null) return NotFound();
            return View("Create", dto);
            }

        [HttpPost]                    
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FinanceDto dto) {
            if (!ModelState.IsValid) return View("Create", dto); 

            try {
                await _financeService.UpdateFinanceAsync(dto);
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                return View("Create", dto);
                }
            }

        [HttpPost]                    
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) {
            try {
                await _financeService.DeleteFinanceAsync(id);
                }
            catch (InvalidOperationException) {
                return NotFound();
                }
            return RedirectToAction(nameof(Index));
            }
        }
    }