using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Data.DTOs.Exam;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Services.Implementations;

/// <summary>
/// 考试服务实现
/// </summary>
public class ExamService : IExamService
{
    private readonly ApplicationDbContext _context;

    public ExamService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<List<ExamDto>> GetExamsAsync(int? subjectId = null, int? classId = null, ExamStatus? status = null)
    {
        // 自动根据时间更新考试状态
        var now = DateTime.UtcNow;
        var examsToUpdate = await _context.Exams
            .Where(e => e.IsActive &&
                ((e.Status == ExamStatus.NotStarted && e.StartTime <= now) ||
                 (e.Status == ExamStatus.InProgress && e.EndTime <= now)))
            .ToListAsync();

        foreach (var exam in examsToUpdate)
        {
            if (exam.Status == ExamStatus.NotStarted && exam.StartTime <= now)
                exam.Status = ExamStatus.InProgress;
            else if (exam.Status == ExamStatus.InProgress && exam.EndTime <= now)
                exam.Status = ExamStatus.Completed;
        }

        if (examsToUpdate.Count > 0)
            await _context.SaveChangesAsync();

        var query = _context.Exams
            .Include(e => e.Subject)
            .Include(e => e.Class)
            .Include(e => e.CreatedByUser)
            .Include(e => e.Questions)
            .Where(e => e.IsActive)
            .AsQueryable();

        if (subjectId.HasValue)
            query = query.Where(e => e.SubjectId == subjectId.Value);

        if (classId.HasValue)
            query = query.Where(e => e.ClassId == classId.Value);

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        return await query.Select(e => MapToDto(e)).ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<ExamDetailDto?> GetExamByIdAsync(int id, bool includeAnswers = false)
    {
        var exam = await _context.Exams
            .Include(e => e.Subject)
            .Include(e => e.Class)
            .Include(e => e.CreatedByUser)
            .Include(e => e.Questions.OrderBy(q => q.SortOrder))
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam == null)
            return null;

        var dto = new ExamDetailDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            SubjectId = exam.SubjectId,
            SubjectName = exam.Subject.Name,
            ClassId = exam.ClassId,
            ClassName = exam.Class.Name,
            CreatedByName = exam.CreatedByUser.RealName,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            DurationMinutes = exam.DurationMinutes,
            TotalScore = exam.TotalScore,
            PassScore = exam.PassScore,
            Status = exam.Status,
            StatusName = GetStatusName(exam.Status),
            QuestionCount = exam.Questions.Count,
            CreatedAt = exam.CreatedAt,
            Questions = exam.Questions.Select(q => includeAnswers ? new QuestionDto
            {
                Id = q.Id,
                Content = q.Content,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Score = q.Score,
                SortOrder = q.SortOrder
            } : new QuestionDto
            {
                Id = q.Id,
                Content = q.Content,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Score = q.Score,
                SortOrder = q.SortOrder
            }).ToList()
        };

        return dto;
    }

    /// <inheritdoc/>
    public async Task<ExamDto> CreateExamAsync(CreateExamRequest request, int createdByUserId)
    {
        var exam = new Exam
        {
            Title = request.Title,
            Description = request.Description,
            SubjectId = request.SubjectId,
            ClassId = request.ClassId,
            CreatedByUserId = createdByUserId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            DurationMinutes = request.DurationMinutes,
            TotalScore = request.TotalScore,
            PassScore = request.PassScore,
            Status = ExamStatus.NotStarted,
            CreatedAt = DateTime.UtcNow
        };

        _context.Exams.Add(exam);
        await _context.SaveChangesAsync();

        // 添加题目
        foreach (var questionRequest in request.Questions)
        {
            var question = new Question
            {
                ExamId = exam.Id,
                Content = questionRequest.Content,
                OptionA = questionRequest.OptionA,
                OptionB = questionRequest.OptionB,
                OptionC = questionRequest.OptionC,
                OptionD = questionRequest.OptionD,
                CorrectAnswer = questionRequest.CorrectAnswer,
                Score = questionRequest.Score,
                SortOrder = questionRequest.SortOrder,
                CreatedAt = DateTime.UtcNow
            };
            _context.Questions.Add(question);
        }

        await _context.SaveChangesAsync();

        return await GetExamByIdAsync(exam.Id) ?? throw new Exception("创建考试失败");
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateExamStatusAsync(int id, ExamStatus status)
    {
        var exam = await _context.Exams.FindAsync(id);
        if (exam == null)
            return false;

        exam.Status = status;
        exam.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteExamAsync(int id)
    {
        var exam = await _context.Exams.FindAsync(id);
        if (exam == null)
            return false;

        exam.IsActive = false;
        exam.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc/>
    public async Task<StartExamResponse?> StartExamAsync(int examId, int studentId)
    {
        var exam = await _context.Exams
            .Include(e => e.Subject)
            .Include(e => e.Class)
            .Include(e => e.CreatedByUser)
            .Include(e => e.Questions.OrderBy(q => q.SortOrder))
            .FirstOrDefaultAsync(e => e.Id == examId && e.IsActive);

        if (exam == null)
            return null;

        // 检查学生是否已提交过该考试
        var submittedRecord = await _context.ExamRecords
            .FirstOrDefaultAsync(r => r.ExamId == examId && r.StudentId == studentId && r.IsSubmitted);
        if (submittedRecord != null)
            return null; // 已提交，不允许再次考试

        // 检查考试是否在进行中
        var now = DateTime.UtcNow;
        if (now < exam.StartTime || now > exam.EndTime)
            return null;

        // 检查学生是否已开始考试（未提交）
        var existingRecord = await _context.ExamRecords
            .FirstOrDefaultAsync(r => r.ExamId == examId && r.StudentId == studentId && !r.IsSubmitted);

        if (existingRecord != null)
        {
            // 返回已存在的考试记录
            return new StartExamResponse
            {
                ExamRecordId = existingRecord.Id,
                Exam = MapToDetailDto(exam, false),
                StartTime = existingRecord.StartTime,
                EndTime = existingRecord.StartTime.AddMinutes(exam.DurationMinutes)
            };
        }

        // 创建新的考试记录
        var record = new ExamRecord
        {
            ExamId = examId,
            StudentId = studentId,
            StartTime = now,
            IsSubmitted = false,
            IsGraded = false,
            CreatedAt = now
        };

        _context.ExamRecords.Add(record);
        await _context.SaveChangesAsync();

        return new StartExamResponse
        {
            ExamRecordId = record.Id,
            Exam = MapToDetailDto(exam, false),
            StartTime = record.StartTime,
            EndTime = record.StartTime.AddMinutes(exam.DurationMinutes)
        };
    }

    /// <inheritdoc/>
    public async Task<ExamRecordDto?> SubmitExamAsync(SubmitExamRequest request, int studentId)
    {
        var record = await _context.ExamRecords
            .Include(r => r.Exam)
                .ThenInclude(e => e.Subject)
            .Include(r => r.Exam)
                .ThenInclude(e => e.Questions)
            .Include(r => r.Student)
                .ThenInclude(s => s.Class)
            .FirstOrDefaultAsync(r => r.ExamId == request.ExamId && r.StudentId == studentId && !r.IsSubmitted);

        if (record == null)
            return null;

        // 保存答案
        foreach (var answerRequest in request.Answers)
        {
            var question = record.Exam.Questions.FirstOrDefault(q => q.Id == answerRequest.QuestionId);
            if (question == null) continue;

            var answer = new Answer
            {
                ExamRecordId = record.Id,
                QuestionId = answerRequest.QuestionId,
                StudentAnswer = answerRequest.StudentAnswer,
                IsCorrect = answerRequest.StudentAnswer == question.CorrectAnswer,
                Score = answerRequest.StudentAnswer == question.CorrectAnswer ? question.Score : 0,
                CreatedAt = DateTime.UtcNow
            };
            _context.Answers.Add(answer);
        }

        // 计算总分
        var totalScore = request.Answers.Sum(a =>
        {
            var question = record.Exam.Questions.FirstOrDefault(q => q.Id == a.QuestionId);
            return question != null && a.StudentAnswer == question.CorrectAnswer ? question.Score : 0;
        });

        record.Score = totalScore;
        record.SubmitTime = DateTime.UtcNow;
        record.IsSubmitted = true;
        record.IsGraded = true;

        await _context.SaveChangesAsync();

        return new ExamRecordDto
        {
            Id = record.Id,
            ExamId = record.ExamId,
            ExamTitle = record.Exam.Title,
            SubjectName = record.Exam.Subject.Name,
            StudentId = record.StudentId,
            StudentName = record.Student.RealName,
            ClassName = record.Student.Class?.Name ?? "",
            StartTime = record.StartTime,
            SubmitTime = record.SubmitTime,
            Score = record.Score,
            TotalScore = record.Exam.TotalScore,
            IsSubmitted = record.IsSubmitted,
            IsGraded = record.IsGraded,
            IsPassed = record.Score >= record.Exam.PassScore
        };
    }

    /// <inheritdoc/>
    public async Task<List<ExamRecordDto>> GetStudentExamRecordsAsync(int studentId)
    {
        return await _context.ExamRecords
            .Include(r => r.Exam)
                .ThenInclude(e => e.Subject)
            .Include(r => r.Student)
                .ThenInclude(s => s.Class)
            .Where(r => r.StudentId == studentId && r.IsSubmitted)
            .OrderByDescending(r => r.SubmitTime)
            .Select(r => new ExamRecordDto
            {
                Id = r.Id,
                ExamId = r.ExamId,
                ExamTitle = r.Exam.Title,
                SubjectName = r.Exam.Subject.Name,
                StudentId = r.StudentId,
                StudentName = r.Student.RealName,
                ClassName = r.Student.Class != null ? r.Student.Class.Name : "",
                StartTime = r.StartTime,
                SubmitTime = r.SubmitTime,
                Score = r.Score,
                TotalScore = r.Exam.TotalScore,
                IsSubmitted = r.IsSubmitted,
                IsGraded = r.IsGraded,
                IsPassed = r.Score >= r.Exam.PassScore
            })
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<List<ExamRecordDto>> GetExamRecordsAsync(int examId)
    {
        return await _context.ExamRecords
            .Include(r => r.Exam)
                .ThenInclude(e => e.Subject)
            .Include(r => r.Student)
                .ThenInclude(s => s.Class)
            .Where(r => r.ExamId == examId && r.IsSubmitted)
            .OrderByDescending(r => r.SubmitTime)
            .Select(r => new ExamRecordDto
            {
                Id = r.Id,
                ExamId = r.ExamId,
                ExamTitle = r.Exam.Title,
                SubjectName = r.Exam.Subject.Name,
                StudentId = r.StudentId,
                StudentName = r.Student.RealName,
                ClassName = r.Student.Class != null ? r.Student.Class.Name : "",
                StartTime = r.StartTime,
                SubmitTime = r.SubmitTime,
                Score = r.Score,
                TotalScore = r.Exam.TotalScore,
                IsSubmitted = r.IsSubmitted,
                IsGraded = r.IsGraded,
                IsPassed = r.Score >= r.Exam.PassScore
            })
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<ExamRecordDto?> GetExamRecordByIdAsync(int recordId)
    {
        return await _context.ExamRecords
            .Include(r => r.Exam)
                .ThenInclude(e => e.Subject)
            .Include(r => r.Student)
                .ThenInclude(s => s.Class)
            .Where(r => r.Id == recordId)
            .Select(r => new ExamRecordDto
            {
                Id = r.Id,
                ExamId = r.ExamId,
                ExamTitle = r.Exam.Title,
                SubjectName = r.Exam.Subject.Name,
                StudentId = r.StudentId,
                StudentName = r.Student.RealName,
                ClassName = r.Student.Class != null ? r.Student.Class.Name : "",
                StartTime = r.StartTime,
                SubmitTime = r.SubmitTime,
                Score = r.Score,
                TotalScore = r.Exam.TotalScore,
                IsSubmitted = r.IsSubmitted,
                IsGraded = r.IsGraded,
                IsPassed = r.Score >= r.Exam.PassScore
            })
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 映射到DTO
    /// </summary>
    private static ExamDto MapToDto(Exam exam)
    {
        return new ExamDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            SubjectId = exam.SubjectId,
            SubjectName = exam.Subject.Name,
            ClassId = exam.ClassId,
            ClassName = exam.Class.Name,
            CreatedByName = exam.CreatedByUser.RealName,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            DurationMinutes = exam.DurationMinutes,
            TotalScore = exam.TotalScore,
            PassScore = exam.PassScore,
            Status = exam.Status,
            StatusName = GetStatusName(exam.Status),
            QuestionCount = exam.Questions.Count,
            CreatedAt = exam.CreatedAt
        };
    }

    /// <summary>
    /// 映射到详情DTO
    /// </summary>
    private static ExamDetailDto MapToDetailDto(Exam exam, bool includeAnswers)
    {
        return new ExamDetailDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            SubjectId = exam.SubjectId,
            SubjectName = exam.Subject.Name,
            ClassId = exam.ClassId,
            ClassName = exam.Class.Name,
            CreatedByName = exam.CreatedByUser.RealName,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            DurationMinutes = exam.DurationMinutes,
            TotalScore = exam.TotalScore,
            PassScore = exam.PassScore,
            Status = exam.Status,
            StatusName = GetStatusName(exam.Status),
            QuestionCount = exam.Questions.Count,
            CreatedAt = exam.CreatedAt,
            Questions = exam.Questions.Select(q => new QuestionDto
            {
                Id = q.Id,
                Content = q.Content,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Score = q.Score,
                SortOrder = q.SortOrder
            }).ToList()
        };
    }

    /// <summary>
    /// 获取状态名称
    /// </summary>
    private static string GetStatusName(ExamStatus status)
    {
        return status switch
        {
            ExamStatus.NotStarted => "未开始",
            ExamStatus.InProgress => "进行中",
            ExamStatus.Completed => "已结束",
            ExamStatus.Cancelled => "已取消",
            _ => "未知"
        };
    }
}
