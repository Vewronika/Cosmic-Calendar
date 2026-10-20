using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure.Configurations
{
    public class SpaceObjectConfiguration : IEntityTypeConfiguration<SpaceObject>
    {
        public void Configure(EntityTypeBuilder<SpaceObject> builder)
        {
            builder.HasData(
                new SpaceObject
                {
                    SpaceObjectId = 1,
                    SpaceObjectName = "The Moon",
                    ObjectType = ObjectTypes.Moon,
                    Magnitude = -12.74,
                    Diameter = 3474.8,
                    Mass = 0.07342,
                    RightAscension = null,
                    Declination = null
                }
            );
        }
    }
}
