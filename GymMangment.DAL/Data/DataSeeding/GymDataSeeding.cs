using GymMangment.DAL.Data.Dbcontext;
using GymMangment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GymMangment.DAL.Data.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedDataAsync(IServiceProvider serviceProvider, CancellationToken ct = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<gymdbcontext>();

            if ((await dbContext.Database.GetPendingMigrationsAsync(ct)).Any())
            {
                await dbContext.Database.MigrateAsync(ct);
            }

            if (!await dbContext.Categories.AnyAsync(ct))
            {
                await dbContext.Categories.AddRangeAsync(
                    new Category { categoryName = "cardio" },
                    new Category { categoryName = "strength" },
                    new Category { categoryName = "yoga" },
                    new Category { categoryName = "boxing" },
                    new Category { categoryName = "crossfit" }
                );
                await dbContext.SaveChangesAsync(ct);
            }

            if (!await dbContext.Plans.AnyAsync(ct))
            {
                await dbContext.Plans.AddRangeAsync(
                    new Plan
                    {
                        Name = "Basic Plan",
                        Description = "Full access to gym equipment and locker rooms for 1 month.",
                        DurationDays = 30,
                        Price = 500m,
                        IsActive = true
                    },
                    new Plan
                    {
                        Name = "Standard Plan",
                        Description = "3-month gym membership including group cardio and strength sessions.",
                        DurationDays = 90,
                        Price = 1300m,
                        IsActive = true
                    },
                    new Plan
                    {
                        Name = "Premium Plan",
                        Description = "6-month all-access membership including all classes and health tracking.",
                        DurationDays = 180,
                        Price = 2400m,
                        IsActive = true
                    },
                    new Plan
                    {
                        Name = "Annual VIP Plan",
                        Description = "Full year unlimited access to all sessions, classes, and priority booking.",
                        DurationDays = 365,
                        Price = 4500m,
                        IsActive = true
                    }
                );
                await dbContext.SaveChangesAsync(ct);
            }
        }
    }
}
