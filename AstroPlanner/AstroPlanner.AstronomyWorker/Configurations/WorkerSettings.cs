using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.AstronomyWorker.Configurations
{
    public class WorkerSettings
    {
        public TimeSpan ExecutionDelay { get; set; } = TimeSpan.FromDays(30);
        public int ForecastWindowMonths { get; set; } = 6;

    }
}
