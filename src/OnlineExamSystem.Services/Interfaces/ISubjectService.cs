using OnlineExamSystem.Data.Entities;

namespace OnlineExamSystem.Services.Interfaces;

/// <summary>
/// 学科服务接口
/// </summary>
public interface ISubjectService
{
    /// <summary>
    /// 获取所有学科
    /// </summary>
    Task<List<Subject>> GetAllSubjectsAsync();

    /// <summary>
    /// 根据ID获取学科
    /// </summary>
    Task<Subject?> GetSubjectByIdAsync(int id);

    /// <summary>
    /// 创建学科
    /// </summary>
    Task<Subject> CreateSubjectAsync(Subject subject);

    /// <summary>
    /// 更新学科
    /// </summary>
    Task<Subject?> UpdateSubjectAsync(int id, Subject subject);

    /// <summary>
    /// 删除学科
    /// </summary>
    Task<bool> DeleteSubjectAsync(int id);
}
