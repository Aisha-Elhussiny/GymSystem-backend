using System.ComponentModel.DataAnnotations;

namespace GymSystem_backend.ViewModels.MemberShip
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Member is required")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [Required(ErrorMessage = "Plan is required")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime ?StartDate { get; set; }
    }
}
