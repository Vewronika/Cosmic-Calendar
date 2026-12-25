using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class SpaceObject
    {
        public ulong SpaceObjectId { get; set; }
        public required string SpaceObjectName { get; set; }
        public required ObjectTypes ObjectType { get; set; }
        public double? Magnitude { get; set; }
        public double? Diameter { get; set; }
        public double? Mass { get; set; } // in kg
        public double? RightAscension { get; set; }  // typically stored as degrees or decimal hours
        public double? Declination { get; set; }     // degrees, -90 to +90
        public ICollection<EventObject> EventObjects { get; set; } = [ ];

    }

}
