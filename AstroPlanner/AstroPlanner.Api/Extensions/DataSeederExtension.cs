using AstroPlanner.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AstroPlanner.Api.Extensions
{
    public static class DataSeederExtension
    {
        public static async Task ApplyMigrationsAndSeedAsync(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();
                var context = services.GetRequiredService<AstroPlannerDbContext>();

                try
                {
                    if (context.Database.IsRelational())
                        await context.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    logger.LogCritical(ex, "Database migration failed; the API cannot start.");
                    throw;
                }

                try
                {
                    await DataSeeder.SeedSpaceObjectsAsync(context);
                }
                catch (Exception ex)
                {
                    logger.LogCritical(ex, "Required space-object seeding failed; the API cannot start.");
                    throw;
                }
            }
        }
    }
}
