using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class Certificate : BaseEntity
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}