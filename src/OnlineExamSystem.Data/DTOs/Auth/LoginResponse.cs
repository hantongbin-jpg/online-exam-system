namespace OnlineExamSystem.Data.DTOs.Auth;

/// <summary>
/// 登录响应
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// JWT Token
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime Expiration { get; set; }

    /// <summary>
    /// 用户信息
    /// </summary>
    public UserInfo UserInfo { get; set; } = null!;
}

/// <summary>
/// 用户信息
/// </summary>
public class UserInfo
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// 真实姓名
    /// </summary>
    public string RealName { get; set; } = string.Empty;

    /// <summary>
    /// 角色
    /// </summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// 班级ID
    /// </summary>
    public int? ClassId { get; set; }

    /// <summary>
    /// 班级名称
    /// </summary>
    public string? ClassName { get; set; }

    /// <summary>
    /// 学科ID
    /// </summary>
    public int? SubjectId { get; set; }

    /// <summary>
    /// 学科名称
    /// </summary>
    public string? SubjectName { get; set; }
}
