using System.ComponentModel.DataAnnotations;

namespace GiveHope.ViewModels
{

    public class DonateViewModel
    {
        public int CampaignId { get; set; }

        [Required]
        [Range(typeof(decimal), "100", "1000000", ErrorMessage = "Amount must be between Rs. 100 and Rs. 1,000,000.")]
        public decimal Amount { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public bool IsAnonymous { get; set; }
    }
}
