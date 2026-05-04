using LMS.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace LMS.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var email = new MimeMessage();

        email.From.Add(new MailboxAddress(
            _configuration["EmailSettings:DisplayName"] ?? "LMS Platform",
            _configuration["EmailSettings:Email"] ?? ""));

        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };
        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(
            _configuration["EmailSettings:Host"] ?? "smtp.gmail.com",
            int.Parse(_configuration["EmailSettings:Port"] ?? "587"),
            SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:Email"] ?? "",
            _configuration["EmailSettings:Password"] ?? "");

        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }

    public async Task SendEnrollmentEmailAsync(
        string studentEmail, string studentName, string courseTitle)
    {
        var subject = $"Welcome to {courseTitle}! 🎉";
        var body = $"""
            <h2>Hello {studentName}! 👋</h2>
            <p>You have successfully enrolled in <strong>{courseTitle}</strong>.</p>
            <p>Start learning now and good luck! 🚀</p>
            <br/>
            <p>Best regards,</p>
            <p><strong>LMS Platform</strong></p>
            """;

        await SendEmailAsync(studentEmail, subject, body);
    }

    public async Task SendCoursePublishedEmailAsync(
        string instructorEmail, string instructorName, string courseTitle)
    {
        var subject = $"Your course '{courseTitle}' is now live! 🚀";
        var body = $"""
            <h2>Congratulations {instructorName}! 🎉</h2>
            <p>Your course <strong>{courseTitle}</strong> has been published successfully.</p>
            <p>Students can now enroll and start learning!</p>
            <br/>
            <p>Best regards,</p>
            <p><strong>LMS Platform</strong></p>
            """;

        await SendEmailAsync(instructorEmail, subject, body);
    }

    public async Task SendCertificateEmailAsync(
        string studentEmail, string studentName,
        string courseTitle, string certificateNumber)
    {
        var subject = "🎓 Congratulations! You earned a certificate!";
        var body = $"""
            <h2>Congratulations {studentName}! 🎓</h2>
            <p>You have successfully completed <strong>{courseTitle}</strong>!</p>
            <p>Your certificate number is: <strong>{certificateNumber}</strong></p>
            <p>You can verify your certificate anytime using this number.</p>
            <br/>
            <p>Keep learning and growing! 🚀</p>
            <p><strong>LMS Platform</strong></p>
            """;

        await SendEmailAsync(studentEmail, subject, body);
    }
}