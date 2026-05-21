using System.Security.Claims;
using UserProfileApi.DTOs;

namespace UserProfileApi.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto?> GetUser(Guid guid);

        Task<object> UploadProfilePicture(
            Guid guid,
            IFormFile file,
            ClaimsPrincipal currentUser,
            HttpRequest request);
    }
}