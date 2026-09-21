
namespace AstroPlanner.Application.DTOs.Responses
{
    public class LoginResponseDTO
    {
        public required UserDTO User { get; set; }
        public required string AccessToken { get; set; }
    }
}
