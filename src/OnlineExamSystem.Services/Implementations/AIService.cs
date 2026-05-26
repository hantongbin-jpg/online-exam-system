using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Services.Implementations;

/// <summary>
/// AI智能体服务实现
/// </summary>
public class AIService : IAIService
{
    private readonly ApplicationDbContext _context;

    public AIService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<AIResponse> AskQuestionAsync(AIRequest request)
    {
        try
        {
            // 获取学科信息作为上下文
            string subjectContext = "";
            if (request.SubjectId.HasValue)
            {
                var subject = await _context.Subjects.FindAsync(request.SubjectId.Value);
                if (subject != null)
                {
                    subjectContext = $"学科：{subject.Name}";
                }
            }

            // 模拟AI响应（实际项目中应接入真实的AI服务）
            var response = GenerateAIResponse(request.Question, subjectContext);

            return new AIResponse
            {
                Success = true,
                Answer = response,
                RelatedResources = new List<string>
                {
                    "https://example.com/study-guide",
                    "https://example.com/practice-tests"
                }
            };
        }
        catch (Exception ex)
        {
            return new AIResponse
            {
                Success = false,
                ErrorMessage = $"AI服务异常：{ex.Message}"
            };
        }
    }

    /// <inheritdoc/>
    public async Task<AIResponse> GetStudyAdviceAsync(int studentId, int? subjectId = null)
    {
        try
        {
            // 获取学生最近的考试记录
            var recentRecords = await _context.ExamRecords
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Subject)
                .Where(r => r.StudentId == studentId && r.IsSubmitted)
                .OrderByDescending(r => r.SubmitTime)
                .Take(5)
                .ToListAsync();

            if (!recentRecords.Any())
            {
                return new AIResponse
                {
                    Success = true,
                    Answer = "你还没有参加过考试。建议你先了解一下各科目的考试内容，做好充分准备。"
                };
            }

            // 分析成绩趋势
            var avgScore = recentRecords.Average(r => r.Score ?? 0);
            var weakSubjects = recentRecords
                .Where(r => r.Score < r.Exam.PassScore)
                .Select(r => r.Exam.Subject.Name)
                .Distinct()
                .ToList();

            var advice = $"根据你最近{recentRecords.Count}次考试的分析：\n\n";
            advice += $"平均分数：{avgScore:F1}分\n\n";

            if (weakSubjects.Any())
            {
                advice += $"需要加强的科目：{string.Join("、", weakSubjects)}\n\n";
                advice += "建议：\n";
                advice += "1. 针对弱项科目进行专项练习\n";
                advice += "2. 多做相关科目的练习题\n";
                advice += "3. 及时向老师请教不懂的问题\n";
            }
            else
            {
                advice += "你的成绩表现良好！继续保持，可以尝试挑战更高难度的题目。";
            }

            return new AIResponse
            {
                Success = true,
                Answer = advice
            };
        }
        catch (Exception ex)
        {
            return new AIResponse
            {
                Success = false,
                ErrorMessage = $"获取学习建议失败：{ex.Message}"
            };
        }
    }

    /// <inheritdoc/>
    public async Task<AIResponse> ExplainQuestionAsync(int questionId)
    {
        try
        {
            var question = await _context.Questions
                .Include(q => q.Exam)
                    .ThenInclude(e => e.Subject)
                .FirstOrDefaultAsync(q => q.Id == questionId);

            if (question == null)
            {
                return new AIResponse
                {
                    Success = false,
                    ErrorMessage = "题目不存在"
                };
            }

            // 生成题目解释
            var explanation = $"题目：{question.Content}\n\n";
            explanation += $"所属科目：{question.Exam.Subject.Name}\n";
            explanation += $"分值：{question.Score}分\n\n";

            if (!string.IsNullOrEmpty(question.OptionA))
            {
                explanation += "选项：\n";
                explanation += $"A. {question.OptionA}\n";
                explanation += $"B. {question.OptionB}\n";
                explanation += $"C. {question.OptionC}\n";
                explanation += $"D. {question.OptionD}\n\n";
            }

            explanation += "提示：这道题考察的是对该知识点的理解和应用能力。建议你先独立思考，再参考相关资料。";

            return new AIResponse
            {
                Success = true,
                Answer = explanation
            };
        }
        catch (Exception ex)
        {
            return new AIResponse
            {
                Success = false,
                ErrorMessage = $"解释题目失败：{ex.Message}"
            };
        }
    }

    /// <summary>
    /// 生成AI响应（模拟）
    /// </summary>
    private string GenerateAIResponse(string question, string subjectContext)
    {
        // 这里是模拟的AI响应，实际项目中应该接入真实的AI服务
        var response = $"感谢你的提问！\n\n";
        response += $"你的问题：{question}\n\n";

        if (!string.IsNullOrEmpty(subjectContext))
        {
            response += $"{subjectContext}\n\n";
        }

        response += "根据我的理解，这个问题涉及到以下知识点：\n\n";
        response += "1. 首先，你需要理解基本概念\n";
        response += "2. 其次，掌握相关的公式和定理\n";
        response += "3. 最后，通过练习来巩固理解\n\n";
        response += "建议你：\n";
        response += "- 查阅教材相关章节\n";
        response += "- 做一些相关的练习题\n";
        response += "- 如果有不明白的地方，可以向老师请教\n\n";
        response += "希望这些信息对你有帮助！";

        return response;
    }
}
