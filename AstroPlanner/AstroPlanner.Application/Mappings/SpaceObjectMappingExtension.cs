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
            return new SpaceObjectDTO
            {
                SpaceObjectId = s.SpaceObjectId,
                SpaceObjectName = s.SpaceObjectName,
                ObjectType = s.ObjectType,
                Magnitude = s.Magnitude,
                Diameter = s.Diameter,
                Mass = s.Mass,
                RightAscension = s.RightAscension,
                Declination = s.Declination
            };
        }

        public static SpaceObject ToEntity(this SpaceObjectDTO s)
        {
            return new SpaceObject
            {
                SpaceObjectId = s.SpaceObjectId,
                SpaceObjectName = s.SpaceObjectName,
                ObjectType = s.ObjectType,
                Magnitude = s.Magnitude,
                Diameter = s.Diameter,
                Mass = s.Mass,
                RightAscension= s.RightAscension,
                Declination= s.Declination,
            };
        }
    }
}
