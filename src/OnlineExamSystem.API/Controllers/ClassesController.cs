using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamSystem.Data.Entities;
using OnlineExamSystem.Services.Interfaces;

namespace OnlineExamSystem.API.Controllers;

/// <summary>
/// 班级管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClassesController : ControllerBase
{
    private readonly IClassService _classService;

    public ClassesController(IClassService classService)
    {
        _classService = classService;
    }

    /// <summary>
    /// 获取所有班级
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Class>>> GetAllClasses()
    {
        var classes = await _classService.GetAllClassesAsync();
        return Ok(classes);
    }

    /// <summary>
    /// 根据ID获取班级
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Class>> GetClass(int id)
    {
        var classEntity = await _classService.GetClassByIdAsync(id);
        if (classEntity == null)
            return NotFound();

        return Ok(classEntity);
    }

    /// <summary>
    /// 创建班级
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Class>> CreateClass([FromBody] Class classEntity)
    {
        var result = await _classService.CreateClassAsync(classEntity);
        return CreatedAtAction(nameof(GetClass), new { id = result.Id }, result);
    }

    /// <summary>
    /// 更新班级
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Class>> UpdateClass(int id, [FromBody] Class classEntity)
    {
        var result = await _classService.UpdateClassAsync(id, classEntity);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// 删除班级
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteClass(int id)
    {
        var result = await _classService.DeleteClassAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
