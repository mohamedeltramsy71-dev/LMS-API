using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class Student : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Enrollment> Enrollments { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<QuizAttempt> QuizAttempts { get; set; } = [];
    public ICollection<CourseRating> Ratings { get; set; } = [];
    public ICollection<Wishlist> Wishlists { get; set; } = [];
    public ICollection<LessonComment> Comments { get; set; } = [];
    public ICollection<Certificate> Certificates { get; set; } = [];
}