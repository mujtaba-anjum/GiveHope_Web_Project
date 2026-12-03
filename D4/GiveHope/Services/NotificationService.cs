using GiveHope.Hubs;
using GiveHope.Models;
using GiveHope.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace GiveHope.Services
{
    public interface INotificationService
    {
        Task NotifyAdminsAsync(string title, string message, string type = "info");
        Task NotifyUserAsync(string userId, string title, string message, string type = "info");
    }

    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;
        private readonly INotificationRepository _notifications;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationService(
            IHubContext<NotificationHub> hub,
            INotificationRepository notifications,
            UserManager<ApplicationUser> userManager)
        {
            _hub = hub;
            _notifications = notifications;
            _userManager = userManager;
        }

        public async Task NotifyAdminsAsync(string title, string message, string type = "info")
        {
            foreach (var admin in await _userManager.GetUsersInRoleAsync("Admin"))
            {
                await SaveAsync(admin.Id, title, message, type);
            }

            await _hub.Clients.Group(NotificationHub.AdminGroup)
                .SendAsync("ReceiveNotification", Build(title, message, type));
        }

        public async Task NotifyUserAsync(string userId, string title, string message, string type = "info")
        {
            if (string.IsNullOrEmpty(userId))
            {
                return;
            }

            await SaveAsync(userId, title, message, type);

            await _hub.Clients.User(userId)
                .SendAsync("ReceiveNotification", Build(title, message, type));
        }

        private Task SaveAsync(string userId, string title, string message, string type)
        {
            return _notifications.AddAsync(new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type
            });
        }

        private static object Build(string title, string message, string type)
        {
            return new { title, message, type, time = DateTime.Now.ToString("dd MMM, HH:mm") };
        }
    }
}
