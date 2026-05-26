using OnlineExamSystem.Data.DTOs.Auth;

namespace OnlineExamSystem.Services.Interfaces;

/// <summary>
/// 认证服务接口
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// 用户登录
    /// </summary>
    Task<LoginResponse?> LoginAsync(LoginRequest request);

    /// <summary>
    /// 验证Token
    /// </summary>
    Task<UserInfo?> ValidateTokenAsync(string token);

    /// <summary>
    /// 修改密码
    /// </summary>
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
}
