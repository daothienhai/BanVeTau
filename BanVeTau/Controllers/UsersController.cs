using BanVeTau.Constants;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BanVeTau.Controllers
{
    /// <summary>Quản lý người dùng và phân quyền (Admin). Dùng UserManager của Identity.</summary>
    [Authorize(Roles = AppRoles.Admin)]
    public class UsersController : BaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager) => _userManager = userManager;

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> List(string? keyword, string? role, int page = 1)
        {
            IQueryable<ApplicationUser> query = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(role) && AppRoles.All.Contains(role))
            {
                var userIdsInRole = (await _userManager.GetUsersInRoleAsync(role)).Select(u => u.Id).ToList();
                query = query.Where(u => userIdsInRole.Contains(u.Id));
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim();
                query = query.Where(u => u.FullName.Contains(k) || u.Email!.Contains(k) || u.PhoneNumber!.Contains(k));
            }

            var users = await PaginatedList<ApplicationUser>.CreateAsync(query.OrderBy(u => u.Email), page, PageSize);

            var items = new List<UserItemViewModel>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                items.Add(new UserItemViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    PhoneNumber = u.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? string.Empty,
                    IsLocked = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.Now,
                    CreatedAt = u.CreatedAt
                });
            }

            ViewBag.CurrentUserId = CurrentUserId;
            return PartialView("_List", new PaginatedList<UserItemViewModel>(items, users.TotalCount, users.PageIndex, PageSize));
        }

        [HttpGet]
        public IActionResult Create() => View(new UserCreateViewModel());

        [HttpPost]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (!AppRoles.All.Contains(model.Role))
                ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ");
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, model.Role);
            SetAlert($"Đã tạo tài khoản {user.Email} ({AppRoles.DisplayName(model.Role)}).");
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Ajax POST: đổi vai trò người dùng (mỗi người 1 vai trò).</summary>
        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string role)
        {
            if (!AppRoles.All.Contains(role))
                return JsonFromResult(ServiceResult.Fail("Vai trò không hợp lệ."));
            if (id == CurrentUserId)
                return JsonFromResult(ServiceResult.Fail("Không thể tự đổi vai trò của chính mình."));

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return JsonFromResult(ServiceResult.Fail("Không tìm thấy người dùng."));

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, role);
            // Cập nhật SecurityStamp để cookie cũ của người dùng hết hiệu lực -> quyền mới có hiệu lực
            await _userManager.UpdateSecurityStampAsync(user);

            return JsonFromResult(ServiceResult.Success($"Đã chuyển {user.Email} sang vai trò {AppRoles.DisplayName(role)}."));
        }

        /// <summary>Ajax POST: khóa / mở khóa tài khoản.</summary>
        [HttpPost]
        public async Task<IActionResult> ToggleLock(string id)
        {
            if (id == CurrentUserId)
                return JsonFromResult(ServiceResult.Fail("Không thể tự khóa tài khoản của chính mình."));

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return JsonFromResult(ServiceResult.Fail("Không tìm thấy người dùng."));

            bool isLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now;
            if (isLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                return JsonFromResult(ServiceResult.Success($"Đã mở khóa tài khoản {user.Email}."), new { locked = false });
            }

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            await _userManager.UpdateSecurityStampAsync(user);   // đăng xuất người dùng khỏi các phiên đang mở
            return JsonFromResult(ServiceResult.Success($"Đã khóa tài khoản {user.Email}."), new { locked = true });
        }
    }
}
