using GiveHope.Models;

namespace GiveHope.ViewModels
{
    public class NotificationBellViewModel
    {
        public List<Notification> Items { get; set; } = new List<Notification>();
        public int Unread { get; set; }
    }
}
