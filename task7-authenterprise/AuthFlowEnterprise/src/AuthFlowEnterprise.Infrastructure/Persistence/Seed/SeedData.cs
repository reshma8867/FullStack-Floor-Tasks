using AuthFlowEnterprise.Domain.Entities;
using AuthFlowEnterprise.Domain.Enums;
using AuthFlowEnterprise.Infrastructure.Persistence;

namespace AuthFlowEnterprise.Infrastructure.Persistence.Seed;

public static class SeedData
{
    public static async Task InitializeAsync(
        ApplicationDbContext context)
    {
        if (context.Users.Any())
        {
            return;
        }

        var admin = new User
        {
            Id = Guid.NewGuid(),

            Name = "Super Admin",

            Email = "admin@authflow.com",

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    "Admin@123"),

            Role = Role.Admin,

            IsFirstLogin = false,

            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}