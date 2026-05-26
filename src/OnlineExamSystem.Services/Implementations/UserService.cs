using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Data.DTOs.User;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Services.Implementations;

/// <summary>
/// 用户服务实现
/// </summary>
public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<List<UserDto>> GetUsersAsync(UserRole? role = null, int? classId = null)
    {
        var query = _context.Users
            .Include(u => u.Class)
            .Include(u => u.Subject)
            .AsQueryable();

        if (role.HasValue)
            query = query.Where(u => u.Role == role.Value);

        if (classId.HasValue)
            query = query.Where(u => u.ClassId == classId.Value);

        return await query.Select(u => MapToDto(u)).ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _context.Users
            .Include(u => u.Class)
            .Include(u => u.Subject)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user == null ? null : MapToDto(user);
    }

    /// <inheritdoc/>
    public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
    {
        var user = new User
        {
            Username = request.Username,
            PasswordHash = AuthService.HashPassword(request.Password),
            RealName = request.RealName,
            Email = request.Email,
            Phone = request.Phone,
            Role = request.Role,
            ClassId = request.ClassId,
            SubjectId = request.SubjectId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return await GetUserByIdAsync(user.Id) ?? throw new Exception("创建用户失败");
    }

    /// <inheritdoc/>
    public async Task<UserDto?> UpdateUserAsync(int id, UpdateUserRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return null;

        user.RealName = request.RealName;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.ClassId = request.ClassId;
        user.SubjectId = request.SubjectId;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetUserByIdAsync(id);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return false;

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc/>
    public async Task<List<UserDto>> GetStudentsByClassIdAsync(int classId)
    {
        return await _context.Users
            .Include(u => u.Class)
            .Where(u => u.ClassId == classId && u.Role == UserRole.Student && u.IsActive)
            .Select(u => MapToDto(u))
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<List<UserDto>> GetTeachersBySubjectIdAsync(int subjectId)
    {
        return await _context.Users
            .Include(u => u.Subject)
            .Where(u => u.SubjectId == subjectId && u.Role == UserRole.SubjectTeacher && u.IsActive)
            .Select(u => MapToDto(u))
            .ToListAsync();
    }

    /// <summary>
    /// 映射到DTO
    /// </summary>
    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            RealName = user.RealName,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            RoleName = user.Role switch
            {
                UserRole.Admin => "系统管理员",
                UserRole.HeadTeacher => "班主任",
                UserRole.SubjectTeacher => "代课老师",
                UserRole.Student => "学生",
                _ => "未知"
            },
            ClassId = user.ClassId,
            ClassName = user.Class?.Name,
            SubjectId = user.SubjectId,
            SubjectName = user.Subject?.Name,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}
