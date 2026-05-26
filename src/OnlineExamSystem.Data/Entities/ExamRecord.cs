using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 考试记录实体
/// </summary>
public class ExamRecord
{
    /// <summary>
    /// 记录ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 考试ID
    /// </summary>
    public int ExamId { get; set; }

    /// <summary>
    /// 学生ID
    /// </summary>
    public int StudentId { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 提交时间
    /// </summary>
    public DateTime? SubmitTime { get; set; }

    /// <summary>
    /// 得分
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 是否已提交
    /// </summary>
    public bool IsSubmitted { get; set; }

    /// <summary>
    /// 是否已批改
    /// </summary>
    public bool IsGraded { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    /// <summary>
    /// 考试
    /// </summary>
    public virtual Exam Exam { get; set; } = null!;

    /// <summary>
    /// 学生
    /// </summary>
    public virtual User Student { get; set; } = null!;

    /// <summary>
    /// 答案列表
    /// </summary>
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
