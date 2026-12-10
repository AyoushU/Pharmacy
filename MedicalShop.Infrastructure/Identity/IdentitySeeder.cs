using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedicalShop.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Create Roles
            string[] roles = { "Admin", "Staff" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }

            // Admin credentials from configuration
            var email = configuration["AdminUser:Email"];
            var password = configuration["AdminUser:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Admin credentials are not configured.");
            }

            // Find existing admin using old email
            var admin = await userManager.FindByEmailAsync(
                "admin@test.com");

            if (admin != null)
            {
                admin.Email = email;
                admin.UserName = email;
                admin.FullName = "System Admin";

                var updateResult = await userManager.UpdateAsync(admin);

                if (!updateResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            updateResult.Errors.Select(x => x.Description)));
                }

                // Reset password
                var token = await userManager.GeneratePasswordResetTokenAsync(admin);

                var passwordResult = await userManager.ResetPasswordAsync(
                    admin, token, password);

                if (!passwordResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            passwordResult.Errors.Select(x => x.Description)));
                }
            }
            else
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "System Admin",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(admin, password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
                }
            }
        }
    }
}