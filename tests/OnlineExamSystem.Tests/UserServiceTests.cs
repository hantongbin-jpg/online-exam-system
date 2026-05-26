using OnlineExamSystem.Data.DTOs.User;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Implementations;

namespace OnlineExamSystem.Tests;

/// <summary>
/// 用户服务测试
/// </summary>
public class UserServiceTests
{
    [Fact]
    public async Task GetUsersAsync_ReturnsAllUsers()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        // Act
        var users = await userService.GetUsersAsync();

        // Assert
        Assert.NotNull(users);
        Assert.True(users.Count > 0);
    }

    [Fact]
    public async Task GetUsersAsync_FilterByRole_ReturnsFilteredUsers()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        // Act
        var students = await userService.GetUsersAsync(role: UserRole.Student);

        // Assert
        Assert.NotNull(students);
        Assert.All(students, u => Assert.Equal(UserRole.Student, u.Role));
    }

    [Fact]
    public async Task GetUserByIdAsync_ExistingUser_ReturnsUser()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        // Act
        var user = await userService.GetUserByIdAsync(1);

        // Assert
        Assert.NotNull(user);
        Assert.Equal("admin", user.Username);
    }

    [Fact]
    public async Task GetUserByIdAsync_NonExistingUser_ReturnsNull()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        // Act
        var user = await userService.GetUserByIdAsync(999);

        // Assert
        Assert.Null(user);
    }

    [Fact]
    public async Task CreateUserAsync_ValidRequest_CreatesUser()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        var request = new CreateUserRequest
        {
            Username = "newuser",
            Password = "password123",
            RealName = "新用户",
            Role = UserRole.Student,
            ClassId = 1
        };

        // Act
        var user = await userService.CreateUserAsync(request);

        // Assert
        Assert.NotNull(user);
        Assert.Equal("newuser", user.Username);
        Assert.Equal("新用户", user.RealName);
        Assert.Equal(UserRole.Student, user.Role);
    }

    [Fact]
    public async Task UpdateUserAsync_ExistingUser_UpdatesUser()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        var request = new UpdateUserRequest
        {
            RealName = "更新后的名字",
            Email = "updated@example.com",
            IsActive = true
        };

        // Act
        var user = await userService.UpdateUserAsync(4, request);

        // Assert
        Assert.NotNull(user);
        Assert.Equal("更新后的名字", user.RealName);
        Assert.Equal("updated@example.com", user.Email);
    }

    [Fact]
    public async Task DeleteUserAsync_ExistingUser_SetsInactive()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        // Act
        var result = await userService.DeleteUserAsync(4);

        // Assert
        Assert.True(result);
        var user = await userService.GetUserByIdAsync(4);
        Assert.NotNull(user);
        Assert.False(user.IsActive);
    }

    [Fact]
    public async Task GetStudentsByClassIdAsync_ReturnsStudents()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var userService = new UserService(context);

        // Act
        var students = await userService.GetStudentsByClassIdAsync(1);

        // Assert
        Assert.NotNull(students);
        Assert.All(students, s => Assert.Equal(UserRole.Student, s.Role));
    }
}
