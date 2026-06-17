using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using DriveHub.Models;
using System.Threading.Tasks;

namespace DriveHub.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Create Customer role
            if (!await roleManager.RoleExistsAsync("Customer"))
            {
                await roleManager.CreateAsync(new IdentityRole("Customer"));
            }

            // Create Admin role
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Seed admin secret code if not exists
            if (!context.AdminSettings.Any(s => s.SettingKey == "AdminSecretCode"))
            {
                context.AdminSettings.Add(new AdminSetting
                {
                    SettingKey = "AdminSecretCode",
                    SettingValue = "AMTECH-26",
                    UpdatedAt = DateTime.Now
                });
                await context.SaveChangesAsync();
            }
        }
    }
}