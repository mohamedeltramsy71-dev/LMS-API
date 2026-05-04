namespace LMS.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);
    Task SendEnrollmentEmailAsync(string studentEmail, string studentName, string courseTitle);
    Task SendCoursePublishedEmailAsync(string instructorEmail, string instructorName, string courseTitle);
    Task SendCertificateEmailAsync(string studentEmail, string studentName, string courseTitle, string certificateNumber);
}