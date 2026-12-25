namespace GymMangment.BLL.viewmodels.memberviewmodel
{
    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Photo { get; set; }
        public string? PlanName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string MembershipStartDate { get; set; } = "N/A";
        public string MembershipEndDate { get; set; } = "N/A";
        public string Address { get; set; } = string.Empty;
    }
}
