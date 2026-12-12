using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using System.Text.Json;

namespace GymSystem_backend.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string SeedPath, CancellationToken ct = default)
        {
            if (!dbContext.Plans.Any())
            {
                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", SeedPath);
                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred while seeding data: {ex.Message}");

                }
            }
        }

    
    public static IEnumerable<T> LoadDataFromJsonFile<T>(string FileName, string FolderPath)
        {
            var filePath = Path.Combine(FolderPath, FileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData, options) ?? [];
        }
    }
}
