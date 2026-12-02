using BanVeTau.Constants;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>Quản lý vé (nhân viên bán vé + quản trị).</summary>
    [Authorize(Roles = AppRoles.AdminOrStaff)]
    public class TicketsController : BaseController
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService) => _ticketService = ticketService;

        public IActionResult Index(TicketFilterViewModel filter) => View(filter);

        /// <summary>Ajax: trả về Partial View bảng vé theo bộ lọc + phân trang.</summary>
        [HttpGet]
        public async Task<IActionResult> List(TicketFilterViewModel filter)
        {
            var tickets = await _ticketService.GetPagedAsync(filter, PageSize);
            return PartialView("_List", tickets);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _ticketService.CancelAsync(id, CurrentUserId!, isStaff: true);
            return JsonFromResult(result);
        }
    }
}
