using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Repositories;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetByEmailAsync(string email);
    Task<Student?> GetStudentWithEnrollmentsAsync(int studentId);
}