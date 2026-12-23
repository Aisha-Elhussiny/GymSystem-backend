using System.ComponentModel.DataAnnotations;

namespace GymSystem_backend.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required (ErrorMessage = "Email is Required")]
        [EmailAddress (ErrorMessage ="Enter valid Email")]
      public  string Email { get; set; }

        [Required (ErrorMessage = "Password is required ")]
        [DataType (DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; } 
    }
}
