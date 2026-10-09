using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using AstroPlanner.Domain;


namespace AstroPlanner.Infrastructure
{
    public class AstroPlannerDbContext : DbContext
    {
        public AstroPlannerDbContext(DbContextOptions<AstroPlannerDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<SpaceObject> SpaceObjects { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<EventObject> EventObjects { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SpaceObject>().HasData(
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

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AstroPlannerDbContext).Assembly);

        }

    }
}
