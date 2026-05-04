using FluentValidation;
using LMS.Application.DTOs.Course;

namespace LMS.Application.Validators;

public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
{
    public CreateCourseDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be 0 or greater");

        RuleFor(x => x)
            .Must(x => x.IsFree || x.Price > 0)
            .WithMessage("Paid course must have a price greater than 0");
    }
}