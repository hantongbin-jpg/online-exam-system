using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OnlineExamSystem.Data;
using OnlineExamSystem.Data.DTOs.Auth;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Services.Implementations;

/// <summary>
/// 认证服务实现
/// </summary>
public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    /// <inheritdoc/>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Class)
            .Include(u => u.Subject)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

        if (user == null)
            return null;

        if (!VerifyPassword(request.Password, user.PasswordHash))
            return null;

        var token = GenerateJwtToken(user);
        var expiration = DateTime.UtcNow.AddHours(24);

        return new LoginResponse
        {
            Token = token,
            Expiration = expiration,
            UserInfo = new UserInfo
            {
                Id = user.Id,
                Username = user.Username,
                RealName = user.RealName,
                Role = user.Role.ToString(),
                ClassId = user.ClassId,
                ClassName = user.Class?.Name,
                SubjectId = user.SubjectId,
                SubjectName = user.Subject?.Name
            }
        };
    }

    /// <inheritdoc/>
    public async Task<UserInfo?> ValidateTokenAsync(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"] ?? "YourSuperSecretKeyHere1234567890123456");

        try
        {
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"] ?? "OnlineExamSystem",
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"] ?? "OnlineExamSystem",
                ClockSkew = TimeSpan.Zero
            }, out _);

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return null;

            var user = await _context.Users
                .Include(u => u.Class)
                .Include(u => u.Subject)
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

            if (user == null)
                return null;

            return new UserInfo
            {
                Id = user.Id,
                Username = user.Username,
                RealName = user.RealName,
                Role = user.Role.ToString(),
                ClassId = user.ClassId,
                ClassName = user.Class?.Name,
                SubjectId = user.SubjectId,
                SubjectName = user.Subject?.Name
            };
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return false;

        if (!VerifyPassword(oldPassword, user.PasswordHash))
            return false;

        user.PasswordHash = HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// 生成JWT Token
    /// </summary>
    private string GenerateJwtToken(Data.Entities.User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"] ?? "YourSuperSecretKeyHere1234567890123456");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("RealName", user.RealName)
        };

        if (user.ClassId.HasValue)
            claims.Add(new Claim("ClassId", user.ClassId.Value.ToString()));

        if (user.SubjectId.HasValue)
            claims.Add(new Claim("SubjectId", user.SubjectId.Value.ToString()));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(24),
            Issuer = _configuration["Jwt:Issuer"] ?? "OnlineExamSystem",
            Audience = _configuration["Jwt:Audience"] ?? "OnlineExamSystem",
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    /// <summary>
    /// 哈希密码
    /// </summary>
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    /// <summary>
    /// 验证密码
    /// </summary>
    private static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}
