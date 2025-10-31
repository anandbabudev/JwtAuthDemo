using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDemo.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController : ControllerBase
    {
        [Authorize(Roles = "User")]
        [HttpGet("secure")]
        public IActionResult SecureEndpoint()
        {
            return Ok("You are authorized!");
        }
    }
}
