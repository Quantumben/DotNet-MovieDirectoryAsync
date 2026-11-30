using Microsoft.AspNetCore.Identity;
using MovieDirectoryAsync.Models;
using MovieDirectoryAsync.Security;

namespace MovieDirectoryAsync.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, bool seedDevelopmentAdmin)
    {
        var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = services
            .GetRequiredService<
                UserManager<ApplicationUser>>();

        string[] roles =
        {
            AppRoles.Admin,
            AppRoles.Member
        };

        foreach (string role in roles)
        {
            bool exists = await roleManager
                .RoleExistsAsync(role);

            if (!exists)
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                EnsureSucceeded(result);
            }
        }

        if (!seedDevelopmentAdmin)
        {
            return;
        }

        string? email = configuration["AdminUser:Email"];

        string? password = configuration["AdminUser:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var admin = await userManager
            .FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,

                Email = email,

                FullName = "Movie Administrator",

                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager
                .CreateAsync(admin, password);

            EnsureSucceeded(createResult);

            var roleResult = await userManager
                .AddToRolesAsync(admin, roles);

            EnsureSucceeded(roleResult);
        }
        else if (!await userManager
            .IsInRoleAsync(admin, AppRoles.Admin))
        {
            throw new InvalidOperationException(
                "Admin email already belongs to a non-admin account. " +
                "Use a fresh development administrator email.");
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        string errors = string.Join("; ", result.Errors.Select(e => e.Description));

        throw new InvalidOperationException(errors);
    }
}