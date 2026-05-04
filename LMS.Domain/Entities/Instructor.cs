using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class Instructor : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ProfilePictureUrl { get; set; }

    public ICollection<Course> Courses { get; set; } = [];
}