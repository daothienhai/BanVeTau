using System.Security.Claims;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Controllers
{
    /// <summary>
    /// Lớp Controller cơ sở chứa các hàm dùng chung (tránh lặp code - nguyên tắc DRY).
    /// </summary>
    public abstract class BaseController : Controller
    {
        protected const int PageSize = 10;

        /// <summary>Id người dùng đang đăng nhập (lấy từ Claims của cookie xác thực).</summary>
        protected string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>Lưu thông báo vào TempData để hiển thị ở trang kế tiếp (sau Redirect).</summary>
        protected void SetAlert(string message, string type = "success")
        {
            TempData["AlertMessage"] = message;
            TempData["AlertType"] = type;
        }

        /// <summary>Chuyển ServiceResult thành JSON thống nhất cho Ajax.</summary>
        protected JsonResult JsonFromResult(ServiceResult result, object? data = null) =>
            Json(new JsonResponseViewModel { Success = result.Succeeded, Message = result.Message, Data = data });
    }
}
