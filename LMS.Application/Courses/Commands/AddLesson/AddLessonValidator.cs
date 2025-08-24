using FluentValidation;

namespace LMS.Application.Courses.Commands.AddLesson;

public sealed class AddLessonValidator : AbstractValidator<AddLessonCommand>
{
    public AddLessonValidator()
    {
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.ModuleId).NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.ContentRef)
            .NotEmpty().MaximumLength(2000);

        RuleFor(x => x.Order)
            .GreaterThan(0);
    }
}
