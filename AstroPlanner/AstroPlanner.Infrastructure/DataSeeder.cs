using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure
{
    public static class DataSeeder
    {
        public static async Task SeedSpaceObjectsAsync(AstroPlannerDbContext context)
        {
            var defaultObjects = new List<SpaceObject>
            {
                new SpaceObject
                {
                    SpaceObjectName = "The Moon",
                    ObjectType = ObjectTypes.Moon,
                    Magnitude = -12.74,
                    Diameter = 3474.8,
                    Mass = 7.342e22,
                    RightAscension = null,
                    Declination = null
                },
                new SpaceObject
                {
                    SpaceObjectName = "The Sun",
                    ObjectType = ObjectTypes.Sun,
                    Magnitude = -26.74,
                    Diameter = 1392700.0,
                    Mass = 1.989e30,
                    RightAscension = null,
                    Declination = null
                }
            };

            foreach (var spaceObject in defaultObjects)
            {
                var existingObj = await context.Set<SpaceObject>().FirstOrDefaultAsync(s => s.ObjectType == spaceObject.ObjectType);

                if(existingObj == null)
                {
                    await context.Set<SpaceObject>().AddAsync(spaceObject);
                }
                else
                {
                    existingObj.SpaceObjectName = spaceObject.SpaceObjectName;
                    existingObj.Magnitude = spaceObject.Magnitude;
                    existingObj.Diameter = spaceObject.Diameter;
                    existingObj.Mass = spaceObject.Mass;
                    existingObj.RightAscension = spaceObject.RightAscension;
                    existingObj.Declination = spaceObject.Declination;
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
