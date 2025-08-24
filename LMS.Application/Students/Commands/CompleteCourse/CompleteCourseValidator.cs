using FluentValidation;

namespace LMS.Application.Students.Commands.CompleteCourse;

public sealed class CompleteCourseValidator : AbstractValidator<CompleteCourseCommand>
{
    public CompleteCourseValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
    }
}