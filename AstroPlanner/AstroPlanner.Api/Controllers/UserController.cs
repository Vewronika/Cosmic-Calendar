using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.DTOs.Responses;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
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

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(1)
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequestDTO request)
        {
            var (response, refreshToken) = await userService.LoginUserAsync(request);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(1)
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);

            return Ok(response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            string authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return Unauthorized("Missing access token.");

            string expiredAccessToken = authHeader.Substring("Bearer ".Length).Trim();

            if (!Request.Cookies.TryGetValue("refreshToken", out var oldRefreshToken))
                return Unauthorized("Missing refresh token cookie.");

            var userId = GetUserIdFromExpiredToken(expiredAccessToken);
            if (userId == null)
                return Unauthorized("Invalid session payload.");

            try
            {
                var (response, newRefreshToken) = await userService.RefreshSessionAsync(oldRefreshToken, userId.Value);

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(1)
                };
                Response.Cookies.Append("refreshToken", newRefreshToken, cookieOptions);

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return Unauthorized(ex.Message);
            }
        }


        private ulong? GetUserIdFromExpiredToken(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var validationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT Key not configured."))),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false
            };

            try
            {
                var principal = tokenHandler.ValidateToken(accessToken, validationParameters, out _);

                var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                {
                    userIdClaim = principal.FindFirst("nameid")?.Value;
                }

                if (!string.IsNullOrEmpty(userIdClaim) && ulong.TryParse(userIdClaim, out ulong parsedId))
                {
                    return parsedId;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

    }
}
