using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Domain;
using Microsoft.AspNetCore.Mvc;

namespace AstroPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventController(IEventService eventService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUpcomingEvents()
        {
            IReadOnlyList<EventDTO> events = await eventService.GetUpcomingEventsAsync();

            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(ulong id)
        {
            EventDTO eventById = await eventService.GetEventByIdAsync(id);

            return Ok(eventById);
        }
    }
}
