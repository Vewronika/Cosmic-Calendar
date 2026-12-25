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
                try
                {
                    var context = services.GetRequiredService<AstroPlannerDbContext>();
                    await context.Database.MigrateAsync();
                    await DataSeeder.SeedSpaceObjectsAsync(context);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding SpaceObject initial data.");
                }
            }
        }
    }
}
