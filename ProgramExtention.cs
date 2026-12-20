using GymSystem_backend.Contexts;
using GymSystem_backend.DataSeeding;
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

            return app;
        }

    }
}
