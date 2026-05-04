using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class Course : BaseEntity
{
    public int InstructorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsFree { get; set; }
    public bool IsPublished { get; set; }

    public Instructor Instructor { get; set; } = null!;
    public ICollection<Lesson> Lessons { get; set; } = [];
    public ICollection<Enrollment> Enrollments { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<Quiz> Quizzes { get; set; } = [];
    public ICollection<CourseRating> Ratings { get; set; } = [];
    public ICollection<Wishlist> Wishlists { get; set; } = [];
    public ICollection<Certificate> Certificates { get; set; } = [];
}