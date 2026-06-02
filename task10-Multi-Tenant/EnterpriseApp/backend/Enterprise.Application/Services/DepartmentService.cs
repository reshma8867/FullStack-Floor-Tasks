using Enterprise.Application.DTOs;
using Enterprise.Application.Interfaces;
using Enterprise.Domain.Entities;

namespace Enterprise.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IUserRepository _repository;

    public DepartmentService(
        IUserRepository repository
    )
    {
        _repository = repository;
    }

    public async Task<List<User>> GetDepartmentUsersAsync(
        Guid loggedInDepartmentId,
        string role,
        Guid requestedDepartmentId
    )
    {
        try
        {
            if (
                role == "Manager"
                &&
                loggedInDepartmentId != requestedDepartmentId
            )
            {
                throw new Exception(
                    "Managers can only access their own department"
                );
            }

            return await _repository
                .GetDepartmentUsersAsync(
                    requestedDepartmentId
                );
        }
        catch
        {
            throw;
        }
    }

    public async Task<string> TransferDepartmentAsync(
        TransferDepartmentDto dto
    )
    {
        try
        {
            await _repository
                .TransferUserDepartmentAsync(
                    dto.UserId,
                    dto.DepartmentId
                );

            return "Department transferred successfully";
        }
        catch
        {
            throw;
        }
    }
}