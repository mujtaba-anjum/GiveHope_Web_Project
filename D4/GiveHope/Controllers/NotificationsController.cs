using GiveHope.Models;
using GiveHope.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    [Authorize(Roles = "Admin,NGO")]
    public class NotificationsController : Controller
    {
        private readonly INotificationRepository _notifications;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationsController(
            INotificationRepository notifications,
            UserManager<ApplicationUser> userManager)
        {
            _notifications = notifications;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead()
        {
            await _notifications.MarkAllReadAsync(_userManager.GetUserId(User));
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            await _notifications.ClearAsync(_userManager.GetUserId(User));
            return Json(new { success = true });
        }
    }
}
