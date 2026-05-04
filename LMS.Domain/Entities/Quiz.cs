using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class Quiz : BaseEntity
{
    public int CourseId { get; set; }
    public int? LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PassingScore { get; set; }
    public bool IsActive { get; set; } = true;

    public Course Course { get; set; } = null!;
    public Lesson? Lesson { get; set; }
    public ICollection<Question> Questions { get; set; } = [];
    public ICollection<QuizAttempt> QuizAttempts { get; set; } = [];
}