using GiveHope.Models;
using GiveHope.ViewModels;

namespace GiveHope.Repositories
{
    public interface IDonationRepository : IRepository<Donation>
    {
        Task<decimal> DonateAsync(Donation donation);

        Task<IEnumerable<Donation>> GetByDonorAsync(string donorId);
        Task<IEnumerable<Donation>> GetByNgoAsync(int ngoId);

        Task<IEnumerable<Donation>> SearchAsync(DonationFilter filter);

        Task<bool> HasDonationsAsync(int campaignId);
    }
}
