using AstroPlanner.Api;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace AstroPlanner.ApiTests
{
    public class EventControllerApiTests
    {
        private readonly HttpClient _client;
        public EventControllerApiTests()
        {
            var factory = new WebApplicationFactory<Program>();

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
