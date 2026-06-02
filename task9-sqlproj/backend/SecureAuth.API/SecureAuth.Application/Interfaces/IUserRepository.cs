using SecureAuth.Domain.Entities;

namespace SecureAuth.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(Guid id);

        Task AddAsync(User user);

        Task UpdateAsync(User user);

        Task AddPasswordHistoryAsync(PasswordHistory history);

        Task SaveChangesAsync();
    }
}
