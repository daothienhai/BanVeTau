using BanVeTau.Constants;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>Quản lý ga tàu (CRUD) - chỉ Admin.</summary>
    [Authorize(Roles = AppRoles.Admin)]
    public class StationsController : BaseController
    {
        private readonly IStationService _service;

        public StationsController(IStationService service) => _service = service;

        // GET: /Stations  (khung trang; bảng dữ liệu được nạp bằng Ajax)
        public IActionResult Index(string? keyword) => View(model: keyword);

        // GET: /Stations/List?keyword=&page=  -> Partial View
        [HttpGet]
        public async Task<IActionResult> List(string? keyword, int page = 1)
        {
            var data = await _service.GetPagedAsync(keyword, page, PageSize);
            return PartialView("_List", data);
        }

        [HttpGet]
        public IActionResult Create() => View("Form", new StationInput());

        [HttpPost]
        public async Task<IActionResult> Create(StationInput input)
        {
            if (!ModelState.IsValid) return View("Form", input);

            var station = new Station();
            input.ApplyTo(station);
            var result = await _service.CreateAsync(station);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View("Form", input);
            }
            SetAlert(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var station = await _service.GetByIdAsync(id);
            if (station == null) return NotFound();
            return View("Form", StationInput.FromEntity(station));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, StationInput input)
        {
            if (id != input.Id) return BadRequest();
            if (!ModelState.IsValid) return View("Form", input);

            var station = await _service.GetByIdAsync(id);
            if (station == null) return NotFound();

            input.ApplyTo(station);
            var result = await _service.UpdateAsync(station);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View("Form", input);
            }
            SetAlert(result.Message);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Stations/Delete/5  (Ajax, trả JSON)
        [HttpPost]
        public async Task<IActionResult> Delete(int id) => JsonFromResult(await _service.DeleteAsync(id));

        // Remote Validation: kiểm tra trùng mã ngay khi nhập (Ajax tự động của jQuery Validation)
        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> CheckCode(string code, int id) =>
            Json(!await _service.CodeExistsAsync(code ?? string.Empty, id));
    }
}
