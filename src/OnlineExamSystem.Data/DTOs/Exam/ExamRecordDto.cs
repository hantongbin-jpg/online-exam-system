namespace OnlineExamSystem.Data.DTOs.Exam;

/// <summary>
/// 考试记录DTO
/// </summary>
public class ExamRecordDto
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
    public int? Score { get; set; }
    public int TotalScore { get; set; }
    public bool IsSubmitted { get; set; }
    public bool IsGraded { get; set; }
    public bool IsPassed { get; set; }
}

/// <summary>
/// 提交考试请求
/// </summary>
public class SubmitExamRequest
{
    public int ExamId { get; set; }
    public List<SubmitAnswerRequest> Answers { get; set; } = new();
}

/// <summary>
/// 提交答案请求
/// </summary>
public class SubmitAnswerRequest
{
    public int QuestionId { get; set; }
    public string? StudentAnswer { get; set; }
}

/// <summary>
/// 开始考试响应
/// </summary>
public class StartExamResponse
{
    public int ExamRecordId { get; set; }
    public ExamDetailDto Exam { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
