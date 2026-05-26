using System.ComponentModel.DataAnnotations;
using OnlineExamSystem.Data.Enums;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 用户实体
/// </summary>
public class User
{
    /// <summary>
    /// 用户ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// 密码哈希
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 真实姓名
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string RealName { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱
    /// </summary>
    [MaxLength(100)]
    public string? Email { get; set; }

    /// <summary>
    /// 手机号
    /// </summary>
    [MaxLength(20)]
    public string? Phone { get; set; }

    /// <summary>
    /// 用户角色
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// 所属班级ID（学生和班主任使用）
    /// </summary>
    public int? ClassId { get; set; }

    /// <summary>
    /// 所属学科ID（代课老师使用）
    /// </summary>
    public int? SubjectId { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // 导航属性
    /// <summary>
    /// 所属班级
    /// </summary>
    public virtual Class? Class { get; set; }

    /// <summary>
    /// 所属学科
    /// </summary>
    public virtual Subject? Subject { get; set; }

    /// <summary>
    /// 考试记录
    /// </summary>
    public virtual ICollection<ExamRecord> ExamRecords { get; set; } = new List<ExamRecord>();
}
