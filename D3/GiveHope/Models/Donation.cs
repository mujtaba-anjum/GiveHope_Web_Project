namespace GiveHope.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public string DonorId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CampaignTitle { get; set; }
        public string NgoName { get; set; }
        public string DonorName { get; set; }
    }
}
