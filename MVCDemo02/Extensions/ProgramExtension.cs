using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.DataSeeding;
using MVCDemo03.Entities.Identity;

namespace MVCDemo03.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var gymdbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending = (await gymdbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation($"Apply {pending.Count} migrations");
                await gymdbContext.Database.MigrateAsync();
            }
            //var seedPath = @"C:\Users\youssef\source\repos\MVCDemo02\MVCDemo02\MVCDemo03\wwwroot\files";
            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.SeedAsync(gymdbContext, seedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await IdentityDataSeeding.SeedIdentityAsync(userManager ,roleManager,logger);

        }
    }
}
