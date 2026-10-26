using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.AstronomyWorker.Configurations
{
    public class WorkerSettings
    {
        public const string SectionName = "WorkerSettings";
        public int ExecutionDelay { get; set; } = 30;
        public int ForecastWindowMonths { get; set; } = 6;

    }
}
