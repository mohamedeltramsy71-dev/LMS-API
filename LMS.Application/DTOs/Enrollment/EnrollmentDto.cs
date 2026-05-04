namespace LMS.Application.DTOs.Enrollment;

public class EnrollmentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public bool IsCompleted { get; set; }
    public double Progress { get; set; }
}