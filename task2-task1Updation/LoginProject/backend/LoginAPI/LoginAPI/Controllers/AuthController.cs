using LoginAPI.DTOs;
using LoginAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoginAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(result.User);
        }


        [Authorize]

        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var name =
                User.FindFirst(ClaimTypes.Name)?.Value;

            var email =
                User.FindFirst(ClaimTypes.Email)?.Value;

            var role =
                User.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Id = userId,
                Name = name,
                Email = email,
                Role = role
            });
        }
    }
}