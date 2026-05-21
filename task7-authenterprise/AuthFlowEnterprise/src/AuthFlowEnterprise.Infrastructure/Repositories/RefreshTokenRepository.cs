using AuthFlowEnterprise.Application.Interfaces.Repositories;
using AuthFlowEnterprise.Domain.Entities;
using AuthFlowEnterprise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthFlowEnterprise.Infrastructure.Repositories;

public class RefreshTokenRepository
    : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        RefreshToken token)
    {
        await _context.RefreshTokens
            .AddAsync(token);

        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> GetByTokenAsync(
        string token)
    {
        return await _context.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(
                x => x.Token == token);
    }

    public async Task UpdateAsync(
        RefreshToken token)
    {
        _context.RefreshTokens.Update(token);

        await _context.SaveChangesAsync();
    }
}