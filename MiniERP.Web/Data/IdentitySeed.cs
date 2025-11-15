using MiniERP.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace MiniERP.Web.Data
{
    public static class IdentitySeed
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Create Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));


            // 2. Create Admin User
            var adminEmail = "admin@erp.com";
            var adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, adminPassword);
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Assign selected user as Admin
            var existingUser = await userManager.FindByEmailAsync("sumitbhosle98@gmail.com");
            if (existingUser != null)
            {
                await userManager.AddToRoleAsync(existingUser, "Admin");
            }

        }
    }
}
