
using Gymcoreprojectfinal;
using GymMangment.DAL.Data.DataSeeding;
using GymMangment.DAL.Data.Dbcontext;
using GymMangment.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.PL
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(
            this WebApplication app,
            CancellationToken ct = default)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<gymdbcontext>();

            var logger = scope.ServiceProvider
                .GetRequiredService<ILogger<Program>>();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var pending = await dbContext.Database.GetPendingMigrationsAsync(ct);

            if (pending.Any())
            {
                logger.LogInformation("Applying pending migrations...");
                await dbContext.Database.MigrateAsync(ct);
            }

            await GymDataSeeding.SeedDataAsync(app.Services, ct);

            await IdentityDataSeeding.SeedIdentityDataAsync(
                roleManager, userManager, logger, ct);
        }
    }
}
