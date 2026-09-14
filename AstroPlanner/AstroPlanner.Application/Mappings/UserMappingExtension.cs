using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Linq;
using System.Collections.Generic;
using AstroPlanner.Application.DTOs.Requests;

namespace AstroPlanner.Application.Mappings
{
    public static class UserMappingExtension
    {
        public static UserDTO ToDTO(this User u)
        {
            return new UserDTO
            {
                UserId = u.UserId,
                Name = u.Name,
                Email = u.Email,
                AutoLocation = u.AutoLocation,
                Locations = u.Locations?.Select(l => l.ToDTO()).ToList() ?? new List<LocationDTO>(),
                Subscriptions = u.Subscriptions?.Select(s => s.ToDTO()).ToList() ?? new List<SubscriptionDTO>()//////////////////
            };
        }

        public static User ToEntity(this RegisterUserRequestDTO request, string passwordHash)
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = passwordHash,
                AutoLocation = request.AutoLocation,
                Locations = new List<Location>(),
                Subscriptions = new List<Subscription>()
            };

            if (request.Latitude.HasValue && request.Longitude.HasValue)
            {
                user.Locations.Add(new Location
                {
                    Latitude = request.Latitude.Value,
                    Longitude = request.Longitude.Value,
                    TimeZoneName = string.Empty
                });
            }

            return user;
        }

        public static User ToEntity(this UserDTO dto)
        {
            return new User
            {
                UserId = dto.UserId,
                Name = dto.Name,
                Email = dto.Email,
                AutoLocation= dto.AutoLocation,
            };
        }
    }
}
