using System.ComponentModel.DataAnnotations;

namespace UserProfileApi.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string? ProfilePicturePath { get; set; }

        public string Role { get; set; } = "User";
    }
}