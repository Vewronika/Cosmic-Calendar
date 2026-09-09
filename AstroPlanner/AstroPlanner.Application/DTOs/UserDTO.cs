using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs
{
    public class UserDTO
    {
        public required ulong UserId { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public bool AutoLocation { get; set; } = true;
        public IReadOnlyList<LocationDTO> Locations { get; set; } = new List<LocationDTO>();
        public IReadOnlyList<SubscriptionDTO> Subscriptions { get; set; } = new List<SubscriptionDTO>();
    }
}
