using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class SpaceObject
    {
        public Guid SpaceObjectID { get; set; } = Guid.CreateVersion7();
        public required string Name { get; set; }
        public required ObjectTypes ObjectType { get; set; }
        public double? Magnitude { get; set; }
        public double? Diameter { get; set; }
        public double? Mass { get; set; }
        public double? RightAscension { get; set; }  // typically stored as degrees or decimal hours
        public double? Declination { get; set; }     // degrees, -90 to +90
        public ICollection<EventObject> EventObjects { get; set; } = [ ];

    }


    public enum ObjectTypes
    {
        Sun,
        Moon,
        Planet,
        Star,
        Comet,
        Meteor,
        Asteroid,
    }
}
