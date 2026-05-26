using OnlineExamSystem.Data.Entities;

namespace OnlineExamSystem.Services.Interfaces;

/// <summary>
/// 班级服务接口
/// </summary>
public interface IClassService
{
    /// <summary>
    /// 获取所有班级
    /// </summary>
    Task<List<Class>> GetAllClassesAsync();

    /// <summary>
    /// 根据ID获取班级
    /// </summary>
    Task<Class?> GetClassByIdAsync(int id);

    /// <summary>
    /// 创建班级
    /// </summary>
    Task<Class> CreateClassAsync(Class classEntity);

    /// <summary>
    /// 更新班级
    /// </summary>
    Task<Class?> UpdateClassAsync(int id, Class classEntity);

    /// <summary>
    /// 删除班级
    /// </summary>
    Task<bool> DeleteClassAsync(int id);
}
