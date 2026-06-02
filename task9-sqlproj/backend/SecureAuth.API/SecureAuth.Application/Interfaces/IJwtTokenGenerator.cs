using SecureAuth.Domain.Entities;

namespace SecureAuth.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
