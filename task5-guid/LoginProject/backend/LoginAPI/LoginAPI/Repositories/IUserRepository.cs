using LoginAPI.Models;

namespace LoginAPI.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task UpdateUserAsync(User user);
        Task<User?> GetUserByRefreshTokenAsync(
            string refreshToken
        );
    }
}