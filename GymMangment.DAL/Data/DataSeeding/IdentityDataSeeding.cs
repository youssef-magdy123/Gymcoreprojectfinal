using GymMangment.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GymMangment.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            CancellationToken ct = default)
        {
            string[] roles = ["Admin", "superadmain"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserWithRoleAsync(
                userManager,
                logger,
                email: "admin@gmail.com",
                userName: "youssefmagdy",
                firstName: "youssef",
                lastName: "magdy",
                phone: "01000000000",
                password: "Admin@123",
                role: "Admin");

            await EnsureUserWithRoleAsync(
                userManager,
                logger,
                email: "admin2@gmail.com",
                userName: "kerlsmagdy",
                firstName: "kerols",
                lastName: "magdy",
                phone: "01000000001",
                password: "kerols@123",
                role: "superadmain");

            logger.LogInformation("Identity data seeding completed successfully.");
        }

        private static async Task EnsureUserWithRoleAsync(
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            string email,
            string userName,
            string firstName,
            string lastName,
            string phone,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    UserName = userName,
                    PhoneNumber = phone,
                    EmailConfirmed = true,
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        logger.LogError("User Creation Error ({Email}): {Error}", email, error.Description);
                    }
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

        public static async Task SeedIdentityDataAsync(IServiceProvider services, IConfiguration configuration, CancellationToken ct = default)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityDataSeeding");

            await SeedIdentityDataAsync(roleManager, userManager, logger, ct);
        }
    }
}
