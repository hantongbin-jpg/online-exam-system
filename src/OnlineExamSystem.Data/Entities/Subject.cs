using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 学科实体
/// </summary>
public class Subject
{
    /// <summary>
    /// 学科ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 学科名称
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 学科描述
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }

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
    /// 代课老师列表
    /// </summary>
    public virtual ICollection<User> Teachers { get; set; } = new List<User>();

    /// <summary>
    /// 学科考试列表
    /// </summary>
    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
