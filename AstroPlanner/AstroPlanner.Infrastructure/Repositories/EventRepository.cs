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

        public async Task<Event?> GetEventByIdAsync(ulong eventId)
            => await _context.Events.FirstOrDefaultAsync(e => e.EventId == eventId);


        public async Task AddEventAsync(Event e) 
            => await _context.Events.AddAsync(e);

        public async Task<DateTime?> GetLatestEventStartTimeAsync(params EventTypes[] types)
        {
            return await _context.Events
                .Where(e => types.Contains(e.EventType))
                .MaxAsync(e => (DateTime?)e.StartTime);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);
        
    }
}
