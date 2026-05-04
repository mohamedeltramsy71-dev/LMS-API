using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class Lesson : BaseEntity
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public ContentType ContentType { get; set; }
    public string? ContentUrl { get; set; }
    public string? TextContent { get; set; }
    public int OrderIndex { get; set; }
    public int DurationMinutes { get; set; }

    public Course Course { get; set; } = null!;
    public ICollection<LessonProgress> LessonProgresses { get; set; } = [];
    public Quiz? Quiz { get; set; }
    public ICollection<LessonComment> Comments { get; set; } = [];
}