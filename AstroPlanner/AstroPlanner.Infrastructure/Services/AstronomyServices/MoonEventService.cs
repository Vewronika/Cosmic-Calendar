using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.Interfaces.Repositories;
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
        private ISpaceObjectRepository _spaceObjectRepository;
        public EventTypes SupportedType => EventTypes.LunarPhase;
        public IReadOnlyCollection<ObjectTypes> CosmicObjectTypesInvolved => [ObjectTypes.Moon];
        private readonly Dictionary<int, (string name, string description, EventTypes type)> _moonPhases
            = new Dictionary<int, (string, string, EventTypes)>
            {
                { 0, ("New Moon", "The moon is completely in shadow.", EventTypes.NewMoon) },
                { 1, ("First Quarter", "The Moon is 50% illuminated on the right side. It rises around noon and sets at midnight.", EventTypes.LunarPhase) },
                { 2, ("Full moon", "The moon is fully illuminated.", EventTypes.FullMoon) },
                { 3, ("Third quarter", "The Moon is 50% illuminated on the left side. It rises around midnight and sets at noon.", EventTypes.LunarPhase) }
            };

        public MoonEventService(ISpaceObjectRepository spaceObjectRepository) { _spaceObjectRepository = spaceObjectRepository; }
        public async Task<IEnumerable<Event>> CalculateEventsAsync(DateTime startTime, DateTime endTime, CancellationToken cancellationToken)
        {
            var moon = await _spaceObjectRepository.GetSpaceObjectByTypeAsync(ObjectTypes.Moon, cancellationToken);
            if(moon == null) throw new InvalidOperationException("Could not find the Moon entity inside the database registry.");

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
                        SpaceObjectId = moon.SpaceObjectId
                    };

                    @event = new Event
                    {
                        Name = _moonPhases[quarter.quarter].name,
                        Description = _moonPhases[quarter.quarter].description,
                        EventType = _moonPhases[quarter.quarter].type,
                        StartTime = quarter.time.ToUtcDateTime(),
                        EventObjects = new List<EventObject> { moonLinker }
                    };

                    events.Add(@event);
                }

                return events;

            });

        }
    }
}
