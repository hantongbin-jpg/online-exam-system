using OnlineExamSystem.Data.DTOs.Auth;
using OnlineExamSystem.Services.Implementations;

namespace OnlineExamSystem.Tests;

/// <summary>
/// 认证服务测试
/// </summary>
public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsLoginResponse()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var configuration = TestHelper.CreateConfiguration();
        var authService = new AuthService(context, configuration);

        var request = new LoginRequest
        {
            Username = "admin",
            Password = "123456"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.Equal("admin", result.UserInfo.Username);
        Assert.Equal("管理员", result.UserInfo.RealName);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsNull()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var configuration = TestHelper.CreateConfiguration();
        var authService = new AuthService(context, configuration);

        var request = new LoginRequest
        {
            Username = "admin",
            Password = "wrongpassword"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_NonExistentUser_ReturnsNull()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var configuration = TestHelper.CreateConfiguration();
        var authService = new AuthService(context, configuration);

        var request = new LoginRequest
        {
            Username = "nonexistent",
            Password = "123456"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ChangePasswordAsync_ValidOldPassword_ReturnsTrue()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var configuration = TestHelper.CreateConfiguration();
        var authService = new AuthService(context, configuration);

        // Act
        var result = await authService.ChangePasswordAsync(1, "123456", "newpassword");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ChangePasswordAsync_InvalidOldPassword_ReturnsFalse()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryContext();
        await TestHelper.SeedTestDataAsync(context);
        var configuration = TestHelper.CreateConfiguration();
        var authService = new AuthService(context, configuration);

        // Act
        var result = await authService.ChangePasswordAsync(1, "wrongpassword", "newpassword");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HashPassword_SamePassword_ReturnsSameHash()
    {
        // Arrange
        var password = "testpassword";

        // Act
        var hash1 = AuthService.HashPassword(password);
        var hash2 = AuthService.HashPassword(password);

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashPassword_DifferentPassword_ReturnsDifferentHash()
    {
        // Arrange
        var password1 = "password1";
        var password2 = "password2";

        // Act
        var hash1 = AuthService.HashPassword(password1);
        var hash2 = AuthService.HashPassword(password2);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }
}
