using OnlineExamSystem.Data.DTOs.User;
using OnlineExamSystem.Data.Enums;

namespace OnlineExamSystem.Services.Interfaces;

/// <summary>
/// 用户服务接口
/// </summary>
public interface IUserService
{
    /// <summary>
    /// 获取用户列表
    /// </summary>
    Task<List<UserDto>> GetUsersAsync(UserRole? role = null, int? classId = null);

    /// <summary>
    /// 根据ID获取用户
    /// </summary>
    Task<UserDto?> GetUserByIdAsync(int id);

    /// <summary>
    /// 创建用户
    /// </summary>
    Task<UserDto> CreateUserAsync(CreateUserRequest request);

    /// <summary>
    /// 更新用户
    /// </summary>
    Task<UserDto?> UpdateUserAsync(int id, UpdateUserRequest request);

    /// <summary>
    /// 删除用户
    /// </summary>
    Task<bool> DeleteUserAsync(int id);

    /// <summary>
    /// 获取班级学生列表
    /// </summary>
    Task<List<UserDto>> GetStudentsByClassIdAsync(int classId);

    /// <summary>
    /// 获取学科老师列表
    /// </summary>
    Task<List<UserDto>> GetTeachersBySubjectIdAsync(int subjectId);
}
