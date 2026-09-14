using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AstroPlanner.Application.DTOs.Requests
{
    public class RegisterUserRequestDTO
    {
        [Required]
        public required string Name { get; set; }

        [Required, EmailAddress]
        public required string Email { get; set; }

        [Required, MinLength(8)]
        public required string Password { get; set; }
        public bool AutoLocation { get; set; } = true;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

    }
}
