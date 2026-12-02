using BanVeTau.Constants;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>Vé của tôi (dành cho khách hàng).</summary>
    [Authorize(Roles = AppRoles.Customer)]
    public class MyTicketsController : BaseController
    {
        private readonly ITicketService _ticketService;

        public MyTicketsController(ITicketService ticketService) => _ticketService = ticketService;

        public async Task<IActionResult> Index()
        {
            var tickets = await _ticketService.GetByCustomerAsync(CurrentUserId!);
            return View(tickets);
        }

        /// <summary>Ajax POST: khách tự hủy vé. Token chống CSRF gửi trong header.</summary>
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _ticketService.CancelAsync(id, CurrentUserId!, isStaff: false);
            return JsonFromResult(result);
        }
    }
}
