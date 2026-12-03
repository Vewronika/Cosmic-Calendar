using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.AstronomyWorker.Configurations;
using AstroPlanner.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace AstroPlanner.AstronomyWorker
{
    public class CelestialEventSchedulerWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CelestialEventSchedulerWorker> _logger;
        private readonly WorkerSettings _settings;

        public CelestialEventSchedulerWorker(
            IServiceProvider serviceProvider, 
            ILogger<CelestialEventSchedulerWorker> logger,
            IOptions<WorkerSettings> options
            )
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _settings = options.Value;
        }
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            TimeSpan delayInterval = TimeSpan.FromDays(_settings.ExecutionDelay);

            _logger.LogInformation($"Celestial background worker started with a cycle rate of {delayInterval.TotalDays} days.");

            await ProcessCosmicEventsAsync(cancellationToken);

            using PeriodicTimer timer = new PeriodicTimer(delayInterval);

            while (await timer.WaitForNextTickAsync(cancellationToken))
            {
                await ProcessCosmicEventsAsync(cancellationToken);
            }
        } 


        private async Task ProcessCosmicEventsAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (IServiceScope scope = _serviceProvider.CreateScope())
                {
                    var eventRepo = scope.ServiceProvider.GetRequiredService<IEventRepository>();
                    IEnumerable<IEventsCalculator> calculators = scope.ServiceProvider.GetServices<IEventsCalculator>();


                    foreach (var calculator in calculators)
                    {
                        DateTime? latestEventTime = await eventRepo.GetLatestEventStartTimeAsync(calculator.SupportedType);
                        DateTime startTime = latestEventTime ?? DateTime.UtcNow;
                        DateTime endTime = DateTime.UtcNow.AddMonths(_settings.ForecastWindowMonths);

                        if (startTime >= endTime)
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

            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred during execution: {ex.Message}");
            }
        }
    }
}
