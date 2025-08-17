using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.App.Seeds
{
    public static class DbUserSeeder
    {
        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var context = serviceProvider.GetRequiredService<AppDbContext>();

            // 1. إنشاء رول Admin لو مش موجود
            var adminRole = await roleManager.FindByNameAsync("Admin");
            if (adminRole == null)
            {
                adminRole = new AppRole { Name = "Admin"};
                await roleManager.CreateAsync(adminRole);
            }

            // 2. إنشاء الأدمن
            var adminEmail = "admin@system.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    FullName = "Admin",
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin@123"); // باسورد افتراضي

                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            //// 3. إضافة كل الصلاحيات للرول Admin كـ Claims
            //var allPermissions = context.Permissions.Select(p => p.Name).ToList();
            //var roleClaims = await roleManager.GetClaimsAsync(adminRole);

            //foreach (var permission in allPermissions)
            //{
            //    if (!roleClaims.Any(c => c.Type == "Permission" && c.Value == permission))
            //    {
            //        await roleManager.AddClaimAsync(adminRole, new Claim("Permission", permission));
            //    }
            //}
        }
    }

}
