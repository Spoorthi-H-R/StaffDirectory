using Microsoft.AspNetCore.Mvc;
using StaffDirectory.API.Models;
using StaffDirectory.API.Services;

namespace StaffDirectory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) { _auth = auth; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password)) return BadRequest();
            var user = await _auth.RegisterAsync(dto.Username, dto.Password);
            return Ok(new { user.Id, user.Username });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _auth.LoginAsync(dto.Username, dto.Password);
            if (token == null) return Unauthorized();
            return Ok(new { token });
        }
    }
}
