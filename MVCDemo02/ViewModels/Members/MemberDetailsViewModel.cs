namespace MVCDemo03.ViewModels.Members
{
    public class MemberDetailsViewModel :MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        //Current [Active or Upcoming membership]
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string?  MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }

    }
}
