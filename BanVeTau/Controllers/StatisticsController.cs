using BanVeTau.Constants;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>Thống kê, báo cáo doanh thu - lọc theo tuần / tháng.</summary>
    [Authorize(Roles = AppRoles.AdminOrStaff)]
    public class StatisticsController : BaseController
    {
        private readonly IStatisticsService _service;

        public StatisticsController(IStatisticsService service) => _service = service;

        public IActionResult Index() => View();

        /// <summary>Ajax (Fetch API) lấy số liệu dạng JSON để vẽ biểu đồ.</summary>
        [HttpGet]
        public async Task<IActionResult> Data(string period = "week", DateTime? date = null)
        {
            var report = await _service.GetReportAsync(period, date ?? AppClock.Today);
            return Json(report);
        }
    }
}
