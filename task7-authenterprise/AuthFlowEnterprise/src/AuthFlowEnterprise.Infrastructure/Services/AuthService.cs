using AuthFlowEnterprise.Application.DTOs.Auth;
using AuthFlowEnterprise.Application.Interfaces.Repositories;
using AuthFlowEnterprise.Application.Interfaces.Services;
using AuthFlowEnterprise.Domain.Entities;


namespace AuthFlowEnterprise.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    private readonly IPasswordService _passwordService;

    private readonly IJwtService _jwtService;

    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public AuthService(
    IUserRepository userRepository,
    IPasswordService passwordService,
    IJwtService jwtService,
    IRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;

        _passwordService = passwordService;

        _jwtService = jwtService;

        _refreshTokenRepository =
            refreshTokenRepository;
    }

    public async Task<LoginResponseDto> LoginAsync(
        LoginRequestDto request)
    {
        var user = await _userRepository
            .GetByEmailAsync(request.Email);

        if (user is null)
        {
            throw new Exception("Invalid email");
        }

        var isPasswordValid =
            _passwordService.VerifyPassword(
                request.Password,
                user.PasswordHash);

        if (!isPasswordValid)
        {
            throw new Exception("Invalid password");
        }

        var accessToken =
            _jwtService.GenerateToken(
                user.Id,
                user.Email,
                user.Role.ToString());

        var refreshToken =
            _jwtService.GenerateRefreshToken();

        var refreshTokenEntity =
        new RefreshToken
        {
            Id = Guid.NewGuid(),

            UserId = user.Id,

            Token = refreshToken,

            ExpiryDate =
                DateTime.UtcNow.AddDays(7),

            IsRevoked = false
        };

        await _refreshTokenRepository
            .AddAsync(refreshTokenEntity);

        return new LoginResponseDto
        {
            AccessToken = accessToken,

            RefreshToken = refreshToken,

            Role = user.Role.ToString(),

            IsFirstLogin = user.IsFirstLogin
        };
    }

    public async Task<LoginResponseDto>
    RefreshTokenAsync(string refreshToken)
    {
        var storedToken =
            await _refreshTokenRepository
                .GetByTokenAsync(refreshToken);

        if (storedToken is null)
        {
            throw new Exception(
                "Invalid refresh token");
        }

        if (storedToken.IsRevoked)
        {
            throw new Exception(
                "Refresh token revoked");
        }

        if (storedToken.ExpiryDate
            < DateTime.UtcNow)
        {
            throw new Exception(
                "Refresh token expired");
        }

        var user = storedToken.User;

        var newAccessToken =
            _jwtService.GenerateToken(
                user.Id,
                user.Email,
                user.Role.ToString());

        var newRefreshToken =
            _jwtService.GenerateRefreshToken();

        storedToken.Token = newRefreshToken;

        storedToken.ExpiryDate =
            DateTime.UtcNow.AddDays(7);

        await _refreshTokenRepository
            .UpdateAsync(storedToken);

        return new LoginResponseDto
        {
            AccessToken = newAccessToken,

            RefreshToken = newRefreshToken,

            Role = user.Role.ToString(),

            IsFirstLogin = user.IsFirstLogin
        };
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordDto request)
    {
        var user = await _userRepository
            .GetByIdAsync(userId);

        if (user is null)
        {
            throw new Exception("User not found");
        }

        var isPasswordValid =
            _passwordService.VerifyPassword(
                request.CurrentPassword,
                user.PasswordHash);

        if (!isPasswordValid)
        {
            throw new Exception("Current password incorrect");
        }

        user.PasswordHash =
            _passwordService.HashPassword(
                request.NewPassword);

        user.IsFirstLogin = false;

        await _userRepository.UpdateAsync(user);
    }
}