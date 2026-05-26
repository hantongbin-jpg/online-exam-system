using OnlineExamSystem.Data.DTOs.Exam;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Implementations;

namespace OnlineExamSystem.Tests;

/// <summary>
/// 考试服务测试
/// </summary>
public class ExamServiceTests
{
    [Fact]
    public async Task GetExamsAsync_ReturnsExams()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // Act
        var exams = await examService.GetExamsAsync();

        // Assert
        Assert.NotNull(exams);
        Assert.True(exams.Count > 0);
    }

    [Fact]
    public async Task GetExamByIdAsync_ExistingExam_ReturnsExam()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // Act
        var exam = await examService.GetExamByIdAsync(1);

        // Assert
        Assert.NotNull(exam);
        Assert.Equal("数学期中考试", exam.Title);
    }

    [Fact]
    public async Task GetExamByIdAsync_NonExistingExam_ReturnsNull()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // Act
        var exam = await examService.GetExamByIdAsync(999);

        // Assert
        Assert.Null(exam);
    }

    [Fact]
    public async Task CreateExamAsync_ValidRequest_CreatesExam()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        var request = new CreateExamRequest
        {
            Title = "英语期中考试",
            Description = "英语期中考试",
            SubjectId = 2,
            ClassId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(3),
            DurationMinutes = 120,
            TotalScore = 100,
            PassScore = 60,
            Questions = new List<CreateQuestionRequest>
            {
                new CreateQuestionRequest
                {
                    Content = "What is 'hello' in Chinese?",
                    OptionA = "你好",
                    OptionB = "再见",
                    OptionC = "谢谢",
                    OptionD = "对不起",
                    CorrectAnswer = "A",
                    Score = 10,
                    SortOrder = 1
                }
            }
        };

        // Act
        var exam = await examService.CreateExamAsync(request, 3);

        // Assert
        Assert.NotNull(exam);
        Assert.Equal("英语期中考试", exam.Title);
        Assert.Equal(1, exam.QuestionCount);
    }

    [Fact]
    public async Task UpdateExamStatusAsync_ExistingExam_UpdatesStatus()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // Act
        var result = await examService.UpdateExamStatusAsync(1, ExamStatus.Completed);

        // Assert
        Assert.True(result);
        var exam = await examService.GetExamByIdAsync(1);
        Assert.NotNull(exam);
        Assert.Equal(ExamStatus.Completed, exam.Status);
    }

    [Fact]
    public async Task StartExamAsync_ValidExam_CreatesRecord()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // Act
        var result = await examService.StartExamAsync(1, 4);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.ExamRecordId > 0);
        Assert.NotNull(result.Exam);
    }

    [Fact]
    public async Task SubmitExamAsync_ValidSubmission_ReturnsResult()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // 先开始考试
        var startResult = await examService.StartExamAsync(1, 4);
        Assert.NotNull(startResult);

        var request = new SubmitExamRequest
        {
            ExamId = 1,
            Answers = new List<SubmitAnswerRequest>
            {
                new SubmitAnswerRequest { QuestionId = 1, StudentAnswer = "B" },
                new SubmitAnswerRequest { QuestionId = 2, StudentAnswer = "C" },
                new SubmitAnswerRequest { QuestionId = 3, StudentAnswer = "C" }
            }
        };

        // Act
        var result = await examService.SubmitExamAsync(request, 4);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Score.HasValue);
        Assert.Equal(30, result.Score); // 全部答对，每题10分
        Assert.False(result.IsPassed); // 30分 < 60分及格线
    }

    [Fact]
    public async Task GetStudentExamRecordsAsync_ReturnsRecords()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var examService = new ExamService(context);

        // 先提交一个考试
        await examService.StartExamAsync(1, 4);
        var submitRequest = new SubmitExamRequest
        {
            ExamId = 1,
            Answers = new List<SubmitAnswerRequest>
            {
                new SubmitAnswerRequest { QuestionId = 1, StudentAnswer = "B" }
            }
        };
        await examService.SubmitExamAsync(submitRequest, 4);

        // Act
        var records = await examService.GetStudentExamRecordsAsync(4);

        // Assert
        Assert.NotNull(records);
        Assert.True(records.Count > 0);
    }
}
