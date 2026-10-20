using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Domain;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;

namespace AstroPlanner.AstronomyWorker
{
    public class CelestialEventSchedulerWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CelestialEventSchedulerWorker> _logger;
        private readonly IConfiguration _configuration;
        private static readonly TimeSpan DefaultDelay = TimeSpan.FromDays(30);

        public CelestialEventSchedulerWorker(
            IServiceProvider serviceProvider, 
            ILogger<CelestialEventSchedulerWorker> logger,
            IConfiguration configuration
            )
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
        }
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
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

                            _logger.LogInformation($"Executing calculation strategy for {calculator.SupportedType}...");

                            IEnumerable<Event> calculatedEvents = await calculator.CalculateEventsAsync(
                                startTime,
                                endTime,
                                cancellationToken
                            );

                            foreach (var ev in calculatedEvents)
                            {
                                await eventRepo.AddEventAsync(ev);
                            }

                            await eventRepo.SaveChangesAsync(cancellationToken);
                        }


                        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    }
                    
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"An error occurred during execution: {ex.Message}");
                }

                TimeSpan delayInterval = _configuration.GetValue<TimeSpan?>("WorkerSettings:ExecutionDelay") ?? DefaultDelay;
                _logger.LogInformation($"Worker entering standby. Next execution in {delayInterval.TotalDays} days.");

                await Task.Delay(delayInterval, cancellationToken);
            }
        }
    }
}
