using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class SubscriptionDTO
    {
        public ulong UserId { get; set; }
        public EventDTO? Event { get; set; }
        public int NotifyMinutesBefore { get; set; }
        public EventTypes? EventType { get; set; }
    }
}
