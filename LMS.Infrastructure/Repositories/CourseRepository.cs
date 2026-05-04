using LMS.Application.Interfaces.Repositories;
using LMS.Domain.Entities;
using LMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class CourseRepository : GenericRepository<Course>, ICourseRepository
{
    public CourseRepository(LmsDbContext context) : base(context) { }

    public async Task<IEnumerable<Course>> GetPublishedCoursesAsync()
        => await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .Where(c => c.IsPublished)
            .ToListAsync();

    public async Task<Course?> GetCourseWithLessonsAsync(int courseId)
        => await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .FirstOrDefaultAsync(c => c.Id == courseId);

    public async Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId)
        => await _context.Courses
            .Include(c => c.Lessons)
            .Where(c => c.InstructorId == instructorId)
            .ToListAsync();
}