using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamSystem.Data.DTOs.Exam;
using OnlineExamSystem.Data.Enums;
using OnlineExamSystem.Services.Interfaces;
using System.Security.Claims;

namespace OnlineExamSystem.API.Controllers;

/// <summary>
/// 考试管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExamsController : ControllerBase
{
    private readonly IExamService _examService;
    private readonly IUserService _userService;

    public ExamsController(IExamService examService, IUserService userService)
    {
        _examService = examService;
        _userService = userService;
    }

    /// <summary>
    /// 获取考试列表
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ExamDto>>> GetExams(
        [FromQuery] int? subjectId = null,
        [FromQuery] int? classId = null,
        [FromQuery] ExamStatus? status = null)
    {
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        // 根据角色过滤考试
        if (currentUserRole == "Student")
        {
            var student = await _userService.GetUserByIdAsync(currentUserId);
            if (student?.ClassId == null)
                return Ok(new List<ExamDto>());

            classId = student.ClassId;
        }
        else if (currentUserRole == "SubjectTeacher")
        {
            var teacher = await _userService.GetUserByIdAsync(currentUserId);
            if (teacher?.SubjectId == null)
                return Ok(new List<ExamDto>());

            subjectId = teacher.SubjectId;
        }

        var exams = await _examService.GetExamsAsync(subjectId, classId, status);
        return Ok(exams);
    }

    /// <summary>
    /// 根据ID获取考试详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ExamDetailDto>> GetExam(int id)
    {
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var includeAnswers = currentUserRole != "Student";

        var exam = await _examService.GetExamByIdAsync(id, includeAnswers);
        if (exam == null)
            return NotFound();

        return Ok(exam);
    }

    /// <summary>
    /// 创建考试
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,HeadTeacher,SubjectTeacher")]
    public async Task<ActionResult<ExamDto>> CreateExam([FromBody] CreateExamRequest request)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var exam = await _examService.CreateExamAsync(request, currentUserId);
        return CreatedAtAction(nameof(GetExam), new { id = exam.Id }, exam);
    }

    /// <summary>
    /// 更新考试状态
    /// </summary>
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin,HeadTeacher,SubjectTeacher")]
    public async Task<ActionResult> UpdateExamStatus(int id, [FromBody] ExamStatus status)
    {
        var result = await _examService.UpdateExamStatusAsync(id, status);
        if (!result)
            return NotFound();

        return Ok(new { message = "考试状态更新成功" });
    }

    /// <summary>
    /// 删除考试
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,HeadTeacher")]
    public async Task<ActionResult> DeleteExam(int id)
    {
        var result = await _examService.DeleteExamAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// 开始考试
    /// </summary>
    [HttpPost("{id}/start")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<StartExamResponse>> StartExam(int id)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var result = await _examService.StartExamAsync(id, currentUserId);
        if (result == null)
            return BadRequest(new { message = "无法开始考试，考试可能未开始或已结束" });

        return Ok(result);
    }

    /// <summary>
    /// 提交考试
    /// </summary>
    [HttpPost("{id}/submit")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<ExamRecordDto>> SubmitExam(int id, [FromBody] SubmitExamRequest request)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        request.ExamId = id;

        var result = await _examService.SubmitExamAsync(request, currentUserId);
        if (result == null)
            return BadRequest(new { message = "提交考试失败" });

        return Ok(result);
    }

    /// <summary>
    /// 获取学生的历史成绩
    /// </summary>
    [HttpGet("my-records")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<List<ExamRecordDto>>> GetMyExamRecords()
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var records = await _examService.GetStudentExamRecordsAsync(currentUserId);
        return Ok(records);
    }

    /// <summary>
    /// 获取考试的所有记录（教师查看）
    /// </summary>
    [HttpGet("{id}/records")]
    [Authorize(Roles = "Admin,HeadTeacher,SubjectTeacher")]
    public async Task<ActionResult<List<ExamRecordDto>>> GetExamRecords(int id)
    {
        var records = await _examService.GetExamRecordsAsync(id);
        return Ok(records);
    }

    /// <summary>
    /// 获取考试记录详情
    /// </summary>
    [HttpGet("records/{recordId}")]
    public async Task<ActionResult<ExamRecordDto>> GetExamRecord(int recordId)
    {
        var record = await _examService.GetExamRecordByIdAsync(recordId);
        if (record == null)
            return NotFound();

        return Ok(record);
    }
}
