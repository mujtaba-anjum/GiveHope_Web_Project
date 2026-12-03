using System.ComponentModel.DataAnnotations.Schema;

namespace GiveHope.Models
{
    public class Campaign
    {
        public int Id { get; set; }
        public int NgoId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal RaisedAmount { get; set; }
        public DateTime Deadline { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public string NgoName { get; set; }

        [NotMapped]
        public string NgoStatus { get; set; }

        [NotMapped]
        public int Percent
        {
            get
            {
                if (TargetAmount <= 0) return 0;
                return (int)Math.Min(100, RaisedAmount * 100 / TargetAmount);
            }
        }
    }
}
