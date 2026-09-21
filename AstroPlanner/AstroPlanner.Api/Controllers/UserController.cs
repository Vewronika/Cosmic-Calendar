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
    public class UserController(IUserService userService, IConfiguration configuration) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(ulong id)
        {
            UserDTO userById = await userService.GetUserByIdAsync(id);

            return Ok(userById);
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequestDTO request)
        {
            var (response, refreshToken) = await userService.RegisterUserAsync(request);

            Response.Cookies.AppendRefreshTokenCookie(refreshToken, configuration);

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequestDTO request)
        {
            var (response, refreshToken) = await userService.LoginUserAsync(request);

            Response.Cookies.AppendRefreshTokenCookie(refreshToken, configuration);

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            string authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return Unauthorized("Missing access token.");

            string expiredAccessToken = authHeader.Substring("Bearer ".Length).Trim();

            if (!Request.Cookies.TryGetValue("refreshToken", out var oldRefreshToken))
                return Unauthorized("Missing refresh token cookie.");

            var userId = this.GetUserIdFromExpiredToken(expiredAccessToken, configuration);
            if (userId == null)
                return Unauthorized("Invalid session payload.");

            var (response, newRefreshToken) = await userService.RefreshSessionAsync(oldRefreshToken, userId.Value);

            Response.Cookies.AppendRefreshTokenCookie(newRefreshToken, configuration);

            return Ok(response);

        }

    }
}
