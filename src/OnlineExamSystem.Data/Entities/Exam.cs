using System.ComponentModel.DataAnnotations;
using OnlineExamSystem.Data.Enums;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 考试实体
/// </summary>
public class Exam
{
    /// <summary>
    /// 考试ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 考试标题
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 考试描述
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// 学科ID
    /// </summary>
    public int SubjectId { get; set; }

    /// <summary>
    /// 班级ID
    /// </summary>
    public int ClassId { get; set; }

    /// <summary>
    /// 创建老师ID
    /// </summary>
    public int CreatedByUserId { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 考试时长（分钟）
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// 总分
    /// </summary>
    public int TotalScore { get; set; }

    /// <summary>
    /// 及格分数
    /// </summary>
    public int PassScore { get; set; }

    /// <summary>
    /// 考试状态
    /// </summary>
    public ExamStatus Status { get; set; } = ExamStatus.NotStarted;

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
    /// 学科
    /// </summary>
    public virtual Subject Subject { get; set; } = null!;

    /// <summary>
    /// 班级
    /// </summary>
    public virtual Class Class { get; set; } = null!;

    /// <summary>
    /// 创建老师
    /// </summary>
    public virtual User CreatedByUser { get; set; } = null!;

    /// <summary>
    /// 考试题目
    /// </summary>
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    /// <summary>
    /// 考试记录
    /// </summary>
    public virtual ICollection<ExamRecord> ExamRecords { get; set; } = new List<ExamRecord>();
}
