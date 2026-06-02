using Microsoft.AspNetCore.Mvc;

namespace RequestLoggingDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Middleware Working");
    }

    [HttpGet("error")]
    public IActionResult Error()
    {
        throw new Exception("Demo Exception");
    }

    [HttpGet("status500")]
    public IActionResult Status500()
    {
        return StatusCode(
            500,
            "Manual Internal Server Error");
    }
}