using GiveHope.Models;

namespace GiveHope.ViewModels
{
    public class DashboardStats
    {
        public int TotalUsers { get; set; }
        public int VerifiedNgos { get; set; }
        public int PendingNgos { get; set; }
        public int TotalCampaigns { get; set; }
        public int ActiveCampaigns { get; set; }
        public decimal TotalRaised { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public List<Ngo> PendingNgos { get; set; } = new List<Ngo>();
    }

    public class AdminNgosViewModel
    {
        public List<Ngo> Ngos { get; set; } = new List<Ngo>();
        public string Status { get; set; }
    }

    public class AdminCampaignsViewModel
    {
        public List<Campaign> Campaigns { get; set; } = new List<Campaign>();
    }

    public class AdminUserRow
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsLocked { get; set; }
    }

    public class DonationFilter
    {
        public int? CampaignId { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public class AdminDonationsViewModel
    {
        public DonationFilter Filter { get; set; } = new DonationFilter();
        public List<Donation> Donations { get; set; } = new List<Donation>();
        public List<Campaign> CampaignOptions { get; set; } = new List<Campaign>();
        public decimal Total { get; set; }
    }
}
