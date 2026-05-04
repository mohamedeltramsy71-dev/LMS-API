using LMS.Application.Services.Interfaces;
using LMS.Infrastructure.Data;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly LmsDbContext _context;

    public PaymentsController(IPaymentService paymentService, LmsDbContext context)
    {
        _paymentService = paymentService;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> ProcessPayment(
        [FromQuery] int studentId,
        [FromQuery] int courseId,
        [FromQuery] decimal amount,
        [FromQuery] string paymentMethod)
    {
        var course = await _context.Courses.FindAsync(courseId);
        if (course is null)
            return NotFound(new { message = "Course not found" });

        var student = await _context.Students.FindAsync(studentId);
        if (student is null)
            return NotFound(new { message = "Student not found" });

        var existing = await _context.Payments
            .FirstOrDefaultAsync(p => p.StudentId == studentId
                                   && p.CourseId == courseId
                                   && p.Status == PaymentStatus.Completed);
        if (existing is not null)
            return BadRequest(new { message = "Course already paid" });

        var payment = new Payment
        {
            StudentId = studentId,
            CourseId = courseId,
            Amount = amount,
            Currency = "USD",
            Status = PaymentStatus.Completed,
            PaymentMethod = paymentMethod,
            TransactionId = Guid.NewGuid().ToString(),
            PaidAt = DateTime.UtcNow
        };

        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            transactionId = payment.TransactionId,
            amount = payment.Amount,
            currency = payment.Currency,
            paidAt = payment.PaidAt
        });
    }

    [HttpGet("check")]
    public async Task<IActionResult> CheckPayment(
        [FromQuery] int studentId,
        [FromQuery] int courseId)
    {
        var isPaid = await _context.Payments
            .AnyAsync(p => p.StudentId == studentId
                        && p.CourseId == courseId
                        && p.Status == PaymentStatus.Completed);

        return Ok(new { isPaid });
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentPayments(int studentId)
    {
        var payments = await _context.Payments
            .Include(p => p.Course)
            .Where(p => p.StudentId == studentId)
            .Select(p => new
            {
                p.Id,
                p.CourseId,
                CourseTitle = p.Course.Title,
                p.Amount,
                p.Currency,
                p.Status,
                p.PaymentMethod,
                p.TransactionId,
                p.PaidAt
            })
            .ToListAsync();

        return Ok(payments);
    }
}