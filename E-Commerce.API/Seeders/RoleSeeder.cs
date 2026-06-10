using E_Commerce.DAL;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.API
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(RoleManager<ApplicationRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(
                    new ApplicationRole
                    {
                        Name = "Admin",
                        Description = "System Administrator"
                    });
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(
                    new ApplicationRole
                    {
                        Name = "User",
                        Description = "Customer User"
                    });
            }

        }

    }
}