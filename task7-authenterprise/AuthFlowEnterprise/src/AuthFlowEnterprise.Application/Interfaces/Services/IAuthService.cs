using AuthFlowEnterprise.Application.DTOs.Auth;

namespace AuthFlowEnterprise.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordDto request);

    Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
}