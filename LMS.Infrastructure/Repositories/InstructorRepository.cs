using LMS.Application.Interfaces.Repositories;
using LMS.Domain.Entities;
using LMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class InstructorRepository : GenericRepository<Instructor>, IInstructorRepository
{
    public InstructorRepository(LmsDbContext context) : base(context) { }

    public async Task<Instructor?> GetByEmailAsync(string email)
        => await _context.Instructors
            .FirstOrDefaultAsync(i => i.Email == email);

    public async Task<Instructor?> GetInstructorWithCoursesAsync(int instructorId)
        => await _context.Instructors
            .Include(i => i.Courses)
                .ThenInclude(c => c.Lessons)
            .FirstOrDefaultAsync(i => i.Id == instructorId);
}