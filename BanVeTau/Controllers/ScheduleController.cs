using BanVeTau.Helpers;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BanVeTau.Controllers
{
    /// <summary>
    /// Lịch trình chạy tàu công khai. Minh họa Response Caching (Bài 9):
    /// - Trang HTML: cache phía trình duyệt 60 giây.
    /// - API JSON: cache dùng chung tại server (ResponseCaching middleware) theo từng ngày/tuyến.
    /// </summary>
    public class ScheduleController : BaseController
    {
        private readonly ITripService _tripService;
        private readonly IRouteService _routeService;

        public ScheduleController(ITripService tripService, IRouteService routeService)
        {
            _tripService = tripService;
            _routeService = routeService;
        }

        [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]
        public async Task<IActionResult> Index()
        {
            var routes = await _routeService.GetAllAsync();
            ViewBag.Routes = new SelectList(routes.Where(r => r.IsActive), "Id", "Name");
            return View();
        }

        /// <summary>
        /// GET /Schedule/Data?date=2025-12-01&amp;routeId=1 -> JSON lịch trình (gọi bằng Fetch API).
        /// Cache-Control: public, max-age=60 ; mỗi bộ tham số date/routeId được cache riêng.
        /// </summary>
        [HttpGet]
        [ResponseCache(CacheProfileName = "Public60", VaryByQueryKeys = new[] { "date", "routeId" })]
        public async Task<IActionResult> Data(DateTime? date, int? routeId)
        {
            var day = (date ?? AppClock.Today).Date;
            var trips = await _tripService.GetScheduleAsync(day, routeId);

            return Json(new
            {
                date = DisplayHelper.DateText(day),
                generatedAt = AppClock.Now.ToString("HH:mm:ss"),   // để thấy khi nào dữ liệu được lấy từ cache
                trips = trips.Select(t => new
                {
                    t.TripId,
                    t.TripCode,
                    t.TrainCode,
                    t.RouteName,
                    t.FromStation,
                    t.ToStation,
                    departure = DisplayHelper.DateTimeText(t.DepartureTime),
                    arrival = DisplayHelper.DateTimeText(t.ArrivalTime),
                    duration = DisplayHelper.Duration(t.DepartureTime, t.ArrivalTime),
                    price = DisplayHelper.Money(t.TicketPrice),
                    t.AvailableSeats,
                    t.TotalSeats,
                    status = t.Status == Models.Entities.TripStatus.Cancelled ? "Đã hủy"
                           : t.DepartureTime <= AppClock.Now ? "Đã khởi hành" : "Đang mở bán",
                    t.CanBook
                })
            });
        }
    }
}
