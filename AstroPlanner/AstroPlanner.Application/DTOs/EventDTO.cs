using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class EventDTO
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public EventTypes EventType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? PeakTime { get; set; }
        public ICollection<EventObjectDTO> EventObjects { get; set; } = new List<EventObjectDTO>();

    }
}
