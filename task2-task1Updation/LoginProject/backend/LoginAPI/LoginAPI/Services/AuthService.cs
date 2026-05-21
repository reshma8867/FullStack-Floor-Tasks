using BCrypt.Net;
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

            string token = _jwtHelper.GenerateToken(user);

            var response = new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Role = user.Role,
                Token = token
            };

            return (true, "Login successful", response);
        }
    }
}