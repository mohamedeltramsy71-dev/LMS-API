using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Services.Implementations;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ProcessPaymentAsync(
        int studentId, int courseId, decimal amount, string paymentMethod)
    {
        var payment = new Payment
        {
            StudentId = studentId,
            CourseId = courseId,
            Amount = amount,
            PaymentMethod = paymentMethod,
            Status = PaymentStatus.Completed,
            PaidAt = DateTime.UtcNow,
            TransactionId = Guid.NewGuid().ToString()
        };

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsCoursePaidAsync(int studentId, int courseId)
    {
        var payments = await _unitOfWork.Students.GetByIdAsync(studentId);
        return payments?.Payments
            .Any(p => p.CourseId == courseId &&
                      p.Status == PaymentStatus.Completed) ?? false;
    }
}