using LoginAPI.Helpers;
using LoginAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LoginAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbHelper _dbHelper;

        public UserRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using SqlConnection con =
                _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand("sp_LoginUser", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    UserGuid = (Guid)reader["UserGuid"],
                    Name = reader["Name"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PasswordHash = reader["PasswordHash"].ToString()!,
                    Role = reader["Role"].ToString()!,
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    RefreshToken =
                        reader["RefreshToken"]?.ToString(),

                    RefreshTokenExpiryTime =
                        reader["RefreshTokenExpiryTime"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(
                            reader["RefreshTokenExpiryTime"]
                        )
                };
            }

            return null;
        }

        public async Task<User?> GetUserByRefreshTokenAsync(
            string refreshToken
        )
        {
            using SqlConnection con =
                _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_GetUserByRefreshToken",
                    con
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@RefreshToken",
                refreshToken
            );

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    UserGuid = Guid.Parse(reader["UserGuid"].ToString()!),
                    Name = reader["Name"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PasswordHash =
                        reader["PasswordHash"].ToString()!,
                    Role = reader["Role"].ToString()!,
                    IsActive =
                        Convert.ToBoolean(reader["IsActive"]),
                    RefreshToken =
                        reader["RefreshToken"]?.ToString(),

                    RefreshTokenExpiryTime =
                        reader["RefreshTokenExpiryTime"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(
                            reader["RefreshTokenExpiryTime"]
                        )
                };
            }

            return null;
        }

        public async Task UpdateUserAsync(User user)
        {
            using SqlConnection con =
                _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_UpdateRefreshToken",
                    con
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", user.Id);

            cmd.Parameters.AddWithValue(
                "@RefreshToken",
                user.RefreshToken
            );

            cmd.Parameters.AddWithValue(
                "@Expiry",
                user.RefreshTokenExpiryTime
            );

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }
    }
}