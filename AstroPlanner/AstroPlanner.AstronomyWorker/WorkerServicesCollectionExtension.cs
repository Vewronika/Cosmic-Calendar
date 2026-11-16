using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.AstronomyWorker.Configurations;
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
            public IServiceCollection AddWorkerStrategies(IConfiguration configuration)
            {
                services.AddScoped<IEventsCalculator, MoonEventService>();
                services.Configure<WorkerSettings>(
                    configuration.GetSection(WorkerSettings.SectionName));


                return services;
            }
        }
    }
}
