using BanVeTau.Constants;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>Quản lý đoàn tàu (CRUD) - chỉ Admin.</summary>
    [Authorize(Roles = AppRoles.Admin)]
    public class TrainsController : BaseController
    {
        private readonly ITrainService _service;

        public TrainsController(ITrainService service) => _service = service;

        public IActionResult Index(string? keyword) => View(model: keyword);

        [HttpGet]
        public async Task<IActionResult> List(string? keyword, int page = 1)
        {
            var data = await _service.GetPagedAsync(keyword, page, PageSize);
            return PartialView("_List", data);
        }

        [HttpGet]
        public IActionResult Create() => View("Form", new TrainInput());

        [HttpPost]
        public async Task<IActionResult> Create(TrainInput input)
        {
            if (!ModelState.IsValid) return View("Form", input);

            var train = new Train();
            input.ApplyTo(train);
            var result = await _service.CreateAsync(train);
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
            var train = await _service.GetByIdAsync(id);
            if (train == null) return NotFound();
            return View("Form", TrainInput.FromEntity(train));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainInput input)
        {
            if (id != input.Id) return BadRequest();
            if (!ModelState.IsValid) return View("Form", input);

            var train = await _service.GetByIdAsync(id);
            if (train == null) return NotFound();

            input.ApplyTo(train);
            var result = await _service.UpdateAsync(train);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View("Form", input);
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
