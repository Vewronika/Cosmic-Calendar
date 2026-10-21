using AstroPlanner.Application;
using AstroPlanner.AstronomyWorker;
using AstroPlanner.AstronomyWorker.Configurations;
using AstroPlanner.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<WorkerSettings>(
    builder.Configuration.GetSection("WorkerSettings"));

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWorkerStrategies();
builder.Services.AddHostedService<CelestialEventSchedulerWorker>();
builder.Services.AddApplication();

var host = builder.Build();
host.Run();
