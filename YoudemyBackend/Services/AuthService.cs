using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs.Auth;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;

namespace YoudemyBackend.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;

        public AuthService(IUnitOfWork uow, IConfiguration config)
        {
            _uow = uow;
            _config = config;
        }

        public async Task<AuthResponseDto> SignupAsync(SignupDto dto)
        {
            if (await _uow.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email already in use");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = Role.Student
            };

            _uow.Users.Add(user);
            await _uow.SaveChangesAsync();

            return new AuthResponseDto { Token = GenerateJwt(user), User = ToDto(user) };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return new AuthResponseDto { Token = GenerateJwt(user), User = ToDto(user) };
        }

        public async Task<UserDto> GetMeAsync(Guid userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId) ?? throw new Exception("User not found");
            return ToDto(user);
        }

        private string GenerateJwt(User user)
        {
            var secret = _config["Jwt:Secret"] ?? throw new Exception("Jwt:Secret is required");
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expiryMinutes = int.Parse(_config["Jwt:AccessTokenExpireMinutes"] ?? "60");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[] {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.UtcNow.AddMinutes(expiryMinutes), signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static UserDto ToDto(User user) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            AvatarUrl = user.AvatarUrl,
            Bio = user.Bio
        };
    }
}
