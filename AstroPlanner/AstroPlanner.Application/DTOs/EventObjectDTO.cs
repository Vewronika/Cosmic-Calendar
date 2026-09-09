using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class EventObjectDTO
    {
        public ulong EventObjectId { get; set; }
        public ulong EventId { get; set; }
        public ulong SpaceObjectId { get; set; }
        public string SpaceObjectName { get; set; } = string.Empty;
        public double? AzimuthAtPeak { get; set; }
        public double? AltitudeAtPeak { get; set; }
        public double? MagnitudeAtPeak { get; set; }
    }
}
