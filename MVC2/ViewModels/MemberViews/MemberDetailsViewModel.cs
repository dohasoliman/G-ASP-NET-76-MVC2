using MVC2.Entities;

namespace MVC2.ViewModels.MemberViews
{
    public class MemberDetailsViewModel : MemberViewModel
    {
       public string DateOfBirth { get; set; }
       public string Address { get; set; }

        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }

    }
}
