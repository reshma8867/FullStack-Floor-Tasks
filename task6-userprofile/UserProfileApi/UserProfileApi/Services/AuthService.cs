using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserProfileApi.Data;
using UserProfileApi.DTOs;
using UserProfileApi.Interfaces;
using UserProfileApi.Models;

namespace UserProfileApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        private readonly IConfiguration _configuration;

        public AuthService(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public string Login(LoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(x =>
                    x.Email == dto.Email);

            if (user == null)
            {
                throw new Exception("Invalid email");
            }

            bool isPasswordCorrect =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.Password);

            if (!isPasswordCorrect)
            {
                throw new Exception("Invalid password");
            }

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Role,
                    user.Role),

                new Claim(
                    ClaimTypes.Email,
                    user.Email)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var creds =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token =
                new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: creds);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        public string Register(RegisterDto dto)
        {
            var existingUser =
                _context.Users.FirstOrDefault(
                    x => x.Email == dto.Email);

            if (existingUser != null)
            {
                throw new Exception(
                    "Email already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),

                Name = dto.Name,

                Email = dto.Email,

                Password =
                    BCrypt.Net.BCrypt.HashPassword(
                        dto.Password),

                Role = "User"
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            return "User registered successfully";
        }
    }
}