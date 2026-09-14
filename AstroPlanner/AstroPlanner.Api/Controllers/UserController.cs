using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AstroPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController(IUserService userService) : ControllerBase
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
            await userService.RegisterUserAsync(request);
            return StatusCode(StatusCodes.Status201Created, new { Message = "User registered successfully." });
        }
    }
}
