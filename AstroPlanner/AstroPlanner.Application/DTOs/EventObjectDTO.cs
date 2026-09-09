using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class EventObjectDTO
    {
        public ulong SpaceObjectId { get; set; }
        public required string Name { get; set; }
        public double? AzimuthAtPeak { get; set; }
        public double? AltitudeAtPeak { get; set; }
        public double? MagnitudeAtPeak { get; set; }
    }
}
