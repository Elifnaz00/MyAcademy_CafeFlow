using CafeFlow.Entities.Concrete;
using CafeFlow.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true &&
                User.IsInRole("Admin"))
            {
                return RedirectToAction(
                    "Index", "Dashboard",
                    new { area = "Admin" });
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager
                .FindByEmailAsync(model.Email.Trim());

            if (user == null ||
                !user.IsActive ||
                !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Giriş bilgileri geçersiz.");

                return View(model);
            }

            var result = await _signInManager
                .PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return RedirectToAction(
                    "Index", "Dashboard",
                    new { area = "Admin" });
            }

            ModelState.AddModelError(
                string.Empty,
                result.IsLockedOut
                    ? "Hesabınız geçici olarak kilitlendi."
                    : "Giriş bilgileri geçersiz.");

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}