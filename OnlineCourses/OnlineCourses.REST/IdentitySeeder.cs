using Microsoft.AspNetCore.Identity;
using OnlineCourses.Infrastructure.Models;

namespace OnlineCourses.REST;

internal static class IdentitySeeder
{
    public const string DefaultAdminEmail = "admin@onlinecourses.local";
    public const string DefaultAdminPassword = "Admin#12345";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await userManager.FindByEmailAsync(DefaultAdminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = DefaultAdminEmail,
                Email = DefaultAdminEmail,
                EmailConfirmed = true,
                FullName = "Адміністратор",
                RegisteredAt = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(admin, DefaultAdminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    "Не вдалося створити admin-користувача: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
            await userManager.AddToRoleAsync(admin, Roles.Admin);
    }
}
