using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Event
    {
        public Guid EventID { get; set; } = Guid.CreateVersion7();
        public required string Name { get; set; }
        public string? Description { get; set; }
        public EventTypes EventType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? PeakTime { get; set; }

        public ICollection<EventObject> EventObjects { get; set; } = new List<EventObject>();
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
