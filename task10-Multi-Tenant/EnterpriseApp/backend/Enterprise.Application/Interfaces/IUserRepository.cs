using Enterprise.Domain.Entities;

namespace Enterprise.Application.Interfaces;

public interface IUserRepository
{
    Task RegisterUserAsync(User user);

    Task<User?> GetUserByEmailAsync(string email);

    Task<List<User>> GetDepartmentUsersAsync(Guid departmentId);

    Task TransferUserDepartmentAsync(Guid userId, Guid departmentId);
}