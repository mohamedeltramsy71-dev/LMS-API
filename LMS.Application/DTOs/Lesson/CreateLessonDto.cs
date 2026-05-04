using LMS.Domain.Enums;

namespace LMS.Application.DTOs.Lesson;

public class CreateLessonDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public ContentType ContentType { get; set; }
    public string? ContentUrl { get; set; }
    public string? TextContent { get; set; }
    public int OrderIndex { get; set; }
    public int DurationMinutes { get; set; }
}