using FluentValidation;

namespace LMS.Application.Courses.Commands.CreateCourse;

public sealed class CreateCourseValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Course title is required.")
            .MaximumLength(200).WithMessage("Title too long (max 200).");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description too long (max 2000).");
    }
}