using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.API.Controllers;

/// <summary>
/// 学科管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _subjectService;

    public SubjectsController(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    /// <summary>
    /// 获取所有学科
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Subject>>> GetAllSubjects()
    {
        var subjects = await _subjectService.GetAllSubjectsAsync();
        return Ok(subjects);
    }

    /// <summary>
    /// 根据ID获取学科
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Subject>> GetSubject(int id)
    {
        var subject = await _subjectService.GetSubjectByIdAsync(id);
        if (subject == null)
            return NotFound();

        return Ok(subject);
    }

    /// <summary>
    /// 创建学科
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Subject>> CreateSubject([FromBody] Subject subject)
    {
        var result = await _subjectService.CreateSubjectAsync(subject);
        return CreatedAtAction(nameof(GetSubject), new { id = result.Id }, result);
    }

    /// <summary>
    /// 更新学科
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Subject>> UpdateSubject(int id, [FromBody] Subject subject)
    {
        var result = await _subjectService.UpdateSubjectAsync(id, subject);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// 删除学科
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteSubject(int id)
    {
        var result = await _subjectService.DeleteSubjectAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
