using AstroPlanner.Domain;
using AstroPlanner.Infrastructure;
using AstroPlanner.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Xunit;
using System;

namespace AstroPlanner.Tests
{
    public class EventRepositoryUnitTests
    {
        [Fact]
        public async Task GetLatestEventStartTimeAsync_TypeConjunction_ShouldReturnNull()
        {
            var options = new DbContextOptionsBuilder<AstroPlannerDbContext>()
                .UseInMemoryDatabase(databaseName: "EventTestDatabase_" + Guid.NewGuid().ToString())
                .Options;

            using (var context = new AstroPlannerDbContext(options))
            {
                var repository = new EventRepository(context);

                DateTime? latestTime = await repository.GetLatestEventStartTimeAsync(EventTypes.Conjunction);

                Assert.Null(latestTime);
            }
        }
    }
}
