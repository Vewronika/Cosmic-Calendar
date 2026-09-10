using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Mappings;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        public EventService(IEventRepository eventRepository) { _eventRepository = eventRepository; }
        public async Task<IReadOnlyList<EventDTO>> GetUpcomingEventsAsync()
        {
            IReadOnlyList<Event> upcomingEvents = await _eventRepository.GetUpcomingEventsAsync();

            return upcomingEvents.Select(e => e.ToDTO()).ToList();
        }

        public async Task<EventDTO> GetEventsByIdAsync(ulong EventId)
        {
            Event eventById = await _eventRepository.GetEventsByIdAsync(EventId);

            return eventById.ToDTO();
        }
    }
}
