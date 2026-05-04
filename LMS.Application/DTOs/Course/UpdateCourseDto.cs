namespace LMS.Application.DTOs.Course;

public class UpdateCourseDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsFree { get; set; }
    public bool IsPublished { get; set; }
}