using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Repositories;

public interface ILessonProgressRepository : IGenericRepository<LessonProgress>
{
    Task<LessonProgress?> GetProgressAsync(int enrollmentId, int lessonId);
    Task<IEnumerable<LessonProgress>> GetEnrollmentProgressAsync(int enrollmentId);
}