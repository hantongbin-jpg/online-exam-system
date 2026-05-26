using OnlineExamSystem.Services.Implementations;

namespace OnlineExamSystem.Tests;

/// <summary>
/// 学科服务测试
/// </summary>
public class SubjectServiceTests
{
    [Fact]
    public async Task GetAllSubjectsAsync_ReturnsAllSubjects()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var subjectService = new SubjectService(context);

        // Act
        var subjects = await subjectService.GetAllSubjectsAsync();

        // Assert
        Assert.NotNull(subjects);
        Assert.True(subjects.Count > 0);
    }

    [Fact]
    public async Task GetSubjectByIdAsync_ExistingSubject_ReturnsSubject()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var subjectService = new SubjectService(context);

        // Act
        var subject = await subjectService.GetSubjectByIdAsync(1);

        // Assert
        Assert.NotNull(subject);
        Assert.Equal("数学", subject.Name);
    }

    [Fact]
    public async Task GetSubjectByIdAsync_NonExistingSubject_ReturnsNull()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var subjectService = new SubjectService(context);

        // Act
        var subject = await subjectService.GetSubjectByIdAsync(999);

        // Assert
        Assert.Null(subject);
    }
}
