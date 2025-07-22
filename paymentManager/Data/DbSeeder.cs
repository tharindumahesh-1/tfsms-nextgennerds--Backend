// Data/DbSeeder.cs

using Microsoft.AspNetCore.Identity;
using paymentManager.Models; // Your AppUser model

namespace paymentManager.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
        {
            // Get the required services from the service provider
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Define the roles you want in your application
            string[] roleNames = { "full-admin", "transport-administrator", "floor-manager", "public-user" };

            // Create roles if they don't already exist
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // --- SEED THE SUPER ADMIN ---

            // Check if the admin user already exists
            if (await userManager.FindByEmailAsync("admin@gmail.com") == null)
            {
                // Create the new admin user
                var user = new AppUser
                {
                    UserName = "admin@gmail.com",
                    Email = "admin@gmail.com",
                    firstName = "Super",
                    lastName = "Admin",
                    MobileNo = "1234567890",
                    EmailConfirmed = true // Important for Identity
                };

                // Create the user with the temporary password
                var result = await userManager.CreateAsync(user, "admin@123");

                if (result.Succeeded)
                {
                    // Assign the 'full-admin' role to the new user
                    await userManager.AddToRoleAsync(user, "full-admin");
                }
            }
        }
    }
}