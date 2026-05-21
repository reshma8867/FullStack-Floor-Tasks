namespace AuthFlowEnterprise.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string role);

    string GenerateRefreshToken();
}