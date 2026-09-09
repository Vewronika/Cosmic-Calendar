using AstroPlanner.Application.DTOs;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Mappings
{
    public static class SpaceObjectMappingExtension
    {
        public static SpaceObjectDTO ToDTO(this SpaceObject s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));

            return new SpaceObjectDTO
            {
                Name = s.Name,
                ObjectType = s.ObjectType,
                Magnitude = s.Magnitude,
                Diameter = s.Diameter,
                Mass = s.Mass,
                RightAscension = s.RightAscension,
                Declination = s.Declination
            };
            }
    }
}
