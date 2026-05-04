using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Repositories;

public interface IInstructorRepository : IGenericRepository<Instructor>
{
    Task<Instructor?> GetByEmailAsync(string email);
    Task<Instructor?> GetInstructorWithCoursesAsync(int instructorId);
}