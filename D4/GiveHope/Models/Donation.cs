using System.ComponentModel.DataAnnotations.Schema;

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

        [NotMapped]
        public string CampaignTitle { get; set; }

        [NotMapped]
        public string NgoName { get; set; }

        [NotMapped]
        public string DonorName { get; set; }
    }
}
