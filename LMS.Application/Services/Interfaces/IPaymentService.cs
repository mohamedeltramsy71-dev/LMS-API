namespace LMS.Application.Services.Interfaces;

public interface IPaymentService
{
    Task<bool> ProcessPaymentAsync(int studentId, int courseId, decimal amount, string paymentMethod);
    Task<bool> IsCoursePaidAsync(int studentId, int courseId);
}