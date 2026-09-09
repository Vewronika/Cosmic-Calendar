using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Subscription
    {
        public ulong SubscriptionId { get; set; }
        public ulong UserId { get; set; }
        public User? User { get; set; }
        public ulong? EventId { get; set; }
        public Event? Event { get; set; }
        public int NotifyMinutesBefore { get; set; }
        public EventTypes? EventType { get; set; } 
    }

}
