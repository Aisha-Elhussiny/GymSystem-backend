using System.ComponentModel.DataAnnotations;

namespace GymSystem_backend.ViewModels.Account
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Enter valid Email")]
        public string Email { get; set; }
    }
}
