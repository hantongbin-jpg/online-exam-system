using OnlineExamSystem.Services.Implementations;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Tests;

/// <summary>
/// AI服务测试
/// </summary>
public class AIServiceTests
{
    [Fact]
    public async Task AskQuestionAsync_ValidQuestion_ReturnsResponse()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var aiService = new AIService(context);

        var request = new AIRequest
        {
            Question = "如何学好数学？"
        };

        // Act
        var response = await aiService.AskQuestionAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.NotEmpty(response.Answer);
    }

    [Fact]
    public async Task GetStudyAdviceAsync_StudentWithRecords_ReturnsAdvice()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);
        var aiService = new AIService(context);

        // 先提交一个考试
        await examService.StartExamAsync(1, 4);
        var submitRequest = new Data.DTOs.Exam.SubmitExamRequest
        {
            ExamId = 1,
            Answers = new List<Data.DTOs.Exam.SubmitAnswerRequest>
            {
                new Data.DTOs.Exam.SubmitAnswerRequest { QuestionId = 1, StudentAnswer = "B" }
            }
        };
        await examService.SubmitExamAsync(submitRequest, 4);

        // Act
        var response = await aiService.GetStudyAdviceAsync(4);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.NotEmpty(response.Answer);
    }

    [Fact]
    public async Task ExplainQuestionAsync_ExistingQuestion_ReturnsExplanation()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var aiService = new AIService(context);

        // Act
        var response = await aiService.ExplainQuestionAsync(1);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.NotEmpty(response.Answer);
    }

    [Fact]
    public async Task ExplainQuestionAsync_NonExistingQuestion_ReturnsError()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var aiService = new AIService(context);

        // Act
        var response = await aiService.ExplainQuestionAsync(999);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.NotNull(response.ErrorMessage);
        Assert.NotEmpty(response.ErrorMessage);
    }
}
