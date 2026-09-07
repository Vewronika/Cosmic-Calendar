using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Location
    {
        public Guid LocationID { get; set; } = Guid.CreateVersion7();
        public required Guid UserID { get; set; }
        public User? User { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public required string TimeZoneName { get; set; }

    }
}
