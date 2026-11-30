using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels
{
    public class EditPlanViewModel
    {
        [Required(ErrorMessage = "Plan Name is required")]
        public string PlanName { get; set; }
        public string Description { get; set; }
        [Range(1,365)]
        public int DurationDays { get; set; }
        public decimal Price { get; set; }

    }
}
