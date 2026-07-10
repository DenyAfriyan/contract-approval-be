using ContractApprovalBE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ContractApprovalBE.Services;

public static class IdentitySeeder
{
    public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<AdminUserOptions>>().Value;

        var existingUser = await userManager.FindByEmailAsync(options.Email);
        if (existingUser is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = options.Username,
            Email = options.Email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, options.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to seed admin user: {errors}");
        }
    }
}
