using Microsoft.AspNetCore.Identity;
using MVCDemo03.Entities.Identity;

namespace MVCDemo03.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(UserManager<ApplicationUser>userManager , RoleManager<IdentityRole>roleManager,ILogger logger)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if(!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser
                {
                    FirstName = "Youssef",
                    LastName = "Mohamed",
                    UserName = "YoussefMohamed",
                    Email = "ym6603158@gmail.com",
                    PhoneNumber = "01013214456",

                };

                var admin01 = new ApplicationUser
                {
                    FirstName = "Mariam",
                    LastName = "Mohamed",
                    UserName = "MariamMohamed",
                    Email = "Mariamgmail.com",
                    PhoneNumber = "01013315856",

                };

                var admin02 = new ApplicationUser
                {
                    FirstName = "Amaira",
                    LastName = "Mohamed",
                    UserName = "AmairaMohamed",
                    Email = "Amairagmail.com",
                    PhoneNumber = "01126315ó7796",

                };

                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                var result01 = await userManager.CreateAsync(admin01, "P@ssw0rd");
                if (result01.Succeeded) await userManager.AddToRoleAsync(admin01, "Admin");

                var result02 = await userManager.CreateAsync(admin02, "P@ssw0rd");
                if (result02.Succeeded) await userManager.AddToRoleAsync(admin02, "Admin");

                logger.LogInformation("Users seeded successfully");
            }
        }
    }
}
