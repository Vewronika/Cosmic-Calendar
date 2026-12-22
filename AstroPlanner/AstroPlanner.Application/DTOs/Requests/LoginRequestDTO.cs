using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.DTOs.Requests
{
    public class LoginRequestDTO
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
