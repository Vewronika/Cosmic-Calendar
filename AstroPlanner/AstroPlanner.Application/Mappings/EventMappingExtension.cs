using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AstroPlanner.Application.Mappings
{
    public static class EventMappingExtension
    {
        public static EventDTO ToDTO(this Event e)
        {
            return new EventDTO
            {
                EventId = e.EventId,
                Name = e.Name, 
                Description = e.Description,
                EventType = e.EventType,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                PeakTime = e.PeakTime,
                EventObjects = e.EventObjects.Select(e => e.ToDTO()).ToList(),
            };
        }
    }
}
