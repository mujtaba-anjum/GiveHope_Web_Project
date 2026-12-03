using Dapper;
using GiveHope.Data;
using GiveHope.Models;
using GiveHope.Repositories;
using GiveHope.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace GiveHope.Services
{
    public interface IDashboardService
    {
        Task<DashboardStats> GetStatsAsync();
        Task<List<Campaign>> GetTopCampaignsAsync();

        void ClearCache();
    }

    public class DashboardService : IDashboardService
    {
        private const string StatsKey = "dashboard-stats";
        private const string TopKey = "dashboard-top-campaigns";
        private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

        private const string StatsSql = @"SELECT
            (SELECT COUNT(*) FROM AspNetUsers) AS TotalUsers,
            (SELECT COUNT(*) FROM Ngos WHERE Status = 'Approved') AS VerifiedNgos,
            (SELECT COUNT(*) FROM Ngos WHERE Status = 'Pending') AS PendingNgos,
            (SELECT COUNT(*) FROM Campaigns) AS TotalCampaigns,
            (SELECT COUNT(*) FROM Campaigns WHERE Status = 'Active') AS ActiveCampaigns,
            (SELECT ISNULL(SUM(RaisedAmount), 0) FROM Campaigns) AS TotalRaised";

        private readonly IMemoryCache _cache;
        private readonly DapperContext _context;
        private readonly ICampaignRepository _campaigns;

        public DashboardService(IMemoryCache cache, DapperContext context, ICampaignRepository campaigns)
        {
            _cache = cache;
            _context = context;
            _campaigns = campaigns;
        }

        public async Task<DashboardStats> GetStatsAsync()
        {
            return await _cache.GetOrCreateAsync(StatsKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = Lifetime;

                using (var connection = _context.CreateConnection())
                {
                    return await connection.QuerySingleAsync<DashboardStats>(StatsSql);
                }
            });
        }

        public async Task<List<Campaign>> GetTopCampaignsAsync()
        {
            return await _cache.GetOrCreateAsync(TopKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = Lifetime;
                return (await _campaigns.GetTopAsync(5)).ToList();
            });
        }

        public void ClearCache()
        {
            _cache.Remove(StatsKey);
            _cache.Remove(TopKey);
        }
    }
}
