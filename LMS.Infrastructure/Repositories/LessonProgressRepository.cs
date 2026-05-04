using LMS.Application.Interfaces.Repositories;
using LMS.Domain.Entities;
using LMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class LessonProgressRepository : GenericRepository<LessonProgress>, ILessonProgressRepository
{
    public LessonProgressRepository(LmsDbContext context) : base(context) { }

    public async Task<LessonProgress?> GetProgressAsync(int enrollmentId, int lessonId)
        => await _context.LessonProgresses
            .FirstOrDefaultAsync(lp => lp.EnrollmentId == enrollmentId
                                    && lp.LessonId == lessonId);

    public async Task<IEnumerable<LessonProgress>> GetEnrollmentProgressAsync(int enrollmentId)
        => await _context.LessonProgresses
            .Where(lp => lp.EnrollmentId == enrollmentId)
            .ToListAsync();
}