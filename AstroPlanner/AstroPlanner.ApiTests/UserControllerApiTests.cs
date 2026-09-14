using AstroPlanner.Infrastructure;
using Azure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace AstroPlanner.ApiTests
{
    public class UserControllerApiTests
    {
        private readonly HttpClient _client;
        public record RegistrationResponse(string Message);
        public UserControllerApiTests()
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
        public async Task RegisterUser_ShouldReturn201()
        {
            var request = new
            {
                Name = "Test",
                Email = "ValidEmail@email.com",
                Password = "Password123!",
                AutoLocation = true,
            };

            var response = await _client.PostAsJsonAsync("api/users/register", request);
            Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<RegistrationResponse>();
            Assert.NotNull(result);
            Assert.Equal("User registered successfully.", result.Message);

        }
    }
}
