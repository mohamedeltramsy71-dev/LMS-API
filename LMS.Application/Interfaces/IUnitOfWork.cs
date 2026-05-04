using LMS.Application.Interfaces.Repositories;

namespace LMS.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICourseRepository Courses { get; }
    IStudentRepository Students { get; }
    IInstructorRepository Instructors { get; }
    IEnrollmentRepository Enrollments { get; }
    IQuizRepository Quizzes { get; }
    ILessonProgressRepository LessonProgresses { get; }

    Task<int> SaveChangesAsync();
}