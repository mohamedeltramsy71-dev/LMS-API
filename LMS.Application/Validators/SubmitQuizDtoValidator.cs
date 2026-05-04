using FluentValidation;
using LMS.Application.DTOs.Quiz;

namespace LMS.Application.Validators;

public class SubmitQuizDtoValidator : AbstractValidator<SubmitQuizDto>
{
    public SubmitQuizDtoValidator()
    {
        RuleFor(x => x.QuizId)
            .GreaterThan(0).WithMessage("QuizId is required");

        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("StudentId is required");

        RuleFor(x => x.Answers)
            .NotEmpty().WithMessage("Answers are required");
    }
}