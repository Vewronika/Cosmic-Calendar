using AstroPlanner.AstronomyWorker;
using AstroPlanner.Infrastructure;
using AstroPlanner.Application;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWorkerStrategies();
builder.Services.AddHostedService<CelestialEventSchedulerWorker>();
builder.Services.AddApplication();

var host = builder.Build();
host.Run();
