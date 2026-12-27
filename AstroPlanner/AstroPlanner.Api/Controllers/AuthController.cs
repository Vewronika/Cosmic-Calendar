using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Api.Extensions;
using Microsoft.AspNetCore.Mvc;
using AstroPlanner.Application.Configurations.Settings;
using Microsoft.Extensions.Options;

namespace AstroPlanner.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IUserService userService, IOptions<JwtSettings> jwtOptions) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequestDTO request)
    {
        await userService.RegisterUserAsync(request);

        return StatusCode(StatusCodes.Status201Created, new { Message = "Registration successful." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser([FromBody] LoginRequestDTO request)
    {
        var (response, refreshToken) = await userService.LoginUserAsync(request);

        Response.Cookies.AppendRefreshTokenCookie(refreshToken, jwtOptions.Value);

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

        var userId = this.GetUserIdFromExpiredToken(expiredAccessToken, jwtOptions.Value);
        if (userId == null)
            return Unauthorized("Invalid session payload.");

        var (response, newRefreshToken) = await userService.RefreshSessionAsync(oldRefreshToken, userId.Value);
        Response.Cookies.AppendRefreshTokenCookie(newRefreshToken, jwtOptions.Value);

        return Ok(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            await userService.LogoutAsync(refreshToken);

        Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
        });
        return NoContent();
    }
}
