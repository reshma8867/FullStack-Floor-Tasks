using Enterprise.Application.DTOs;
using Enterprise.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Enterprise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterDto dto
    )
    {
        try
        {
            var result =
                await _service.RegisterAsync(dto);

            return StatusCode(201, new
            {
                Message = result
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Message = ex.Message
            });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto dto
    )
    {
        try
        {
            var token =
                await _service.LoginAsync(dto);

            return Ok(new
            {
                Token = token
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Message = ex.Message
            });
        }
    }
}