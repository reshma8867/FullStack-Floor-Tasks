using AuthFlowEnterprise.Application.DTOs.Admin;

namespace AuthFlowEnterprise.Application.Interfaces.Services;

public interface IAdminService
{
    Task<string> CreateUserAsync(
    CreateUserDto request);
}