using FluentValidation;

namespace LMS.Application.Students.Commands.Enroll;

public sealed class EnrollValidator : AbstractValidator<EnrollCommand>
{
    public EnrollValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
    }
}