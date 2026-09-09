using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class SpaceObjectDTO
    {
        public required ulong SpaceObjectId { get; set; }
        public required string SpaceObjectName { get; set; }
        public required ObjectTypes ObjectType { get; set; }
        public double? Magnitude { get; set; }
        public double? Diameter { get; set; }
        public double? Mass { get; set; }
        public double? RightAscension { get; set; }
        public double? Declination { get; set; }
    }
}
