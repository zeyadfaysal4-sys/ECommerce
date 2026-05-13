using ECommerce.ViewModels;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            //var applicationUserVM = new ApplicationUserVM();

            //applicationUserVM.Name = user.Name;
            //applicationUserVM.Email = user.Email;
            //applicationUserVM.PhoneNumber = user.PhoneNumber;
            //applicationUserVM.Address = user.Address;

            var applicationUserVM = user.Adapt<ApplicationUserVM>();

            return View(applicationUserVM);
        }
        public async Task<IActionResult> UpdateProfile(ApplicationUserVM applicationUserVM)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            user.Name = applicationUserVM.Name;
            user.PhoneNumber = applicationUserVM.PhoneNumber;
            user.Address = applicationUserVM.Address;
            var result =  await _userManager.UpdateAsync(user);
            if(!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                TempData["Error-Notification"] = errors;

                return View(nameof(Index), applicationUserVM);
            }
            else
            {
                TempData["Success-Notification"] = "User updated Successfully ";
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> UpdatePassword(ApplicationUserVM applicationUserVM)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var result = await _userManager.ChangePasswordAsync(user, applicationUserVM.CurrentPassword, applicationUserVM.NewPassword);
            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                TempData["Error-Notification"] = errors;

                return View(nameof(Index), applicationUserVM);
            }
            else
            {
                TempData["Success-Notification"] = "Password cahnge Successfully ";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
