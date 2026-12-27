using AstroPlanner.Api;
using AstroPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;

namespace AstroPlanner.ApiTests
{
    public class EventControllerApiTests
    {
        private readonly HttpClient _client;
        public EventControllerApiTests()
        {
            var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptorsToRemove = services.Where(d =>
                        d.ServiceType == typeof(AstroPlannerDbContext) ||
                        d.ServiceType == typeof(DbContextOptions<AstroPlannerDbContext>) ||
                        d.ServiceType.Name.Contains("DbContextOptions") ||
                        d.ServiceType.FullName?.Contains("IDbContextOptionsConfiguration") == true
                    ).ToList();

                    foreach (var descriptor in descriptorsToRemove)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddDbContext<AstroPlannerDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("UserTestDb");
                    });


                });
            });
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AstroPlannerDbContext>();
                db.Database.EnsureCreated();
            }

            _client = factory.CreateClient();
        }


        [Fact]
        public async Task GetUpcomingEvents_ShouldReturn200_WhenGetEvents()
        {
            var response = await _client.GetAsync("api/events");

            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        }
    }
}
