using Microsoft.EntityFrameworkCore;
using SecureAuth.Application.Interfaces;
using SecureAuth.Domain.Entities;
using SecureAuth.Infrastructure.Data;

namespace SecureAuth.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(x => x.PasswordHistories)
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(x => x.PasswordHistories)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task AddPasswordHistoryAsync(PasswordHistory history)
        {
            await _context.PasswordHistories.AddAsync(history);
        }
        public Task UpdateAsync(User user)
        {
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}