using GymSystem_backend.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymSystem_backend.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManager)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!userManager.Users.Any())
            {
                var SuperAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01012341234"
                };
                var result = await userManager.CreateAsync(SuperAdmin , "P@ssw0rd");
                if(result.Succeeded)
                     await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");

                var Admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "front@gym.com",
                    PhoneNumber = "01012341222"

                };

                 result = await userManager.CreateAsync(Admin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(Admin, "Admin");



                var user = new ApplicationUser()
                {
                    FirstName = "Aish",
                    LastName = "Ahmed",
                    UserName = "AishaAhmed",
                    Email = "aasshhelhussiny@gmail.com",
                    PhoneNumber = "01012341111"
                };


                result = await userManager.CreateAsync(user, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");
            }

        }
    }
}
