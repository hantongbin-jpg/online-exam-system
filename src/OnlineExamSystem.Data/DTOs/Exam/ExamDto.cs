using OnlineExamSystem.Data.Enums;

namespace OnlineExamSystem.Data.DTOs.Exam;

/// <summary>
/// 考试DTO
/// </summary>
public class ExamDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalScore { get; set; }
    public int PassScore { get; set; }
    public ExamStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// 创建考试请求
/// </summary>
public class CreateExamRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SubjectId { get; set; }
    public int ClassId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalScore { get; set; }
    public int PassScore { get; set; }
    public List<CreateQuestionRequest> Questions { get; set; } = new();
}

/// <summary>
/// 创建题目请求
/// </summary>
public class CreateQuestionRequest
{
    public string Content { get; set; } = string.Empty;
    public string? OptionA { get; set; }
    public string? OptionB { get; set; }
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string CorrectAnswer { get; set; } = string.Empty;
    public int Score { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// 考试详情DTO
/// </summary>
public class ExamDetailDto : ExamDto
{
    public List<QuestionDto> Questions { get; set; } = new();
}

/// <summary>
/// 题目DTO（学生视角，不包含正确答案）
/// </summary>
public class QuestionDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? OptionA { get; set; }
    public string? OptionB { get; set; }
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public int Score { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// 题目DTO（教师视角，包含正确答案）
/// </summary>
public class QuestionWithAnswerDto : QuestionDto
{
    public string CorrectAnswer { get; set; } = string.Empty;
}
