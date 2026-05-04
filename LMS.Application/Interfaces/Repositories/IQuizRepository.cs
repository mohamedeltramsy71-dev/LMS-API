using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Repositories;

public interface IQuizRepository : IGenericRepository<Quiz>
{
    Task<Quiz?> GetQuizWithQuestionsAsync(int quizId);
    Task<IEnumerable<Quiz>> GetCourseQuizzesAsync(int courseId);
}