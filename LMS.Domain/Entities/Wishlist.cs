using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class Wishlist : BaseEntity
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}