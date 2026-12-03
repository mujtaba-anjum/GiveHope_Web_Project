using GiveHope.Models;

namespace GiveHope.Repositories
{
    public interface INgoRepository : IRepository<Ngo>
    {
        Task<Ngo> GetByUserIdAsync(string userId);
        Task<IEnumerable<Ngo>> GetByStatusAsync(string status);
        Task<int> SetStatusAsync(int id, string status);
    }
}
