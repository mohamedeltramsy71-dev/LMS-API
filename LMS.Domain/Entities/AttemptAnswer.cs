using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class AttemptAnswer : BaseEntity
{
    public int QuizAttemptId { get; set; }
    public int QuestionId { get; set; }
    public int SelectedAnswerId { get; set; }
    public bool IsCorrect { get; set; }

    public QuizAttempt QuizAttempt { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public Answer SelectedAnswer { get; set; } = null!;
}