namespace GiveHope.Models
{
    public class Ngo
    {
        public int Id { get; set; }
        public string UserId { get; set; }           
        public string Name { get; set; }
        public string RegistrationNumber { get; set; }
        public string City { get; set; }
        public string Status { get; set; } = "Pending";   
        public DateTime CreatedAt { get; set; }
    }
}
