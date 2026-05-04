namespace LMS.Application.DTOs.Quiz;

public class SubmitQuizDto
{
    public int StudentId { get; set; }
    public int QuizId { get; set; }
    public List<SubmitAnswerDto> Answers { get; set; } = [];
}

public class SubmitAnswerDto
{
    public int QuestionId { get; set; }
    public int SelectedAnswerId { get; set; }
}