using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();

        foreach (var roleName in new[] { "Admin", "User" })
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded && !await roleManager.RoleExistsAsync(roleName))
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not create the '{roleName}' role: {errors}");
            }
        }

        var adminUsername = configuration["Identity:Admin:Username"]?.Trim().ToLowerInvariant();
        var adminPassword = configuration["Identity:Admin:Password"];
        if (string.IsNullOrWhiteSpace(adminUsername) && string.IsNullOrWhiteSpace(adminPassword))
            return;

        if (string.IsNullOrWhiteSpace(adminUsername) || string.IsNullOrWhiteSpace(adminPassword))
            throw new InvalidOperationException(
                "Both Identity:Admin:Username (an email) and Identity:Admin:Password must be configured to seed an admin.");

        var admin = await userManager.FindByNameAsync(adminUsername);
        if (admin is null)
        {
            // Username = email
            admin = new AppUser { UserName = adminUsername, Email = adminUsername, FullName = "Administrator" };
            var userResult = await userManager.CreateAsync(admin, adminPassword);
            if (!userResult.Succeeded)
            {
                var errors = string.Join(", ", userResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not create the configured admin user: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not assign the Admin role: {errors}");
            }
        }
    }
}