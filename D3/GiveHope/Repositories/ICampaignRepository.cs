using GiveHope.Models;

namespace GiveHope.Repositories
{
    public interface ICampaignRepository
    {
        Task<IEnumerable<Campaign>> GetAllAsync(string term = null);
        Task<Campaign> GetByIdAsync(int id);
        Task<IEnumerable<Campaign>> GetByNgoAsync(int ngoId);
        Task<int> AddAsync(Campaign campaign);
    }
}
