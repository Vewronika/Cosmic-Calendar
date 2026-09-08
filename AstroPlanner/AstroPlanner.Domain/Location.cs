using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Location
    {
        public ulong LocationID { get; set; }
        public required ulong UserID { get; set; }
        public User? User { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public required string TimeZoneName { get; set; }

    }
}
