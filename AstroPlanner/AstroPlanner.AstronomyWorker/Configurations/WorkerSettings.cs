using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AstroPlanner.AstronomyWorker.Configurations
{
    public class WorkerSettings : IValidatableObject
    {
        public const string SectionName = "WorkerSettings";

        [Range(1, 365, ErrorMessage = "Execution delay must be between 1 and 365 days.")]
        public int ExecutionDelay { get; set; } = 30;

        [Range(1,12, ErrorMessage = "Forecast window must be between 1 and 12 months.")]
        public int ForecastWindowMonths { get; set; } = 6;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            DateTime now = DateTime.UtcNow;
            if (now.AddDays(ExecutionDelay) > now.AddMonths(ForecastWindowMonths))
            {
                yield return new ValidationResult(
                    $"ExecutionDelay ({ExecutionDelay} days) cannot exceed ForecastWindowMonths ({ForecastWindowMonths} months).",
                    [nameof(ExecutionDelay), nameof(ForecastWindowMonths)]);
            }
        }
    }
}
