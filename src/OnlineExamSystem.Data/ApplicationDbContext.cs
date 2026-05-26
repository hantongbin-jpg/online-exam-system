using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Data.Enums;

namespace OnlineExamSystem.Data;

/// <summary>
/// 应用程序数据库上下文
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// 用户表
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// 班级表
    /// </summary>
    public DbSet<Class> Classes { get; set; }

    /// <summary>
    /// 学科表
    /// </summary>
    public DbSet<Subject> Subjects { get; set; }

    /// <summary>
    /// 考试表
    /// </summary>
    public DbSet<Exam> Exams { get; set; }

    /// <summary>
    /// 题目表
    /// </summary>
    public DbSet<Question> Questions { get; set; }

    /// <summary>
    /// 考试记录表
    /// </summary>
    public DbSet<ExamRecord> ExamRecords { get; set; }

    /// <summary>
    /// 答案表
    /// </summary>
    public DbSet<Answer> Answers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 用户配置
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasOne(e => e.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Subject)
                .WithMany(s => s.Teachers)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 班级配置
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasOne(e => e.HeadTeacher)
                .WithMany()
                .HasForeignKey(e => e.HeadTeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 考试配置
        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasOne(e => e.Subject)
                .WithMany(s => s.Exams)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Class)
                .WithMany()
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 题目配置
        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasOne(e => e.Exam)
                .WithMany(ex => ex.Questions)
                .HasForeignKey(e => e.ExamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 考试记录配置
        modelBuilder.Entity<ExamRecord>(entity =>
        {
            entity.HasOne(e => e.Exam)
                .WithMany(ex => ex.ExamRecords)
                .HasForeignKey(e => e.ExamId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Student)
                .WithMany(u => u.ExamRecords)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 答案配置
        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasOne(e => e.ExamRecord)
                .WithMany(r => r.Answers)
                .HasForeignKey(e => e.ExamRecordId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(e => e.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 初始化种子数据
        SeedData(modelBuilder);
    }

    /// <summary>
    /// 初始化种子数据
    /// </summary>
    private void SeedData(ModelBuilder modelBuilder)
    {
        // 初始化学科
        modelBuilder.Entity<Subject>().HasData(
            new Subject { Id = 1, Name = "语文", Description = "语文学科", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Subject { Id = 2, Name = "数学", Description = "数学学科", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Subject { Id = 3, Name = "英语", Description = "英语学科", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Subject { Id = 4, Name = "物理", Description = "物理学科", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Subject { Id = 5, Name = "化学", Description = "化学学科", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // 初始化班级
        modelBuilder.Entity<Class>().HasData(
            new Class { Id = 1, Name = "一年级一班", Description = "一年级一班", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Class { Id = 2, Name = "一年级二班", Description = "一年级二班", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Class { Id = 3, Name = "二年级一班", Description = "二年级一班", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // 初始化用户（密码为123456的SHA256哈希）
        var passwordHash = "jZae727K08KaOmKSgOaGzww/XVqGr/PKEgIMkjrcbJI="; // 123456

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", PasswordHash = passwordHash, RealName = "系统管理员", Role = UserRole.Admin, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, Username = "headteacher1", PasswordHash = passwordHash, RealName = "张老师", Role = UserRole.HeadTeacher, ClassId = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 3, Username = "teacher_math", PasswordHash = passwordHash, RealName = "李老师", Role = UserRole.SubjectTeacher, SubjectId = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 4, Username = "teacher_eng", PasswordHash = passwordHash, RealName = "王老师", Role = UserRole.SubjectTeacher, SubjectId = 3, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 5, Username = "student1", PasswordHash = passwordHash, RealName = "赵同学", Role = UserRole.Student, ClassId = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 6, Username = "student2", PasswordHash = passwordHash, RealName = "钱同学", Role = UserRole.Student, ClassId = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 7, Username = "student3", PasswordHash = passwordHash, RealName = "孙同学", Role = UserRole.Student, ClassId = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // 初始化考试（为一年级一班提供数学和英语两场考试）
        modelBuilder.Entity<Exam>().HasData(
            new Exam
            {
                Id = 1,
                Title = "数学期中考试",
                Description = "一年级数学期中考试",
                SubjectId = 2,
                ClassId = 1,
                CreatedByUserId = 3,
                StartTime = new DateTime(2026, 5, 26, 0, 0, 0, DateTimeKind.Utc),
                EndTime = new DateTime(2026, 12, 31, 23, 59, 0, DateTimeKind.Utc),
                DurationMinutes = 60,
                TotalScore = 50,
                PassScore = 30,
                Status = ExamStatus.InProgress,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Exam
            {
                Id = 2,
                Title = "英语单元测试",
                Description = "一年级英语第一单元测试",
                SubjectId = 3,
                ClassId = 1,
                CreatedByUserId = 4,
                StartTime = new DateTime(2026, 5, 26, 0, 0, 0, DateTimeKind.Utc),
                EndTime = new DateTime(2026, 12, 31, 23, 59, 0, DateTimeKind.Utc),
                DurationMinutes = 45,
                TotalScore = 40,
                PassScore = 24,
                Status = ExamStatus.InProgress,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // 初始化数学考试题目
        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 1, ExamId = 1, Content = "计算：3 + 5 = ?", OptionA = "7", OptionB = "8", OptionC = "9", OptionD = "10", CorrectAnswer = "B", Score = 10, SortOrder = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 2, ExamId = 1, Content = "计算：12 - 7 = ?", OptionA = "4", OptionB = "5", OptionC = "6", OptionD = "7", CorrectAnswer = "B", Score = 10, SortOrder = 2, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 3, ExamId = 1, Content = "计算：4 × 6 = ?", OptionA = "20", OptionB = "22", OptionC = "24", OptionD = "26", CorrectAnswer = "C", Score = 10, SortOrder = 3, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 4, ExamId = 1, Content = "计算：15 ÷ 3 = ?", OptionA = "3", OptionB = "4", OptionC = "5", OptionD = "6", CorrectAnswer = "C", Score = 10, SortOrder = 4, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 5, ExamId = 1, Content = "一个三角形有几条边？", OptionA = "2", OptionB = "3", OptionC = "4", OptionD = "5", CorrectAnswer = "B", Score = 10, SortOrder = 5, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // 初始化英语考试题目
        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 6, ExamId = 2, Content = "What is the English word for '苹果'?", OptionA = "Banana", OptionB = "Apple", OptionC = "Orange", OptionD = "Grape", CorrectAnswer = "B", Score = 10, SortOrder = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 7, ExamId = 2, Content = "How do you say '你好' in English?", OptionA = "Goodbye", OptionB = "Thanks", OptionC = "Hello", OptionD = "Sorry", CorrectAnswer = "C", Score = 10, SortOrder = 2, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 8, ExamId = 2, Content = "What color is the sky?", OptionA = "Red", OptionB = "Green", OptionC = "Yellow", OptionD = "Blue", CorrectAnswer = "D", Score = 10, SortOrder = 3, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Question { Id = 9, ExamId = 2, Content = "Which animal says 'Woof'?", OptionA = "Cat", OptionB = "Dog", OptionC = "Bird", OptionD = "Fish", CorrectAnswer = "B", Score = 10, SortOrder = 4, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
