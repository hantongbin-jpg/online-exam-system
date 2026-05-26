using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Services.Implementations;

/// <summary>
/// 班级服务实现
/// </summary>
public class ClassService : IClassService
{
    private readonly ApplicationDbContext _context;

    public ClassService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<List<Class>> GetAllClassesAsync()
    {
        return await _context.Classes
            .Include(c => c.HeadTeacher)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Class?> GetClassByIdAsync(int id)
    {
        return await _context.Classes
            .Include(c => c.HeadTeacher)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }

    /// <inheritdoc/>
    public async Task<Class> CreateClassAsync(Class classEntity)
    {
        classEntity.CreatedAt = DateTime.UtcNow;
        classEntity.IsActive = true;
        _context.Classes.Add(classEntity);
        await _context.SaveChangesAsync();
        return classEntity;
    }

    /// <inheritdoc/>
    public async Task<Class?> UpdateClassAsync(int id, Class classEntity)
    {
        var existing = await _context.Classes.FindAsync(id);
        if (existing == null || !existing.IsActive)
            return null;

        existing.Name = classEntity.Name;
        existing.Description = classEntity.Description;
        existing.HeadTeacherId = classEntity.HeadTeacherId;

        await _context.SaveChangesAsync();
        return existing;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteClassAsync(int id)
    {
        var classEntity = await _context.Classes.FindAsync(id);
        if (classEntity == null)
            return false;

        classEntity.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
