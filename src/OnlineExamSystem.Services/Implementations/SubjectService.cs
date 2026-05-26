using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.Services.Implementations;

/// <summary>
/// 学科服务实现
/// </summary>
public class SubjectService : ISubjectService
{
    private readonly ApplicationDbContext _context;

    public SubjectService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<List<Subject>> GetAllSubjectsAsync()
    {
        return await _context.Subjects
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Subject?> GetSubjectByIdAsync(int id)
    {
        return await _context.Subjects
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
    }

    /// <inheritdoc/>
    public async Task<Subject> CreateSubjectAsync(Subject subject)
    {
        subject.CreatedAt = DateTime.UtcNow;
        subject.IsActive = true;
        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();
        return subject;
    }

    /// <inheritdoc/>
    public async Task<Subject?> UpdateSubjectAsync(int id, Subject subject)
    {
        var existing = await _context.Subjects.FindAsync(id);
        if (existing == null || !existing.IsActive)
            return null;

        existing.Name = subject.Name;
        existing.Description = subject.Description;

        await _context.SaveChangesAsync();
        return existing;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteSubjectAsync(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null)
            return false;

        subject.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
