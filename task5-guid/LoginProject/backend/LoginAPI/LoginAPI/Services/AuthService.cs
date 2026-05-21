using LoginAPI.DTOs;
using LoginAPI.Helpers;
using LoginAPI.Repositories;

namespace LoginAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        private readonly JwtHelper _jwtHelper;

        public AuthService(
            IUserRepository userRepository,
            JwtHelper jwtHelper
        )
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<(bool Success, string Message, LoginResponseDto? User)>
            LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository
                .GetUserByEmailAsync(request.Email);

            if (user == null)
            {
                return (false, "User not found", null);
            }

            if (!user.IsActive)
            {
                return (false, "Account inactive", null);
            }

            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash
                );

            if (!isPasswordValid)
            {
                return (false, "Wrong password", null);
            }

            string token =
                _jwtHelper.GenerateToken(user);

            string refreshToken =
                _jwtHelper.GenerateRefreshToken();

            user.RefreshToken = refreshToken;

            user.RefreshTokenExpiryTime =
                DateTime.Now.AddDays(7);

            await _userRepository.UpdateUserAsync(user);

            var response = new LoginResponseDto
            {
                Id = user.Id,
                UserGuid = user.UserGuid,
                Name = user.Name,
                Role = user.Role,
                Email = user.Email,
                Token = token,
                RefreshToken = refreshToken
            };

            return (true, "Login successful", response);
        }

        public async Task<(bool Success, string Message, LoginResponseDto? User)>
            RefreshTokenAsync(string refreshToken)
        {
            var user = await _userRepository
                .GetUserByRefreshTokenAsync(refreshToken);

            if (user == null)
            {
                return (false, "Invalid refresh token", null);
            }

            if (user.RefreshTokenExpiryTime < DateTime.Now)
            {
                return (false, "Refresh token expired", null);
            }

            string newAccessToken =
                _jwtHelper.GenerateToken(user);

            var response = new LoginResponseDto
            {
                Id = user.Id,
                UserGuid = user.UserGuid,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = newAccessToken,
                RefreshToken = user.RefreshToken!
            };

            return (true, "Token refreshed", response);
        }
    }
}