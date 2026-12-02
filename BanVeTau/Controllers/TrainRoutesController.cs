using BanVeTau.Constants;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BanVeTau.Controllers
{
    /// <summary>Quản lý tuyến tàu (CRUD) - chỉ Admin.</summary>
    [Authorize(Roles = AppRoles.Admin)]
    public class TrainRoutesController : BaseController
    {
        private readonly IRouteService _service;
        private readonly IStationService _stationService;

        public TrainRoutesController(IRouteService service, IStationService stationService)
        {
            _service = service;
            _stationService = stationService;
        }

        public IActionResult Index(string? keyword) => View(model: keyword);

        [HttpGet]
        public async Task<IActionResult> List(string? keyword, int page = 1)
        {
            var data = await _service.GetPagedAsync(keyword, page, PageSize);
            return PartialView("_List", data);
        }

        private async Task<IActionResult> FormView(RouteInput input)
        {
            var stations = await _stationService.GetAllAsync();   // lấy từ cache
            ViewBag.Stations = new SelectList(stations, "Id", "Name");
            return View("Form", input);
        }

        [HttpGet]
        public Task<IActionResult> Create() => FormView(new RouteInput());

        [HttpPost]
        public async Task<IActionResult> Create(RouteInput input)
        {
            if (!ModelState.IsValid) return await FormView(input);

            var route = new TrainRoute();
            input.ApplyTo(route);
            var result = await _service.CreateAsync(route);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return await FormView(input);
            }
            SetAlert(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var route = await _service.GetByIdAsync(id);
            if (route == null) return NotFound();
            return await FormView(RouteInput.FromEntity(route));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, RouteInput input)
        {
            if (id != input.Id) return BadRequest();
            if (!ModelState.IsValid) return await FormView(input);

            var route = await _service.GetByIdAsync(id);
            if (route == null) return NotFound();

            input.ApplyTo(route);
            var result = await _service.UpdateAsync(route);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return await FormView(input);
            }
            SetAlert(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id) => JsonFromResult(await _service.DeleteAsync(id));

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> CheckCode(string code, int id) =>
            Json(!await _service.CodeExistsAsync(code ?? string.Empty, id));
    }
}
