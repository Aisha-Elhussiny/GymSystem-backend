using System.ComponentModel.DataAnnotations;

namespace GymSystem_backend.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        [Display(Name = "Price(EGP")]
        public decimal Price { get; set; }
        [Range(1, 365,ErrorMessage ="Duration Must Be Between 1 And 365 Days")]
        [Required(ErrorMessage = "Duration is required")]
        public int DurationDays { get; set; }
        public DateTime UpdatedAt { get; internal set; }
    }
}
