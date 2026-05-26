namespace OnlineExamSystem.Services.Interfaces;

/// <summary>
/// AI智能体服务接口
/// </summary>
public interface IAIService
{
    /// <summary>
    /// 发送问题到AI智能体
    /// </summary>
    Task<AIResponse> AskQuestionAsync(AIRequest request);

    /// <summary>
    /// 获取学习建议
    /// </summary>
    Task<AIResponse> GetStudyAdviceAsync(int studentId, int? subjectId = null);

    /// <summary>
    /// 解释题目
    /// </summary>
    Task<AIResponse> ExplainQuestionAsync(int questionId);
}

/// <summary>
/// AI请求
/// </summary>
public class AIRequest
{
    /// <summary>
    /// 用户问题
    /// </summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// 学科ID（可选）
    /// </summary>
    public int? SubjectId { get; set; }

    /// <summary>
    /// 上下文（可选）
    /// </summary>
    public string? Context { get; set; }
}

/// <summary>
/// AI响应
/// </summary>
public class AIResponse
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 回答内容
    /// </summary>
    public string Answer { get; set; } = string.Empty;

    /// <summary>
    /// 相关资源链接
    /// </summary>
    public List<string>? RelatedResources { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string? ErrorMessage { get; set; }
}
