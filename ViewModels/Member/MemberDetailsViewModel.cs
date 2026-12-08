namespace GymSystem_backend.ViewModels.Member
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string Address { get; set; }
        public string DateOfBirth { get; set; }
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
