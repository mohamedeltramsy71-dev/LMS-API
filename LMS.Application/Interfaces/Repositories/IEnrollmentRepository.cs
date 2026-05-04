using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Repositories;

public interface IEnrollmentRepository : IGenericRepository<Enrollment>
{
    Task<Enrollment?> GetEnrollmentAsync(int studentId, int courseId);
    Task<IEnumerable<Enrollment>> GetStudentEnrollmentsAsync(int studentId);
}