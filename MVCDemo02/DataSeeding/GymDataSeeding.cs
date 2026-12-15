using Azure.Core.Serialization;
using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVCDemo03.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext gymDbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try 
            {
                if (!await gymDbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json",seedFilesPath);
                    if(plans.Count>0)
                    {
                        gymDbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} plans");
                    }
                }
                if(gymDbContext.ChangeTracker.HasChanges())
                    await gymDbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex) 
            {
                logger.LogError(ex, "Gym data seeding failed");
                throw;
            }
        }
        private static List<T> LoadDataFromJsonFile<T>(string fileName , string folderPath)
        {
            var filePath=Path.Combine(folderPath, fileName);

            if(!File.Exists(filePath))
                throw new FileNotFoundException($"seed data file not found : {filePath}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ??[];
        }

    }
}
