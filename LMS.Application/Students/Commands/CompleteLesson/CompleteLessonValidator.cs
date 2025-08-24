using FluentValidation;

namespace LMS.Application.Students.Commands.CompleteLesson;

public sealed class CompleteLessonValidator : AbstractValidator<CompleteLessonCommand>
{
    public CompleteLessonValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.LessonId).NotEmpty();
    }
}