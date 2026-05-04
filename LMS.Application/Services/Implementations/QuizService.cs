using LMS.Application.DTOs.Quiz;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Domain.Entities;

namespace LMS.Application.Services.Implementations;

public class QuizService : IQuizService
{
    private readonly IUnitOfWork _unitOfWork;

    public QuizService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<QuizDto?> GetQuizAsync(int quizId)
    {
        var quiz = await _unitOfWork.Quizzes.GetQuizWithQuestionsAsync(quizId);
        if (quiz is null) return null;

        return new QuizDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            PassingScore = quiz.PassingScore,
            LessonId = quiz.LessonId,
            CourseId = quiz.CourseId,
            Questions = quiz.Questions.Select(q => new QuestionDto
            {
                Id = q.Id,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType.ToString(),
                Answers = q.Answers.Select(a => new AnswerDto
                {
                    Id = a.Id,
                    AnswerText = a.AnswerText
                }).ToList()
            }).ToList()
        };
    }

    public async Task<QuizAttemptDto> SubmitQuizAsync(SubmitQuizDto dto)
    {
        var quiz = await _unitOfWork.Quizzes.GetQuizWithQuestionsAsync(dto.QuizId)
            ?? throw new Exception("Quiz not found");

        var attemptAnswers = new List<AttemptAnswer>();
        int score = 0;

        foreach (var submitted in dto.Answers)
        {
            var question = quiz.Questions.FirstOrDefault(q => q.Id == submitted.QuestionId);
            if (question is null) continue;

            var selectedAnswer = question.Answers
                .FirstOrDefault(a => a.Id == submitted.SelectedAnswerId);

            bool isCorrect = selectedAnswer?.IsCorrect ?? false;
            if (isCorrect) score++;

            attemptAnswers.Add(new AttemptAnswer
            {
                QuestionId = submitted.QuestionId,
                SelectedAnswerId = submitted.SelectedAnswerId,
                IsCorrect = isCorrect
            });
        }

        int totalQuestions = quiz.Questions.Count;
        int finalScore = totalQuestions > 0
            ? (int)Math.Round((double)score / totalQuestions * 100)
            : 0;

        var attempt = new QuizAttempt
        {
            QuizId = dto.QuizId,
            StudentId = dto.StudentId,
            Score = finalScore,
            IsPassed = finalScore >= quiz.PassingScore,
            AttemptedAt = DateTime.UtcNow,
            AttemptAnswers = attemptAnswers
        };

        await _unitOfWork.SaveChangesAsync();

        return new QuizAttemptDto
        {
            Id = attempt.Id,
            Score = attempt.Score,
            IsPassed = attempt.IsPassed,
            AttemptedAt = attempt.AttemptedAt
        };
    }

    public async Task<IEnumerable<QuizAttemptDto>> GetStudentAttemptsAsync(
        int studentId, int quizId)
    {
        var attempts = await _unitOfWork.Quizzes.GetCourseQuizzesAsync(quizId);

        return attempts.Select(q => new QuizAttemptDto()).ToList();
    }
}