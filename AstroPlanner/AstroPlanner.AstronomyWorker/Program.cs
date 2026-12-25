using AstroPlanner.Application;
using AstroPlanner.AstronomyWorker;
using AstroPlanner.AstronomyWorker.Configurations;
using AstroPlanner.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWorkerStrategies(builder.Configuration);
builder.Services.AddHostedService<CelestialEventSchedulerWorker>();
builder.Services.AddApplication();

var host = builder.Build();
host.Run();
