using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {

    [Authorize]
    public class StoreController : Controller {
        private readonly IStoreService _service;

        public StoreController(IStoreService service) {
            _service = service;
            }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var items = await _service.GetAllItemsAsync();
            return View(items);
            }

        [HttpGet]
        public IActionResult Create() {
            return View(new StoreItemDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StoreItemDto dto) {
            if (!ModelState.IsValid)
                return View(dto);

            try {
                await _service.AddItemAsync(dto);
                return RedirectToAction(nameof(Index));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
                }
            }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var dto = await _service.GetItemByIdAsync(id);
            if (dto == null) return NotFound();
            return View("Create", dto);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StoreItemDto dto) {
            if (!ModelState.IsValid)
                return View("Create", dto);

            try {
                await _service.UpdateItemAsync(dto);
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
                await _service.DeleteItemAsync(id);
                }
            catch (InvalidOperationException) {
                return NotFound();
                }
            return RedirectToAction(nameof(Index));
            }

        // ── Store Collections

        [HttpGet]
        public async Task<IActionResult> Collections() {
            var collections = await _service.GetAllCollectionsAsync();
            return View(collections);
            }

        [HttpGet]
        public async Task<IActionResult> Collect() {
            ViewBag.StoreItems = await _service.GetAllItemsAsync();
            return View(new StoreCollectionDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Collect(StoreCollectionDto dto) {
            if (!ModelState.IsValid) {
                ViewBag.StoreItems = await _service.GetAllItemsAsync();
                return View(dto);
                }
            try {
                await _service.AddCollectionAsync(dto);
                return RedirectToAction(nameof(Collections));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.StoreItems = await _service.GetAllItemsAsync();
                return View(dto);
                }
            }

        [HttpGet]
        public async Task<IActionResult> EditCollection(int id) {  
            var dto = await _service.GetCollectionByIdAsync(id);
            if (dto == null) return NotFound();

            ViewBag.StoreItems = await _service.GetAllItemsAsync(); 
            return View("EditCollection", dto);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCollection(StoreCollectionDto dto) { 
            if (!ModelState.IsValid) {
                ViewBag.StoreItems = await _service.GetAllItemsAsync(); 
                return View("EditCollection", dto);  
                }

            try {
                await _service.UpdateCollectionAsync(dto);
                return RedirectToAction(nameof(Collections));
                }
            catch (InvalidOperationException ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.StoreItems = await _service.GetAllItemsAsync();
                return View("EditCollection", dto);  
                }
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCollection(int id) {
            try {
                await _service.DeleteCollectionAsync(id);
                }
            catch (InvalidOperationException) {
                return NotFound();
                }
            return RedirectToAction(nameof(Collections));
            }
        }
    }