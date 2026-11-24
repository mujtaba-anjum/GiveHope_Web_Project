using GiveHope.Models;

namespace GiveHope.Repositories
{
    public interface INgoRepository
    {
        Task<int> AddAsync(Ngo ngo);
        Task<Ngo> GetByUserIdAsync(string userId);
        Task<IEnumerable<Ngo>> GetByStatusAsync(string status);
        Task<int> SetStatusAsync(int id, string status);
    }
}
