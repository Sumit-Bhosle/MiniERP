using MiniERP.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace MiniERP.Web.Data
{
    public static class IdentitySeed
    {
        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            try
            {
                //  Create Roles (idempotent)
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!await roleManager.RoleExistsAsync("User"))
                {
                    await roleManager.CreateAsync(new IdentityRole("User"));
                }

                // Create Admin User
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

                    var createResult = await userManager.CreateAsync(adminUser, adminPassword);

                    if (createResult.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                }

                // Assign existing user as Admin (safe)
                var existingUser = await userManager.FindByEmailAsync("sumitbhosle98@gmail.com");

                if (existingUser != null && !await userManager.IsInRoleAsync(existingUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(existingUser, "Admin");
                }
            }
            catch (Exception ex)
            {
                //CRITICAL: Never crash app on seed failure
                Console.WriteLine("⚠ Identity seeding skipped:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
