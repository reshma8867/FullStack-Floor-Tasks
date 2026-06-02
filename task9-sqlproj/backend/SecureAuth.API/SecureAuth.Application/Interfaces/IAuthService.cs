using SecureAuth.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecureAuth.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginRequestDto dto);

        Task RegisterAsync(RegisterDto dto);

        Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto);

        Task UnlockAccountAsync(Guid userId);
    }
}
