using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 班级实体
/// </summary>
public class Class
{
    /// <summary>
    /// 班级ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 班级名称
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 班级描述
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// 班主任ID
    /// </summary>
    public int? HeadTeacherId { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    /// <summary>
    /// 班主任
    /// </summary>
    public virtual User? HeadTeacher { get; set; }

    /// <summary>
    /// 班级学生
    /// </summary>
    public virtual ICollection<User> Students { get; set; } = new List<User>();
}
