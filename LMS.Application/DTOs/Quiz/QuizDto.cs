using LMS.Domain.Enums;

namespace LMS.Application.DTOs.Quiz;

public class QuizDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PassingScore { get; set; }
    public int? LessonId { get; set; }
    public int CourseId { get; set; }
    public List<QuestionDto> Questions { get; set; } = [];
}

public class QuestionDto
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public List<AnswerDto> Answers { get; set; } = [];
}

public class AnswerDto
{
    public int Id { get; set; }
    public string AnswerText { get; set; } = string.Empty;
}

public class CreateQuizDto
{
    public int CourseId { get; set; }
    public int? LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PassingScore { get; set; } = 50;
}

public class CreateQuestionDto
{
    public string QuestionText { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public int OrderIndex { get; set; }
    public List<CreateAnswerDto> Answers { get; set; } = [];
}

public class CreateAnswerDto
{
    public string AnswerText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}