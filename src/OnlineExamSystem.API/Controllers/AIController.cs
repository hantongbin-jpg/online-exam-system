using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamSystem.Services.Interfaces;
using System.Security.Claims;

namespace OnlineExamSystem.API.Controllers;

/// <summary>
/// AI智能体控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    /// <summary>
    /// 向AI智能体提问
    /// </summary>
    [HttpPost("ask")]
    public async Task<ActionResult<AIResponse>> AskQuestion([FromBody] AIRequest request)
    {
        var response = await _aiService.AskQuestionAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// 获取学习建议
    /// </summary>
    [HttpGet("study-advice")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<AIResponse>> GetStudyAdvice([FromQuery] int? subjectId = null)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var response = await _aiService.GetStudyAdviceAsync(currentUserId, subjectId);
        return Ok(response);
    }

    /// <summary>
    /// 解释题目
    /// </summary>
    [HttpGet("explain-question/{questionId}")]
    public async Task<ActionResult<AIResponse>> ExplainQuestion(int questionId)
    {
        var response = await _aiService.ExplainQuestionAsync(questionId);
        return Ok(response);
    }
}
