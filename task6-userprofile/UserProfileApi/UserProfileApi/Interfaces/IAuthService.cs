using UserProfileApi.DTOs;

namespace UserProfileApi.Interfaces
{
    public interface IAuthService
    {
        string Login(LoginDto dto);

        string Register(RegisterDto dto);
    }
}