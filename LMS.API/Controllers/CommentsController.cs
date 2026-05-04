using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly LmsDbContext _context;

    public CommentsController(LmsDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(
        [FromQuery] int studentId,
        [FromQuery] int lessonId,
        [FromQuery] string comment,
        [FromQuery] int? parentId = null)
    {
        var lesson = await _context.Lessons.FindAsync(lessonId);
        if (lesson is null)
            return NotFound(new { message = "Lesson not found" });

        var newComment = new LMS.Domain.Entities.LessonComment
        {
            StudentId = studentId,
            LessonId = lessonId,
            Comment = comment,
            ParentId = parentId
        };

        await _context.LessonComments.AddAsync(newComment);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment added successfully", id = newComment.Id });
    }

    [HttpGet("lesson/{lessonId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLessonComments(int lessonId)
    {
        var comments = await _context.LessonComments
            .Include(c => c.Student)
            .Include(c => c.Replies)
                .ThenInclude(r => r.Student)
            .Where(c => c.LessonId == lessonId && c.ParentId == null)
            .Select(c => new
            {
                c.Id,
                c.Comment,
                c.CreatedAt,
                StudentName = $"{c.Student.FirstName} {c.Student.LastName}",
                Replies = c.Replies.Select(r => new
                {
                    r.Id,
                    r.Comment,
                    r.CreatedAt,
                    StudentName = $"{r.Student.FirstName} {r.Student.LastName}"
                })
            })
            .ToListAsync();

        return Ok(comments);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _context.LessonComments.FindAsync(id);
        if (comment is null)
            return NotFound(new { message = "Comment not found" });

        _context.LessonComments.Remove(comment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateComment(
        int id,
        [FromQuery] string newComment)
    {
        var comment = await _context.LessonComments.FindAsync(id);
        if (comment is null)
            return NotFound(new { message = "Comment not found" });

        comment.Comment = newComment;
        comment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment updated successfully" });
    }
}