using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Authorization
{
    public static class DefaultRolesAndPermissionsSeeder
    {
        public static async Task SeedAsync(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var adminRoleName = "Admin";

            if (!await roleManager.RoleExistsAsync(adminRoleName))
            {
                var role = new ApplicationRole
                {
                    Name = adminRoleName,
                    Description = "System Administrator"
                };

                await roleManager.CreateAsync(role);

                var permissions = typeof(Permissions)
                    .GetNestedTypes()
                    .SelectMany(t => t.GetFields())
                    .Select(f => f.GetValue(null)?.ToString());

                foreach (var permission in permissions)
                {
                    await roleManager.AddClaimAsync(
                        role,
                        new Claim("Permission", permission));
                }
            }

            var adminEmail = "admin@library.com";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true,
                    IsActive = true
                };

                await userManager.CreateAsync(user, "Admin@123");
                await userManager.AddToRoleAsync(user, adminRoleName);
            }
        }
    }
}

