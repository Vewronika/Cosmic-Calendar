using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Linq;
using System.Collections.Generic;

namespace AstroPlanner.Application.Mappings
{
    public static class UserMappingExtension
    {
        public static UserDTO ToDTO(this User u)
        {
            if (u == null) throw new ArgumentNullException(nameof(u));

            return new UserDTO
            {
                Name = u.Name,
                Email = u.Email,
                AutoLocation = u.AutoLocation,
                Locations = u.Locations?.Select(l => l.ToDTO()).ToList() ?? new List<LocationDTO>(),
                Subscriptions = u.Subscriptions?.Select(s => s.ToDTO()).ToList() ?? new List<SubscriptionDTO>()
            };
        }
    }
}
