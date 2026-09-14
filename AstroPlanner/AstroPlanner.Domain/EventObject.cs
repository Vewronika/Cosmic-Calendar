using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class EventObject
    {
        public ulong EventObjectId { get; set; }
        public ulong EventId { get; set; }
        public Event? Event { get; set; }
        public ulong SpaceObjectId { get; set; }
        public SpaceObject? SpaceObject { get; set; }
        public double? AzimuthAtPeak { get; set; }
        public double? AltitudeAtPeak { get; set; }
        public double? MagnitudeAtPeak { get; set; }

    }
}
