using LoginAPI.Data;
using LoginAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LoginAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == email
                );
        }
        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
        }
        public async Task<User?> GetUserByRefreshTokenAsync(
            string refreshToken
        )
        {
            return await _context.Users
            .FirstOrDefaultAsync(u =>
            u.RefreshToken == refreshToken
            );
        }
    }
}