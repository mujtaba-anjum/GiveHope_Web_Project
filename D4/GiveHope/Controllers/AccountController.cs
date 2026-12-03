using GiveHope.Models;
using GiveHope.Repositories;
using GiveHope.Services;
using GiveHope.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly INgoRepository _ngos;
        private readonly IDashboardService _dashboard;
        private readonly INotificationService _notifications;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            INgoRepository ngos,
            IDashboardService dashboard,
            INotificationService notifications)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _ngos = ngos;
            _dashboard = dashboard;
            _notifications = notifications;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToRoleHome(CurrentRole());
            }

            return View(new RegisterViewModel { Role = "Donor" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Role != "Donor" && model.Role != "NGO")
            {
                ModelState.AddModelError("Role", "Please choose Donor or NGO.");
            }

            if (model.Role == "NGO" && string.IsNullOrWhiteSpace(model.RegistrationNumber))
            {
                ModelState.AddModelError("RegistrationNumber", "NGO registration number is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                City = model.City
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, model.Role);

            if (model.Role == "NGO")
            {
                await _ngos.AddAsync(new Ngo
                {
                    UserId = user.Id,
                    Name = model.FullName,
                    RegistrationNumber = model.RegistrationNumber,
                    City = model.City,
                    Status = "Pending"
                });

                await _notifications.NotifyAdminsAsync(
                    "New NGO registered",
                    model.FullName + " (" + model.City + ") is waiting for approval.",
                    "ngo");
            }

            _dashboard.ClearCache();

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToRoleHome(model.Role);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToRoleHome(CurrentRole());
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Your account has been locked by the admin.");
                return View(model);
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            var roles = await _userManager.GetRolesAsync(user);
            return RedirectToRoleHome(roles.FirstOrDefault());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private string CurrentRole()
        {
            if (User.IsInRole("Admin")) return "Admin";
            if (User.IsInRole("NGO")) return "NGO";
            if (User.IsInRole("Donor")) return "Donor";
            return null;
        }

        private IActionResult RedirectToRoleHome(string role)
        {
            switch (role)
            {
                case "Admin": return RedirectToAction("Index", "Admin");
                case "NGO": return RedirectToAction("Index", "Ngo");
                case "Donor": return RedirectToAction("Index", "Donor");
                default: return RedirectToAction("Index", "Home");
            }
        }
    }
}
