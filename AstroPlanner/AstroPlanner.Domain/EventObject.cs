using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class EventObject
    {
        public ulong EventObjectID { get; set; }
        public required ulong EventID { get; set; }
        public Event? Event { get; set; }
        public required ulong SpaceObjectID { get; set; }
        public SpaceObject? SpaceObject { get; set; }
        public double? AzimuthAtPeak { get; set; }
        public double? AltitudeAtPeak { get; set; }
        public double? MagnitudeAtPeak { get; set; }

    }
}
