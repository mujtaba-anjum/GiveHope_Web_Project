using GiveHope.Models;

namespace GiveHope.ViewModels
{
    public class DonorDashboardViewModel
    {
        public List<Donation> Donations { get; set; } = new List<Donation>();
        public List<Campaign> Campaigns { get; set; } = new List<Campaign>();
        public decimal TotalDonated { get; set; }
    }

    public class NgoDashboardViewModel
    {
        public Ngo Ngo { get; set; }
        public List<Campaign> Campaigns { get; set; } = new List<Campaign>();
        public decimal TotalRaised { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public List<Ngo> PendingNgos { get; set; } = new List<Ngo>();
        public List<Ngo> ApprovedNgos { get; set; } = new List<Ngo>();
        public List<Campaign> Campaigns { get; set; } = new List<Campaign>();
        public decimal TotalRaised { get; set; }
    }
}
