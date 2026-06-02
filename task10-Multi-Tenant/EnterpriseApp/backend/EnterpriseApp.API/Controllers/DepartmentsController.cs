using Enterprise.Application.DTOs;
using Enterprise.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Enterprise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentsController(
        IDepartmentService service
    )
    {
        _service = service;
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("{departmentId}/users")]
    public async Task<IActionResult> GetDepartmentUsers(
        Guid departmentId
    )
    {
        try
        {
            var role =
                User.FindFirst(ClaimTypes.Role)?.Value!;

            var departmentClaim =
                User.FindFirst("DepartmentId")?.Value!;

            var users =
                await _service.GetDepartmentUsersAsync(
                    Guid.Parse(departmentClaim),
                    role,
                    departmentId
                );

            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Message = ex.Message
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("transfer")]
    public async Task<IActionResult> TransferDepartment(
        TransferDepartmentDto dto
    )
    {
        try
        {
            var result =
                await _service.TransferDepartmentAsync(
                    dto
                );

            return Ok(new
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
}