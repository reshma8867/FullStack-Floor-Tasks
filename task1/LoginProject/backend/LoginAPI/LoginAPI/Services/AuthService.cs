using LoginAPI.DTOs;
using LoginAPI.Repositories;

namespace LoginAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<(bool Success, string Message, LoginResponseDto? User)> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user == null)
            {
                return (false, "User not found", null);
            }

            if (!user.IsActive)
            {
                return (false, "Account inactive", null);
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash
            );

            if (!isPasswordValid)
            {
                return (false, "Wrong password", null);
            }

            var response = new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Role = user.Role
            };

            return (true, "Login successful", response);
        }
    }
}