namespace GymMangment.DAL.Data.Models
{
    public class Plan : baseEntity
    {
        public string Name { get; set; } 
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Membership> planmember { get; set; }

    }
}
