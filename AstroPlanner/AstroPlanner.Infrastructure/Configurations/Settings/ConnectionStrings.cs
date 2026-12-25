using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AstroPlanner.Infrastructure.Configurations.Settings
{
    public class ConnectionStrings
    {
        public const string SectionName = "ConnectionStrings";

        [Required(ErrorMessage = "The AstroPlannerDb connection string is required.")]
        public string AstroPlannerDb { get; set; } = string.Empty;
    }
}
