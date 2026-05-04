using LMS.Application.Interfaces;
using LMS.Application.Interfaces.Repositories;
using LMS.Infrastructure.Data;

namespace LMS.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly LmsDbContext _context;

    public ICourseRepository Courses { get; }
    public IStudentRepository Students { get; }
    public IInstructorRepository Instructors { get; }
    public IEnrollmentRepository Enrollments { get; }
    public IQuizRepository Quizzes { get; }
    public ILessonProgressRepository LessonProgresses { get; }

    public UnitOfWork(
        LmsDbContext context,
        ICourseRepository courses,
        IStudentRepository students,
        IInstructorRepository instructors,
        IEnrollmentRepository enrollments,
        IQuizRepository quizzes,
        ILessonProgressRepository lessonProgresses)
    {
        _context = context;
        Courses = courses;
        Students = students;
        Instructors = instructors;
        Enrollments = enrollments;
        Quizzes = quizzes;
        LessonProgresses = lessonProgresses;
    }

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}