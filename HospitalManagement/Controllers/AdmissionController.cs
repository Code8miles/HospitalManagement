// Controllers/AdmissionController.cs
using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {
    [Authorize]
    public class AdmissionController : Controller {
        private readonly IAdmissionService _admissionService;
        private readonly IStoreService _storeService;

        public AdmissionController(
            IAdmissionService admissionService,
            IStoreService storeService) {
            _admissionService = admissionService;
            _storeService = storeService;
            }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var patients = await _admissionService.GetAllPatientsAsync();
            return View(patients);
            }

        
        [HttpGet]
        public async Task<IActionResult> GetPatients() {
            var patients = await _admissionService.GetAllPatientsAsync();
            var result = patients.Select(p => new {
                id = p.Id,
                fullName = p.FullName,
                phone = p.Phone,
                address = p.Address
                });
            return Json(result);
            }

        [HttpGet]
        public async Task<IActionResult> Detail(int id) {
            var patient = await _admissionService.GetPatientByIdAsync(id);
            if (patient == null) return NotFound();
            return View(patient);
            }

        [HttpGet]
        public async Task<IActionResult> Admit() {
            ViewBag.StoreItems = await _storeService.GetAllItemsAsync();
            return View(new AdmissionDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Admit(AdmissionDto dto) {
            if (!ModelState.IsValid) {
                ViewBag.StoreItems = await _storeService.GetAllItemsAsync();
                return View(dto);
                }
            try {
                await _admissionService.AdmitPatientAsync(dto);
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.StoreItems = await _storeService.GetAllItemsAsync();
                return View(dto);
                }
            }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var dto = await _admissionService.GetPatientByIdAsync(id);
            if (dto == null) return NotFound();
            ViewBag.StoreItems = await _storeService.GetAllItemsAsync();
            return View("Admit", dto);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdmissionDto dto) {
            if (!ModelState.IsValid) {
                ViewBag.StoreItems = await _storeService.GetAllItemsAsync();
                return View("Admit", dto);
                }
            try {
                await _admissionService.UpdatePatientAsync(dto);
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.StoreItems = await _storeService.GetAllItemsAsync();
                return View("Admit", dto);
                }
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Discharge(int id) {
            try {
                await _admissionService.DischargePatientAsync(id);
                }
            catch (InvalidOperationException) {
                return NotFound();
                }
            return RedirectToAction(nameof(Index));
            }
        }
    }