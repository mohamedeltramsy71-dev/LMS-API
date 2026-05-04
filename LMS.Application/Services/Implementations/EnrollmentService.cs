using LMS.Application.DTOs.Enrollment;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Domain.Entities;

namespace LMS.Application.Services.Implementations;

public class EnrollmentService : IEnrollmentService
{
    private readonly IUnitOfWork _unitOfWork;

    public EnrollmentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<EnrollmentDto> EnrollStudentAsync(CreateEnrollmentDto dto)
    {
        var existing = await _unitOfWork.Enrollments
            .GetEnrollmentAsync(dto.StudentId, dto.CourseId);

        if (existing is not null)
            throw new InvalidOperationException("Student already enrolled in this course");

        var course = await _unitOfWork.Courses.GetCourseWithLessonsAsync(dto.CourseId)
            ?? throw new KeyNotFoundException("Course not found");

        var enrollment = new Enrollment
        {
            StudentId = dto.StudentId,
            CourseId = dto.CourseId,
            EnrolledAt = DateTime.UtcNow
        };

        await _unitOfWork.Enrollments.AddAsync(enrollment);
        await _unitOfWork.SaveChangesAsync();

        return new EnrollmentDto
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseId,
            CourseTitle = course.Title,
            EnrolledAt = enrollment.EnrolledAt
        };
    }

    public async Task<IEnumerable<EnrollmentDto>> GetStudentEnrollmentsAsync(int studentId)
    {
        var enrollments = await _unitOfWork.Enrollments
            .GetStudentEnrollmentsAsync(studentId);

        return enrollments.Select(e => new EnrollmentDto
        {
            Id = e.Id,
            StudentId = e.StudentId,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrolledAt = e.EnrolledAt,
            IsCompleted = e.IsCompleted
        });
    }

    public async Task<double> GetCourseProgressAsync(int enrollmentId)
    {
        var progresses = await _unitOfWork.LessonProgresses
            .GetEnrollmentProgressAsync(enrollmentId);

        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(enrollmentId)
            ?? throw new KeyNotFoundException("Enrollment not found");

        var course = await _unitOfWork.Courses
            .GetCourseWithLessonsAsync(enrollment.CourseId)
            ?? throw new KeyNotFoundException("Course not found");

        var totalLessons = course.Lessons.Count;
        if (totalLessons == 0) return 0;

        var completed = progresses.Count(lp => lp.IsCompleted);
        return Math.Round((double)completed / totalLessons * 100, 2);
    }

    public async Task MarkLessonCompleteAsync(int enrollmentId, int lessonId)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(enrollmentId)
            ?? throw new KeyNotFoundException("Enrollment not found");

        var progress = await _unitOfWork.LessonProgresses
            .GetProgressAsync(enrollmentId, lessonId);

        if (progress is null)
        {
            var newProgress = new LessonProgress
            {
                EnrollmentId = enrollmentId,
                LessonId = lessonId,
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow,
                LastAccessedAt = DateTime.UtcNow
            };
            await _unitOfWork.LessonProgresses.AddAsync(newProgress);
        }
        else
        {
            progress.IsCompleted = true;
            progress.CompletedAt = DateTime.UtcNow;
            progress.LastAccessedAt = DateTime.UtcNow;
        }

        await _unitOfWork.SaveChangesAsync();
    }
}