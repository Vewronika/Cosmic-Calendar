using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class LocationDTO
    {
        public required ulong LocationId { get; set; }
        public required ulong UserId { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string TimeZoneName { get; set; } = string.Empty;
    }
}
