using System.Diagnostics;
using System.Text.Json;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BanVeTau.Controllers
{
    public class HomeController : BaseController
    {
        private const string SessionKeyLastSearch = "LastSearch";   // Session (server)
        private const string CookieKeyRecentRoute = "RecentRoute";  // Cookie (trình duyệt)

        private readonly ITripService _tripService;
        private readonly IStationService _stationService;

        public HomeController(ITripService tripService, IStationService stationService)
        {
            _tripService = tripService;
            _stationService = stationService;
        }

        /// <summary>Trang chủ: form tìm chuyến. Điền sẵn điều kiện lần trước từ Session hoặc Cookie.</summary>
        public async Task<IActionResult> Index()
        {
            var model = new TripSearchViewModel();

            // 1. Ưu tiên Session (còn trong phiên làm việc)
            var json = HttpContext.Session.GetString(SessionKeyLastSearch);
            if (!string.IsNullOrEmpty(json))
            {
                model = JsonSerializer.Deserialize<TripSearchViewModel>(json) ?? model;
                if (model.TravelDate.HasValue && model.TravelDate.Value.Date < AppClock.Today)
                    model.TravelDate = null;
            }
            // 2. Hết phiên thì đọc Cookie (lưu 7 ngày) để nhớ ga đi/ga đến
            else if (Request.Cookies.TryGetValue(CookieKeyRecentRoute, out var cookie))
            {
                var parts = cookie.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out var f) && int.TryParse(parts[1], out var t))
                {
                    model.FromStationId = f;
                    model.ToStationId = t;
                }
            }

            await LoadStationsAsync();
            return View(model);
        }

        /// <summary>
        /// Ajax: tìm chuyến tàu, trả về Partial View (HTML) để chèn vào trang không cần tải lại.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search(TripSearchViewModel search)
        {
            var trips = await _tripService.SearchAsync(search.FromStationId, search.ToStationId, search.TravelDate);

            // Lưu điều kiện tìm kiếm vào Session
            HttpContext.Session.SetString(SessionKeyLastSearch, JsonSerializer.Serialize(search));

            // Lưu ga đi - ga đến vào Cookie 7 ngày
            if (search.FromStationId.HasValue && search.ToStationId.HasValue)
            {
                Response.Cookies.Append(CookieKeyRecentRoute, $"{search.FromStationId}-{search.ToStationId}",
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.Now.AddDays(7),
                        HttpOnly = true,
                        IsEssential = true,
                        SameSite = SameSiteMode.Lax
                    });
            }

            return PartialView("_TripResults", trips);
        }

        private async Task LoadStationsAsync()
        {
            var stations = await _stationService.GetAllAsync();
            ViewBag.Stations = new SelectList(stations, "Id", "Name");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>Trang thông báo lỗi theo mã HTTP (404, 403...).</summary>
        [Route("Home/StatusCode/{code:int}")]
        public IActionResult StatusCodePage(int code)
        {
            var model = new ErrorViewModel { StatusCode = code };
            switch (code)
            {
                case 404:
                    model.Title = "Không tìm thấy trang";
                    model.Message = "Trang bạn yêu cầu không tồn tại hoặc đã bị xóa.";
                    break;
                case 403:
                    model.Title = "Không có quyền truy cập";
                    model.Message = "Bạn không có quyền thực hiện chức năng này.";
                    break;
                case 400:
                    model.Title = "Yêu cầu không hợp lệ";
                    model.Message = "Yêu cầu gửi lên không hợp lệ (có thể phiên làm việc đã hết hạn). Vui lòng tải lại trang.";
                    break;
            }
            Response.StatusCode = code;
            return View("Error", model);
        }
    }
}
