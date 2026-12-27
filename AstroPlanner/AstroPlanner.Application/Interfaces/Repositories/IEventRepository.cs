using System;
using System.Collections.Generic;
using System.Text;
using AstroPlanner.Domain;
using System.Threading.Tasks;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface IEventRepository
    {
        Task<IReadOnlyList<Event>> GetUpcomingEventsAsync();

        Task<Event?> GetEventByIdAsync(ulong eventId);
        Task AddEventAsync(Event e);
        Task<DateTime?> GetLatestEventStartTimeAsync(params EventTypes[] types);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
