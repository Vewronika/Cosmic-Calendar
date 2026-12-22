using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Location
    {
        public ulong LocationId { get; set; }
        public ulong UserId { get; set; }
        public User? User { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string TimeZoneName { get; set; } = string.Empty;

    }
}
