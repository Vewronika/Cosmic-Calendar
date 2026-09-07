using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class User
    {
        public Guid UserID { get; set; } = Guid.CreateVersion7();
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public bool AutoLocation { get; set; } = true;
        public ICollection<Location> Locations { get; set; } = new List<Location>();
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
