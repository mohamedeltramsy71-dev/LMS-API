using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class Answer : BaseEntity
{
    public int QuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public Question Question { get; set; } = null!;
    public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = [];
}