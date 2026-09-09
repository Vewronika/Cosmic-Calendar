using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;

namespace AstroPlanner.Application.Mappings
{
    public static class SubscribtionMappingExtention
    {
        public static SubscriptionDTO ToDTO(this Subscription s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));

            return new SubscriptionDTO
            {
                UserId = s.UserId,
                Event = s.Event?.ToDTO(),
                NotifyMinutesBefore = s.NotifyMinutesBefore,
                EventType = s.EventType
            };
        }
    }
}
