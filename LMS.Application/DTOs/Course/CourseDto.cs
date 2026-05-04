namespace LMS.Application.DTOs.Course;

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsFree { get; set; }
    public bool IsPublished { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int LessonsCount { get; set; }
}