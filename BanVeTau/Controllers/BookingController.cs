using BanVeTau.Constants;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>
    /// Đặt vé: khách hàng đặt online, nhân viên/quản trị bán vé tại quầy.
    /// </summary>
    [Authorize]
    public class BookingController : BaseController
    {
        private readonly ITripService _tripService;
        private readonly ITicketService _ticketService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingController(ITripService tripService, ITicketService ticketService, UserManager<ApplicationUser> userManager)
        {
            _tripService = tripService;
            _ticketService = ticketService;
            _userManager = userManager;
        }

        private bool IsCounterSale => User.IsInRole(AppRoles.Staff) || User.IsInRole(AppRoles.Admin);

        [HttpGet]
        public async Task<IActionResult> Create(int tripId)
        {
            var trip = await _tripService.GetItemAsync(tripId);
            if (trip == null) return NotFound();

            if (!trip.CanBook)
            {
                SetAlert("Chuyến tàu này không còn mở bán.", "warning");
                return RedirectToAction("Index", "Home");
            }

            var model = new BookingViewModel
            {
                Trip = trip,
                IsCounterSale = IsCounterSale,
                Input = new BookingInput { TripId = tripId }
            };

            if (IsCounterSale)
            {
                model.Input.PaymentMethod = PaymentMethod.Cash;
            }
            else
            {
                // Khách hàng: điền sẵn họ tên, SĐT từ tài khoản
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    model.Input.PassengerName = user.FullName;
                    model.Input.PassengerPhone = user.PhoneNumber ?? string.Empty;
                }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind(Prefix = "Input")] BookingInput input)
        {
            var trip = await _tripService.GetItemAsync(input.TripId);
            if (trip == null) return NotFound();

            var model = new BookingViewModel { Trip = trip, Input = input, IsCounterSale = IsCounterSale };
            if (!ModelState.IsValid) return View(model);

            // Khách tự đặt -> gắn CustomerId ; bán tại quầy -> gắn SoldById
            var result = IsCounterSale
                ? await _ticketService.BookAsync(input, customerId: null, staffId: CurrentUserId)
                : await _ticketService.BookAsync(input, customerId: CurrentUserId, staffId: null);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            SetAlert(result.Message);
            return RedirectToAction(nameof(Ticket), new { code = result.Data!.TicketCode });
        }

        /// <summary>Ajax (Fetch API): trả về JSON danh sách ghế đã bán để vẽ sơ đồ ghế.</summary>
        [HttpGet]
        public async Task<IActionResult> Seats(int tripId)
        {
            var seatMap = await _tripService.GetSeatMapAsync(tripId);
            if (seatMap == null) return NotFound();
            return Json(seatMap);
        }

        /// <summary>Xem/in vé theo mã vé.</summary>
        [HttpGet]
        public async Task<IActionResult> Ticket(string code)
        {
            var ticket = await _ticketService.GetByCodeAsync(code);
            if (ticket == null) return NotFound();

            // Khách hàng chỉ xem được vé của mình (chống truy cập trái phép qua URL)
            if (!IsCounterSale && ticket.CustomerId != CurrentUserId) return Forbid();

            return View(ticket);
        }
    }
}
