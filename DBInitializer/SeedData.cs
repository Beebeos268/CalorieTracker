using CalorieTracker.Models;
using Microsoft.AspNetCore.Identity;

namespace CalorieTracker.DBInitializer
{


    public static class SeedData
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role)) // <--- Nhớ await
                {
                    await roleManager.CreateAsync(new IdentityRole(role)); // <--- Nhớ await
                }
                
            }

            var adminEmail = "admin@calorietracker.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new AppUser
                {
                    UserName = "admin_vip",
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(newAdmin, "AdminVIP@123");
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }
    }
}