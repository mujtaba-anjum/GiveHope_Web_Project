using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GiveHope.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public const string AdminGroup = "Admins";

        public override async Task OnConnectedAsync()
        {
            if (Context.User != null && Context.User.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);
            }

            await base.OnConnectedAsync();
        }
    }
}
