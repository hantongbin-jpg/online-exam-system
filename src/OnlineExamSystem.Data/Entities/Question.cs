using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Data.Entities;

/// <summary>
/// 题目实体
/// </summary>
public class Question
{
    /// <summary>
    /// 题目ID
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 考试ID
    /// </summary>
    public int ExamId { get; set; }

    /// <summary>
    /// 题目内容
    /// </summary>
    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 选项A
    /// </summary>
    [MaxLength(500)]
    public string? OptionA { get; set; }

    /// <summary>
    /// 选项B
    /// </summary>
    [MaxLength(500)]
    public string? OptionB { get; set; }

    /// <summary>
    /// 选项C
    /// </summary>
    [MaxLength(500)]
    public string? OptionC { get; set; }

    /// <summary>
    /// 选项D
    /// </summary>
    [MaxLength(500)]
    public string? OptionD { get; set; }

    /// <summary>
    /// 正确答案
    /// </summary>
    [Required]
    [MaxLength(10)]
    public string CorrectAnswer { get; set; } = string.Empty;

    /// <summary>
    /// 分值
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// 题目序号
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    /// <summary>
    /// 所属考试
    /// </summary>
    public virtual Exam Exam { get; set; } = null!;

    /// <summary>
    /// 答案记录
    /// </summary>
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
