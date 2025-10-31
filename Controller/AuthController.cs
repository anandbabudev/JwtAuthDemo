using JwtAuthDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDemo.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        public AuthController(TokenService tokenService) => _tokenService = tokenService;

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // Replace with real user validation
            string[] roles = { "User" };
            var token = _tokenService.GenerateToken(model.Username, roles);
            return Ok(new { token });
        }
        [HttpPost("login1")]
        public IActionResult Login()
        {
            return Unauthorized();
        }
    }
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}

