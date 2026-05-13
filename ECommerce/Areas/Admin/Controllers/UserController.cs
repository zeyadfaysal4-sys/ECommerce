using ECommerce.Utiltes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE},{CD.ADMIN_ROLE}")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var user = _userManager.Users;
            return View(user);
        }
        public async Task<IActionResult> LockUnLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if(user is null)
            {
                return NotFound();
            }

            bool issuperadmin = await _userManager.IsInRoleAsync(user, CD.SUPER_ADMIN_ROLE);
            if(issuperadmin)
            {
                TempData["Error-Notification"] = "You Cant Lock SuperAdmin !!!";
                return RedirectToAction(nameof(Index));
            }

            if (user.LockoutEnd is null || DateTime.UtcNow>user.LockoutEnd)
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTime.UtcNow.AddMinutes(2));
                TempData["Success-Notification"] = "User locked successfully";

            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                TempData["Success-Notification"] = "User unlocked successfully";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
