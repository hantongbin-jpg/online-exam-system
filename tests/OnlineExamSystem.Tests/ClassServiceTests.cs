using OnlineExamSystem.Services.Implementations;

namespace OnlineExamSystem.Tests;

/// <summary>
/// 班级服务测试
/// </summary>
public class ClassServiceTests
{
    [Fact]
    public async Task GetAllClassesAsync_ReturnsAllClasses()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var classService = new ClassService(context);

        // Act
        var classes = await classService.GetAllClassesAsync();

        // Assert
        Assert.NotNull(classes);
        Assert.True(classes.Count > 0);
    }

    [Fact]
    public async Task GetClassByIdAsync_ExistingClass_ReturnsClass()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var classService = new ClassService(context);

        // Act
        var classEntity = await classService.GetClassByIdAsync(1);

        // Assert
        Assert.NotNull(classEntity);
        Assert.Equal("一年级一班", classEntity.Name);
    }

    [Fact]
    public async Task GetClassByIdAsync_NonExistingClass_ReturnsNull()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var classService = new ClassService(context);

        // Act
        var classEntity = await classService.GetClassByIdAsync(999);

        // Assert
        Assert.Null(classEntity);
    }
}
