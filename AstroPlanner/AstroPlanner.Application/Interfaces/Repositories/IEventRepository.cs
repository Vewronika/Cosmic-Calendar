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
        //Task<IReadOnlyList<Event>> GetEventsByIdAsync(ulong EventId);
    }
}
