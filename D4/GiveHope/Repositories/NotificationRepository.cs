using Dapper;
using GiveHope.Data;
using GiveHope.Models;

namespace GiveHope.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(DapperContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Notification>> GetLatestAsync(string userId, int count)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Notification>(
                    "SELECT TOP (@Count) * FROM Notifications WHERE UserId = @UserId ORDER BY CreatedAt DESC, Id DESC",
                    new { UserId = userId, Count = count });
            }
        }

        public async Task<int> CountUnreadAsync(string userId)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Notifications WHERE UserId = @UserId AND IsRead = 0",
                    new { UserId = userId });
            }
        }

        public async Task MarkAllReadAsync(string userId)
        {
            using (var connection = Context.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "UPDATE Notifications SET IsRead = 1 WHERE UserId = @UserId", new { UserId = userId });
            }
        }

        public async Task ClearAsync(string userId)
        {
            using (var connection = Context.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "DELETE FROM Notifications WHERE UserId = @UserId", new { UserId = userId });
            }
        }
    }
}
