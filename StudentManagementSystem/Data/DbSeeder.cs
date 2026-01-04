using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            var userManager = service.GetService<UserManager<IdentityUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();

            // 1. Roles Create karein
            string[] roleNames = { "SuperAdmin", "Admin" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Super Admin Create karein
            var superAdmin = new IdentityUser { UserName = "superadmin@kiet.edu", Email = "superadmin@kiet.edu", EmailConfirmed = true };
            if (await userManager.FindByEmailAsync(superAdmin.Email) == null)
            {
                await userManager.CreateAsync(superAdmin, "Admin@123"); // Password
                await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            }

            // 3. Admin Create karein
            var admin = new IdentityUser { UserName = "admin@kiet.edu", Email = "admin@kiet.edu", EmailConfirmed = true };
            if (await userManager.FindByEmailAsync(admin.Email) == null)
            {
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}