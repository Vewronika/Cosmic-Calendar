using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class EventObject
    {
        public Guid EventObjectID { get; set; } = Guid.CreateVersion7();
        public required Guid EventID { get; set; }
        public Event? Event { get; set; }
        public required Guid SpaceObjectID { get; set; }
        public SpaceObject? SpaceObject { get; set; }
        public double? AzimuthAtPeak { get; set; }
        public double? AltitudeAtPeak { get; set; }
        public double? MagnitudeAtPeak { get; set; }

    }
}
