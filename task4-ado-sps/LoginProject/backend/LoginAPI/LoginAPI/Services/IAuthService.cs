using LoginAPI.DTOs;

namespace LoginAPI.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, LoginResponseDto? User)>
            LoginAsync(LoginRequestDto request);

        Task<(bool Success, string Message, LoginResponseDto? User)>
            RefreshTokenAsync(string refreshToken);
    }
}