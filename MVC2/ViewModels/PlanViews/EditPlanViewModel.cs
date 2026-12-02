using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.PlanViews
{
    public class EditPlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200,MinimumLength = 5, ErrorMessage ="Description length must be between 5 and 200")]
        public string Description { get; set; }
        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1,365,ErrorMessage = "DurationDays must be between 1 and 365")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "price must be greater than 0")]
        [Display(Name = " Price (EGP)")]
        public decimal Price { get; set; }

    }
}
