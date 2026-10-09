using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Domain;
using CosineKitty;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure.Services.AstronomyServices
{
    public class MoonEventService : IEventsCalculator
    {
        public EventTypes SupportedType => EventTypes.LunarPhase;
        private readonly string _descriptionNewMoon = "New Moon";
        private readonly string _descriptionFirstQuarter = "First Quarter";
        private readonly string _descriptionFullMoon = "Full Moon";
        private readonly string _descriptionThirdQuarter = "Third Quarter";

        public async Task<IEnumerable<Event>> CalculateEventsAsync(DateTime startTime, DateTime endTime, ulong moonObjectId)
        {
            return await Task.Run(() =>
            {

                var events = new List<Event>();

                var currentAstroTime = new AstroTime(startTime.ToUniversalTime());
                var endAstroTime = new AstroTime(endTime.ToUniversalTime());

                var upcomingQuarters = Astronomy.MoonQuartersAfter(currentAstroTime).TakeWhile(mq => mq.time.ToUtcDateTime() < endAstroTime.ToUtcDateTime()); ;

                foreach (var quarter in upcomingQuarters)
                {
                    Event @event;

                    var moonLinker = new EventObject
                    {
                        SpaceObjectId = moonObjectId
                    };

                    switch (quarter.quarter)
                    {
                        case 0:
                            @event = new Event
                            {
                                Name = "New Moon",
                                Description = _descriptionNewMoon,
                                EventType = EventTypes.NewMoon,
                                StartTime = quarter.time.ToUtcDateTime(),
                                EventObjects = new List<EventObject> { moonLinker }
                            };
                            break;
                        case 1:
                            @event = new Event
                            {
                                Name = "First Quarter",
                                Description = _descriptionFirstQuarter,
                                EventType = EventTypes.LunarPhase,
                                StartTime = quarter.time.ToUtcDateTime(),
                                EventObjects = new List<EventObject> { moonLinker }
                            };
                            break;
                        case 2:
                            @event = new Event
                            {
                                Name = "Full Moon",
                                Description = _descriptionFullMoon,
                                EventType = EventTypes.FullMoon,
                                StartTime = quarter.time.ToUtcDateTime(),
                                EventObjects = new List<EventObject> { moonLinker }
                            };
                            break;
                        case 3:
                            @event = new Event
                            {
                                Name = "Third Quarter",
                                Description = _descriptionThirdQuarter,
                                EventType = EventTypes.LunarPhase,
                                StartTime = quarter.time.ToUtcDateTime(),
                                EventObjects = new List<EventObject> { moonLinker }
                            };
                            break;
                        default:
                            continue;

                    }

                    events.Add(@event);
                }

                return events;

            });

        }
    }
}
