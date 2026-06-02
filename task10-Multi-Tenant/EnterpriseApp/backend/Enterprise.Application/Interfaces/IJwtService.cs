using Enterprise.Domain.Entities;

namespace Enterprise.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}