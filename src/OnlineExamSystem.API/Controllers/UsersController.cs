using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamSystem.Data.DTOs.User;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Interfaces;
using System.Security.Claims;

namespace OnlineExamSystem.API.Controllers;

/// <summary>
/// 用户管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// 获取用户列表
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,HeadTeacher")]
    public async Task<ActionResult<List<UserDto>>> GetUsers([FromQuery] UserRole? role = null, [FromQuery] int? classId = null)
    {
        var users = await _userService.GetUsersAsync(role, classId);
        return Ok(users);
    }

    /// <summary>
    /// 根据ID获取用户
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // 学生只能查看自己的信息
        if (currentUserRole == "Student" && currentUserId != id)
            return Forbid();

        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    /// <summary>
    /// 创建用户
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            var user = await _userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// 更新用户
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        var user = await _userService.UpdateUserAsync(id, request);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    /// <summary>
    /// 删除用户
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// 获取班级学生列表
    /// </summary>
    [HttpGet("class/{classId}/students")]
    [Authorize(Roles = "Admin,HeadTeacher")]
    public async Task<ActionResult<List<UserDto>>> GetStudentsByClass(int classId)
    {
        // 班主任只能查看自己班级的学生
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;
        if (currentUserRole == "HeadTeacher")
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var currentUser = await _userService.GetUserByIdAsync(currentUserId);
            if (currentUser?.ClassId != classId)
                return Forbid();
        }

        var students = await _userService.GetStudentsByClassIdAsync(classId);
        return Ok(students);
    }
}
