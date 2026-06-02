using Enterprise.Application.Interfaces;
using Enterprise.Domain.Entities;
using Enterprise.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Enterprise.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly SqlConnectionFactory _factory;

    public UserRepository(SqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task RegisterUserAsync(User user)
    {
        try
        {
            using SqlConnection connection =
                _factory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_RegisterUser",
                    connection
                );

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Name",
                user.Name
            );

            command.Parameters.AddWithValue(
                "@Email",
                user.Email
            );

            command.Parameters.AddWithValue(
                "@PasswordHash",
                user.PasswordHash
            );

            command.Parameters.AddWithValue(
                "@Role",
                user.Role
            );

            command.Parameters.AddWithValue(
                "@DepartmentId",
                user.DepartmentId
            );

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();
        }
        catch
        {
            throw;
        }
    }

    public async Task<User?> GetUserByEmailAsync(
        string email
    )
    {
        try
        {
            using SqlConnection connection =
                _factory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetUserByEmail",
                    connection
                );

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Email",
                email
            );

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetGuid(
                        reader.GetOrdinal("Id")
                    ),

                    Name = reader["Name"].ToString()!,

                    Email = reader["Email"].ToString()!,

                    PasswordHash =
                        reader["PasswordHash"].ToString()!,

                    Role = reader["Role"].ToString()!,

                    DepartmentId = reader.GetGuid(
                        reader.GetOrdinal("DepartmentId")
                    )
                };
            }

            return null;
        }
        catch
        {
            throw;
        }
    }

    public async Task<List<User>> GetDepartmentUsersAsync(
        Guid departmentId
    )
    {
        try
        {
            List<User> users = new();

            using SqlConnection connection =
                _factory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetDepartmentUsers",
                    connection
                );

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@DepartmentId",
                departmentId
            );

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    Id = reader.GetGuid(
                        reader.GetOrdinal("Id")
                    ),

                    Name = reader["Name"].ToString()!,

                    Email = reader["Email"].ToString()!,

                    Role = reader["Role"].ToString()!,

                    DepartmentName =
                        reader["DepartmentName"].ToString()!
                });
            }

            return users;
        }
        catch
        {
            throw;
        }
    }

    public async Task TransferUserDepartmentAsync(
        Guid userId,
        Guid departmentId
    )
    {
        try
        {
            using SqlConnection connection =
                _factory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_TransferUserDepartment",
                    connection
                );

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            command.Parameters.AddWithValue(
                "@DepartmentId",
                departmentId
            );

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();
        }
        catch
        {
            throw;
        }
    }
}