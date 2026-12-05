using MVC2.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.TrainerViews
{
    public class UpdateTrainerViewModel
    {
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Building Number is required")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Name can only contain letters amd spaces")]
        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "city msut be between 2 and 100 characters")]
        public string Street { get; set; }
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters amd spaces")]
        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "city msut be between 2 and 100 characters")]
        public string City { get; set; }
        public Speciality Speciality { get; set; }

    }
}
