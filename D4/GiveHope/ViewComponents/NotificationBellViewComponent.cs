using GiveHope.Models;
using GiveHope.Repositories;
using GiveHope.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.ViewComponents
{
    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly INotificationRepository _notifications;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationBellViewComponent(
            INotificationRepository notifications,
            UserManager<ApplicationUser> userManager)
        {
            _notifications = notifications;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(UserClaimsPrincipal);

            return View(new NotificationBellViewModel
            {
                Items = (await _notifications.GetLatestAsync(userId, 10)).ToList(),
                Unread = await _notifications.CountUnreadAsync(userId)
            });
        }
    }
}
