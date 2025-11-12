using Microsoft.AspNetCore.Mvc;
using CompanyApi.Services;
using System.Collections.Generic;

namespace CompanyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly Dictionary<string, (string Password, string Role)> _users = new()
        {
            { "admin", ("admin123", "Admin") },
            { "user", ("user123", "User") }
        };

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Username and password are required.");

            if (!_users.ContainsKey(dto.Username) || _users[dto.Username].Password != dto.Password)
                return Unauthorized("Invalid username or password.");

            var role = _users[dto.Username].Role;
            var token = _tokenService.GenerateToken(dto.Username, role);

            return Ok(new { token, role });
        }
    }
    public record LoginDto(string Username, string Password);
}
