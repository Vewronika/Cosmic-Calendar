using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;
using AstroPlanner.Application.Interfaces.Repositories;

namespace AstroPlanner.Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AstroPlannerDbContext _context;
        public EventRepository(AstroPlannerDbContext context)
        {
            _context = context;
        }
        public async Task<IReadOnlyList<Event>> GetUpcomingEventsAsync() 
            => await _context.Events.Where(e => e.StartTime >= DateTime.UtcNow).ToListAsync();


        public async Task<Event> GetEventsByIdAsync(ulong EventId)
        {
            var @event = await _context.Events.Where(e => e.EventId == EventId).FirstOrDefaultAsync();

            return @event ?? throw new KeyNotFoundException($"Event with ID {EventId} was not found.");
        }


    }
}
