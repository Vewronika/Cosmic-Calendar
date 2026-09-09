using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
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
        public async Task<List<EventDTO>> GetUpcomingEventsAsync()
        {
            List<Event> upcomingEvents = await _eventRepository.GetUpcomingEventsAsync();

            List<EventDTO> eventsDTO = new List<EventDTO>(); 

            foreach(Event e in upcomingEvents)
            {
                eventsDTO.Add(new EventDTO{
                    Name = e.Name,
                    Description = e.Description,
                    EventType = e.EventType,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    PeakTime = e.PeakTime,
                    ///////////////// ADD EVENT OBJECTS 
                });
            }

            return eventsDTO;
        }
    }
}
