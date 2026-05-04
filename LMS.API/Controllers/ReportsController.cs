using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly LmsDbContext _context;

    public ReportsController(LmsDbContext context)
    {
        _context = context;
    }

    // ── Instructor Dashboard ──────────────────────────────
    [HttpGet("instructor/{instructorId}")]
    public async Task<IActionResult> GetInstructorDashboard(int instructorId)
    {
        var instructor = await _context.Instructors.FindAsync(instructorId);
        if (instructor is null)
            return NotFound(new { message = "Instructor not found" });

        var courses = await _context.Courses
            .Include(c => c.Enrollments)
            .Include(c => c.Ratings)
            .Include(c => c.Payments)
            .Where(c => c.InstructorId == instructorId)
            .ToListAsync();

        var totalCourses = courses.Count;
        var publishedCourses = courses.Count(c => c.IsPublished);
        var totalStudents = courses.Sum(c => c.Enrollments.Count);
        var totalRevenue = courses.Sum(c => c.Payments.Sum(p => p.Amount));
        var averageRating = courses.Any(c => c.Ratings.Any())
            ? Math.Round(courses.SelectMany(c => c.Ratings).Average(r => r.Rating), 2)
            : 0;

        var courseStats = courses.Select(c => new
        {
            c.Id,
            c.Title,
            c.IsPublished,
            Students = c.Enrollments.Count,
            Revenue = c.Payments.Sum(p => p.Amount),
            AverageRating = c.Ratings.Any()
                ? Math.Round(c.Ratings.Average(r => r.Rating), 2)
                : 0,
            TotalRatings = c.Ratings.Count
        });

        return Ok(new
        {
            instructorId,
            instructorName = $"{instructor.FirstName} {instructor.LastName}",
            totalCourses,
            publishedCourses,
            totalStudents,
            totalRevenue,
            averageRating,
            courses = courseStats
        });
    }

    // ── Course Detailed Report ────────────────────────────
    [HttpGet("course/{courseId}")]
    public async Task<IActionResult> GetCourseReport(int courseId)
    {
        var course = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .Include(c => c.Ratings)
            .Include(c => c.Payments)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course is null)
            return NotFound(new { message = "Course not found" });

        var completedStudents = course.Enrollments.Count(e => e.IsCompleted);
        var totalRevenue = course.Payments.Sum(p => p.Amount);
        var averageRating = course.Ratings.Any()
            ? Math.Round(course.Ratings.Average(r => r.Rating), 2)
            : 0;

        var enrolledStudents = course.Enrollments.Select(e => new
        {
            e.Student.Id,
            StudentName = $"{e.Student.FirstName} {e.Student.LastName}",
            e.Student.Email,
            e.EnrolledAt,
            e.IsCompleted,
            e.CompletedAt
        });

        return Ok(new
        {
            courseId,
            title = course.Title,
            instructorName = $"{course.Instructor.FirstName} {course.Instructor.LastName}",
            totalLessons = course.Lessons.Count,
            totalEnrollments = course.Enrollments.Count,
            completedStudents,
            completionRate = course.Enrollments.Count > 0
                ? Math.Round((double)completedStudents / course.Enrollments.Count * 100, 2)
                : 0,
            totalRevenue,
            averageRating,
            totalRatings = course.Ratings.Count,
            enrolledStudents
        });
    }

    // ── Admin Dashboard ───────────────────────────────────
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAdminDashboard()
    {
        var totalStudents = await _context.Students.CountAsync();
        var totalInstructors = await _context.Instructors.CountAsync();
        var totalCourses = await _context.Courses.CountAsync();
        var publishedCourses = await _context.Courses.CountAsync(c => c.IsPublished);
        var totalEnrollments = await _context.Enrollments.CountAsync();
        var totalRevenue = await _context.Payments.SumAsync(p => p.Amount);
        var totalCertificates = await _context.Certificates.CountAsync();

        var topCourses = await _context.Courses
            .Include(c => c.Enrollments)
            .Include(c => c.Instructor)
            .OrderByDescending(c => c.Enrollments.Count)
            .Take(5)
            .Select(c => new
            {
                c.Id,
                c.Title,
                InstructorName = $"{c.Instructor.FirstName} {c.Instructor.LastName}",
                Enrollments = c.Enrollments.Count
            })
            .ToListAsync();

        var topInstructors = await _context.Instructors
            .Include(i => i.Courses)
                .ThenInclude(c => c.Enrollments)
            .OrderByDescending(i => i.Courses.Sum(c => c.Enrollments.Count))
            .Take(5)
            .Select(i => new
            {
                i.Id,
                Name = $"{i.FirstName} {i.LastName}",
                TotalCourses = i.Courses.Count,
                TotalStudents = i.Courses.Sum(c => c.Enrollments.Count)
            })
            .ToListAsync();

        var monthlyEnrollments = await _context.Enrollments
            .GroupBy(e => new { e.EnrolledAt.Year, e.EnrolledAt.Month })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Enrollments = g.Count()
            })
            .OrderByDescending(g => g.Year)
            .ThenByDescending(g => g.Month)
            .Take(6)
            .ToListAsync();

        return Ok(new
        {
            totalStudents,
            totalInstructors,
            totalCourses,
            publishedCourses,
            totalEnrollments,
            totalRevenue,
            totalCertificates,
            topCourses,
            topInstructors,
            monthlyEnrollments
        });
    }

    // ── Student Report ────────────────────────────────────
    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentReport(int studentId)
    {
        var student = await _context.Students.FindAsync(studentId);
        if (student is null)
            return NotFound(new { message = "Student not found" });

        var enrollments = await _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .ToListAsync();

        var certificates = await _context.Certificates
            .Include(c => c.Course)
            .Where(c => c.StudentId == studentId)
            .ToListAsync();

        var quizAttempts = await _context.QuizAttempts
            .Include(a => a.Quiz)
            .Where(a => a.StudentId == studentId)
            .ToListAsync();

        var totalSpent = await _context.Payments
            .Where(p => p.StudentId == studentId)
            .SumAsync(p => p.Amount);

        return Ok(new
        {
            studentId,
            studentName = $"{student.FirstName} {student.LastName}",
            email = student.Email,
            totalEnrollments = enrollments.Count,
            completedCourses = enrollments.Count(e => e.IsCompleted),
            totalCertificates = certificates.Count,
            totalQuizAttempts = quizAttempts.Count,
            passedQuizzes = quizAttempts.Count(a => a.IsPassed),
            totalSpent,
            enrollments = enrollments.Select(e => new
            {
                e.Id,
                CourseTitle = e.Course.Title,
                e.EnrolledAt,
                e.IsCompleted,
                e.CompletedAt
            }),
            certificates = certificates.Select(c => new
            {
                c.CertificateNumber,
                CourseTitle = c.Course.Title,
                c.IssuedAt
            })
        });
    }
}