using FluentValidation;

namespace LMS.Application.Courses.Commands.AddModule;

public sealed class AddModuleValidator : AbstractValidator<AddModuleCommand>
{
    public AddModuleValidator()
    {
        RuleFor(x => x.CourseId)
            .NotEmpty().WithMessage("CourseId is required.");

        RuleFor(x => x.Title)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.Order)
            .GreaterThan(0).WithMessage("Order must be positive.");
    }
}