using AuthFlowEnterprise.Application.DTOs.Admin;
using AuthFlowEnterprise.Application.Interfaces.Repositories;
using AuthFlowEnterprise.Application.Interfaces.Services;
using AuthFlowEnterprise.Domain.Entities;
using AuthFlowEnterprise.Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace AuthFlowEnterprise.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly IUserRepository _userRepository;

    private readonly IPasswordService _passwordService;

    private readonly IEmailService _emailService;

    private readonly IConfiguration _configuration;

    public AdminService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;

        _passwordService = passwordService;

        _emailService = emailService;

        _configuration = configuration;
    }

    public async Task<string> CreateUserAsync(
        CreateUserDto request)
    {
        var existingUser =
            await _userRepository.GetByEmailAsync(
                request.Email);

        if (existingUser is not null)
        {
            throw new Exception("Email already exists");
        }

        var tempPassword =
            GenerateTemporaryPassword();

        Enum.TryParse<Role>(
            request.Role,
            true,
            out var role);

        var user = new User
        {
            Id = Guid.NewGuid(),

            Name = request.Name,

            Email = request.Email,

            PasswordHash =
                _passwordService.HashPassword(
                    tempPassword),

            Role = role,

            IsFirstLogin = true
        };

        await _userRepository.AddAsync(user);

        var loginLink =
            $"{_configuration["FrontendUrl"]}/login";

        await _emailService
            .SendUserCredentialsEmailAsync(
                user.Email,
                user.Name,
                tempPassword,
                loginLink);

        return tempPassword;
    }

    private string GenerateTemporaryPassword()
    {
        return "Temp@" + Random.Shared.Next(1000, 9999);
    }
}