using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class CourseRating : BaseEntity
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Review { get; set; }

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}