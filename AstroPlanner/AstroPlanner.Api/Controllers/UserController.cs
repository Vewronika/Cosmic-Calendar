using AstroPlanner.Api.Extensions;
using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.DTOs.Responses;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AstroPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UserController(IUserService userService, IConfiguration configuration) : ControllerBase
    {
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userIdValue =
                User.FindFirst("nameid")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!ulong.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var user = await userService.GetUserByIdAsync(userId);
            return Ok(user);
        }

    }
}
