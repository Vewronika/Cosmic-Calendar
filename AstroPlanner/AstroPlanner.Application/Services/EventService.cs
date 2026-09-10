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
            IReadOnlyList<Event> upcomingEvents = 
                await _eventRepository.GetUpcomingEventsAsync();

            return [.. upcomingEvents.Select(e => e.ToDTO())];
        }

        public async Task<EventDTO> GetEventsByIdAsync(ulong EventId)
        {
            Event @event = await _eventRepository.GetEventsByIdAsync(EventId) 
                ?? throw new KeyNotFoundException($"Event with ID {EventId} was not found.");

            return @event.ToDTO();
        }
    }
}
