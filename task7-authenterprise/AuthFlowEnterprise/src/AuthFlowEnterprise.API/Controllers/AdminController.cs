using AuthFlowEnterprise.Application.DTOs.Admin;
using AuthFlowEnterprise.Application.Interfaces.Repositories;
using AuthFlowEnterprise.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthFlowEnterprise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    private readonly IUserRepository _userRepository;

    public AdminController(
        IAdminService adminService,
        IUserRepository userRepository)
    {
        _adminService = adminService;

        _userRepository = userRepository;
    }

    [HttpPost("create-user")]
    public async Task<IActionResult> CreateUser(
        CreateUserDto request)
    {
        var tempPassword =
    await _adminService
        .CreateUserAsync(request);

        return Ok(new
        {
            Message = "User created successfully",
            TempPassword = tempPassword
        });
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userRepository.GetAllAsync();

        return Ok(users);
    }
}