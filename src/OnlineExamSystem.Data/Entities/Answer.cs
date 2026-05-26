using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 答案实体
/// </summary>
public class Answer
{
    /// <summary>
    /// 答案ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 考试记录ID
    /// </summary>
    public int ExamRecordId { get; set; }

    /// <summary>
    /// 题目ID
    /// </summary>
    public int QuestionId { get; set; }

    /// <summary>
    /// 学生答案
    /// </summary>
    [MaxLength(10)]
    public string? StudentAnswer { get; set; }

    /// <summary>
    /// 是否正确
    /// </summary>
    public bool? IsCorrect { get; set; }

    /// <summary>
    /// 得分
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    /// <summary>
    /// 考试记录
    /// </summary>
    public virtual ExamRecord ExamRecord { get; set; } = null!;

    /// <summary>
    /// 题目
    /// </summary>
    public virtual Question Question { get; set; } = null!;
}
