using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Services
{
    public interface IEventsCalculator
    {
        EventTypes SupportedType { get; }
        IReadOnlyCollection<ObjectTypes> CosmicObjectTypesInvolved { get; }

        Task<IEnumerable<Event>> CalculateEventsAsync(DateTime start, DateTime end, CancellationToken cancellationToken);

    }
}
