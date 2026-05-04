using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Repositories;

public interface ICourseRepository : IGenericRepository<Course>
{
    Task<IEnumerable<Course>> GetPublishedCoursesAsync();
    Task<Course?> GetCourseWithLessonsAsync(int courseId);
    Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId);
}