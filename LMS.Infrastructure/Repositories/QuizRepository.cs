using LMS.Application.Interfaces.Repositories;
using LMS.Domain.Entities;
using LMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class QuizRepository : GenericRepository<Quiz>, IQuizRepository
{
    public QuizRepository(LmsDbContext context) : base(context) { }

    public async Task<Quiz?> GetQuizWithQuestionsAsync(int quizId)
        => await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == quizId);

    public async Task<IEnumerable<Quiz>> GetCourseQuizzesAsync(int courseId)
        => await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .Where(q => q.CourseId == courseId)
            .ToListAsync();
}