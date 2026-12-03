using GiveHope.Models;

namespace GiveHope.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetLatestAsync(string userId, int count);
        Task<int> CountUnreadAsync(string userId);
        Task MarkAllReadAsync(string userId);
        Task ClearAsync(string userId);
    }
}
