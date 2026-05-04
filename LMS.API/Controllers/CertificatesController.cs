using LMS.Application.Interfaces;
using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CertificatesController : ControllerBase
{
    private readonly LmsDbContext _context;
    private readonly IEmailService _emailService;

    public CertificatesController(LmsDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateCertificate(
        [FromQuery] int studentId,
        [FromQuery] int courseId)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId
                                   && e.CourseId == courseId);

        if (enrollment is null)
            return BadRequest(new { message = "Student is not enrolled in this course" });

        var course = await _context.Courses
            .Include(c => c.Lessons)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course is null)
            return NotFound(new { message = "Course not found" });

        var totalLessons = course.Lessons.Count;
        if (totalLessons == 0)
            return BadRequest(new { message = "Course has no lessons" });

        var completedLessons = await _context.LessonProgresses
            .CountAsync(lp => lp.EnrollmentId == enrollment.Id
                            && lp.IsCompleted);

        var progress = (double)completedLessons / totalLessons * 100;

        if (progress < 100)
            return BadRequest(new { message = $"Course not completed yet. Progress: {Math.Round(progress, 2)}%" });

        var existing = await _context.Certificates
            .FirstOrDefaultAsync(c => c.StudentId == studentId
                                   && c.CourseId == courseId);

        if (existing is not null)
            return BadRequest(new { message = "Certificate already issued", certificateNumber = existing.CertificateNumber });

        var certificate = new LMS.Domain.Entities.Certificate
        {
            StudentId = studentId,
            CourseId = courseId,
            CertificateNumber = $"LMS-{courseId}-{studentId}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            IssuedAt = DateTime.UtcNow
        };

        await _context.Certificates.AddAsync(certificate);

        enrollment.IsCompleted = true;
        enrollment.CompletedAt = DateTime.UtcNow;
        _context.Enrollments.Update(enrollment);

        await _context.SaveChangesAsync();

        try
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student is not null)
            {
                await _emailService.SendCertificateEmailAsync(
                    student.Email,
                    $"{student.FirstName} {student.LastName}",
                    course.Title,
                    certificate.CertificateNumber);
            }
        }
        catch { }

        return Ok(new
        {
            message = "Certificate issued successfully! 🎓",
            certificateNumber = certificate.CertificateNumber,
            issuedAt = certificate.IssuedAt,
            studentId = certificate.StudentId,
            courseId = certificate.CourseId
        });
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentCertificates(int studentId)
    {
        var certificates = await _context.Certificates
            .Include(c => c.Course)
                .ThenInclude(c => c.Instructor)
            .Where(c => c.StudentId == studentId)
            .Select(c => new
            {
                c.Id,
                c.CertificateNumber,
                c.IssuedAt,
                CourseTitle = c.Course.Title,
                InstructorName = $"{c.Course.Instructor.FirstName} {c.Course.Instructor.LastName}"
            })
            .ToListAsync();

        return Ok(certificates);
    }

    [HttpGet("verify/{certificateNumber}")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyCertificate(string certificateNumber)
    {
        var certificate = await _context.Certificates
            .Include(c => c.Student)
            .Include(c => c.Course)
                .ThenInclude(c => c.Instructor)
            .FirstOrDefaultAsync(c => c.CertificateNumber == certificateNumber);

        if (certificate is null)
            return NotFound(new { message = "Certificate not found or invalid" });

        return Ok(new
        {
            isValid = true,
            certificateNumber = certificate.CertificateNumber,
            studentName = $"{certificate.Student.FirstName} {certificate.Student.LastName}",
            courseTitle = certificate.Course.Title,
            instructorName = $"{certificate.Course.Instructor.FirstName} {certificate.Course.Instructor.LastName}",
            issuedAt = certificate.IssuedAt
        });
    }
}