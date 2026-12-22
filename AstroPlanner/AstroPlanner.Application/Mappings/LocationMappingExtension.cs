using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Mappings
{
    public static class LocationMappingExtension
    {
        public static LocationDTO ToDTO(this Location l)
        {
            return new LocationDTO
            {
                LocationId = l.LocationId,
                UserId = l.UserId,
                Latitude = l.Latitude,
                Longitude = l.Longitude,
                TimeZoneName = l.TimeZoneName,
            };
        }

        public static Location ToEntity(this LocationDTO l)
        {
            return new Location
            {
                LocationId = l.LocationId,
                UserId = l.UserId,
                User = null,
                Latitude = l.Latitude,
                Longitude = l.Longitude,
                TimeZoneName = l.TimeZoneName,
            };
        }
    }
}
