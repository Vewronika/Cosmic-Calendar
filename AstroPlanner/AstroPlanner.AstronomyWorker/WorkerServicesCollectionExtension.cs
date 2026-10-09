using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Infrastructure.Services.AstronomyServices;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace AstroPlanner.AstronomyWorker
{
    public static class WorkerServicesCollectionExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddWorkerStrategies()
            {
                services.AddScoped<IEventsCalculator, MoonEventService>();

                return services;
            }
        }
    }
}
