using LMS.Application.DTOs.Quiz;

namespace LMS.Application.Services.Interfaces;

public interface IQuizService
{
    Task<QuizDto?> GetQuizAsync(int quizId);
    Task<QuizAttemptDto> SubmitQuizAsync(SubmitQuizDto dto);
    Task<IEnumerable<QuizAttemptDto>> GetStudentAttemptsAsync(int studentId, int quizId);
}