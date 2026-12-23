using GymSystem_backend.Contexts;
using GymSystem_backend.DataSeeding;
using GymSystem_backend.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend
{
    public static class ProgramExtension
    {

        public static async Task<WebApplication> MigrateAndSeed(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(
                app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, folderPath);
           var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await IdentityDataSeeding.IdentitySeedAsync(userManager , roleManager);
            return app;
        }

    }
}
