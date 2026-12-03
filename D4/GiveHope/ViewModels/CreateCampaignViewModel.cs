using System.ComponentModel.DataAnnotations;

namespace GiveHope.ViewModels
{
    public class CreateCampaignViewModel
    {
        [Required(ErrorMessage = "Please enter a title.")]
        [StringLength(150)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please choose a category.")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Please enter the target amount.")]
        [Range(typeof(decimal), "1000", "100000000", ErrorMessage = "Target must be at least Rs. 1,000.")]
        [Display(Name = "Target amount (Rs.)")]
        public decimal TargetAmount { get; set; }

        [Required(ErrorMessage = "Please choose a deadline.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Deadline { get; set; }

        [Required(ErrorMessage = "Please write a short description.")]
        [StringLength(1000)]
        public string Description { get; set; }
    }
}
