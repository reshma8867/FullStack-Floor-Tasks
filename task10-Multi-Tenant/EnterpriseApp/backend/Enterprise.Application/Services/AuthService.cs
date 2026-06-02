using Enterprise.Application.DTOs;
using Enterprise.Application.Interfaces;
using Enterprise.Domain.Entities;

namespace Enterprise.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repository;

    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository repository,
        IJwtService jwtService
    )
    {
        _repository = repository;
        _jwtService = jwtService;
    }

    public async Task<string> RegisterAsync(RegisterDto dto)
    {
        try
        {
            var existingUser =
                await _repository.GetUserByEmailAsync(
                    dto.Email
                );

            if (existingUser != null)
            {
                throw new Exception(
                    "User already exists"
                );
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User",
                DepartmentId = dto.DepartmentId
            };

            await _repository.RegisterUserAsync(user);

            return "User Registered Successfully";
        }
        catch
        {
            throw;
        }
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        try
        {
            var user =
                await _repository.GetUserByEmailAsync(
                    dto.Email
                );

            if (user == null)
            {
                throw new Exception(
                    "Invalid Email"
                );
            }

            bool validPassword =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash
                );

            if (!validPassword)
            {
                throw new Exception(
                    "Invalid Password"
                );
            }

            return _jwtService.GenerateToken(user);
        }
        catch
        {
            throw;
        }
    }
}