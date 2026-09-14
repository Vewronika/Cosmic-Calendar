using System;
using System.Collections.Generic;
using System.Text;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AstroPlanner.Application
{
    public static class ApplicationCollectionExtension
    {
        extension(IServiceCollection services)
        { 
            public IServiceCollection AddApplication()
            {
                services.AddScoped<IEventService, EventService>();
                services.AddScoped<IUserService, UserService>();
                return services;
            }
        }
    }
}
