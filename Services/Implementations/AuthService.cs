using Microsoft.IdentityModel.Tokens;
using SmartRent.Data;
using SmartRent.DTOs;
using SmartRent.DTOs.Auth;
using SmartRent.Models;
using SmartRent.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
namespace SmartRent.Services.Implementations

{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly INotificationService _notif;

        public AuthService(AppDbContext db, IConfiguration config, INotificationService notif) // Constructor fixed
        {
            _db = db;
            _config = config;
            _notif = notif;
        }

        public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == dto.Email.ToLower()))
                return ServiceResult<AuthResponseDto>.Fail("Email already registered.");

            if (!Enum.TryParse<UserRole>(dto.Role, true, out var role) || role == UserRole.Admin)
                return ServiceResult<AuthResponseDto>.Fail("Role must be 'Organizer' or 'Participant'.");

            if (role == UserRole.Organizer && string.IsNullOrWhiteSpace(dto.OrganizationName))
                return ServiceResult<AuthResponseDto>.Fail("OrganizationName is required for Organizers.");

            var user = new User
            {
                Email = dto.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Role = role,
            };
            _db.Users.Add(user);

            if (role == UserRole.Organizer)
                _db.Organizers.Add(new Organizer
                {
                    UserId = user.UserId,
                    OrganizationName = dto.OrganizationName!,
                    Bio = dto.Bio,
                    WebsiteUrl = dto.WebsiteUrl,
                });
            else
                _db.Participants.Add(new Participant { UserId = user.UserId });

            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                user.UserId, 
                "Welcome to SmartRent!", 
                "We are glad to have you here. Start exploring events now!", 
                NotificationType.Information
            );

            return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Token = GenerateToken(user),
                UserId = user.UserId.ToString(),
                Email = user.Email,
                FullName = $"{user.FirstName} {user.LastName}",
                Role = role.ToString(),
            });
        }

        public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ServiceResult<AuthResponseDto>.Fail("Invalid email or password.");

            if (!user.IsActive) return ServiceResult<AuthResponseDto>.Fail("Account is inactive.");
            if (user.IsBlocked) return ServiceResult<AuthResponseDto>.Fail($"Account is blocked. Reason: {user.BlockedReason}");

            return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Token = GenerateToken(user),
                UserId = user.UserId.ToString(),
                Email = user.Email,
                FullName = $"{user.FirstName} {user.LastName}",
                Role = user.Role.ToString(),
            });
        }

        private string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim(ClaimTypes.Role,           user.Role.ToString()),
            new Claim("FullName",                $"{user.FirstName} {user.LastName}"),
        };
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
