using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Domain;

namespace AstroPlanner.AstronomyWorker
{
    public class CelestialEventSchedulerWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CelestialEventSchedulerWorker> _logger;

        public CelestialEventSchedulerWorker(IServiceProvider serviceProvider, ILogger<CelestialEventSchedulerWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (IServiceScope scope = _serviceProvider.CreateScope())
                    {
                        var eventRepo = scope.ServiceProvider.GetRequiredService<IEventRepository>();
                        var spaceObjectRepo = scope.ServiceProvider.GetRequiredService<ISpaceObjectRepository>();
                        IEnumerable<IEventsCalculator> calculators = scope.ServiceProvider.GetServices<IEventsCalculator>();


                        foreach(var calculator in calculators)
                        {
                            DateTime? latestEventTime = await eventRepo.GetLatestEventStartTimeAsync(calculator.SupportedType);
                            DateTime startTime = latestEventTime ?? DateTime.UtcNow;
                            DateTime endTime = DateTime.UtcNow.AddYears(1);

                            if(startTime >= endTime)
                            {
                                _logger.LogInformation($"Calendar for {calculator.SupportedType} is already filled");
                                continue;
                            }

                            ulong targetSpaceObjectId = 0;

                            switch (calculator.SupportedType)
                            {
                                case EventTypes.LunarPhase:
                                    var moonId = await spaceObjectRepo.GetIdByTypeAsync(ObjectTypes.Moon, stoppingToken);
                                    targetSpaceObjectId = moonId ?? 0;
                                    break;
                            }

                            if (targetSpaceObjectId == 0)
                            {
                                _logger.LogWarning($"Could not find a valid database SpaceObject for {calculator.SupportedType}. Skipping.");
                                continue;
                            }

                            _logger.LogInformation($"Executing calculation strategy for {calculator.SupportedType}...");

                            IEnumerable<Event> calculatedEvents = await calculator.CalculateEventsAsync(
                                startTime,
                                endTime,
                                targetSpaceObjectId
                            );

                            foreach (var ev in calculatedEvents)
                            {
                                await eventRepo.AddEventAsync(ev);
                            }

                            await eventRepo.SaveChangesAsync(stoppingToken);
                        }


                        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    }
                    
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"An error occurred during execution: {ex.Message}");
                }



                await Task.Delay(TimeSpan.FromDays(30), stoppingToken);
            }
        }
    }
}
