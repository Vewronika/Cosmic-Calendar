using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AstroPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController(IUserService _userService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(ulong id)
        {
            UserDTO userById = await _userService.GetUserByIdAsync(id);

            return Ok(userById);
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequestDTO request)
        {
            await _userService.RegisterUserAsync(request);
            return StatusCode(StatusCodes.Status201Created, new { Message = "User registered successfully." });
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequestDTO request)
        {
            UserDTO loggedUser = await _userService.LoginUserAsync(request);
            return Ok(loggedUser);
        }
    }
}
