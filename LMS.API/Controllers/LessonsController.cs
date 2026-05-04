using LMS.Application.DTOs.Lesson;
using LMS.Application.Interfaces;
using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly LmsDbContext _context;

    public LessonsController(IUnitOfWork unitOfWork, LmsDbContext context)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }

    [HttpGet("course/{courseId}")]
    public async Task<IActionResult> GetCourseLessons(int courseId)
    {
        var course = await _unitOfWork.Courses.GetCourseWithLessonsAsync(courseId);
        if (course is null) return NotFound(new { message = "Course not found" });

        var lessons = course.Lessons
            .OrderBy(l => l.OrderIndex)
            .Select(l => new LessonDto
            {
                Id = l.Id,
                Title = l.Title,
                ContentType = l.ContentType,
                ContentUrl = l.ContentUrl,
                TextContent = l.TextContent,
                OrderIndex = l.OrderIndex,
                DurationMinutes = l.DurationMinutes
            });

        return Ok(lessons);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson is null) return NotFound(new { message = "Lesson not found" });

        return Ok(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            ContentType = lesson.ContentType,
            ContentUrl = lesson.ContentUrl,
            TextContent = lesson.TextContent,
            OrderIndex = lesson.OrderIndex,
            DurationMinutes = lesson.DurationMinutes
        });
    }

    [HttpPost]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Create([FromBody] CreateLessonDto dto)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(dto.CourseId);
        if (course is null) return NotFound(new { message = "Course not found" });

        var lesson = new LMS.Domain.Entities.Lesson
        {
            CourseId = dto.CourseId,
            Title = dto.Title,
            ContentType = dto.ContentType,
            ContentUrl = dto.ContentUrl,
            TextContent = dto.TextContent,
            OrderIndex = dto.OrderIndex,
            DurationMinutes = dto.DurationMinutes
        };

        await _context.Lessons.AddAsync(lesson);
        await _context.SaveChangesAsync();

        return Ok(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            ContentType = lesson.ContentType,
            ContentUrl = lesson.ContentUrl,
            TextContent = lesson.TextContent,
            OrderIndex = lesson.OrderIndex,
            DurationMinutes = lesson.DurationMinutes
        });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateLessonDto dto)
    {
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson is null) return NotFound(new { message = "Lesson not found" });

        lesson.Title = dto.Title;
        lesson.ContentType = dto.ContentType;
        lesson.ContentUrl = dto.ContentUrl;
        lesson.TextContent = dto.TextContent;
        lesson.OrderIndex = dto.OrderIndex;
        lesson.DurationMinutes = dto.DurationMinutes;
        lesson.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            ContentType = lesson.ContentType,
            ContentUrl = lesson.ContentUrl,
            TextContent = lesson.TextContent,
            OrderIndex = lesson.OrderIndex,
            DurationMinutes = lesson.DurationMinutes
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Delete(int id)
    {
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson is null) return NotFound(new { message = "Lesson not found" });

        _context.Lessons.Remove(lesson);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}