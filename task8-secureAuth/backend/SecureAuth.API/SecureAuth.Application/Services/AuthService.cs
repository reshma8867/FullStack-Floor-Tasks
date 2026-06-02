using SecureAuth.Application.DTOs;
using SecureAuth.Application.Interfaces;
using SecureAuth.Application.Validators;
using SecureAuth.Domain.Entities;

namespace SecureAuth.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

        if (existingUser != null)
            throw new Exception("Email already exists");

        if (!PasswordValidator.IsValid(dto.Password))
            throw new Exception(
                "Password must contain uppercase, number, special character and minimum 8 chars");

        var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = hash,
            Role = "User"
        };

        user.PasswordHistories.Add(new PasswordHistory
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            PasswordHash = hash,
            CreatedAt = DateTime.UtcNow
        });

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task<string> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email)
            ?? throw new Exception("Invalid credentials");

        if (user.IsLocked)
            throw new Exception("Account locked");

        var validPassword = BCrypt.Net.BCrypt.Verify(
            dto.Password,
            user.PasswordHash);

        if (!validPassword)
        {
            user.FailedLoginAttempts++;

            if (user.FailedLoginAttempts >= 5)
            {
                user.IsLocked = true;
            }

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            throw new Exception("Invalid credentials");
        }

        user.FailedLoginAttempts = 0;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();

        return _jwtTokenGenerator.GenerateToken(user);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new Exception("User not found");

        var validOldPassword = BCrypt.Net.BCrypt.Verify(
            dto.OldPassword,
            user.PasswordHash);

        if (!validOldPassword)
            throw new Exception("Old password incorrect");

        if (!PasswordValidator.IsValid(dto.NewPassword))
            throw new Exception(
                "Password must contain uppercase, number, special character and minimum 8 chars");

        var recentPasswords = user.PasswordHistories
            .OrderByDescending(x => x.CreatedAt)
            .Take(3)
            .ToList();

        foreach (var history in recentPasswords)
        {
            if (BCrypt.Net.BCrypt.Verify(dto.NewPassword, history.PasswordHash))
            {
                throw new Exception("Cannot reuse last 3 passwords");
            }
        }

        var newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        // update user password
        user.PasswordHash = newHash;

        // save NEW password history separately
        var passwordHistory = new PasswordHistory
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            PasswordHash = newHash,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddPasswordHistoryAsync(passwordHistory);

        await _userRepository.UpdateAsync(user);

        await _userRepository.SaveChangesAsync();
    }
    public async Task UnlockAccountAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new Exception("User not found");

        user.IsLocked = false;
        user.FailedLoginAttempts = 0;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
    }
}