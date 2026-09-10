using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using AstroPlanner.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure
{
    public static class InfrastructureCollectionExtension
    {
        extension(IServiceCollection services)
        {

            //Update to IOptions
            public IServiceCollection AddInfrastructure(IConfiguration _configuration)
            {
                services.AddDbContext<AstroPlannerDbContext>(options =>
                    options.UseSqlServer(_configuration.GetConnectionString("AstroPlannerDb")));
                services.AddScoped<IEventRepository, EventRepository>();
                return services; 
            }
        }
    }
}
