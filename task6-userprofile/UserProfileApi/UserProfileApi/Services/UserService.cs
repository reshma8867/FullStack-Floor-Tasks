using System.Security.Claims;
using UserProfileApi.Data;
using UserProfileApi.DTOs;
using UserProfileApi.Interfaces;

namespace UserProfileApi.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserResponseDto?> GetUser(Guid guid)
        {
            var user = await _context.Users.FindAsync(guid);

            if (user == null)
            {
                return null;
            }

            return new UserResponseDto
            {
                Id = user.Id,

                Name = user.Name,

                Email = user.Email,

                ProfilePictureUrl = user.ProfilePicturePath
            };
        }

        public async Task<object> UploadProfilePicture(
            Guid guid,
            IFormFile file,
            ClaimsPrincipal currentUser,
            HttpRequest request)
        {
            var user = await _context.Users.FindAsync(guid);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            var loggedInUserId =
                currentUser.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value;

            var role =
                currentUser.FindFirst(
                    ClaimTypes.Role)?.Value;

            if (loggedInUserId != guid.ToString()
                && role != "Admin")
            {
                throw new Exception(
                    "You are not allowed to change this profile picture");
            }

            if (file == null || file.Length == 0)
            {
                throw new Exception("No file uploaded");
            }

            if (file.Length > 2 * 1024 * 1024)
            {
                throw new Exception(
                    "File size exceeds 2MB");
            }

            var allowedExtensions =
                new[] { ".jpg", ".jpeg", ".png" };

            var extension =
                Path.GetExtension(file.FileName)
                .ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                throw new Exception(
                    "Only JPG and PNG files are allowed");
            }

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "profilepics");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(
                    uploadsFolder);
            }

            var uniqueFileName =
                $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(
                uploadsFolder,
                uniqueFileName);

            using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            user.ProfilePicturePath =
                $"{request.Scheme}://{request.Host}/uploads/profilepics/{uniqueFileName}";

            await _context.SaveChangesAsync();

            return new
            {
                Message =
                    "Profile picture uploaded successfully",

                ProfilePictureUrl =
                    user.ProfilePicturePath
            };
        }
    }
}