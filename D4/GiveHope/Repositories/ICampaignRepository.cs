using GiveHope.Models;

namespace GiveHope.Repositories
{
    public interface ICampaignRepository : IRepository<Campaign>
    {
        Task<IEnumerable<Campaign>> GetPublicAsync(string term = null);

        Task<IEnumerable<Campaign>> GetByNgoAsync(int ngoId);
        Task<IEnumerable<Campaign>> GetTopAsync(int count);
        Task<int> SetStatusAsync(int id, string status);
    }
}
