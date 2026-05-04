using LMS.Application.DTOs.Enrollment;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public EnrollmentsController(
        IEnrollmentService enrollmentService,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    [HttpPost]
    public async Task<IActionResult> Enroll([FromBody] CreateEnrollmentDto dto)
    {
        var result = await _enrollmentService.EnrollStudentAsync(dto);

        try
        {
            var student = await _unitOfWork.Students.GetByIdAsync(dto.StudentId);
            var course = await _unitOfWork.Courses.GetByIdAsync(dto.CourseId);
            if (student is not null && course is not null)
            {
                await _emailService.SendEnrollmentEmailAsync(
                    student.Email,
                    $"{student.FirstName} {student.LastName}",
                    course.Title);
            }
        }
        catch { }

        return Ok(result);
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentEnrollments(int studentId)
    {
        var result = await _enrollmentService.GetStudentEnrollmentsAsync(studentId);
        return Ok(result);
    }

    [HttpGet("{enrollmentId}/progress")]
    public async Task<IActionResult> GetProgress(int enrollmentId)
    {
        var result = await _enrollmentService.GetCourseProgressAsync(enrollmentId);
        return Ok(new { progress = result });
    }

    [HttpPost("{enrollmentId}/lessons/{lessonId}/complete")]
    public async Task<IActionResult> MarkLessonComplete(int enrollmentId, int lessonId)
    {
        await _enrollmentService.MarkLessonCompleteAsync(enrollmentId, lessonId);
        return Ok(new { message = "Lesson marked as complete" });
    }
}