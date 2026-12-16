namespace GymMangment.DAL.Data.Models
{
    public class Plan : baseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Membership> planmember { get; set; } = new List<Membership>();

    }
}
