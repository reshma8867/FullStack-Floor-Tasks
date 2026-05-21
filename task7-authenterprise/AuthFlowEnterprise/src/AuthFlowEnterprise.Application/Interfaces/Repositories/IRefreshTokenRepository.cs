using AuthFlowEnterprise.Domain.Entities;

namespace AuthFlowEnterprise.Application.Interfaces.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);

        Task<RefreshToken?> GetByTokenAsync(string token);

        Task UpdateAsync(RefreshToken token);
    }
}
