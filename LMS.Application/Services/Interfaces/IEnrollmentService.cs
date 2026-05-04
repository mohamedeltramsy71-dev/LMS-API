using LMS.Application.DTOs.Enrollment;

namespace LMS.Application.Services.Interfaces;

public interface IEnrollmentService
{
    Task<EnrollmentDto> EnrollStudentAsync(CreateEnrollmentDto dto);
    Task<IEnumerable<EnrollmentDto>> GetStudentEnrollmentsAsync(int studentId);
    Task<double> GetCourseProgressAsync(int enrollmentId);
    Task MarkLessonCompleteAsync(int enrollmentId, int lessonId);
}