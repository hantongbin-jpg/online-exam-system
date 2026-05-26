using OnlineExamSystem.Data.DTOs.Exam;
using OnlineExamSystem.Data.Enums;

namespace OnlineExamSystem.Services.Interfaces;

/// <summary>
/// 考试服务接口
/// </summary>
public interface IExamService
{
    /// <summary>
    /// 获取考试列表
    /// </summary>
    Task<List<ExamDto>> GetExamsAsync(int? subjectId = null, int? classId = null, ExamStatus? status = null);

    /// <summary>
    /// 根据ID获取考试详情
    /// </summary>
    Task<ExamDetailDto?> GetExamByIdAsync(int id, bool includeAnswers = false);

    /// <summary>
    /// 创建考试
    /// </summary>
    Task<ExamDto> CreateExamAsync(CreateExamRequest request, int createdByUserId);

    /// <summary>
    /// 更新考试状态
    /// </summary>
    Task<bool> UpdateExamStatusAsync(int id, ExamStatus status);

    /// <summary>
    /// 删除考试
    /// </summary>
    Task<bool> DeleteExamAsync(int id);

    /// <summary>
    /// 开始考试
    /// </summary>
    Task<StartExamResponse?> StartExamAsync(int examId, int studentId);

    /// <summary>
    /// 提交考试
    /// </summary>
    Task<ExamRecordDto?> SubmitExamAsync(SubmitExamRequest request, int studentId);

    /// <summary>
    /// 获取学生的考试记录
    /// </summary>
    Task<List<ExamRecordDto>> GetStudentExamRecordsAsync(int studentId);

    /// <summary>
    /// 获取考试的所有记录（教师查看）
    /// </summary>
    Task<List<ExamRecordDto>> GetExamRecordsAsync(int examId);

    /// <summary>
    /// 获取考试记录详情
    /// </summary>
    Task<ExamRecordDto?> GetExamRecordByIdAsync(int recordId);
}
