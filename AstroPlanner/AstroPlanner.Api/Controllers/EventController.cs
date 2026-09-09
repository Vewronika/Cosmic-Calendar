using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AstroPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : Controller
    {
        private readonly IEventService _eventService;

        public EventController(IEventService eventService) => _eventService = eventService;

        [HttpGet]
        public async Task<IActionResult> GetUpcomingEvents()
        {
            List<EventDTO> events = await _eventService.GetUpcomingEventsAsync();

            return Ok(events);
        }
    }
}
