using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AstroPlanner.Application.Mappings
{
    public static class EventObjectMappingExtension
    {
        public static EventObjectDTO ToDTO(this EventObject e)
        {
            return new EventObjectDTO
            {
                EventObjectId = e.EventObjectId,
                EventId = e.EventId,
                SpaceObjectId = e.SpaceObject?.SpaceObjectId,
                SpaceObjectName = e.SpaceObject?.SpaceObjectName,
                AzimuthAtPeak = e.AzimuthAtPeak,
                AltitudeAtPeak = e.AltitudeAtPeak,
                MagnitudeAtPeak  = e.MagnitudeAtPeak,
            };
        }
    }
}
