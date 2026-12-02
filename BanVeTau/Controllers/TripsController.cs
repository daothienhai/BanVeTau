using BanVeTau.Constants;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BanVeTau.Controllers
{
    /// <summary>Quản lý chuyến tàu / lịch trình (CRUD + hủy chuyến) - chỉ Admin.</summary>
    [Authorize(Roles = AppRoles.Admin)]
    public class TripsController : BaseController
    {
        private readonly ITripService _service;
        private readonly IRouteService _routeService;
        private readonly ITrainService _trainService;

        public TripsController(ITripService service, IRouteService routeService, ITrainService trainService)
        {
            _service = service;
            _routeService = routeService;
            _trainService = trainService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Routes = new SelectList(await _routeService.GetAllAsync(), "Id", "Name");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> List(string? keyword, int? routeId, DateTime? date, int page = 1)
        {
            var data = await _service.GetPagedAsync(keyword, routeId, date, page, PageSize);
            return PartialView("_List", data);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var trip = await _service.GetItemAsync(id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        private async Task<IActionResult> FormView(TripInput input)
        {
            var routes = (await _routeService.GetAllAsync()).Where(r => r.IsActive || r.Id == input.TrainRouteId);
            var trains = (await _trainService.GetAllAsync()).Where(t => t.IsActive || t.Id == input.TrainId);
            ViewBag.Routes = new SelectList(routes, "Id", "Name");
            ViewBag.Trains = new SelectList(trains.Select(t => new { t.Id, Text = $"{t.Code} - {t.Name} ({t.TotalSeats} ghế)" }), "Id", "Text");
            return View("Form", input);
        }

        [HttpGet]
        public Task<IActionResult> Create() => FormView(new TripInput());

        [HttpPost]
        public async Task<IActionResult> Create(TripInput input)
        {
            if (!ModelState.IsValid) return await FormView(input);

            var trip = new Trip();
            input.ApplyTo(trip);
            trip.Status = TripStatus.Open;
            var result = await _service.CreateAsync(trip);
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
            var trip = await _service.GetByIdAsync(id);
            if (trip == null) return NotFound();
            return await FormView(TripInput.FromEntity(trip));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TripInput input)
        {
            if (id != input.Id) return BadRequest();
            if (!ModelState.IsValid) return await FormView(input);

            var trip = await _service.GetByIdAsync(id);
            if (trip == null) return NotFound();

            var currentStatus = trip.Status;
            input.ApplyTo(trip);
            trip.Status = currentStatus;   // trạng thái chỉ đổi qua chức năng "Hủy chuyến"

            var result = await _service.UpdateAsync(trip);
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

        [HttpPost]
        public async Task<IActionResult> Cancel(int id) => JsonFromResult(await _service.CancelTripAsync(id));
    }
}
