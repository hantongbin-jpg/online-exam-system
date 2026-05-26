using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OnlineExamSystem.Data;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Implementations;

namespace OnlineExamSystem.Tests;

/// <summary>
/// 测试辅助类
/// </summary>
public static class TestHelper
{
    /// <summary>
    /// 创建内存数据库上下文
    /// </summary>
    public static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    /// <summary>
    /// 创建测试配置
    /// </summary>
    public static IConfiguration CreateConfiguration()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            { "Jwt:Secret", "YourSuperSecretKeyHere1234567890123456" },
            { "Jwt:Issuer", "OnlineExamSystem" },
            { "Jwt:Audience", "OnlineExamSystem" },
            { "ConnectionStrings:DefaultConnection", "Server=localhost;Database=Test;Trusted_Connection=True" }
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings!)
            .Build();
    }

    /// <summary>
    /// 初始化测试数据
    /// </summary>
    public static async Task SeedTestDataAsync(ApplicationDbContext context)
    {
        // 添加学科
        var subjects = new List<Subject>
        {
            new Subject { Id = 1, Name = "数学", Description = "数学学科", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Subject { Id = 2, Name = "英语", Description = "英语学科", IsActive = true, CreatedAt = DateTime.UtcNow }
        };
        await context.Subjects.AddRangeAsync(subjects);

        // 添加班级
        var classes = new List<Class>
        {
            new Class { Id = 1, Name = "一年级一班", Description = "一年级一班", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Class { Id = 2, Name = "一年级二班", Description = "一年级二班", IsActive = true, CreatedAt = DateTime.UtcNow }
        };
        await context.Classes.AddRangeAsync(classes);

        // 添加用户
        var passwordHash = AuthService.HashPassword("123456");
        var users = new List<User>
        {
            new User { Id = 1, Username = "admin", PasswordHash = passwordHash, RealName = "管理员", Role = UserRole.Admin, IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Id = 2, Username = "headteacher1", PasswordHash = passwordHash, RealName = "张老师", Role = UserRole.HeadTeacher, ClassId = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Id = 3, Username = "teacher_math", PasswordHash = passwordHash, RealName = "李老师", Role = UserRole.SubjectTeacher, SubjectId = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Id = 4, Username = "student1", PasswordHash = passwordHash, RealName = "赵同学", Role = UserRole.Student, ClassId = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Id = 5, Username = "student2", PasswordHash = passwordHash, RealName = "钱同学", Role = UserRole.Student, ClassId = 1, IsActive = true, CreatedAt = DateTime.UtcNow }
        };
        await context.Users.AddRangeAsync(users);

        // 添加考试
        var exams = new List<Exam>
        {
            new Exam
            {
                Id = 1,
                Title = "数学期中考试",
                Description = "数学期中考试",
                SubjectId = 1,
                ClassId = 1,
                CreatedByUserId = 3,
                StartTime = DateTime.UtcNow.AddHours(-1),
                EndTime = DateTime.UtcNow.AddHours(2),
                DurationMinutes = 120,
                TotalScore = 100,
                PassScore = 60,
                Status = ExamStatus.InProgress,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.Exams.AddRangeAsync(exams);

        // 添加题目
        var questions = new List<Question>
        {
            new Question { Id = 1, ExamId = 1, Content = "1+1=?", OptionA = "1", OptionB = "2", OptionC = "3", OptionD = "4", CorrectAnswer = "B", Score = 10, SortOrder = 1, CreatedAt = DateTime.UtcNow },
            new Question { Id = 2, ExamId = 1, Content = "2+2=?", OptionA = "2", OptionB = "3", OptionC = "4", OptionD = "5", CorrectAnswer = "C", Score = 10, SortOrder = 2, CreatedAt = DateTime.UtcNow },
            new Question { Id = 3, ExamId = 1, Content = "3*3=?", OptionA = "6", OptionB = "8", OptionC = "9", OptionD = "12", CorrectAnswer = "C", Score = 10, SortOrder = 3, CreatedAt = DateTime.UtcNow }
        };
        await context.Questions.AddRangeAsync(questions);

        await context.SaveChangesAsync();
    }
}
