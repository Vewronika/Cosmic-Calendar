using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class EventObject
    {
        public ulong EventObjectId { get; set; }
        public required ulong EventId { get; set; }
        public Event? Event { get; set; }
        public required ulong SpaceObjectId { get; set; }
        public SpaceObject? SpaceObject { get; set; }
        public double? AzimuthAtPeak { get; set; }
        public double? AltitudeAtPeak { get; set; }
        public double? MagnitudeAtPeak { get; set; }

    }
}
