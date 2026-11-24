using GiveHope.Models;

namespace GiveHope.Repositories
{
    public interface IDonationRepository
    {
        Task<decimal> AddAsync(Donation donation);
        Task<IEnumerable<Donation>> GetByDonorAsync(string donorId);
        Task<IEnumerable<Donation>> GetByNgoAsync(int ngoId);
    }
}
