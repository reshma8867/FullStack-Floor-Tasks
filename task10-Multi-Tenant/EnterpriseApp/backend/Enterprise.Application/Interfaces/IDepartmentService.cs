using Enterprise.Application.DTOs;
using Enterprise.Domain.Entities;

namespace Enterprise.Application.Interfaces;

public interface IDepartmentService
{
    Task<List<User>> GetDepartmentUsersAsync(
        Guid loggedInDepartmentId,
        string role,
        Guid requestedDepartmentId
    );

    Task<string> TransferDepartmentAsync(
        TransferDepartmentDto dto
    );
}