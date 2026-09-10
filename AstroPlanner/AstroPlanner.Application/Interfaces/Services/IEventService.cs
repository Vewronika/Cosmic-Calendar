using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Services
{
    public interface IEventService
    {
        Task<IReadOnlyList<EventDTO>> GetUpcomingEventsAsync();

        Task<EventDTO> GetEventsByIdAsync(ulong EventId);
    }
}
