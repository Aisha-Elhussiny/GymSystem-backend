using GymSystem_backend.Entities.Identity;
using GymSystem_backend.MailHelpers;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem_backend.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IMailService mailService;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager ,
            IMailService mailService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mailService = mailService;
        }
        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);

            var user = await userManager.FindByEmailAsync(login.Email);
            if (user is not null)
            {

                var result = await signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, " This account is locked , Try again later");
                    return View(login);
                }

            }

            ModelState.AddModelError(string.Empty, " Invalid Email or Password");
            return View(login);


        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
                return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

               var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);

                await mailService.SendEmailAsync(new MailHelpers.Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password ",
                    Body = EmailTemplates.ResetPassword(user.FirstName , resetLink)
                });

            }

            return RedirectToAction("CheckYourInbox");
        }



        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }



        [HttpGet]
         public IActionResult ResetPassword(string email , string token )
        {

            if (email is null || token is null) return BadRequest();
            return View(new ResetPasswordViewModel() { Email = email , Token = token });
        }

        [HttpPost]

        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction("Login");

            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded) 
                {
                TempData["SuccessMessage "] = " Password changed successfully";
                return RedirectToAction("Login");
            }
            foreach(var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }

            return View(model);
        }





    }
}
