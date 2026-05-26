namespace OnlineExamSystem.Data.Enums;

/// <summary>
/// 用户角色枚举
/// </summary>
public enum UserRole
{
    /// <summary>
    /// 系统管理员
    /// </summary>
    Admin = 0,

    /// <summary>
    /// 班主任老师
    /// </summary>
    HeadTeacher = 1,

    /// <summary>
    /// 代课老师
    /// </summary>
    SubjectTeacher = 2,

    /// <summary>
    /// 学生
    /// </summary>
    Student = 3
}
